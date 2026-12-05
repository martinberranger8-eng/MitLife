namespace Game.GameSystems
{
	public abstract class Provider // TypeDefIndex: 9019
	{
		// Fields
		[CompilerGenerated]
		private string <FailReason>k__BackingField; // 0x10
		[CompilerGenerated]
		private Action<Provider> <OnFailedAfterLoad>k__BackingField; // 0x18

		// Properties
		public string FailReason { get; set; }
		public Action<Provider> OnFailedAfterLoad { get; set; }

		// Methods

		// RVA: -1 Offset: -1 Slot: 4
		public abstract IEnumerator Load(Action<bool> onComplete);

		[CompilerGenerated]
		// RVA: 0x4A9ADFC Offset: 0x4A9ADFC VA: 0x4A9ADFC
		public string get_FailReason() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A9AE04 Offset: 0x4A9AE04 VA: 0x4A9AE04
		private void set_FailReason(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A9AE0C Offset: 0x4A9AE0C VA: 0x4A9AE0C
		public Action<Provider> get_OnFailedAfterLoad() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A9AE14 Offset: 0x4A9AE14 VA: 0x4A9AE14
		public void set_OnFailedAfterLoad(Action<Provider> value) { throw new System.NotImplementedException(); }


		// RVA: 0x4A9AE1C Offset: 0x4A9AE1C VA: 0x4A9AE1C
		public void ResetLoadState() { throw new System.NotImplementedException(); }


		// RVA: 0x4A95698 Offset: 0x4A95698 VA: 0x4A95698
		protected bool Fail(string reason) { throw new System.NotImplementedException(); }


		// RVA: 0x4A93954 Offset: 0x4A93954 VA: 0x4A93954
		protected void FailAfterLoad(string reason) { throw new System.NotImplementedException(); }


		// RVA: 0x4A9AE24 Offset: 0x4A9AE24 VA: 0x4A9AE24 Slot: 5
		public virtual void Unload() { throw new System.NotImplementedException(); }

		// RVA: 0x4A92D98 Offset: 0x4A92D98 VA: 0x4A92D98
		protected void .ctor() { throw new System.NotImplementedException(); }
	}

}
