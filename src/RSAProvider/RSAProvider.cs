using System;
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

    public class RSAProvider : IEncryptionProvider
    {
		public string[,] GetEncryptionType()
		{
			string[,] arrResult = new string[,]
			{
				{ "RSA4096", "RSA-4096" }
			};
			return arrResult;
		}

        public byte[]? Encrypt(byte[]? plaintext, byte[]? key, byte[]? iv = null)
        {
            if (plaintext == null || key == null) return null;

            try
            {
                using (RSA rsa = RSA.Create())
                {
                    try
                    {
                        rsa.ImportRSAPublicKey(key, out _);
                    }
                    catch
                    {
                        rsa.ImportRSAPrivateKey(key, out _);
                    }
                    return rsa.Encrypt(plaintext, RSAEncryptionPadding.OaepSHA256);
                }
            }
            catch
            {
                return null;
            }
        }

        public byte[]? Decrypt(byte[]? ciphertext, byte[]? key, byte[]? iv = null)
        {
            if (ciphertext == null || key == null) return null;

            try
            {
                using (RSA rsa = RSA.Create())
                {
                    rsa.ImportRSAPrivateKey(key, out _);
                    return rsa.Decrypt(ciphertext, RSAEncryptionPadding.OaepSHA256);
                }
            }
            catch
            {
                return null;
            }
        }

        public byte[]? GenerateKey()
        {
            try
            {
                using (RSA rsa = RSA.Create(4096))
                {
                    return rsa.ExportRSAPrivateKey();
                }
            }
            catch
            {
                return null;
            }
        }

        public byte[]? GenerateIV() => null;
    }
}