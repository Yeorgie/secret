using System;
using System.IO;
using System.Security.Cryptography;
using System.Collections.Generic;
using System.Numerics;
using Microsoft.VisualBasic;
using System.Text;

class Secret
{    
    const string dirName = "cipher";

    // Should normally store this with the ciphertext but declaring here for sake of brevity
    const string salt = "91BUz";

    static void Main(string[] args)
    {
        // Identifier is key, val is ciphertext
        Directory.CreateDirectory(dirName);
        Dictionary<string, string> hashes = new Dictionary<string, string>();
        loadHashes(hashes);

        string identifier = "init";

        // Continually read input until no identifier is provided
        while (identifier != null && !identifier.Equals(""))
        {
            Console.Write("\nPlease enter a file encryption identifier:\n >> ");
            identifier = Console.ReadLine()!;

            if (identifier.Equals(""))
            {
                return;
            }

            if (hashes.ContainsKey(identifier))
            {
                Console.Write("\nPlease enter password for " + identifier + ":\n >> ");
                string passAttempt = Console.ReadLine()!;
                string hash = hashes[identifier];
                SHA3_256 sha = SHA3_256.Create();
                string hashAttempt = Encoding.ASCII.GetString(sha.ComputeHash(Encoding.ASCII.GetBytes(passAttempt + salt)));

                if (!hashAttempt.Equals(hash))
                {
                    Console.WriteLine("Incorrect password for " + identifier);
                    continue;
                }

                // If the hash is correct, we retrieve the file and decrypt it using the user's input as the key
                getFile(identifier, passAttempt);
            }

            else
            {
                Console.Write("Do you wish to encrypt a new file with identifier " + identifier + "? Y/n\n >> ");
                string response = Console.ReadLine()!;
                response = response.ToLower();

                if (!response.Equals("y"))
                {
                    continue;
                }

                hashes = newFile(identifier, hashes);

                continue;
            }
        }

        return;
    }

    static Dictionary<string, string> loadHashes(Dictionary<string, string> dict)
    {
        // Don't want a try catch here because we want the program to halt if this doesn't work
        foreach (string file in Directory.EnumerateFiles("cipher", "*-pword.txt"))
        {
            string id = file.Substring(0, file.Length - 10);
            string hash = File.ReadAllText(file);
            dict.Add(id, hash);
        }

        return dict;
    }

