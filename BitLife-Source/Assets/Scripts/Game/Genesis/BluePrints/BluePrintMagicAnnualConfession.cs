namespace Game.Genesis.BluePrints
{
	public sealed class BluePrintMagicAnnualConfession : IBluePrint, ISuppressFollowUp, IAbortBlueprintChainOnFailure // TypeDefIndex: 8256
	{
		// Fields
		private ScenarioController _controller; // 0x10
		private string _choice; // 0x18
		private bool _executed; // 0x20
		private Scenario _next; // 0x28
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x30

		// Properties
		public BluePrintType BluePrintType { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4945514 Offset: 0x4945514 VA: 0x4945514 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x494551C Offset: 0x494551C VA: 0x494551C Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x4945524 Offset: 0x4945524 VA: 0x4945524 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x494558C Offset: 0x494558C VA: 0x494558C Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x4945BD0 Offset: 0x4945BD0 VA: 0x4945BD0 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x49455B8 Offset: 0x49455B8 VA: 0x49455B8
		private void Execute() { throw new System.NotImplementedException(); }


		// RVA: 0x4945BF4 Offset: 0x4945BF4 VA: 0x4945BF4
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
