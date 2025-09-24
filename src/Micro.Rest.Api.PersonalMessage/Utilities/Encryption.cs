using System;
using System.IO;
using System.Security.Cryptography;


namespace Micro.Rest.Api.PersonalMessage.Utilities
{
    /// <summary>
    ///  Encryption Class
    /// </summary>
    public class Encryption
    {    /// <summary>
         ///  Encrypt Method
         /// </summary>
        public string Encrypt(string text, string key, out string iv)
        {
            byte[] encrypted;
            using (var rij = new RijndaelManaged())
            {
                rij.Key = Convert.FromBase64String(key);
                iv = Convert.ToBase64String(rij.IV);
                using (var ms = new MemoryStream())
                {
                    using (var cs = new CryptoStream(ms, rij.CreateEncryptor(rij.Key, rij.IV), CryptoStreamMode.Write))
                    using (var sw = new StreamWriter(cs))
                    {
                        sw.Write(text);
                    }
                    encrypted = ms.ToArray();
                }
            }
            return Convert.ToBase64String(encrypted);
        }

    }
}