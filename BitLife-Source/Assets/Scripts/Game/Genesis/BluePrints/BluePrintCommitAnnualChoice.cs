namespace Game.Genesis.BluePrints
{
	public sealed class BluePrintCommitAnnualChoice : IBluePrint, ISuppressFollowUp, IAbortBlueprintChainOnFailure // TypeDefIndex: 8223
	{
		// Fields
		private ScenarioController _controller; // 0x10
		private int _choice; // 0x18
		private bool _executed; // 0x1C
		private bool _succeeded; // 0x1D
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x20

		// Properties
		public BluePrintType BluePrintType { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4936BEC Offset: 0x4936BEC VA: 0x4936BEC Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4936BF4 Offset: 0x4936BF4 VA: 0x4936BF4 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x492CE3C Offset: 0x492CE3C VA: 0x492CE3C Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x4936BFC Offset: 0x4936BFC VA: 0x4936BFC Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x4936D44 Offset: 0x4936D44 VA: 0x4936D44 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x4936CA4 Offset: 0x4936CA4 VA: 0x4936CA4
		private void Execute() { throw new System.NotImplementedException(); }


		// RVA: 0x492CE34 Offset: 0x492CE34 VA: 0x492CE34
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
