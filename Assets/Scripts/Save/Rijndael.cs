using UnityEngine;
using System;
using System.Text;
using System.IO;
using System.Security.Cryptography;

class AesEncryptionService
{
    // Decrypts encrypted byte array using a provided key
    public string DecryptMessage(byte[] encryptedData, string key)
    {
        string decryptedText = "";

        try
        {
            byte[] iv = Encoding.ASCII.GetBytes("1234567890123456");
            byte[] keyBytes = Encoding.ASCII.GetBytes(key);

            using (RijndaelManaged aes = new RijndaelManaged())
            {
                aes.Key = keyBytes;
                aes.IV = iv;

                decryptedText = DecryptFromBytes(encryptedData, aes.Key, aes.IV);
            }
        }
        catch (Exception ex)
        {
            Debug.LogFormat("Decryption Error: {0}", ex.Message);
        }

        return decryptedText;
    }

    // Encrypts plain text using a provided key
    public byte[] EncryptMessage(string plainText, string key)
    {
        byte[] encryptedBytes = null;

        try
        {
            byte[] iv = Encoding.ASCII.GetBytes("1234567890123456");
            byte[] keyBytes = Encoding.ASCII.GetBytes(key);

            using (RijndaelManaged aes = new RijndaelManaged())
            {
                aes.Key = keyBytes;
                aes.IV = iv;

                encryptedBytes = EncryptToBytes(plainText, aes.Key, aes.IV);
            }
        }
        catch (Exception ex)
        {
            Debug.LogFormat("Encryption Error: {0}", ex.Message);
        }

        return encryptedBytes;
    }

    // Internal method to perform encryption
    private static byte[] EncryptToBytes(string plainText, byte[] key, byte[] iv)
    {
        if (string.IsNullOrEmpty(plainText))
            throw new ArgumentNullException(nameof(plainText));
        if (key == null || key.Length == 0)
            throw new ArgumentNullException(nameof(key));
        if (iv == null || iv.Length == 0)
            throw new ArgumentNullException(nameof(iv));

        using (RijndaelManaged aes = new RijndaelManaged())
        {
            aes.Key = key;
            aes.IV = iv;

            ICryptoTransform encryptor = aes.CreateEncryptor();

            using (MemoryStream memoryStream = new MemoryStream())
            {
                using (CryptoStream cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
                using (StreamWriter writer = new StreamWriter(cryptoStream))
                {
                    writer.Write(plainText);
                }

                return memoryStream.ToArray(); // ✅ Return here inside the block
            }
        }
    }

    // Internal method to perform decryption
    private static string DecryptFromBytes(byte[] cipherText, byte[] key, byte[] iv)
    {
        if (cipherText == null || cipherText.Length == 0)
            throw new ArgumentNullException(nameof(cipherText));
        if (key == null || key.Length == 0)
            throw new ArgumentNullException(nameof(key));
        if (iv == null || iv.Length == 0)
            throw new ArgumentNullException(nameof(iv));

        using (RijndaelManaged aes = new RijndaelManaged())
        {
            aes.Key = key;
            aes.IV = iv;

            ICryptoTransform decryptor = aes.CreateDecryptor();

            using (MemoryStream memoryStream = new MemoryStream(cipherText))
            using (CryptoStream cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read))
            using (StreamReader reader = new StreamReader(cryptoStream))
            {
                return reader.ReadToEnd(); // ✅ Read decrypted text
            }
        }
    }
}
