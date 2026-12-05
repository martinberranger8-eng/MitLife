namespace Genesis.Services
{
	public static class GenesisAdvancedLogicRouter // TypeDefIndex: 6413
	{
		// Fields
		private const string RoutePoolHistoryMemoryKey = "__genesis_route_pool_history_v1";
		private const int MaximumNumericExpressionLength = 4096;
		private const int MaximumNumericExpressionTokens = 512;
		private const int MaximumNumericExpressionParenthesisDepth = 32;
		private const int MaximumNumericExpressionTagLength = 256;
		private const int MaximumRandomTokenBound = 1000000;
		private static readonly Regex DirectGenesisNumericToken; // 0x0
		private static readonly Regex DirectNpcNumericTag; // 0x8
		private static readonly Regex DirectHeroNumericTag; // 0x10
		private static readonly Regex DirectContainerNumericTag; // 0x18
		private static readonly Regex DirectGfcNumericTag; // 0x20
		private static readonly Regex DirectRandomNumericTag; // 0x28
		private static readonly Regex DirectSameTextTag; // 0x30
		private static readonly Regex PlainNumericValue; // 0x38
		internal static Func<int, int> RandomRangeSeam; // 0x40
		internal const string EntryFilterExpressionMarker = "expr:";

		// Methods

		// RVA: 0x4577950 Offset: 0x4577950 VA: 0x4577950
		private static int DefaultRandomRange(int upperBoundExclusive) { throw new System.NotImplementedException(); }


		// RVA: 0x4577960 Offset: 0x4577960 VA: 0x4577960
		public static bool TrySelect(AdvancedLogicBlock advancedLogic, ScenarioController controller, out GenesisAdvancedLogicRouter.Selection selection) { throw new System.NotImplementedException(); }


		// RVA: 0x4577B18 Offset: 0x4577B18 VA: 0x4577B18
		public static bool TryApplyFocusSetup(string setupRoute, ScenarioController controller, out string focusedEntityId) { throw new System.NotImplementedException(); }


		// RVA: 0x4578B58 Offset: 0x4578B58 VA: 0x4578B58
		public static bool TryApplyFocusSetup(string setupRoute, ScenarioController controller, out string focusedEntityId, bool requireExactOriginal) { throw new System.NotImplementedException(); }


		// RVA: 0x45792EC Offset: 0x45792EC VA: 0x45792EC
		private static bool RejectFocusSetup(ScenarioController controller, string warning) { throw new System.NotImplementedException(); }


		// RVA: 0x4579448 Offset: 0x4579448 VA: 0x4579448
		private static void ClearFocusSetupContext(ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x45794D4 Offset: 0x45794D4 VA: 0x45794D4
		private static void ClearEntityFocusSetupContext(ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4579550 Offset: 0x4579550 VA: 0x4579550
		public static void ApplySideEffects(GenesisAdvancedLogicRouter.Selection selection, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4579AD0 Offset: 0x4579AD0 VA: 0x4579AD0
		public static bool CommitSuccessfulRoute(GenesisAdvancedLogicRouter.Selection selection, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4577B94 Offset: 0x4577B94 VA: 0x4577B94
		private static AdvancedLogicThen ResolveWinningThen(AdvancedLogicBlock advancedLogic, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x457AA88 Offset: 0x457AA88 VA: 0x457AA88
		public static bool IsConditionSatisfied(AdvancedLogicCondition condition, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x457AB14 Offset: 0x457AB14 VA: 0x457AB14
		public static bool TryResolveEntityPopulation(DesignerEntityDropdownPopulation population, ScenarioController controller, out List<GenesisListDataSourceItem> items, out string failureReason) { throw new System.NotImplementedException(); }


		// RVA: 0x457C108 Offset: 0x457C108 VA: 0x457C108
		public static GenesisAdvancedLogicRouter.EntityPopulationSourceKind ClassifyAndResolveObjectEntityPopulation(DesignerEntityDropdownPopulation population, ScenarioController controller, out List<GenesisListDataSourceItem> items, out string failureReason) { throw new System.NotImplementedException(); }


		// RVA: 0x457B3C8 Offset: 0x457B3C8 VA: 0x457B3C8
		private static bool TryResolveEntityPopulationExclusions(IEnumerable<string> authoredIds, ScenarioController controller, out HashSet<string> excludedEntityIds, out string failureReason) { throw new System.NotImplementedException(); }


		// RVA: 0x457BA1C Offset: 0x457BA1C VA: 0x457BA1C
		private static bool TryValidateEntityPopulationDisplay(DesignerEntityDropdownPopulation population, IEnumerable<GenesisListDataSourceItem> items, out string failureReason) { throw new System.NotImplementedException(); }


		// RVA: 0x457C8A0 Offset: 0x457C8A0 VA: 0x457C8A0
		private static bool ContainsUnresolvedTag(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x457848C Offset: 0x457848C VA: 0x457848C
		private static bool TryResolveCategory(RouteOption category, ScenarioController controller, string forcedChildRoute, string focusedEntityIdOverride, out GenesisAdvancedLogicRouter.Selection selection) { throw new System.NotImplementedException(); }


		// RVA: 0x457CECC Offset: 0x457CECC VA: 0x457CECC
		private static bool IsPooledScenarioEligible(RouteOption child, RouteOption category, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x4577D54 Offset: 0x4577D54 VA: 0x4577D54
		private static RouteOption SelectWeightedRoute(IReadOnlyList<RouteOption> routeOptions) { throw new System.NotImplementedException(); }


		// RVA: 0x457A120 Offset: 0x457A120 VA: 0x457A120
		private static bool EvaluateCondition(AdvancedLogicCondition condition, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x457D428 Offset: 0x457D428 VA: 0x457D428
		internal static bool EvaluateEntryFilterExpression(string expression, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x457D4B4 Offset: 0x457D4B4 VA: 0x457D4B4
		internal static bool IsExpressionCell(string rawFilterCell) { throw new System.NotImplementedException(); }


		// RVA: 0x457D660 Offset: 0x457D660 VA: 0x457D660
		internal static bool TryEvaluateExpressionCell(string rawFilterCell, ScenarioController controller, out bool eligible) { throw new System.NotImplementedException(); }


		// RVA: 0x457D524 Offset: 0x457D524 VA: 0x457D524
		private static bool TryExtractExpression(string rawFilterCell, out string expression) { throw new System.NotImplementedException(); }


		// RVA: 0x457D840 Offset: 0x457D840 VA: 0x457D840
		internal static bool TrySplitCombinedFilterCell(string rawFilterCell, out string legacyCell, out string expression) { throw new System.NotImplementedException(); }


		// RVA: 0x457D1B4 Offset: 0x457D1B4 VA: 0x457D1B4
		private static bool EvaluateBooleanExpression(string expression, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x457DAAC Offset: 0x457DAAC VA: 0x457DAAC
		private static bool TryBuildDecimalExpression(string expression, ScenarioController controller, out string decimalExpression) { throw new System.NotImplementedException(); }


		// RVA: 0x457E45C Offset: 0x457E45C VA: 0x457E45C
		private static bool TryResolveGenesisNumericToken(string token, ScenarioController controller, out Decimal value) { throw new System.NotImplementedException(); }


		// RVA: 0x457E5B4 Offset: 0x457E5B4 VA: 0x457E5B4
		private static bool TryResolveMasterNumericToken(string token, ScenarioController controller, out Decimal value) { throw new System.NotImplementedException(); }


		// RVA: 0x457F524 Offset: 0x457F524 VA: 0x457F524
		private static bool TryResolveSameTextOperand(string operand, ScenarioController controller, out string text) { throw new System.NotImplementedException(); }


		// RVA: 0x457F050 Offset: 0x457F050 VA: 0x457F050
		private static bool TryConvertToDecimal(object stored, out Decimal value) { throw new System.NotImplementedException(); }


		// RVA: 0x457E1E0 Offset: 0x457E1E0 VA: 0x457E1E0
		private static bool TryParsePlainDecimal(string raw, out Decimal value) { throw new System.NotImplementedException(); }


		// RVA: 0x457E308 Offset: 0x457E308 VA: 0x457E308
		private static void AppendDecimal(StringBuilder output, Decimal value) { throw new System.NotImplementedException(); }


		// RVA: 0x457C94C Offset: 0x457C94C VA: 0x457C94C
		private static bool ValidateBlueprintRoute(string routeTo, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x457983C Offset: 0x457983C VA: 0x457983C
		private static void ApplyRouteOptionSideEffects(RouteOption option, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x457CC20 Offset: 0x457CC20 VA: 0x457CC20
		private static bool TryGetFocusedEntityId(ScenarioController controller, out string focusedEntityId) { throw new System.NotImplementedException(); }


		// RVA: 0x457CE20 Offset: 0x457CE20 VA: 0x457CE20
		private static string MakeCompositeHistoryKey(string poolId, string focusedEntityId) { throw new System.NotImplementedException(); }


		// RVA: 0x4579E24 Offset: 0x4579E24 VA: 0x4579E24
		private static bool TryReadHistory(ScenarioController controller, out GenesisAdvancedLogicRouter.RoutePoolHistoryDocument history) { throw new System.NotImplementedException(); }


		// RVA: 0x457F7B0 Offset: 0x457F7B0 VA: 0x457F7B0
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
