namespace Game.Genesis.BluePrints
{
	public sealed class BluePrintBrokenHomeHexHeroBreakUp : IBluePrint, ISuppressFollowUp, IAbortBlueprintChainOnFailure // TypeDefIndex: 8222
	{
		// Fields
		internal const string OriginalLoverMemoryKey = "mm_spell27_original_lover";
		internal const string ShownCastCountKey = "Spell27HeroBreakUpShownCastCount";
		internal const string CompletedCastCountKey = "Spell27HeroBreakUpCompletedCastCount";
		private ScenarioController _controller; // 0x10
		private bool _executed; // 0x18
		private Scenario _next; // 0x20
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x28

		// Properties
		public BluePrintType BluePrintType { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x49365D0 Offset: 0x49365D0 VA: 0x49365D0 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49365D8 Offset: 0x49365D8 VA: 0x49365D8 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x492CE0C Offset: 0x492CE0C VA: 0x492CE0C Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x49365E0 Offset: 0x49365E0 VA: 0x49365E0 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x4936AE4 Offset: 0x4936AE4 VA: 0x4936AE4 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x493660C Offset: 0x493660C VA: 0x493660C
		private void Execute() { throw new System.NotImplementedException(); }


		// RVA: 0x4936B08 Offset: 0x4936B08 VA: 0x4936B08
		internal static bool IsHeroPoofCard(string scenarioId) { throw new System.NotImplementedException(); }


		// RVA: 0x492CE04 Offset: 0x492CE04 VA: 0x492CE04
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
