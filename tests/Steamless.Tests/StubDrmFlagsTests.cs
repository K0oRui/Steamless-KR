namespace Steamless.Tests
{
    using Steamless.Unpacker.Common;

    internal static class StubDrmFlagsTests
    {
        public static void A20HeaderSetsTheBitWhenEncrypted()
        {
            Assert.True(StubDrmFlags.EncryptsCodeSectionV20(0x04), "bit set means encrypted");
            Assert.False(StubDrmFlags.EncryptsCodeSectionV20(0x00), "bit clear means plain");
            Assert.False(StubDrmFlags.EncryptsCodeSectionV20(0x10), "another bit does not count");
        }

        public static void A21HeaderClearsTheBitWhenEncrypted()
        {
            Assert.False(StubDrmFlags.EncryptsCodeSectionV21(0x04), "bit set means plain");
            Assert.True(StubDrmFlags.EncryptsCodeSectionV21(0x00), "bit clear means encrypted");
            Assert.True(StubDrmFlags.EncryptsCodeSectionV21(0x10), "another bit does not count");
        }
    }
}
