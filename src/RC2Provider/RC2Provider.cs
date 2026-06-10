using System;
using System.IO;
using System.Security.Cryptography;

namespace Encrypt.Plugins
{
    public interface IEncryptionProvider
    {
        string[,] GetEncryptionType();
        byte[]? Encrypt(byte[]? plaintext, byte[]? key, byte[]? iv = null);
        byte[]? Decrypt(byte[]? ciphertext, byte[]? key, byte[]? iv = null);
        byte[]? GenerateKey();
        byte[]? GenerateIV();
    }

    public class RC2Provider : IEncryptionProvider
    {
        private const int IV_SIZE = 8;

		public string[,] GetEncryptionType()
		{
			string[,] arrResult = new string[,]
			{
				{ "RC2", "RC2" }
			};
			return arrResult;
		}

        public byte[]? Encrypt(byte[]? plaintext, byte[]? key, byte[]? iv = null)
        {
            if (plaintext == null || key == null) return null;

            byte[] arrIV = iv ?? GenerateIV() ?? RandomNumberGenerator.GetBytes(IV_SIZE);

            try
            {
                using (RC2 rc2 = RC2.Create())
                {
                    rc2.Key = key;
                    rc2.IV = arrIV;
                    rc2.Mode = CipherMode.CBC;
                    rc2.Padding = PaddingMode.PKCS7;

                    using (MemoryStream ms = new MemoryStream())
                    {
                        ms.Write(arrIV, 0, IV_SIZE);

                        using (CryptoStream cs = new CryptoStream(ms, rc2.CreateEncryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(plaintext, 0, plaintext.Length);
                            cs.FlushFinalBlock();
                        }

                        return ms.ToArray();
                    }
                }
            }
            catch
            {
                return null;
            }
        }

        public byte[]? Decrypt(byte[]? ciphertext, byte[]? key, byte[]? iv = null)
        {
            if (ciphertext == null || key == null || ciphertext.Length < IV_SIZE) return null;

            byte[] arrIV = new byte[IV_SIZE];
            byte[] arrCiphertext = new byte[ciphertext.Length - IV_SIZE];

            Array.Copy(ciphertext, 0, arrIV, 0, IV_SIZE);
            Array.Copy(ciphertext, IV_SIZE, arrCiphertext, 0, arrCiphertext.Length);

            try
            {
                using (RC2 rc2 = RC2.Create())
                {
                    rc2.Key = key;
                    rc2.IV = arrIV;
                    rc2.Mode = CipherMode.CBC;
                    rc2.Padding = PaddingMode.PKCS7;

                    using (MemoryStream ms = new MemoryStream(arrCiphertext))
                    using (CryptoStream cs = new CryptoStream(ms, rc2.CreateDecryptor(), CryptoStreamMode.Read))
                    using (MemoryStream outMs = new MemoryStream())
                    {
                        cs.CopyTo(outMs);
                        return outMs.ToArray();
                    }
                }
            }
            catch
            {
                return null;
            }
        }

        public byte[]? GenerateKey() => RandomNumberGenerator.GetBytes(16);
        public byte[]? GenerateIV() => RandomNumberGenerator.GetBytes(IV_SIZE);
    }
}