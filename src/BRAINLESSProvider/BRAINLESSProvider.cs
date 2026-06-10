// Encrypt.Plugins - BRAINLESS Provider
// Ouroboros XOR chain encryption on top of ZOSCII I(M;A)=0 foundation.
// Forward mode (blnStreamable = true): tail feeds head, streaming capable.
// Reverse mode (blnStreamable = false): head feeds tail, requires full payload.
// (c) 2026 Cyborg Unicorn Pty Ltd - UNINTELLIGENCE License

using System;
using System.Security.Cryptography;

namespace Encrypt.Plugins
{
    public struct EncryptionType
    {
        public string Code { get; set; }
        public string Name { get; set; }
    }

    public interface IEncryptionProvider
    {
        EncryptionType GetEncryptionType();
        byte[]? Encrypt(byte[]? plaintext, byte[]? key, byte[]? iv = null);
        byte[]? Decrypt(byte[]? ciphertext, byte[]? key, byte[]? iv = null);
        byte[]? GenerateKey();
        byte[]? GenerateIV();
    }

    /// <summary>
    /// BRAINLESS Protocol — Ouroboros XOR chain.
    /// Key is ignored (can be null) — this is keyless encryption.
    /// IV determines mode: null = reverse (requires full payload, default)
    ///                 non-null with 1 byte = forward (streamable)
    /// </summary>
    public class BRAINLESSProvider : IEncryptionProvider
    {
        public EncryptionType GetEncryptionType()
        {
            return new EncryptionType { Code = "BRAINLESS", Name = "BRAINLESS Ouroboros" };
        }

        /// <summary>
        /// Encrypt using Ouroboros XOR chain.
        /// If iv == null or iv[0] == 0: reverse mode (head feeds tail, requires full payload)
        /// If iv[0] != 0: forward mode (tail feeds head, streamable)
        /// Key is ignored (keyless).
        /// </summary>
        public byte[]? Encrypt(byte[]? plaintext, byte[]? key, byte[]? iv = null)
        {
            if (plaintext == null || plaintext.Length == 0)
            {
                return null;
            }

            bool blnForward = (iv != null && iv.Length > 0 && iv[0] != 0);
            byte[] arrResult = new byte[plaintext.Length];
            Array.Copy(plaintext, arrResult, plaintext.Length);

            try
            {
                if (blnForward)
                {
                    // Forward BRAINLESS: tail feeds head (streamable)
                    // Each byte XORs with the next byte, last XORs with first
                    byte byPrev = arrResult[arrResult.Length - 1];

                    for (int intI = 0; intI < arrResult.Length; intI++)
                    {
                        byte byCurrent = arrResult[intI];
                        arrResult[intI] = (byte)(byCurrent ^ byPrev);
                        byPrev = byCurrent;
                    }
                }
                else
                {
                    // Reverse BRAINLESS: head feeds tail (requires full payload)
                    // Each byte XORs with the previous byte, first XORs with last
                    byte byPrev = arrResult[0];

                    for (int intI = arrResult.Length - 1; intI >= 0; intI--)
                    {
                        byte byCurrent = arrResult[intI];
                        arrResult[intI] = (byte)(byCurrent ^ byPrev);
                        byPrev = byCurrent;
                    }
                }
            }
            catch
            {
                return null;
            }

            return arrResult;
        }

        /// <summary>
        /// Decrypt is identical to encrypt — Ouroboros XOR is symmetric.
        /// Must use same mode (forward/reverse) as encryption.
        /// </summary>
        public byte[]? Decrypt(byte[]? ciphertext, byte[]? key, byte[]? iv = null)
        {
            // XOR is its own inverse — same operation
            return Encrypt(ciphertext, key, iv);
        }

        /// <summary>
        /// BRAINLESS is keyless — returns null.
        /// The security comes from ZOSCII I(M;A)=0 foundation, not a key.
        /// </summary>
        public byte[]? GenerateKey()
        {
            return null;
        }

        /// <summary>
        /// IV determines mode: null = reverse, non-null = forward.
        /// Returns a 1-byte array with 0x01 to enable forward (streamable) mode.
        /// Returns null to use reverse mode (requires full payload).
        /// </summary>
        public byte[]? GenerateIV()
        {
            // Return 1-byte array to enable forward mode
            // Return null for reverse mode (default, requires full payload)
            return new byte[] { 0x01 };
        }
    }
}