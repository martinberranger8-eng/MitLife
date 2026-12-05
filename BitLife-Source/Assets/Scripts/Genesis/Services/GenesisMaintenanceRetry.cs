namespace Genesis.Services
{
	[Serializable]
	internal sealed class GenesisMaintenanceRetry // TypeDefIndex: 6464
	{
		// Fields
		[OptionalField]
		internal int Failures; // 0x10
		[OptionalField]
		internal long NextUtcTicks; // 0x18
		[OptionalField]
		internal bool Held; // 0x20
		[OptionalField]
		internal GenesisMaintenanceHoldReason Reason; // 0x24
		[OptionalField]
		internal int RemainingActions; // 0x28
		private long _lastAction; // 0x30
		private bool _observedAction; // 0x38
		internal bool ReleasedFailureHoldOnLoad; // 0x39

		// Properties
		internal bool CanRestoreTakeover { get; }

		// Methods

		// RVA: 0x459C1A0 Offset: 0x459C1A0 VA: 0x459C1A0
		internal bool get_CanRestoreTakeover() { throw new System.NotImplementedException(); }


		// RVA: 0x459C1C0 Offset: 0x459C1C0 VA: 0x459C1C0
		internal bool CanAttempt(long action) { throw new System.NotImplementedException(); }


		// RVA: 0x459C218 Offset: 0x459C218 VA: 0x459C218
		internal void Failed(bool declarationChanged = False) { throw new System.NotImplementedException(); }

		// RVA: 0x459C4A4 Offset: 0x459C4A4 VA: 0x459C4A4
		internal void AfterSavedLifeLoad(bool capturedDeclarationStillCurrent) { throw new System.NotImplementedException(); }


		// RVA: 0x459C514 Offset: 0x459C514 VA: 0x459C514
		internal void RequestRetry() { throw new System.NotImplementedException(); }


		// RVA: 0x459C530 Offset: 0x459C530 VA: 0x459C530
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
