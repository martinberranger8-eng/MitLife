namespace Game.Genesis.BluePrints
{
	public sealed class BluePrintPot28HeroTermination : IBluePrint, ISuppressFollowUp, IAbortBlueprintChainOnFailure // TypeDefIndex: 8273
	{
		// Fields
		internal const string ShownDrinkCountKey = "Pot28TerminationShownDrinkCount";
		internal const string CompletedDrinkCountKey = "Pot28TerminationCompletedDrinkCount";
		private ScenarioController _controller; // 0x10
		private string _kind; // 0x18
		private bool _executed; // 0x20
		private Scenario _next; // 0x28
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x30

		// Properties
		public BluePrintType BluePrintType { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x494EBE4 Offset: 0x494EBE4 VA: 0x494EBE4 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x494EBEC Offset: 0x494EBEC VA: 0x494EBEC Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x494EBF4 Offset: 0x494EBF4 VA: 0x494EBF4 Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x494EC5C Offset: 0x494EC5C VA: 0x494EC5C Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x494F728 Offset: 0x494F728 VA: 0x494F728 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x494EC88 Offset: 0x494EC88 VA: 0x494EC88
		private void Execute() { throw new System.NotImplementedException(); }


		// RVA: 0x494FA94 Offset: 0x494FA94 VA: 0x494FA94
		private static void CompleteJobLoss(Life life, GenesisFeatureContainer owner, int receipt, bool hadPartTimeJobs) { throw new System.NotImplementedException(); }


		// RVA: 0x494F74C Offset: 0x494F74C VA: 0x494F74C
		internal static bool IsPot28EmployeeEffectCard(string scenarioId) { throw new System.NotImplementedException(); }


		// RVA: 0x49502AC Offset: 0x49502AC VA: 0x49502AC
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
