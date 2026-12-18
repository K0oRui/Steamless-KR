namespace Steamless.Tests
{
    using Steamless.API.Model;

    internal static class DetectionReportTests
    {
        public static void TheKeysStayStable()
        {
            var packed = new DetectionResult(true, false, true, isBindSectionEmpty: false, new[] { "SteamStub Variant 3.0", "Other" });
            Assert.Equal("PE: PE32", DetectionReport.Lines(packed)[0], "32-bit flavour");
            Assert.Equal("Bind: yes", DetectionReport.Lines(packed)[1], "bind present");
            Assert.Equal("Plugin: SteamStub Variant 3.0; Other", DetectionReport.Lines(packed)[2], "claimed variants");

            var empty = new DetectionResult(true, true, true, isBindSectionEmpty: true, new string[0]);
            Assert.Equal("PE: PE32+", DetectionReport.Lines(empty)[0], "64-bit flavour");
            Assert.Equal("Bind: yes (empty, packed)", DetectionReport.Lines(empty)[1], "empty bind");
            Assert.Equal("Plugin: none", DetectionReport.Lines(empty)[2], "no claimant");

            var invalid = new DetectionResult(false, false, false, isBindSectionEmpty: false, new string[0]);
            Assert.Equal("PE: invalid", DetectionReport.Lines(invalid)[0], "not a PE");
            Assert.Equal("Bind: no", DetectionReport.Lines(invalid)[1], "no bind");
        }
    }
}
