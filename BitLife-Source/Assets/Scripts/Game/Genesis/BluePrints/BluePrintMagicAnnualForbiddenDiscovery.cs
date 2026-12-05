namespace Game.Genesis.BluePrints
{
	public sealed class BluePrintMagicAnnualForbiddenDiscovery : IBluePrint, ISuppressFollowUp, IAbortBlueprintChainOnFailure // TypeDefIndex: 8257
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
		// RVA: 0x4945BFC Offset: 0x4945BFC VA: 0x4945BFC Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4945C04 Offset: 0x4945C04 VA: 0x4945C04 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x4945C0C Offset: 0x4945C0C VA: 0x4945C0C Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x4945C74 Offset: 0x4945C74 VA: 0x4945C74 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x49466C4 Offset: 0x49466C4 VA: 0x49466C4 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x4945CA0 Offset: 0x4945CA0 VA: 0x4945CA0
		private void Execute() { throw new System.NotImplementedException(); }


		// RVA: 0x49466E8 Offset: 0x49466E8 VA: 0x49466E8
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
