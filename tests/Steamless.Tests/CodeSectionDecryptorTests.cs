namespace Steamless.Tests
{
    using System;
    using Steamless.API.Model;
    using Steamless.API.PE;
    using Steamless.API.Services;
    using Steamless.Unpacker.Common;

    internal static class CodeSectionDecryptorTests
    {
        private const int SectionSize = 0x400;

        public static void DecryptsTheSection()
        {
            var key = AesFixture.Key;
            var iv = AesFixture.Iv;

            var plain = new byte[SectionSize];
            for (var x = 0; x < plain.Length; x++)
                plain[x] = (byte)((x * 17) + 3);

            var cipher = AesFixture.Encrypt(plain, key, iv);
            var stolen = cipher[..AesFixture.BlockSize];

            var body = new byte[SectionSize];
            Array.Copy(cipher, AesFixture.BlockSize, body, 0, SectionSize - AesFixture.BlockSize);

            using var dir = new TestDirectory();
            var file = PeImage.Load(dir.Write("packed.exe", PeBuilder.Build(false, null, new[] { (".text", 0x1000u, body) }))).Image!;
            var section = file.FindSection(".text")!;
            var offset = file.FileOffsetFromRva(section.VirtualAddress);
            var log = new LoggingService();

            var destination = file.ReadSection(section);
            Assert.True(
                CodeSectionDecryptor.TryDecrypt(file, stolen, offset, sourceSize: SectionSize, destination, key, iv, log),
                "the decrypt failed");
            Assert.SameBytes(plain, destination, "plaintext");
        }

        /// <summary>
        /// The 2.1 stream ends in a full padding block. The section can hold unencrypted code right
        /// after the encrypted data, and that code has to survive.
        /// </summary>
        public static void TheV21FlowKeepsTheBytesAfterTheEncryptedData()
        {
            const int encryptedSize = 0x200;
            const uint codeRva = 0x1000;

            var plain = new byte[SectionSize];
            for (var x = 0; x < plain.Length; x++)
                plain[x] = (byte)((x * 17) + 3);

            var padded = new byte[encryptedSize + AesFixture.BlockSize];
            Array.Copy(plain, padded, encryptedSize);
            AesFixture.Block(0x10, AesFixture.BlockSize).CopyTo(padded, encryptedSize);
            var cipher = AesFixture.Encrypt(padded, AesFixture.Key, AesFixture.Iv);

            var body = (byte[])plain.Clone();
            Array.Copy(cipher, AesFixture.BlockSize, body, 0, encryptedSize);

            using var dir = new TestDirectory();
            var file = PeImage.Load(dir.Write("packed.exe", PeBuilder.Build(false, null, new[]
            {
                (".text", codeRva, body),
                (".bind", 0x2000u, PeBuilder.Pattern(0x44, 0x200)),
            }))).Image!;

            var payload = new byte[0x100];
            BitConverter.GetBytes((uint)file.ImageBase + codeRva).CopyTo(payload, 0x0C);
            BitConverter.GetBytes(encryptedSize).CopyTo(payload, 0x10);
            AesFixture.Key.CopyTo(payload, 0x20);
            AesFixture.Iv.CopyTo(payload, 0x40);
            Array.Copy(cipher, 0, payload, 0x50, AesFixture.BlockSize);

            Assert.True(
                Stub21PayloadLayout.TryCreate(new[] { 0x00, 0x04, 0x08, 0x0C, 0x10, 0x20, 0x40, 0x50 }, out var layout),
                "the layout was rejected");
            Assert.True(
                Stub21Flow.TryRemoveBindAndDecryptCodeSection(file, payload, layout, BindSection.Open(file)!, new SteamlessOptions(), new LoggingService()),
                "the 2.1 decrypt failed");
            Assert.SameBytes(plain, file.ReadSection(file.FindSection(".text")!), "the code section");
        }
    }
}
