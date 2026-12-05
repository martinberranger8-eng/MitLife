namespace Game.Genesis.BluePrints
{
	public class BluePrintBridgeFocus : IBluePrint, IAbortBlueprintChainOnFailure, ISuppressFollowUp // TypeDefIndex: 8221
	{
		// Fields
		private BluePrintData _data; // 0x10
		private string _selector; // 0x18
		private static readonly Regex CapturedHandleTag; // 0x0
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x20

		// Properties
		public BluePrintType BluePrintType { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4936068 Offset: 0x4936068 VA: 0x4936068 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4936070 Offset: 0x4936070 VA: 0x4936070 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x492D234 Offset: 0x492D234 VA: 0x492D234 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x4936078 Offset: 0x4936078 VA: 0x4936078 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x4936530 Offset: 0x4936530 VA: 0x4936530 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x492D22C Offset: 0x492D22C VA: 0x492D22C
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4936538 Offset: 0x4936538 VA: 0x4936538
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
