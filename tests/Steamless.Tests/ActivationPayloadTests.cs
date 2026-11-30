namespace Steamless.Tests
{
    using Steamless.Host;
    using System;
    using System.IO;
    using System.Threading;

    internal static class ActivationPayloadTests
    {
        public static void RoundTripsArguments()
        {
            using var stream = new MemoryStream();
            ActivationPayload.Write(stream, new[] { "A.exe", @"C:\Games\B b.exe" });
            stream.Position = 0;

            var args = ActivationPayload.ReadAsync(stream, CancellationToken.None).GetAwaiter().GetResult();

            Assert.Equal(2, args.Length, "count");
            Assert.Equal("A.exe", args[0], "first argument");
            Assert.Equal(@"C:\Games\B b.exe", args[1], "second argument");
        }

        public static void WritesAnEmptyPayload()
        {
            using var stream = new MemoryStream();
            ActivationPayload.Write(stream, Array.Empty<string>());
            stream.Position = 0;

            var args = ActivationPayload.ReadAsync(stream, CancellationToken.None).GetAwaiter().GetResult();

            Assert.Equal(0, args.Length, "empty payload");
        }

        public static void RejectsAnOversizeCount()
        {
            using var stream = new MemoryStream();
            var bytes = BitConverter.GetBytes(ActivationPayload.MaxArguments + 1);
            stream.Write(bytes, 0, bytes.Length);
            stream.Position = 0;

            Assert.Throws<InvalidDataException>(
                () => { ActivationPayload.ReadAsync(stream, CancellationToken.None).GetAwaiter().GetResult(); },
                "oversize count");
        }

        public static void RejectsAnOversizeArgument()
        {
            using var stream = new MemoryStream();
            var count = BitConverter.GetBytes(1);
            var length = BitConverter.GetBytes(ActivationPayload.MaxArgumentBytes + 1);
            stream.Write(count, 0, count.Length);
            stream.Write(length, 0, length.Length);
            stream.Position = 0;

            Assert.Throws<InvalidDataException>(
                () => { ActivationPayload.ReadAsync(stream, CancellationToken.None).GetAwaiter().GetResult(); },
                "oversize argument");
        }

        public static void RejectsATruncatedPayload()
        {
            using var stream = new MemoryStream(new byte[] { 1, 0, 0, 0 });
            Assert.Throws<EndOfStreamException>(
                () => { ActivationPayload.ReadAsync(stream, CancellationToken.None).GetAwaiter().GetResult(); },
                "truncated payload");
        }
    }
}
