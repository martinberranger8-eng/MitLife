namespace Game.GameSystems
{
	public abstract class ProviderInput : IProviderInput // TypeDefIndex: 9021
	{
		// Fields
		[CompilerGenerated]
		private DataLoadStatus <LoadStatus>k__BackingField; // 0x10
		[CompilerGenerated]
		private string <LoadMessage>k__BackingField; // 0x18

		// Properties
		public DataLoadStatus LoadStatus { get; set; }
		public string LoadMessage { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4A9AE28 Offset: 0x4A9AE28 VA: 0x4A9AE28 Slot: 5
		public DataLoadStatus get_LoadStatus() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A9AE30 Offset: 0x4A9AE30 VA: 0x4A9AE30
		private void set_LoadStatus(DataLoadStatus value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A9AE38 Offset: 0x4A9AE38 VA: 0x4A9AE38 Slot: 6
		public string get_LoadMessage() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A9AE40 Offset: 0x4A9AE40 VA: 0x4A9AE40
		private void set_LoadMessage(string value) { throw new System.NotImplementedException(); }


		// RVA: -1 Offset: -1 Slot: 7
		public abstract bool TryApply(string json);

		// RVA: 0x4A9568C Offset: 0x4A9568C VA: 0x4A9568C
		public void SetLoadStatus(DataLoadStatus status, string message) { throw new System.NotImplementedException(); }


		// RVA: 0x4A9AE48 Offset: 0x4A9AE48 VA: 0x4A9AE48
		protected bool ApplyResult(bool applied, string message) { throw new System.NotImplementedException(); }


		// RVA: 0x4A92C34 Offset: 0x4A92C34 VA: 0x4A92C34
		protected void .ctor() { throw new System.NotImplementedException(); }
	}

}
