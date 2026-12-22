namespace Steamless.Tests
{
    using System;
    using Steamless.API.Events;
    using Steamless.API.Model;
    using Steamless.API.PE;
    using Steamless.API.Services;
    using Steamless.Unpacker.Common;

    /// <summary>
    /// The layouts copy real games: SteamStub points the header at its own copy of the import table in
    /// `.bind`, and S.T.A.L.K.E.R.: Clear Sky holds an outdated table in `.rdata` next to the full one.
    /// </summary>
    internal static class OriginalImportTableTests
    {
        private const uint RdataRva = 0x2000;

        private const uint RelocRva = 0x3000;

        private const uint BindRva = 0x4000;

        /// <summary>Not a multiple of four, like the table in the game.</summary>
        private const int FullTableOffset = 0x43;

        private static readonly uint[] OutdatedEntries = { RdataRva + 0x100, RdataRva + 0x120 };

        private static readonly uint[] FullEntries = { RdataRva + 0x100, RdataRva + 0x120, RelocRva + 0x180 };

        public static void TheFullTableIsChosenOverAnOutdatedOne()
        {
            using var dir = new TestDirectory();
            var file = Load(dir, Table(FullTableOffset, FullEntries));

            Assert.True(BindSection.Open(file)!.Remove(file, new SteamlessOptions(), new LoggingService()), "the removal failed");
            Assert.False(file.HasSection(".bind"), "the stub section is gone");
            Assert.Equal(RelocRva + FullTableOffset, file.ImportTable.VirtualAddress, "the import table");
            Assert.Equal(80u, file.ImportTable.Size, "three entries and the end marker");
        }

        public static void BindIsKeptWhenTheOriginalTableIsMissing()
        {
            using var dir = new TestDirectory();
            var file = Load(dir, new byte[0x200]);
            var log = new LoggingService();
            var warnings = 0;
            log.AddLogMessage += (_, e) => warnings += e.MessageType == LogMessageType.Warning ? 1 : 0;

            Assert.True(BindSection.Open(file)!.Remove(file, new SteamlessOptions(), log), "the unpack goes on");
            Assert.True(file.HasSection(".bind"), "the section that holds the only full table stays");
            Assert.Equal(BindRva + 0x20, file.ImportTable.VirtualAddress, "the import table");
            Assert.Equal(1, warnings, "warnings logged");
        }

        private static PeImage Load(TestDirectory dir, byte[] reloc)
        {
            var file = PeImage.Load(dir.Write("packed.exe", PeBuilder.Build(false, null, new[]
            {
                (".text", 0x1000u, PeBuilder.Pattern(0x11, 0x200)),
                (".rdata", RdataRva, Table(0, OutdatedEntries)),
                (".reloc", RelocRva, reloc),
                (".bind", BindRva, Table(0x20, new[] { FullEntries[0], FullEntries[1], FullEntries[2], BindRva + 0x180 })),
            }))).Image!;

            file.ImportTable = new PeDataDirectory(BindRva + 0x20, 100);
            return file;
        }

        /// <summary>Writes one 20-byte descriptor per name, then an empty one.</summary>
        private static byte[] Table(int offset, uint[] names)
        {
            var data = new byte[0x200];
            for (var x = 0; x < names.Length; x++)
            {
                var entry = offset + (x * 20);
                PeBuilder.WriteUInt32(data, entry, names[x] + 0x10);
                PeBuilder.WriteUInt32(data, entry + 12, names[x]);
                PeBuilder.WriteUInt32(data, entry + 16, names[x] + 0x18);
            }

            return data;
        }
    }
}
