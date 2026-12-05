namespace Genesis.Services
{
	public class GenesisFilterProcessing // TypeDefIndex: 6458
	{
		// Fields
		public const BindingFlags FlagsForGenesis = 117;
		private static readonly string[] ContainerLineFilterRow; // 0x0
		private static readonly Regex ListenerScalarTag; // 0x8
		private static readonly Regex ListenerUnresolvedTag; // 0x10
		private static readonly Regex ListenerScalarPath; // 0x18
		private static readonly Regex ListenerHeroScalar; // 0x20
		private const string FocusedEntityMemoryKey = "entity";

		// Methods

		// RVA: 0x458DE0C Offset: 0x458DE0C VA: 0x458DE0C
		internal static bool IsEntryFilterExpressionCell(string filterCell) { throw new System.NotImplementedException(); }

		// RVA: 0x458DE94 Offset: 0x458DE94 VA: 0x458DE94
		internal static List<GenesisFilterModel> ParseRuntimeFilters(string[] parts, ScenarioController controller, bool enforceScenarioPrison = True) { throw new System.NotImplementedException(); }

		// RVA: 0x458E7D4 Offset: 0x458E7D4 VA: 0x458E7D4
		public static string ExecuteFilter(GENESIS_FILTER filter, ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x458E8D8 Offset: 0x458E8D8 VA: 0x458E8D8
		public static List<GenesisFilterResults> GetMatchingScenarios(GENESIS_FILTER filter, ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x458EE4C Offset: 0x458EE4C VA: 0x458EE4C
		public static void ApplySelectedActions(GenesisFilterResults selected) { throw new System.NotImplementedException(); }

		// RVA: 0x459177C Offset: 0x459177C VA: 0x459177C
		public static List<ValueTuple<string, AgeUpPlacement>> CollectAgeUpPlacements(ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x45918F4 Offset: 0x45918F4 VA: 0x45918F4
		public static List<GenesisAgeUpPlacementCandidate> CollectAgeUpPlacementCandidates(ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x4591D7C Offset: 0x4591D7C VA: 0x4591D7C
		private static bool TryParseAgeUpPlacementFilters(string filterString, string scenarioId, out List<GenesisFilterModel> filters) { throw new System.NotImplementedException(); }

		// RVA: 0x4592154 Offset: 0x4592154 VA: 0x4592154
		private static void LogMalformedAgeUpPlacementFilter(string scenarioId, string filterString) { throw new System.NotImplementedException(); }

		// RVA: 0x4592290 Offset: 0x4592290 VA: 0x4592290
		public static bool TryValidateContainerLineFilter(string filterString) { throw new System.NotImplementedException(); }

		// RVA: 0x45927E8 Offset: 0x45927E8 VA: 0x45927E8
		public static bool EvaluateContainerLineFilter(string filterString, ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x4592A94 Offset: 0x4592A94 VA: 0x4592A94
		internal static bool EvaluateHeadlessContainerLineFilter(string filterString, ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x4592854 Offset: 0x4592854 VA: 0x4592854
		private static bool EvaluateContainerLineFilterCore(string filterString, ScenarioController controller, bool enforceScenarioPrison) { throw new System.NotImplementedException(); }

		// RVA: 0x4592668 Offset: 0x4592668 VA: 0x4592668
		private static string[] NormalizeContainerLineFilterParts(string[] rawParts) { throw new System.NotImplementedException(); }

		// RVA: 0x4592B00 Offset: 0x4592B00 VA: 0x4592B00
		public static string ExecuteFilter(string filterString, ScenarioController controller, string targetID) { throw new System.NotImplementedException(); }

		// RVA: 0x4592FD4 Offset: 0x4592FD4 VA: 0x4592FD4
		public static bool EvaluateListenerRowConditions(ScenarioController controller, string scenarioId) { throw new System.NotImplementedException(); }

		// RVA: 0x458E15C Offset: 0x458E15C VA: 0x458E15C
		private static bool TryResolveListenerScalars(string condition, ScenarioController controller, out string resolved) { throw new System.NotImplementedException(); }

		// RVA: 0x45935FC Offset: 0x45935FC VA: 0x45935FC
		private static List<string> StripListenerTokens(string legacyCell) { throw new System.NotImplementedException(); }

		// RVA: 0x45937DC Offset: 0x45937DC VA: 0x45937DC
		private static bool IsListenerToken(string part) { throw new System.NotImplementedException(); }

		// RVA: 0x458EFA8 Offset: 0x458EFA8 VA: 0x458EFA8
		public static bool FilterResult(List<GenesisFilterModel> filters, string[] itemValue, ScenarioController controller, ScenarioCSVData evaluationCsvData) { throw new System.NotImplementedException(); }

		// RVA: 0x4593994 Offset: 0x4593994 VA: 0x4593994
		private static bool CheckIfExistsGenesis(GenesisFilterModel filter, ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: -1 Offset: -1
		private static T2 CheckCollectionSize<T1, T2>(T1 collection, GenesisFilterModel filter, out bool wasNumberOrEmpty) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x570DF28 Offset: 0x570DF28 VA: 0x570DF28
		|-GenesisFilterProcessing.CheckCollectionSize<object, object>
		|
		|-RVA: 0x570E120 Offset: 0x570E120 VA: 0x570E120
		|-GenesisFilterProcessing.CheckCollectionSize<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
		*/

		// RVA: -1 Offset: -1
		private static T2 CheckIfExistsAndWithDataInArray<T1, T2>(T1 collection, GenesisFilterModel filter) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x570E470 Offset: 0x570E470 VA: 0x570E470
		|-GenesisFilterProcessing.CheckIfExistsAndWithDataInArray<object, object>
		|
		|-RVA: 0x570EA20 Offset: 0x570EA20 VA: 0x570EA20
		|-GenesisFilterProcessing.CheckIfExistsAndWithDataInArray<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
		*/

		// RVA: 0x45940B0 Offset: 0x45940B0 VA: 0x45940B0
		private static bool CheckIfExistsAndWithData(SimPerson target, GenesisFilterModel filter) { throw new System.NotImplementedException(); }

		// RVA: 0x4593D18 Offset: 0x4593D18 VA: 0x4593D18
		private static bool CheckIfExistsAndWithData(object target, GenesisFilterModel filter) { throw new System.NotImplementedException(); }

		// RVA: 0x4594F1C Offset: 0x4594F1C VA: 0x4594F1C
		private static bool UsesLegacyOrList(GenesisFilterModel filter) { throw new System.NotImplementedException(); }

		// RVA: 0x45953EC Offset: 0x45953EC VA: 0x45953EC
		private static bool EqualsAnyOredValue(string methodOutput, string data) { throw new System.NotImplementedException(); }

		// RVA: 0x4594FA8 Offset: 0x4594FA8 VA: 0x4594FA8
		private static bool CheckFilterResults(string methodOutput, string data, MATH_OPERATOR mathOperator) { throw new System.NotImplementedException(); }

		// RVA: 0x45941D4 Offset: 0x45941D4 VA: 0x45941D4
		private static bool CheckGfcFilter(GenesisFilterModel filter) { throw new System.NotImplementedException(); }

		// RVA: 0x4594308 Offset: 0x4594308 VA: 0x4594308
		private static bool CheckEntityFilter(GenesisFilterModel filter, ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x45954CC Offset: 0x45954CC VA: 0x45954CC
		private static IGenesisEntity ResolveFocusedEntity(ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x4595654 Offset: 0x4595654 VA: 0x4595654
		private static string ReadFocusedEntityProperty(IGenesisEntity entity, string propertyKey) { throw new System.NotImplementedException(); }

		// RVA: 0x4594524 Offset: 0x4594524 VA: 0x4594524
		private static bool CheckFeatureFilter(GenesisFilterModel filter, ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x4594608 Offset: 0x4594608 VA: 0x4594608
		private static bool CheckAliasFilter(GenesisFilterModel filter, ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x45946F8 Offset: 0x45946F8 VA: 0x45946F8
		private static bool CheckCandidateFilter(GenesisFilterModel filter, ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x45947DC Offset: 0x45947DC VA: 0x45947DC
		private static bool CheckPersonFilter(GenesisFilterModel filter, ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x4594878 Offset: 0x4594878 VA: 0x4594878
		private static bool CheckCastFilter(GenesisFilterModel filter, ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x459495C Offset: 0x459495C VA: 0x459495C
		private static bool CheckMurderFilter(GenesisFilterModel filter, ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x4595A50 Offset: 0x4595A50 VA: 0x4595A50
		private static bool CheckResolvedRootValue(GenesisFilterModel filter, string resolvedValue, string rootLabel) { throw new System.NotImplementedException(); }

		// RVA: 0x459658C Offset: 0x459658C VA: 0x459658C
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4596594 Offset: 0x4596594 VA: 0x4596594
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
