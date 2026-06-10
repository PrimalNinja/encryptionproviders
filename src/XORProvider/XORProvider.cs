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

    public class XORProvider : IEncryptionProvider
    {
		public string[,] GetEncryptionType()
		{
			string[,] arrResult = new string[,]
			{
				{ "XOR", "XOR (repeating key)" }
			};
			return arrResult;
		}

        public byte[]? Encrypt(byte[]? plaintext, byte[]? key, byte[]? iv = null)
        {
            return Xor(plaintext, key);
        }

        public byte[]? Decrypt(byte[]? ciphertext, byte[]? key, byte[]? iv = null)
        {
            return Xor(ciphertext, key);
        }

        public byte[]? GenerateKey() => RandomNumberGenerator.GetBytes(256);
        public byte[]? GenerateIV() => null;

        private static byte[]? Xor(byte[]? input, byte[]? key)
        {
            if (input == null || key == null || input.Length == 0 || key.Length == 0)
                return null;

            byte[] result = new byte[input.Length];
            for (int i = 0; i < input.Length; i++)
                result[i] = (byte)(input[i] ^ key[i % key.Length]);
            return result;
        }
    }
}