    static void getFile(string id, string passAttempt)
    {
        try
            {
                byte[] iv = Encoding.ASCII.GetBytes(File.ReadAllText("cipher\\" + id + "-iv.txt"));
                byte[] cipher = Encoding.ASCII.GetBytes(File.ReadAllText("cipher\\" + id + "-cipher.txt"));
                byte[] pat = Encoding.ASCII.GetBytes(passAttempt);
                Aes aes = Aes.Create();
                // Code below is lifted pretty much verbatim from C# doc
                string decrypt = DecryptStringFromBytes_Aes(cipher, pat, iv);

                FileStream fout = File.Open(id + "-decrypt.txt", FileMode.OpenOrCreate);
                fout.Write(Encoding.ASCII.GetBytes(decrypt));
                Console.WriteLine("File successfully decrypted and stored in " + id + "-decrypt.txt");
                
                fout.Close();

            } catch (Exception e)
            {
                Console.WriteLine($"Issue decrypting file: {e}\n Returning...");
            }
    }
    static Dictionary<string, string> newFile(string id, Dictionary<string, string> dict)
    {
        try
        {
            Console.Write("Please specify a file to encrypt: \n >> ");
            string fname = Console.ReadLine()!;
            // Will throw an exception if it doesn't exist, which we have handled below

            byte[] unencrypted = Encoding.ASCII.GetBytes(File.ReadAllText(fname));

            Console.Write("Please enter a password for " + id + ":\n >> ");
            string pass = Console.ReadLine()!;
            Console.Write("Please confirm password:\n >> ");
            string pass2 = Console.ReadLine()!;

            if (!pass.Equals(pass2))
            {
                Console.WriteLine("Passwords do not match. Returning...");
                return dict;
            }

            string newHashIn = pass + salt;
            SHA3_256 sha = SHA3_256.Create();
            byte[] newHash = sha.ComputeHash(Encoding.ASCII.GetBytes(newHashIn));
            FileStream pfout = File.Open("cipher\\" + id + "-pword.txt", FileMode.Create);
            pfout.Write(newHash, 0, newHash.Length);
            pfout.Close();

            Aes aes = Aes.Create();
            int keyLen = aes.Key.Length;

            while (pass.Length < keyLen)
            {
                pass += " ";
            }

            byte[] key = Encoding.ASCII.GetBytes(pass);

            aes.Key = key;
            byte[] iv = aes.IV;

            FileStream ivfout = File.Open("cipher\\" + id + "-iv.txt", FileMode.Create);
            ivfout.Write(iv, 0, iv.Length);
            ivfout.Close();

            byte[] encrypted = EncryptStringToBytes_Aes(Encoding.ASCII.GetString(unencrypted), aes.Key, aes.IV);

            FileStream fout = File.Open("cipher\\" + id + "-cipher.txt", FileMode.Create);
            fout.Write(encrypted, 0, encrypted.Length);

            fout.Close();
            Console.WriteLine("File encrypted");

            SHA3_256 sha2 = SHA3_256.Create();
            string hashAttempt = Encoding.ASCII.GetString(sha2.ComputeHash(Encoding.ASCII.GetBytes(pass + salt)));
            dict.Add(id, hashAttempt);

            return dict;

        } catch (Exception e)
        {
            // Would be better to catch different exceptions and specify what failed, but this is a small demo
            // so I will omit that for sake of brevity
            Console.WriteLine($"Issue creating new encrypted file: {e}\n Returning...");
            return dict;
        }
    }

    // All code below here has been shamelessly copied from the C# documentation at 
    // https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.aes?view=net-10.0
    static byte[] EncryptStringToBytes_Aes(string plainText, byte[] Key, byte[] IV)
        {
            // Check arguments.
            if (plainText == null || plainText.Length <= 0)
                throw new ArgumentNullException("plainText");
            if (Key == null || Key.Length <= 0)
                throw new ArgumentNullException("Key");
            if (IV == null || IV.Length <= 0)
                throw new ArgumentNullException("IV");
            byte[] encrypted;

            // Create an Aes object
            // with the specified key and IV.
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Key;
                aesAlg.IV = IV;

                // Create an encryptor to perform the stream transform.
                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                // Create the streams used for encryption.
                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                        {
                            //Write all data to the stream.
                            swEncrypt.Write(plainText);
                        }
                    }

                    encrypted = msEncrypt.ToArray();
                }
            }

            // Return the encrypted bytes from the memory stream.
            return encrypted;
        }

        static string DecryptStringFromBytes_Aes(byte[] cipherText, byte[] Key, byte[] IV)
        {
            // Check arguments.
            if (cipherText == null || cipherText.Length <= 0)
                throw new ArgumentNullException("cipherText");
            if (Key == null || Key.Length <= 0)
                throw new ArgumentNullException("Key");
            if (IV == null || IV.Length <= 0)
                throw new ArgumentNullException("IV");

            // Declare the string used to hold
            // the decrypted text.
            string plaintext = null;

            // Create an Aes object
            // with the specified key and IV.
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Key;
                aesAlg.IV = IV;

                // Create a decryptor to perform the stream transform.
                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                // Create the streams used for decryption.
                using (MemoryStream msDecrypt = new MemoryStream(cipherText))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                        {

                            // Read the decrypted bytes from the decrypting stream
                            // and place them in a string.
                            plaintext = srDecrypt.ReadToEnd();
                        }
                    }
                }
            }

            return plaintext;
        }

}