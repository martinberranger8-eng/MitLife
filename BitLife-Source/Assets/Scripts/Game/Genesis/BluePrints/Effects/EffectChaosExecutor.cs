namespace Game.Genesis.BluePrints.Effects
{
	public static class EffectChaosExecutor // TypeDefIndex: 8341
	{
		// Fields
		public const string OutcomeKey = "chaos_result_outcome";
		public const string OutcomeClassKey = "chaos_result_class";
		public const string StatKey = "chaos_result_stat";
		public const string StatOldKey = "chaos_result_stat_old";
		public const string StatNewKey = "chaos_result_stat_new";
		public const string LevelKey = "chaos_result_level";
		private const int StatMaxValue = 100;

		// Methods

		// RVA: 0x496D284 Offset: 0x496D284 VA: 0x496D284
		public static ChaosExecutionResult Execute(ScenarioController controller, string sheetId, int level, IGenesisEntity focus) { throw new System.NotImplementedException(); }


		// RVA: 0x496D294 Offset: 0x496D294 VA: 0x496D294
		public static ChaosExecutionResult Execute(ScenarioController controller, string sheetId, int level, EffectTarget target) { throw new System.NotImplementedException(); }


		// RVA: 0x496D690 Offset: 0x496D690 VA: 0x496D690
		private static bool TryValidateEffectCell(ChaosOutcomeRow row, EffectTarget target, out string error) { throw new System.NotImplementedException(); }


		// RVA: 0x496DEC8 Offset: 0x496DEC8 VA: 0x496DEC8
		private static ChaosOutcomeRow WeightedPick(List<ChaosOutcomeRow> rows) { throw new System.NotImplementedException(); }


		// RVA: 0x496E168 Offset: 0x496E168 VA: 0x496E168
		private static ChaosExecutionResult ApplyPicked(ScenarioController controller, ChaosOutcomeRow picked, EffectTarget target) { throw new System.NotImplementedException(); }


		// RVA: 0x496EFF0 Offset: 0x496EFF0 VA: 0x496EFF0
		private static bool ApplyEffectCell(string effectCell, EffectTarget target) { throw new System.NotImplementedException(); }


		// RVA: 0x496F394 Offset: 0x496F394 VA: 0x496F394
		private static bool ApplyMaxEffectCell(string effectCell, EffectTarget target) { throw new System.NotImplementedException(); }


		// RVA: 0x496ED94 Offset: 0x496ED94 VA: 0x496ED94
		private static void Record(ScenarioController controller, ChaosOutcomeRow picked, ChaosExecutionResult result) { throw new System.NotImplementedException(); }

	}

}
