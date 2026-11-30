namespace Steamless.Tests
{
    using Steamless.Host.Model;
    using System;
    using System.IO;

    internal static class InputItemTests
    {
        public static void AFileShowsItsNameAndFolder()
        {
            var path = Path.Combine("games", "A.exe");
            var item = new InputItem(path, isFolder: false);

            Assert.Equal(path, item.Path, "path");
            Assert.Equal("A.exe", item.Name, "name");
            Assert.Equal("games", item.Folder, "folder");
            Assert.False(item.IsFolder, "file flag");
        }

        public static void AFolderWithATrailingSeparatorDropsIt()
        {
            var folder = Path.Combine("games", "A");
            var path = folder + Path.DirectorySeparatorChar;
            var item = new InputItem(path, isFolder: true);

            Assert.Equal(path, item.Path, "path");
            Assert.Equal("A", item.Name, "name");
            Assert.Equal("games", item.Folder, "folder");
            Assert.True(item.IsFolder, "folder flag");
        }

        public static void ARelativePathHasNoFolder()
        {
            var item = new InputItem("A.exe", isFolder: false);

            Assert.Equal("A.exe", item.Name, "name");
            Assert.Equal(string.Empty, item.Folder, "folder");
        }

        public static void ARootKeepsItsPath()
        {
            if (!OperatingSystem.IsWindows())
                return;

            var item = new InputItem(@"C:\", isFolder: true);

            Assert.Equal(@"C:\", item.Name, "name");
            Assert.Equal(string.Empty, item.Folder, "folder");
        }

        public static void AUncPathKeepsTheServerAndShare()
        {
            if (!OperatingSystem.IsWindows())
                return;

            var item = new InputItem(@"\\server\share\games\A.exe", isFolder: false);

            Assert.Equal("A.exe", item.Name, "name");
            Assert.Equal(@"\\server\share\games", item.Folder, "folder");
        }

        public static void TheFolderFlagIsStored()
        {
            Assert.True(new InputItem("games", isFolder: true).IsFolder, "folder");
            Assert.False(new InputItem("games", isFolder: false).IsFolder, "file");
        }
    }
}
