using System;
using System.IO;
using System.Security.Cryptography;
using System.Collections.Generic;
using System.Numerics;
using Microsoft.VisualBasic;

class Secret
{    
    const string dirName = "cipher";

    // Should normally store this with the ciphertext but declaring here for sake of brevity
    const string salt = "91BUz";

    // Identifier is key, val is ciphertext
    Dictionary<string, Vector2<string, string>> hashes;

    static void Main(string[] args)
    {
        Directory.CreateDirectory(dirName);
        loadHashes();

        string identifier = "init";

        // Continually read input until no identifier is provided
        while (identifier != null && !identifier.Equals(""))
        {
            Console.Write("\nPlease enter a file encryption identifier:\n >> ");
            string identifier = Console.ReadLine();

            if (hashes.ContainsKey(identifier))
            {
                Console.Write("\nPlease enter password for " + line + ":\n >> ");
                string passAttempt = Console.ReadLine();
                string hash = hashes[identifier];
                SHA3_256 sha = SHA3_256.Create();
                string hashAttempt = sha.ComputeHash(passAttempt + salt);

                if (!hashAttempt.Equals(hash))
                {
                    Console.WriteLine("Incorrect password for " + identifier);
                    continue;
                }

                // If the hash is correct, we retrieve the file and decrypt it using the user's input as the key
                getFile(identifier);
            }

            else
            {
                Console.Write("Do you wish to encrypt a new file with identifier " + identifier + "? Y/n\n >> ");
                string response = Console.ReadLine();
                response = response.ToLower();

                if (!response.Equals("y"))
                {
                    continue;
                }

                newFile(identifier);

                continue;
            }
        }

        return;
    }

    static void loadHashes()
    {
        
    }

    static void getFile(string id)
    {
        try
            {
                FileStream fs = Open("cipher\\" + id + "-pword.txt", FileMode.Open);
                FileStream ivfs = Open("cipher\\" + id + "-iv.txt", FileMode.Open);
                string iv = ivfs.ReadAllText();

                Aes aes = Aes.Create();
                // Code below is lifted pretty much verbatim from C# doc
                CryptoStream cs = new CryptoStream(fs, aes.CreateDecryptor(passAttempt, (byte[]) iv), CryptoStreamMode.Read);
                StreamReader decryptReader = new(cs);
                string decrypt = await decryptReader.ReadToEndAsync();

                FileStream fout = Open(id + "-decrypt.txt", FileMode.OpenOrCreate);
                await fout.WriteAsync((byte[]) decrypt);
                Console.WriteLine("File successfully decrypted and stored in " + id + "-decrypt.txt");
                
                fs.Close();
                ivfs.Close();
                fout.Close();

            } catch (Exception e)
            {
                Console.WriteLine($"Issue decrypting file: {e}\n Returning...");
            }
    }
    static async Task newFile(string id)
    {
        try
        {
            Console.WriteLine("Please specify a file to encrypt: \n >> ");
            string fname = Console.ReadLine();
            // Will throw an exception if it doesn't exist, which we have handled below
            FileStream fin = Open(fname, FileMode.Open);

            Console.WriteLine("Please enter a password for " + id + ":\n >> ");
            string pass = Console.ReadLine();
            Console.WriteLine("Please confirm password:\n >> ");
            string pass2 = Console.ReadLine();

            if (!pass.Equals(pass2))
            {
                Console.WriteLine("Passwords do not match. Returning...");
                return;
            }

            string newHashIn = pass + salt;
            SHA3_256 sha = SHA3_256.Create();
            byte[] newHash = sha.ComputeHash(newHashIn + salt);
            FileStream pfout = Open("ciphers\\" + id + "-pword.txt", FileMode.Create);
            await pfout.WriteAsync(newHash, 0, newHash.length);
            pfout.Close();

            Aes aes = Aes.Create();
            byte[] key = (byte[]) pass;
            aes.Key = key;
            byte[] iv = aes.IV;

            FileStream ivfout = Open("ciphers\\" + id + "-iv.txt", FileMode.Create);
            await ivfout.WriteAsync(iv, 0, iv.Length);
            ivfout.Close();

            FileStream fout = Open("ciphers\\" + id + "-cipher.txt", FileMode.Create);

            CryptoStream cs = new(fout, aes.CreateEncryptor(), CryptoStreamMode.Write());
            StreamWriter sw = new(cs);
            sw.WriteLine(await fin.ReadAllText());
            fin.Close();
            fout.Close();
            Console.WriteLine("File encrypted");
            

        } catch (Exception e)
        {
            // Would be better to catch different exceptions and specify what failed, but this is a small demo
            // so I will omit that for sake of brevity
            Console.WriteLine($"Issue creating new encrypted file: {e}\n Returning...");
        }
    }
}