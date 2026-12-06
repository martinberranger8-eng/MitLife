namespace Game.Genesis.BluePrints
{
	public sealed class BluePrintSafeSexAction : IBluePrint, IAbortBlueprintChainOnFailure // TypeDefIndex: 8291
	{
		// Fields
		public const string HeroEnjoymentMemoryKey = "mdHookupHeroEnjoyment";
		public const string NpcEnjoymentMemoryKey = "mdHookupNpcEnjoyment";
		public const string PendingNpcIdMemoryKey = "mdHookupPendingNpcId";
		public const string OutcomeReadyMemoryKey = "mdHookupOutcomeReady";
		private ScenarioController _controller; // 0x10
		private bool _payloadIsValid; // 0x18
		private bool _executed; // 0x19
		private bool _succeeded; // 0x1A
		private int _relationshipImpact; // 0x1C
		private int _stdChance; // 0x20
		private int _pregnancyChance; // 0x24
		private int _enjoymentMin; // 0x28
		private int _enjoymentMax; // 0x2C
		private string _nextScenarioId; // 0x30
		private Scenario _nextScenario; // 0x38
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x40

		// Properties
		public BluePrintType BluePrintType { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x495479C Offset: 0x495479C VA: 0x495479C Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49547A4 Offset: 0x49547A4 VA: 0x49547A4 Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }


		// RVA: 0x49547AC Offset: 0x49547AC VA: 0x49547AC Slot: 4
		public void Setup(BluePrintData data) { throw new System.NotImplementedException(); }


		// RVA: 0x4954BB8 Offset: 0x4954BB8 VA: 0x4954BB8 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }


		// RVA: 0x4955164 Offset: 0x4955164 VA: 0x4955164 Slot: 8
		public Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x4954BDC Offset: 0x4954BDC VA: 0x4954BDC
		private void EnsureExecuted() { throw new System.NotImplementedException(); }


		// RVA: 0x49553A8 Offset: 0x49553A8 VA: 0x49553A8
		public static int DrawInclusiveScore(int min, int max) { throw new System.NotImplementedException(); }


		// RVA: 0x4955514 Offset: 0x4955514 VA: 0x4955514
		private static SimDisease TryTransmitActualNpcStd(SimHero hero, SimPerson npc, int chance) { throw new System.NotImplementedException(); }


		// RVA: 0x4955A14 Offset: 0x4955A14 VA: 0x4955A14
		private static SimPregnancy TryCreatePregnancy(SimHero hero, SimPerson npc, int chance) { throw new System.NotImplementedException(); }


		// RVA: 0x4954A94 Offset: 0x4954A94 VA: 0x4954A94
		private static bool TryParsePercent(string raw, out int value) { throw new System.NotImplementedException(); }


		// RVA: 0x49549D8 Offset: 0x49549D8 VA: 0x49549D8
		private static bool TryParseScore(string raw, out int value) { throw new System.NotImplementedException(); }


		// RVA: 0x4954B50 Offset: 0x4954B50 VA: 0x4954B50
		private static bool IsFullScenarioId(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x495525C Offset: 0x495525C VA: 0x495525C
		private static bool ReadBool(object raw) { throw new System.NotImplementedException(); }


		// RVA: 0x4955484 Offset: 0x4955484 VA: 0x4955484
		private static void SetTransient(ScenarioController controller, string key, object value) { throw new System.NotImplementedException(); }


		// RVA: 0x495549C Offset: 0x495549C VA: 0x495549C
		internal static void ClearTransient(ScenarioController controller, string[] keys) { throw new System.NotImplementedException(); }


		// RVA: 0x4955188 Offset: 0x4955188 VA: 0x4955188
		private static void ClearLegacyPersistentScratch(ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4955B3C Offset: 0x4955B3C VA: 0x4955B3C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
