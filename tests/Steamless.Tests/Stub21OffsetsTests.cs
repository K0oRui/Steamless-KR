namespace Steamless.Tests
{
    using System;
    using System.Collections.Generic;
    using Steamless.API.Services;
    using Steamless.Unpacker.Common;

    internal static class Stub21OffsetsTests
    {
        private const int Flags = 0x10;
        private const int AppId = 0x14;
        private const int EntryPoint = 0x18;
        private const int CodeVa = 0x1C;
        private const int CodeSize = 0x20;
        private const int AesKey = 0x100;
        private const int AesIv = 0x200;

        /// <summary>
        /// Later SteamDRMP.dll builds put a push between the loads, which moves every field the
        /// fixed reader expects. The disassembly reader must still take the key from the lea and
        /// the IV from the add, with the stolen block straight after the IV.
        /// </summary>
        public static void TheDisassemblyReaderTakesTheKeyFromTheLeaAndTheIvFromTheAdd()
        {
            var code = new List<byte>();
            Load(code, 0x88, Flags);
            Store(code, 0x0D, 0x1007CAB4);
            Load(code, 0x90, AppId);
            Store(code, 0x15, 0x1007CAB0);
            Load(code, 0x90, EntryPoint);
            Store(code, 0x15, 0x1007CAB8);
            Load(code, 0x90, CodeVa);
            Store(code, 0x15, 0x1007CABC);
            Load(code, 0x90, CodeSize);
            code.Add(0x53);
            Store(code, 0x15, 0x1007CAC0);
            code.AddRange(new byte[] { 0x8D, 0x90 });
            code.AddRange(BitConverter.GetBytes(AesKey));
            code.Add(0x56);
            code.AddRange(new byte[] { 0x8B, 0x35, 0x4C, 0xC0, 0x05, 0x10 });
            code.Add(0x05);
            code.AddRange(BitConverter.GetBytes(AesIv));
            code.AddRange(new byte[] { 0x33, 0xDB, 0x57 });
            Store(code, 0x15, 0x1007CAC4);

            var drmp = new byte[0x2000];
            code.CopyTo(drmp, 0x1000);
            var payload = new byte[0x1000];

            Assert.True(Stub21Offsets.TryRead(payload, drmp, new LoggingService(), out var layout), "no layout found");
            Assert.Equal(Flags, layout.Flags, "flags");
            Assert.Equal(AppId, layout.AppId, "app id");
            Assert.Equal(EntryPoint, layout.OriginalEntryPoint, "entry point");
            Assert.Equal(CodeVa, layout.CodeSectionVa, "code section address");
            Assert.Equal(CodeSize, layout.CodeSectionSize, "code section size");
            Assert.Equal(AesKey, layout.AesKey, "the key comes from the lea");
            Assert.Equal(AesIv, layout.AesIv, "the IV comes from the add");
            Assert.Equal(AesIv + 16, layout.StolenBlock, "the stolen block follows the IV");
        }

        private static void Load(List<byte> code, byte modRm, int displacement)
        {
            code.AddRange(new byte[] { 0x8B, modRm });
            code.AddRange(BitConverter.GetBytes(displacement));
        }

        private static void Store(List<byte> code, byte modRm, uint address)
        {
            code.AddRange(new byte[] { 0x89, modRm });
            code.AddRange(BitConverter.GetBytes(address));
        }
    }
}
