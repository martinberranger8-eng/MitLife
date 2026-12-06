namespace Genesis.Lists.Runtime
{
	public static class GenesisListFilterEvaluator // TypeDefIndex: 6354
	{
		// Fields
		private static readonly Regex BracketGroupRegex; // 0x0
		private static readonly Regex ScalarTagRegex; // 0x8

		// Methods

		// RVA: 0x4557AD4 Offset: 0x4557AD4 VA: 0x4557AD4
		public static bool EvaluateIsVisible(ScenarioController controller, string expression) { throw new System.NotImplementedException(); }


		// RVA: 0x4562E18 Offset: 0x4562E18 VA: 0x4562E18
		public static bool EvaluateIsEnabled(ScenarioController controller, string expression) { throw new System.NotImplementedException(); }


		// RVA: 0x456CCF8 Offset: 0x456CCF8 VA: 0x456CCF8
		public static bool EvaluateRequired(ScenarioController controller, string expression) { throw new System.NotImplementedException(); }


		// RVA: 0x456CAC8 Offset: 0x456CAC8 VA: 0x456CAC8
		private static bool Evaluate(ScenarioController controller, string expression, bool defaultValue) { throw new System.NotImplementedException(); }


		// RVA: 0x456D944 Offset: 0x456D944 VA: 0x456D944
		private static bool EvaluateBooleanExpression(ScenarioController controller, string expression, bool defaultValue) { throw new System.NotImplementedException(); }


		// RVA: 0x456DD50 Offset: 0x456DD50 VA: 0x456DD50
		private static bool TryResolveBracketParts(ScenarioController controller, Match group, out string[] parts) { throw new System.NotImplementedException(); }


		// RVA: 0x456CD88 Offset: 0x456CD88 VA: 0x456CD88
		private static bool IsBracketOnlyExpression(string expression) { throw new System.NotImplementedException(); }


		// RVA: 0x456CE34 Offset: 0x456CE34 VA: 0x456CE34
		private static bool EvaluateMixedFilter(ScenarioController controller, string expression) { throw new System.NotImplementedException(); }


		// RVA: 0x456DFD4 Offset: 0x456DFD4 VA: 0x456DFD4
		private static bool TryEvaluateBracketGroup(ScenarioController controller, Match group, out bool result) { throw new System.NotImplementedException(); }


		// RVA: 0x456D020 Offset: 0x456D020 VA: 0x456D020
		private static bool EvaluateBracketFilter(ScenarioController controller, string expression, bool defaultValue) { throw new System.NotImplementedException(); }


		// RVA: 0x456E360 Offset: 0x456E360 VA: 0x456E360
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
