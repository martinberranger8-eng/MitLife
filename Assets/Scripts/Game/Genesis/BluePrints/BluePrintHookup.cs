namespace Game.Genesis.BluePrints
{
	public class BluePrintHookup : BluePrintNpcInteractionBase // TypeDefIndex: 8250
	{
		// Fields
		private BluePrintData _data; // 0x20
		private bool _configuredModeRequested; // 0x28
		private bool _configuredPayloadIsValid; // 0x29
		private bool _configuredRouteWasResolved; // 0x2A
		private string _heroReputationExpression; // 0x30
		private string _npcFameExpression; // 0x38
		private string _maleHeroFemaleNpcScenarioId; // 0x40
		private string _femaleHeroMaleNpcScenarioId; // 0x48
		private string _maleHeroMaleNpcScenarioId; // 0x50
		private string _femaleHeroFemaleNpcScenarioId; // 0x58
		private string _failureScenarioId; // 0x60
		private Scenario _configuredScenario; // 0x68

		// Methods

		// RVA: 0x4941E90 Offset: 0x4941E90 VA: 0x4941E90
		public void .ctor(ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x4941EBC Offset: 0x4941EBC VA: 0x4941EBC Slot: 9
		public override void Setup(BluePrintData data) { throw new System.NotImplementedException(); }

		// RVA: 0x49421B4 Offset: 0x49421B4 VA: 0x49421B4
		public static string ResolveSuccessScenarioId(int heroGender, int npcGender, string maleHeroFemaleNpc, string femaleHeroMaleNpc, string maleHeroMaleNpc, string femaleHeroFemaleNpc) { throw new System.NotImplementedException(); }

		// RVA: 0x494221C Offset: 0x494221C VA: 0x494221C Slot: 10
		public override bool ConditionSelected() { throw new System.NotImplementedException(); }

		// RVA: 0x494279C Offset: 0x494279C VA: 0x494279C Slot: 11
		public override Scenario GetNextScenario(string followupScenario) { throw new System.NotImplementedException(); }

		// RVA: 0x4942AC0 Offset: 0x4942AC0 VA: 0x4942AC0
		public static float CalculateAttractionScore(SimHero hero, SimPerson person, float heroReputation) { throw new System.NotImplementedException(); }

		// RVA: 0x4942BEC Offset: 0x4942BEC VA: 0x4942BEC
		public static float CalculateResistance(SimPerson person, float npcFame) { throw new System.NotImplementedException(); }

		// RVA: 0x4942C80 Offset: 0x4942C80 VA: 0x4942C80
		public static bool MeetsAttractionThreshold(SimHero hero, SimPerson person, float heroReputation, float npcFame) { throw new System.NotImplementedException(); }

		// RVA: 0x494236C Offset: 0x494236C VA: 0x494236C
		private Scenario EnsureConfiguredRoute() { throw new System.NotImplementedException(); }

		// RVA: 0x4942E60 Offset: 0x4942E60 VA: 0x4942E60
		private bool TryResolveFiniteFloat(string expression, out float value) { throw new System.NotImplementedException(); }

		// RVA: 0x4942BC4 Offset: 0x4942BC4 VA: 0x4942BC4
		private static bool IsFinite(float value) { throw new System.NotImplementedException(); }

		// RVA: 0x4942104 Offset: 0x4942104 VA: 0x4942104
		private static string NormalizeScenarioId(string value) { throw new System.NotImplementedException(); }

		// RVA: 0x494214C Offset: 0x494214C VA: 0x494214C
		private static bool IsFullScenarioId(string value) { throw new System.NotImplementedException(); }
	}

}
