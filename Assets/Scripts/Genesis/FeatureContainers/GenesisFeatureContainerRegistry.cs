namespace Genesis.FeatureContainers
{
	public static class GenesisFeatureContainerRegistry // TypeDefIndex: 6604
	{
		// Fields
		private const string CsvFileName = "genesis_feature_containers";
		private static readonly Dictionary<string, GenesisFeatureContainerDefinition> _definitions; // 0x0
		private static readonly List<GenesisFeatureContainerDefinition> _entriesInOrder; // 0x8
		private static readonly Dictionary<string, GenesisFeatureContainerRegistry.CachedPropertySheet> _propertySheetsByResource; // 0x10
		private static readonly Dictionary<string, GenesisFeatureContainerRegistry.CachedPropertySheet> _testPropertySheetsByContainer; // 0x18
		private static readonly HashSet<string> _warnedMissingPropertySheets; // 0x20
		private static readonly HashSet<string> _warnedInvalidPropertySheets; // 0x28
		private static bool _loaded; // 0x30
		private static int _propertySchemaGeneration; // 0x34
		private static bool _warnedLoadFailure; // 0x38
		public const string OnAgeUpLogicPropertyKey = "on_age_up_logic";
		public const string OnEntityDeathLogicPropertyKey = "on_entity_death_logic";
		public const string OnFirstSafeRestoreLogicPropertyKey = "on_first_safe_restore_logic";

		// Properties
		public static int PropertySchemaGeneration { get; }

		// Methods

		// RVA: 0x4603354 Offset: 0x4603354 VA: 0x4603354
		public static int get_PropertySchemaGeneration() { throw new System.NotImplementedException(); }

		// RVA: 0x45F2F24 Offset: 0x45F2F24 VA: 0x45F2F24
		public static void EnsureLoaded() { throw new System.NotImplementedException(); }

		// RVA: 0x46033D0 Offset: 0x46033D0 VA: 0x46033D0
		public static void LoadFromResources() { throw new System.NotImplementedException(); }

		// RVA: 0x460345C Offset: 0x460345C VA: 0x460345C
		private static void LoadFromResourcePath(string resourcePath) { throw new System.NotImplementedException(); }

		// RVA: 0x4603664 Offset: 0x4603664 VA: 0x4603664
		public static void LoadFromText(string csvText) { throw new System.NotImplementedException(); }

		// RVA: 0x4604414 Offset: 0x4604414 VA: 0x4604414
		private static bool HasUnclosedCsvQuote(string text) { throw new System.NotImplementedException(); }

		// RVA: 0x45F302C Offset: 0x45F302C VA: 0x45F302C
		public static GenesisFeatureContainerDefinition GetDefinition(string containerId) { throw new System.NotImplementedException(); }

		// RVA: 0x46031D0 Offset: 0x46031D0 VA: 0x46031D0
		public static List<GenesisFeatureContainerDefinition> GetAllDefinitions() { throw new System.NotImplementedException(); }

		// RVA: 0x45FF48C Offset: 0x45FF48C VA: 0x45FF48C
		public static List<GenesisFeatureContainerDefinition> GetAllEntries() { throw new System.NotImplementedException(); }

		// RVA: 0x46047B0 Offset: 0x46047B0 VA: 0x46047B0
		public static bool HasDefinition(string containerId) { throw new System.NotImplementedException(); }

		// RVA: 0x4604854 Offset: 0x4604854 VA: 0x4604854
		public static GenesisFeatureContainerDefinition GetDefinitionByRootAlias(string rootAlias) { throw new System.NotImplementedException(); }

		// RVA: 0x4604A44 Offset: 0x4604A44 VA: 0x4604A44
		public static void Clear() { throw new System.NotImplementedException(); }

		// RVA: 0x4604B34 Offset: 0x4604B34 VA: 0x4604B34
		public static GenesisFeaturePropertySchemaResult GetPropertyDefinitions(string containerId) { throw new System.NotImplementedException(); }

		// RVA: 0x4604FC4 Offset: 0x4604FC4 VA: 0x4604FC4
		public static bool TryGetOnFirstSafeRestoreLogicChain(string containerId, out string chain) { throw new System.NotImplementedException(); }

		// RVA: 0x46053C8 Offset: 0x46053C8 VA: 0x46053C8
		public static bool TryGetOnEntityDeathLogicChain(string containerId, out string chain) { throw new System.NotImplementedException(); }

		// RVA: 0x45F4F04 Offset: 0x45F4F04 VA: 0x45F4F04
		public static bool TryGetOnAgeUpLogicChain(string containerId, out string chain) { throw new System.NotImplementedException(); }

		// RVA: 0x46057CC Offset: 0x46057CC VA: 0x46057CC
		public static GenesisFeaturePropertyLookupResult GetPropertyDefinitionLookup(string containerId, string exactPropertyKey) { throw new System.NotImplementedException(); }

		// RVA: 0x4605BE4 Offset: 0x4605BE4 VA: 0x4605BE4
		public static GenesisFeaturePropertySchemaResult RegisterPropertyDefinitionsForTests(string containerId, string csvText) { throw new System.NotImplementedException(); }

		// RVA: 0x4604BA8 Offset: 0x4604BA8 VA: 0x4604BA8
		private static GenesisFeaturePropertySchemaResult ResolveContainerPropertySchema(string containerId, out GenesisFeatureContainerRegistry.CachedPropertySheet resolvedSheet) { throw new System.NotImplementedException(); }

		// RVA: 0x4606D60 Offset: 0x4606D60 VA: 0x4606D60
		private static GenesisFeatureContainerRegistry.CachedPropertySheet GetOrLoadResourcePropertySheet(string dataSheetName) { throw new System.NotImplementedException(); }

		// RVA: 0x4606C48 Offset: 0x4606C48 VA: 0x4606C48
		private static GenesisFeaturePropertySchemaResult ToSchemaResult(GenesisFeatureContainerRegistry.CachedPropertySheet sheet) { throw new System.NotImplementedException(); }

		// RVA: 0x4605BCC Offset: 0x4605BCC VA: 0x4605BCC
		private static GenesisFeaturePropertyLookupStatus MapLookupStatus(GenesisFeaturePropertySchemaStatus status) { throw new System.NotImplementedException(); }

		// RVA: 0x4606014 Offset: 0x4606014 VA: 0x4606014
		private static GenesisFeatureContainerRegistry.CachedPropertySheet ParsePropertySheet(string csvText, string sourceName) { throw new System.NotImplementedException(); }

		// RVA: 0x4607734 Offset: 0x4607734 VA: 0x4607734
		private static bool TryValidatePropertyHeader(string[] columns, out int expectedColumns, out string error) { throw new System.NotImplementedException(); }

		// RVA: 0x4607B60 Offset: 0x4607B60 VA: 0x4607B60
		private static bool TryBuildPropertyDefinition(string key, string type, string rawDefault, bool resetOnAgeUp, string minimumCell, string maximumCell, out GenesisFeaturePropertyDefinition definition, out string error) { throw new System.NotImplementedException(); }

		// RVA: 0x460870C Offset: 0x460870C VA: 0x460870C
		private static bool TryParseIntegerDefault(string value, out int minimum, out int maximum) { throw new System.NotImplementedException(); }

		// RVA: 0x4608828 Offset: 0x4608828 VA: 0x4608828
		private static bool TryParseFiniteFloat(string value, out float parsed) { throw new System.NotImplementedException(); }

		// RVA: 0x46074B0 Offset: 0x46074B0 VA: 0x46074B0
		private static GenesisFeatureContainerRegistry.CachedPropertySheet ValidPropertySheet(List<GenesisFeaturePropertyDefinition> definitions) { throw new System.NotImplementedException(); }

		// RVA: 0x4607668 Offset: 0x4607668 VA: 0x4607668
		private static GenesisFeatureContainerRegistry.CachedPropertySheet InvalidPropertySheet(string sourceName, int lineNumber, string error) { throw new System.NotImplementedException(); }

		// RVA: 0x4607560 Offset: 0x4607560 VA: 0x4607560
		private static string[] DecodeColumns(string[] rawColumns) { throw new System.NotImplementedException(); }

		// RVA: 0x4608954 Offset: 0x4608954 VA: 0x4608954
		private static string DecodeCsvCell(string raw) { throw new System.NotImplementedException(); }

		// RVA: 0x46079E8 Offset: 0x46079E8 VA: 0x46079E8
		private static string GetColumn(string[] columns, int index) { throw new System.NotImplementedException(); }

		// RVA: 0x4608A78 Offset: 0x4608A78 VA: 0x4608A78
		public static List<ValueTuple<string, string, string>> ParseInitDataSheet(string csvText) { throw new System.NotImplementedException(); }

		// RVA: 0x4608E74 Offset: 0x4608E74 VA: 0x4608E74
		public static List<ValueTuple<string, string, string>> LoadInitDefaults(string dataSheetName) { throw new System.NotImplementedException(); }

		// RVA: 0x4608F28 Offset: 0x4608F28 VA: 0x4608F28
		public static List<ValueTuple<string, string, string>> ParseResetOnAgeUpDefaults(string csvText) { throw new System.NotImplementedException(); }

		// RVA: 0x45F3550 Offset: 0x45F3550 VA: 0x45F3550
		public static List<ValueTuple<string, string, string>> LoadResetOnAgeUpDefaults(string dataSheetName) { throw new System.NotImplementedException(); }

		// RVA: 0x4608BA4 Offset: 0x4608BA4 VA: 0x4608BA4
		private static List<ValueTuple<string, string, string>> ProjectInitDefaults(IReadOnlyList<GenesisFeaturePropertyDefinition> definitions) { throw new System.NotImplementedException(); }

		// RVA: 0x4609054 Offset: 0x4609054 VA: 0x4609054
		private static List<ValueTuple<string, string, string>> ProjectResetDefaults(IReadOnlyList<GenesisFeaturePropertyDefinition> definitions) { throw new System.NotImplementedException(); }

		// RVA: 0x4607A20 Offset: 0x4607A20 VA: 0x4607A20
		private static bool IsResetFlagTruthy(string flag) { throw new System.NotImplementedException(); }

		// RVA: 0x4604234 Offset: 0x4604234 VA: 0x4604234
		private static void InvalidatePropertyDefinitionCaches(bool clearTestOverrides) { throw new System.NotImplementedException(); }

		// RVA: 0x4606B84 Offset: 0x4606B84 VA: 0x4606B84
		private static void AdvancePropertySchemaGeneration() { throw new System.NotImplementedException(); }

		// RVA: 0x4604494 Offset: 0x4604494 VA: 0x4604494
		private static int ParseInt(string value) { throw new System.NotImplementedException(); }

		// RVA: 0x46044C8 Offset: 0x46044C8 VA: 0x46044C8
		private static bool ContainerLevelColumnsConflict(GenesisFeatureContainerDefinition first, GenesisFeatureContainerDefinition incoming, out string conflictSummary) { throw new System.NotImplementedException(); }

		// RVA: 0x4609494 Offset: 0x4609494 VA: 0x4609494
		private static void .cctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x46092D0 Offset: 0x46092D0 VA: 0x46092D0
		internal static void <ContainerLevelColumnsConflict>g__Check|57_0(string column, string firstValue, string incomingValue, ref GenesisFeatureContainerRegistry.<>c__DisplayClass57_0 ) { throw new System.NotImplementedException(); }
	}

}
