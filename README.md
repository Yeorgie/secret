# secret
A simple CLI-based encryption/decryption utility for txt files on windows

## Usage
Install C# and run from VSCode to start the CLI application, then follow the prompts. Files specified for encryption must be identified in relation to the working directory. Once encrypted, specified files will be deleted (if permission exists). When a file is decrypted, it will be added to the working directory.

## Purpose
This is a tiny project I'm writing for an interview at a company. This company deals with medical data, so I thought it would be useful to demonstrate my ability to safely and securely store data that would be resistant to attacks in the case of leaked ciphertext.

## Design
On startup, the system loads into main memory a keyed dictionary containing a series of identifiers and their corresponding ciphertext. The system follows a very simple prompt loop. When the user provides an identifier, the program checks whether this identifier is already in use.

If the identifier does not exist, the user is asked to specify a file. When the file is specified, the user is asked to input a password, then asked to input again to verify. A salt is generated as a random int, is appended to the user's plaintext, and is then hashed using SHA-3. the ciphertext then stored locally as a variable. Next, the user is asked to specify a file to encrypt. As long as a valid file is specified, and the file may be read, the program outputs three files to the directory `ciphers`: `<identifier>-pword.txt`, `<identifier>-iv.txt`, and `<identifier>-file.txt`. The original file is then deleted.

If the identifier exists, the user is asked to input the password for the given identifier. The program then takes their input, salts it, and hashes it with SHA-3 using a given initialization vector, then compares with the salted hash stored. If the hashes match, the plaintext from the user is used as a key to decrypt and write out the ciphertext using AES encryption. If the hashes do not match, the password was incorrect, and the program returns to asking which identifier to access.

## Functions


## Potential Vulnerabilities
