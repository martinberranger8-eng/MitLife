namespace Game.Genesis.BluePrints
{
	public sealed class BluePrintGrantFame : IBluePrint, ISuppressFollowUp, IAbortBlueprintChainOnFailure // TypeDefIndex: 8245
	{
		// Fields
		private FAME_TYPE _fameType; // 0x10
		private bool _payloadIsValid; // 0x14
		private bool _executed; // 0x15
		private bool _succeeded; // 0x16
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x18

		// Properties
		public BluePrintType BluePrintType { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x49409F4 Offset: 0x49409F4 VA: 0x49409F4 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49409FC Offset: 0x49409FC VA: 0x49409FC Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x4940A04 Offset: 0x4940A04 VA: 0x4940A04 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x4940C04 Offset: 0x4940C04 VA: 0x4940C04 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x4940E50 Offset: 0x4940E50 VA: 0x4940E50 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x4940C28 Offset: 0x4940C28 VA: 0x4940C28
		private void EnsureExecuted() { throw new System.NotImplementedException(); }


		// RVA: 0x4940E68 Offset: 0x4940E68 VA: 0x4940E68
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
