namespace Steamless.Tests
{
    using System;
    using System.Collections.Generic;
    using Steamless.API.Model;
    using Steamless.API.PE;

    internal sealed class FakePlugin : SteamlessPlugin
    {
        private readonly string m_Name;

        public FakePlugin(string name)
        {
            this.m_Name = name;
        }

        public override string Name => this.m_Name;

        public override string Description => "A test plugin.";

        public bool Claims { get; set; } = true;

        public bool Unpacks { get; set; } = true;

        public bool ThrowsOnClaim { get; set; }

        public bool ThrowsOnProcess { get; set; }

        public string? DetectedVariant { get; set; }

        public string[]? DeclaredVariants { get; set; }

        public override IReadOnlyList<string> Variants => this.DeclaredVariants ?? base.Variants;

        public Action? OnProcess { get; set; }

        public Action<PeImage>? OnProcessFile { get; set; }

        public Func<PeImage, bool>? ClaimWhen { get; set; }

        public int ClaimCalls { get; private set; }

        public int ProcessCalls { get; private set; }

        public int DisposeCalls { get; private set; }

        public override bool CanProcessFile(PeImage file)
        {
            this.ClaimCalls++;

            if (this.ThrowsOnClaim)
                throw new InvalidOperationException($"{this.m_Name} cannot read this file.");

            return this.ClaimWhen?.Invoke(file) ?? this.Claims;
        }

        public override string DetectVariant(PeImage file)
        {
            return this.DetectedVariant ?? base.DetectVariant(file);
        }

        public override bool ProcessFile(PeImage file, SteamlessOptions options)
        {
            this.ProcessCalls++;

            this.OnProcess?.Invoke();
            this.OnProcessFile?.Invoke(file);

            if (this.ThrowsOnProcess)
                throw new InvalidOperationException($"{this.m_Name} failed on this file.");

            return this.Unpacks;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                this.DisposeCalls++;
        }
    }
}
