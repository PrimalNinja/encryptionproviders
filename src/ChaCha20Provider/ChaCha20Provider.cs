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

    public class ChaCha20Provider : IEncryptionProvider
    {
        private const int IV_SIZE = 12;
        private const int TAG_SIZE = 16;

		public string[,] GetEncryptionType()
		{
			string[,] arrResult = new string[,]
			{
				{ "CHACHA20", "ChaCha20-Poly1305" }
			};
			return arrResult;
		}

        public byte[]? Encrypt(byte[]? plaintext, byte[]? key, byte[]? iv = null)
        {
            if (plaintext == null || key == null) return null;

            byte[] arrIV = iv ?? GenerateIV() ?? RandomNumberGenerator.GetBytes(IV_SIZE);
            byte[] ciphertext = new byte[plaintext.Length];
            byte[] tag = new byte[TAG_SIZE];

            try
            {
                using (ChaCha20Poly1305 chacha = new ChaCha20Poly1305(key))
                {
                    chacha.Encrypt(arrIV, plaintext, ciphertext, tag);
                }

                byte[] result = new byte[IV_SIZE + TAG_SIZE + ciphertext.Length];
                Array.Copy(arrIV, 0, result, 0, IV_SIZE);
                Array.Copy(tag, 0, result, IV_SIZE, TAG_SIZE);
                Array.Copy(ciphertext, 0, result, IV_SIZE + TAG_SIZE, ciphertext.Length);
                return result;
            }
            catch
            {
                return null;
            }
        }

        public byte[]? Decrypt(byte[]? ciphertext, byte[]? key, byte[]? iv = null)
        {
            if (ciphertext == null || key == null || ciphertext.Length < IV_SIZE + TAG_SIZE) return null;

            byte[] arrIV = new byte[IV_SIZE];
            byte[] tag = new byte[TAG_SIZE];
            byte[] encrypted = new byte[ciphertext.Length - IV_SIZE - TAG_SIZE];

            Array.Copy(ciphertext, 0, arrIV, 0, IV_SIZE);
            Array.Copy(ciphertext, IV_SIZE, tag, 0, TAG_SIZE);
            Array.Copy(ciphertext, IV_SIZE + TAG_SIZE, encrypted, 0, encrypted.Length);

            byte[] plaintext = new byte[encrypted.Length];

            try
            {
                using (ChaCha20Poly1305 chacha = new ChaCha20Poly1305(key))
                {
                    chacha.Decrypt(arrIV, encrypted, tag, plaintext);
                }
                return plaintext;
            }
            catch
            {
                return null;
            }
        }

        public byte[]? GenerateKey() => RandomNumberGenerator.GetBytes(32);
        public byte[]? GenerateIV() => RandomNumberGenerator.GetBytes(IV_SIZE);
    }
}