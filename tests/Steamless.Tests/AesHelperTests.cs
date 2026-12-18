namespace Steamless.Tests
{
    using System;
    using System.Security.Cryptography;
    using Steamless.API.Crypto;

    internal static class AesHelperTests
    {
        public static void DecryptRestoresTheStolenBlockAndChunkedInput()
        {
            var key = AesFixture.Key;
            var iv = AesFixture.Iv;

            var plain = new byte[AesHelper.ChunkSize + 32];
            for (var x = 0; x < plain.Length; x++)
                plain[x] = (byte)((x * 31) + 7);

            var cipher = AesFixture.Encrypt(plain, key, iv);
            var prefix = cipher[..AesFixture.BlockSize];
            var source = cipher[AesFixture.BlockSize..];

            using var helper = new AesHelper(key, iv);
            Assert.True(helper.RebuildIv(iv), "the IV did not rebuild");

            var destination = new byte[plain.Length];
            Assert.True(
                helper.Decrypt(prefix, source, source.Length, destination, destination.Length, CipherMode.CBC, PaddingMode.None),
                "the decrypt failed");

            Assert.SameBytes(plain, destination, "decrypted code section");
        }

        public static void DecryptRejectsAMisalignedSource()
        {
            var key = AesFixture.Key;
            var iv = AesFixture.Iv;

            using var helper = new AesHelper(key, iv);
            Assert.True(helper.RebuildIv(iv), "the IV did not rebuild");

            var destination = new byte[64];

            Assert.False(
                helper.Decrypt(new byte[AesFixture.BlockSize], new byte[AesFixture.BlockSize + 1], AesFixture.BlockSize + 1, destination, destination.Length, CipherMode.CBC, PaddingMode.None),
                "a misaligned source");
        }
    }
}
