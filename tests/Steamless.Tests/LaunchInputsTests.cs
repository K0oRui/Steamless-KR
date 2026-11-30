namespace Steamless.Tests
{
    using Steamless.Host;
    using System.IO;

    internal static class LaunchInputsTests
    {
        public static void KeepsOnlyExistingPaths()
        {
            using var dir = new TestDirectory();
            var file = dir.Write("A.exe", new byte[] { 1 });
            var folder = dir.PathFor("games");
            Directory.CreateDirectory(folder);

            var entries = LaunchInputs.Classify(new[] { file, folder, dir.PathFor("missing.exe"), "--foo", "" });

            Assert.Equal(2, entries.Length, "kept entries");
            Assert.Equal(file, entries[0].Path, "file path");
            Assert.False(entries[0].IsFolder, "file flag");
            Assert.Equal(folder, entries[1].Path, "folder path");
            Assert.True(entries[1].IsFolder, "folder flag");
        }

        public static void SkipsNullAndBlank()
        {
            Assert.Equal(0, LaunchInputs.Classify(null).Length, "null list");
            Assert.Equal(0, LaunchInputs.Classify(new[] { "", "  ", "--quiet" }).Length, "blank and switch");
        }
    }
}
