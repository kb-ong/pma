using System;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;

namespace Micro.Service.Core.Utilities
{
    public class Cryptography
    {
        //CONSTANT VALUES
        private const int SALT_BYTE_SIZE = 20;
        private const int HASH_BYTE_SIZE = 20;
        private const int PBKDF2_ITERATIONS = 1000;

        private const int CODELENGTH = 30;
        private const char CHR21 = (char)21;
        private const int DEFAULT_ENCODING_UNICODE = 1;

        private static byte[] _saltBytes = {0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d,
                        0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76}; 
        private const char HASHSALTDELIMITER = ':';

        //STATIC METHODS
        public static string CreateHashWithSalt(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new System.Exception("Value for hashing cannot be empty");
            }

            //Generate a random salt value
            RNGCryptoServiceProvider _proRNG = new RNGCryptoServiceProvider();
            byte[] _bytSalt = new byte[SALT_BYTE_SIZE];
            _proRNG.GetBytes(_bytSalt);

            //Apply salting and hashing to the password
            byte[] _bytHash = PBKDF2(value, _bytSalt, PBKDF2_ITERATIONS, HASH_BYTE_SIZE);

            //Return a string value considing of the SALT value and HASHED output
            return Convert.ToBase64String(_bytSalt) + HASHSALTDELIMITER.ToString() + Convert.ToBase64String(_bytHash);
        }
        public static bool ValidateHashWithSalt(string value, string hash)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new System.Exception("Value for hashing cannot be empty");
            }

            if (string.IsNullOrEmpty(hash))
            {
                throw new System.Exception("Hashed value cannot be empty");
            }

            //Extract the salt and hashed value from the dbValue
            string[] _strSplit = hash.Split(HASHSALTDELIMITER);
            byte[] _bytSalt = Convert.FromBase64String(_strSplit[0]);
            byte[] _bytHash = Convert.FromBase64String(_strSplit[1]);

            //Apply salting and hashing to the password
            byte[] testHash = PBKDF2(value, _bytSalt, PBKDF2_ITERATIONS, HASH_BYTE_SIZE);

            //Compare the user input password (hashed output) against that in the DB
            return SlowEquals(_bytHash, testHash);
        }
        public static string CreateHashCustom(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new System.Exception("Value for hashing cannot be empty");
            }

            int codeSpace = CODELENGTH - value.Length;

            if (codeSpace > 1)
            {
                for (int passwordChar = 1; passwordChar <= codeSpace; passwordChar++)
                    value += CHR21;
            }

            double newCode = 1;

            for (int position = 0; position < CODELENGTH; position++)
            {
                newCode *= CODELENGTH + StringToAsc(value.Substring(position, 1)) * (position + 1);
            }

            value = newCode.ToString(CultureInfo.InvariantCulture);
            string passwordHex = String.Empty;

            const int charLength = 3;
            for (int position = 0; position < value.Length; position++)
            {
                int length = position + charLength;
                if (length > value.Length)
                {
                    passwordHex += Hexcode(value.Substring(position));
                    continue;
                }
                passwordHex += Hexcode(value.Substring(position, charLength));
            }

            string encodedString = String.Empty;
            for (int position = 20; position <= passwordHex.Length - 18; position += 2)
                encodedString += passwordHex.Substring(position - 1, 1);

            return encodedString;
        }
        public static bool ValidateHashCustom(string value, string hash)
        {
            return (CreateHashCustom(value).Equals(hash, StringComparison.InvariantCulture));
        }
        public static string Encrypt(string clearText, string keyPassword)
        {
            // Default Value for Encode Option = 1 (Unicode), used by BOSS
            return EncryptWithSalt(clearText, keyPassword, _saltBytes, DEFAULT_ENCODING_UNICODE);
        }

        public static string EncryptWithSalt(string clearText, string keyPassword, byte[] saltBytes, int encodeOption)
        {
            if (string.IsNullOrWhiteSpace(clearText))
                throw new Exception ("ClearTextRequired");
            if (string.IsNullOrWhiteSpace(keyPassword))
                throw new Exception ("KeyPasswordRequired");

            byte[] clearBytes = EncodeText(encodeOption, clearText);
            
            PasswordDeriveBytes pdb = new PasswordDeriveBytes(keyPassword, saltBytes);

            byte[] encryptedData = Encryption(clearBytes, pdb.GetBytes(32), pdb.GetBytes(16));

            return Convert.ToBase64String(encryptedData);
        }

        public static string Decrypt(string cipherText, string keyPassword)
        {
            // Default Value for Encode Option = 1 (Unicode), used by BOSS
            return DecryptWithSalt(cipherText, keyPassword, _saltBytes, DEFAULT_ENCODING_UNICODE);
        }

        public static string DecryptWithSalt(string cipherText, string keyPassword, byte[] saltBytes, int encodeOption)
        {
            if (string.IsNullOrWhiteSpace(cipherText))
                throw new Exception ("ChiperTextRequired");
            if (string.IsNullOrWhiteSpace(keyPassword))
                throw new Exception ("KeyPasswordRequired");

            byte[] cipherBytes = Convert.FromBase64String(cipherText);

            PasswordDeriveBytes pdb = new PasswordDeriveBytes(keyPassword, saltBytes);

            byte[] decryptedData = Decryption(cipherBytes, pdb.GetBytes(32), pdb.GetBytes(16));

            return DecodeValue(encodeOption,decryptedData);
            
        }

        public static byte[] EncodeText(int option, string input)
        {
            //0 = utf 8
            //1 = unicode
            //2 = ascii 
            //3 = default

            //If, however string is UTF-8 encoded, we must first check if first character is a one or two byte char, then we need to perform same check on second character, and only then we can access the third character. The difference in performance will be the bigger, the longer the string.


            byte[] encoded = null;
            switch (option)
            {
                case 0:
                    encoded = System.Text.Encoding.UTF8.GetBytes(input);
                    break;
                case 1:
                    encoded = System.Text.Encoding.Unicode.GetBytes(input);
                    break;
                case 2:
                    encoded = System.Text.Encoding.ASCII.GetBytes(input);
                    break;
                case 3:
                    encoded = System.Text.Encoding.Default.GetBytes(input);
                    break;
            }

            return encoded;
        }

        public static string DecodeValue(int option, byte[] value)
        {
            string decoded = "";

            switch (option)
            {
                case 0:
                    decoded = System.Text.Encoding.UTF8.GetString(value);
                    break;
                case 1:
                    decoded = System.Text.Encoding.Unicode.GetString(value);
                    break;
                case 2:
                    decoded = System.Text.Encoding.ASCII.GetString(value);
                    break;
                case 3:
                    decoded = System.Text.Encoding.Default.GetString(value);
                    break;
            }

            return decoded;
        }

        public static string GetSalt(string fullToken)
        {
            return fullToken.Split(HASHSALTDELIMITER)[0];
        }
        public static string GetHash(string fullToken)
        {
            return fullToken.Split(HASHSALTDELIMITER)[1];
        }
        public static string CreateFullToken(string salt, string hash)
        {
            return salt + HASHSALTDELIMITER.ToString() + hash;
        }

        //PRIVATE METHODS
        private static byte[] PBKDF2(string password, byte[] salt, int iterations, int outputBytes)
        {
            Rfc2898DeriveBytes _objPBKDF2 = new Rfc2898DeriveBytes(password, salt, iterations);
            return _objPBKDF2.GetBytes(outputBytes);
        }
        private static bool SlowEquals(byte[] a, byte[] b)
        {
            uint diff = (uint)a.Length ^ (uint)b.Length;
            for (int i = 0; i < a.Length && i < b.Length; i++)
                diff |= (uint)(a[i] ^ b[i]);
            return diff == 0;
        }
        private static string Hexcode(string hexString)
        {
            string result = String.Empty;
            for (int position = 0; position < hexString.Length; position++)
            {
                result += StringToAsc(hexString.Substring(position, 1));
            }
            return ToHexString(result);
        }
        private static string ToHexString(string theWord)
        {
            // Get the integral value of the character. 
            int value = Convert.ToInt32(theWord);
            // Convert the decimal value to a hexadecimal value in string form. 
            return String.Format("{0:X}", value);
        }
        private static int StringToAsc(string value)
        {
            if (value.Length == 0)
                return 0;

            if (value.Length > 1)
                value = value[0].ToString(CultureInfo.InvariantCulture);

            return Convert.ToChar(value);
        }
        private static byte[] Encryption(byte[] clearData, byte[] Key, byte[] IV)
        {

            MemoryStream ms = new MemoryStream();

            Rijndael alg = Rijndael.Create();

            alg.Key = Key;

            alg.IV = IV;

            CryptoStream cs = new CryptoStream(ms, alg.CreateEncryptor(), CryptoStreamMode.Write);

            cs.Write(clearData, 0, clearData.Length);

            cs.Close();

            byte[] encryptedData = ms.ToArray();

            return encryptedData;

        }
        private static byte[] Decryption(byte[] cipherData, byte[] Key, byte[] IV)
        {

            MemoryStream ms = new MemoryStream();

            Rijndael alg = Rijndael.Create();

            alg.Key = Key;

            alg.IV = IV;

            CryptoStream cs = new CryptoStream(ms, alg.CreateDecryptor(), CryptoStreamMode.Write);

            cs.Write(cipherData, 0, cipherData.Length);

            cs.Close();

            byte[] decryptedData = ms.ToArray();

            return decryptedData;

        }

    }
}

