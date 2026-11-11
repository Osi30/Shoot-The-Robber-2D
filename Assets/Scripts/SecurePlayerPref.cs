using System.Security.Cryptography;
using System;
using System.Text;
using UnityEngine;
using System.IO;

public class SecurePlayerPref
{
    private static byte[] SALT; // Store as byte array
    private static readonly string SALT_KEY = "Salt"; // Key for storing the salt in PlayerPrefs
    private static readonly string KEY_NAME = "EncryptedData_"; // Use a prefix for keys

    static SecurePlayerPref() // Static constructor to initialize SALT
    {
        string saltString = PlayerPrefs.GetString(SALT_KEY, null);
        if (string.IsNullOrEmpty(saltString)) // Generate and store if it doesn't exist
        {
            saltString = GenerateSalt();
            PlayerPrefs.SetString(SALT_KEY, saltString);
            PlayerPrefs.Save();
        }
        SALT = Convert.FromBase64String(saltString); // Load as byte array
    }


    public static string GenerateSalt(int length = 32)
    {
        using (var rng = RandomNumberGenerator.Create())
        {
            var bytes = new byte[length];
            rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }
    }

    public static void SetString(string key, string value)
    {
        try
        {
            string encryptedValue = Encrypt(value);
            PlayerPrefs.SetString(KEY_NAME + key, encryptedValue); // Add the key to prevent simple overwriting
            PlayerPrefs.Save();
        }
        catch (Exception e)
        {
            Debug.LogError("Error saving PlayerPrefs: " + e.Message);
            // Handle the error appropriately, e.g., show a message to the user.
        }
    }

    public static string GetString(string key, string defaultValue = "")
    {
        try
        {
            string encryptedValue = PlayerPrefs.GetString(KEY_NAME + key, null);

            if (string.IsNullOrEmpty(encryptedValue))
            {
                return defaultValue;
            }

            return Decrypt(encryptedValue);
        }
        catch (Exception e)
        {
            Debug.LogError("Error loading PlayerPrefs: " + e.Message);
            return defaultValue; // Return default value on error
        }
    }

    private static string Encrypt(string plainText)
    {
        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.Key = DeriveKey(); // Derive the encryption key
            aesAlg.IV = GenerateIV(); // Generate a random IV

            using (ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV))
            {
                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        byte[] plaintextBytes = Encoding.UTF8.GetBytes(plainText);
                        csEncrypt.Write(plaintextBytes, 0, plaintextBytes.Length);
                    }
                    byte[] encryptedBytes = msEncrypt.ToArray();

                    // Combine IV and ciphertext for storage (Base64 encoded)
                    byte[] combined = new byte[aesAlg.IV.Length + encryptedBytes.Length];
                    Array.Copy(aesAlg.IV, combined, aesAlg.IV.Length);
                    Array.Copy(encryptedBytes, 0, combined, aesAlg.IV.Length, encryptedBytes.Length);
                    return Convert.ToBase64String(combined);
                }
            }
        }
    }

    private static string Decrypt(string cipherText)
    {
        byte[] combined = Convert.FromBase64String(cipherText);
        byte[] iv = new byte[16]; // AES block size is 16 bytes
        Array.Copy(combined, iv, iv.Length);
        byte[] encryptedBytes = new byte[combined.Length - iv.Length];
        Array.Copy(combined, iv.Length, encryptedBytes, 0, encryptedBytes.Length);


        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.Key = DeriveKey();
            aesAlg.IV = iv;

            using (ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV))
            {
                using (MemoryStream msDecrypt = new MemoryStream(encryptedBytes))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                        {
                            return srDecrypt.ReadToEnd();
                        }
                    }
                }
            }
        }
    }

    private static byte[] DeriveKey()
    {
        // Use a strong key derivation function (e.g., PBKDF2)
        using (var deriveBytes = new Rfc2898DeriveBytes(SALT, SALT, 10000)) // 10000 iterations - adjust as needed
        {
            return deriveBytes.GetBytes(32); // 256-bit key
        }
    }

    private static byte[] GenerateIV()
    {
        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.GenerateIV();
            return aesAlg.IV;
        }
    }
}
