namespace Game.Translation
{
	public sealed class TranslationRequestContext : IDisposable // TypeDefIndex: 8483
	{
		// Fields
		private readonly CancellationTokenSource cancellation; // 0x10
		private readonly CancellationToken token; // 0x18
		private bool disposed; // 0x20
		private readonly Func<bool> owner; // 0x28
		private readonly double deadline; // 0x30
		private readonly int generation; // 0x38
		private readonly Life life; // 0x40

		// Properties
		public CancellationToken Token { get; }
		public double RemainingSeconds { get; }
		internal bool ConfigurationIsCurrent { get; }
		internal bool OwnerIsCurrent { get; }
		public bool IsCurrent { get; }

		// Methods

		// RVA: 0x49D1558 Offset: 0x49D1558 VA: 0x49D1558
		public CancellationToken get_Token() { throw new System.NotImplementedException(); }

		// RVA: 0x49B9E98 Offset: 0x49B9E98 VA: 0x49B9E98
		public double get_RemainingSeconds() { throw new System.NotImplementedException(); }

		// RVA: 0x49D1560 Offset: 0x49D1560 VA: 0x49D1560
		internal bool get_ConfigurationIsCurrent() { throw new System.NotImplementedException(); }

		// RVA: 0x49D1684 Offset: 0x49D1684 VA: 0x49D1684
		internal bool get_OwnerIsCurrent() { throw new System.NotImplementedException(); }

		// RVA: 0x49B8F3C Offset: 0x49B8F3C VA: 0x49B8F3C
		public bool get_IsCurrent() { throw new System.NotImplementedException(); }

		// RVA: 0x49D16CC Offset: 0x49D16CC VA: 0x49D16CC
		internal void .ctor(Func<bool> owner) { throw new System.NotImplementedException(); }

		// RVA: 0x49D1830 Offset: 0x49D1830 VA: 0x49D1830
		internal TranslationRequestContext RenewForRetry() { throw new System.NotImplementedException(); }

		// RVA: 0x49D1898 Offset: 0x49D1898 VA: 0x49D1898 Slot: 4
		public void Dispose() { throw new System.NotImplementedException(); }
	}

}
