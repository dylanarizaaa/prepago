using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace _4.SeguridadTransversal.Entidades.Recursos
{
    public class Encripcion
    {
        private readonly string EncryptionKey;
        private readonly string PDB;

        public Encripcion()
        {
            EncryptionKey = Base64Decode(RecursosAplicacion.KeyEncryipt);
            PDB = Base64Decode(RecursosAplicacion.PDB);
        }

        public static string GetSecretHash(string username, string appClientId, string appSecretKey)
        {
            string dataString = username + appClientId;
            byte[] data = Encoding.UTF8.GetBytes(dataString);
            byte[] key = Encoding.UTF8.GetBytes(appSecretKey);
            return Convert.ToBase64String(HmacSHA256(data, key));
        }

        public static byte[] HmacSHA256(byte[] data, byte[] key)
        {
            using HMACSHA256 shaAlgorithm = new(key);
            byte[] result = shaAlgorithm.ComputeHash(data);
            return result;
        }

        public static string Base64Decode(string str)
        {
            try
            {
                byte[] decbuff = Convert.FromBase64String(str);
                return Encoding.UTF8.GetString(decbuff);
            }
            catch
            {
                //si se envia una cadena si codificación base64, mandamos vacio
                return "";
            }
        }

        /// <summary>
        /// Metodo Para Cifrar Cadenas con AES128
        /// </summary>
        /// <param name="encryptString"></param>
        /// <returns></returns>
        public string Encrypt(string encryptString)
        {
            byte[] clearBytes = Encoding.Unicode.GetBytes(encryptString);
            using (Aes encryptor = Aes.Create())
            {
                byte[] bytes = Encoding.Default.GetBytes(PDB);
                Rfc2898DeriveBytes pdb = new(EncryptionKey, bytes);
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using MemoryStream ms = new();
                using (CryptoStream cs = new(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(clearBytes, 0, clearBytes.Length);
                    cs.Close();
                }
                encryptString = Convert.ToBase64String(ms.ToArray());
            }
            return encryptString;
        }

        /// <summary>
        /// Metodo Para Descifrar Cadenas con AES128
        /// </summary>
        /// <param name="cipherText"></param>
        /// <returns></returns>
        public string Decrypt(string cipherText)
        {
            cipherText = cipherText.Replace(" ", "+");
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                byte[] bytes = Encoding.Default.GetBytes(PDB);
                Rfc2898DeriveBytes pdb = new(EncryptionKey, bytes);
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using MemoryStream ms = new();
                using (CryptoStream cs = new(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(cipherBytes, 0, cipherBytes.Length);
                    cs.Close();
                }
                cipherText = Encoding.Unicode.GetString(ms.ToArray());
            }
            return cipherText;
        }
    }
}
