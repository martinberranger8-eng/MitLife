namespace Genesis.Entities.Bridge
{
	public static class GenesisBridgeDefinitionLoader // TypeDefIndex: 6697
	{
		// Fields
		private const string CsvResourceName = "genesis_bridge_defs";
		private const string CsvFileName = "genesis_bridge_defs.csv";
		private const int ColNpcType = 0;
		private const int ColDefaultProperties = 1;
		private const int ColInteractionGating = 2;
		private const int MinColumnCount = 1;
		private static Dictionary<string, GenesisBridgeDefinition> _definitions; // 0x0
		private static bool _loaded; // 0x8

		// Properties
		public static IReadOnlyCollection<string> AllNpcTypes { get; }

		// Methods

		// RVA: 0x464261C Offset: 0x464261C VA: 0x464261C
		public static void LoadDefinitions(bool forceReload = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4642C88 Offset: 0x4642C88 VA: 0x4642C88
		public static void LoadDefinitionsFromText(string csvText) { throw new System.NotImplementedException(); }

		// RVA: 0x4642E14 Offset: 0x4642E14 VA: 0x4642E14
		public static void Clear() { throw new System.NotImplementedException(); }

		// RVA: 0x4642E64 Offset: 0x4642E64 VA: 0x4642E64
		public static void EnsureLoaded() { throw new System.NotImplementedException(); }

		// RVA: 0x4642EC4 Offset: 0x4642EC4 VA: 0x4642EC4
		public static GenesisBridgeDefinition GetDefinition(string npcType) { throw new System.NotImplementedException(); }

		// RVA: 0x4643010 Offset: 0x4643010 VA: 0x4643010
		public static IReadOnlyCollection<string> get_AllNpcTypes() { throw new System.NotImplementedException(); }

		// RVA: 0x4642B20 Offset: 0x4642B20 VA: 0x4642B20
		private static void ParseCsvText(string csvText) { throw new System.NotImplementedException(); }

		// RVA: 0x46431E0 Offset: 0x46431E0 VA: 0x46431E0
		private static GenesisBridgeDefinition ParseRow(string line, int lineNumber) { throw new System.NotImplementedException(); }

		// RVA: 0x464343C Offset: 0x464343C VA: 0x464343C
		private static Dictionary<string, string> ParseFlatJsonObject(string json, int lineNumber) { throw new System.NotImplementedException(); }

		// RVA: 0x4643B80 Offset: 0x4643B80 VA: 0x4643B80
		private static string ParseJsonString(string text, ref int pos) { throw new System.NotImplementedException(); }

		// RVA: 0x464391C Offset: 0x464391C VA: 0x464391C
		private static HashSet<string> ParseGatingFlags(string raw) { throw new System.NotImplementedException(); }

		// RVA: 0x4642884 Offset: 0x4642884 VA: 0x4642884
		private static string LoadCsvText(string resourceName, string fileName) { throw new System.NotImplementedException(); }
	}

}
