namespace Genesis.Services
{
	public sealed class GenesisRequiredRewardAttempt // TypeDefIndex: 6491
	{
		// Fields
		private readonly Func<bool> _ownerIsCurrent; // 0x10
		private readonly Func<bool> _continue; // 0x18
		private readonly Action _cleanup; // 0x20
		private bool _accepted; // 0x28
		private bool _earned; // 0x29
		private bool _closed; // 0x2A
		private bool _terminal; // 0x2B
		[CompilerGenerated]
		private bool <WasDelivered>k__BackingField; // 0x2C

		// Properties
		public bool IsActive { get; }
		public bool HasClosed { get; }
		public bool WasDelivered { get; set; }

		// Methods

		// RVA: 0x45C03F4 Offset: 0x45C03F4 VA: 0x45C03F4
		public bool get_IsActive() { throw new System.NotImplementedException(); }

		// RVA: 0x45C0404 Offset: 0x45C0404 VA: 0x45C0404
		public bool get_HasClosed() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x45C040C Offset: 0x45C040C VA: 0x45C040C
		public bool get_WasDelivered() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x45C0414 Offset: 0x45C0414 VA: 0x45C0414
		private void set_WasDelivered(bool value) { throw new System.NotImplementedException(); }

		// RVA: 0x45C041C Offset: 0x45C041C VA: 0x45C041C
		public void .ctor(Func<bool> ownerIsCurrent, Func<bool> continuation, Action cleanup) { throw new System.NotImplementedException(); }

		// RVA: 0x45C04FC Offset: 0x45C04FC VA: 0x45C04FC
		public void AcceptStart() { throw new System.NotImplementedException(); }

		// RVA: 0x45C06C0 Offset: 0x45C06C0 VA: 0x45C06C0
		public void NotifyEarned() { throw new System.NotImplementedException(); }

		// RVA: 0x45C06D8 Offset: 0x45C06D8 VA: 0x45C06D8
		public void NotifyClosed() { throw new System.NotImplementedException(); }

		// RVA: 0x45C06F0 Offset: 0x45C06F0 VA: 0x45C06F0
		public void ExpireCloseOnlyGrace() { throw new System.NotImplementedException(); }

		// RVA: 0x45C073C Offset: 0x45C073C VA: 0x45C073C
		public void Cancel() { throw new System.NotImplementedException(); }

		// RVA: 0x45C051C Offset: 0x45C051C VA: 0x45C051C
		private void TryDeliver() { throw new System.NotImplementedException(); }
	}

}
