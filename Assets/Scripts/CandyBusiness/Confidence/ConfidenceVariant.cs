namespace CandyBusiness.Confidence
{
	public abstract class ConfidenceVariant : IDisposable // TypeDefIndex: 9358
	{
		// Fields
		private Action _onUpdated; // 0x10
		[CompilerGenerated]
		private bool <ResolvedStatus>k__BackingField; // 0x18

		// Properties
		public bool ResolvedStatus { get; set; }
		public abstract ConfidenceFlag Flag { get; }
		public bool IsArchived { get; }
		public ArchivedAttribute ArchiveInfo { get; }

		// Methods

		// RVA: 0x4B1BF74 Offset: 0x4B1BF74 VA: 0x4B1BF74
		public void add_OnUpdated(Action value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B1C0B8 Offset: 0x4B1C0B8 VA: 0x4B1C0B8
		public void remove_OnUpdated(Action value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B1C154 Offset: 0x4B1C154 VA: 0x4B1C154
		public bool get_ResolvedStatus() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B1C15C Offset: 0x4B1C15C VA: 0x4B1C15C
		private void set_ResolvedStatus(bool value) { throw new System.NotImplementedException(); }

		// RVA: -1 Offset: -1 Slot: 5
		public abstract ConfidenceFlag get_Flag();

		// RVA: 0x4B1C164 Offset: 0x4B1C164 VA: 0x4B1C164
		public bool get_IsArchived() { throw new System.NotImplementedException(); }

		// RVA: 0x4B1C2B4 Offset: 0x4B1C2B4 VA: 0x4B1C2B4
		public ArchivedAttribute get_ArchiveInfo() { throw new System.NotImplementedException(); }

		// RVA: 0x4B1C548 Offset: 0x4B1C548 VA: 0x4B1C548 Slot: 6
		public virtual void Update() { throw new System.NotImplementedException(); }

		// RVA: 0x4B1C5E8 Offset: 0x4B1C5E8 VA: 0x4B1C5E8 Slot: 4
		public void Dispose() { throw new System.NotImplementedException(); }

		// RVA: 0x4B1C6CC Offset: 0x4B1C6CC VA: 0x4B1C6CC
		protected void .ctor() { throw new System.NotImplementedException(); }
	}

}
