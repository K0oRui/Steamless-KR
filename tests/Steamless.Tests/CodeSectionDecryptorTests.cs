namespace Steamless.Tests
{
    using System;
    using Steamless.API.PE;
    using Steamless.API.Services;
    using Steamless.Unpacker.Common;

    internal static class CodeSectionDecryptorTests
    {
        private const int SectionSize = 0x400;

        public static void DecryptsTheSectionForBothSizeRules()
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
                CodeSectionDecryptor.TryDecrypt(file, stolen, offset, sourceSize: SectionSize, outputSize: SectionSize, destination, key, iv, log),
                "the 3.x sizes failed");
            Assert.SameBytes(plain, destination, "3.x plaintext");

            Array.Clear(destination);
            Assert.True(
                CodeSectionDecryptor.TryDecrypt(file, stolen, offset, sourceSize: SectionSize - AesFixture.BlockSize, outputSize: SectionSize, destination, key, iv, log),
                "the 2.1 sizes failed");
            Assert.SameBytes(plain, destination, "2.1 plaintext");
        }
    }
}
