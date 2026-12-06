namespace Genesis.Entities
{
	public static class GenesisEntityDefinitionLoader // TypeDefIndex: 6669
	{
		// Fields
		private const string CsvResourceName = "genesis_entity_defs";
		private const string SubtypesResourceName = "genesis_npc_subtypes";
		private const string ObjectSubtypesResourceName = "genesis_object_subtypes";
		private const string CsvFileName = "genesis_entity_defs.csv";
		private const string SubtypesCsvFileName = "genesis_npc_subtypes.csv";
		private const string ObjectSubtypesCsvFileName = "genesis_object_subtypes.csv";
		private const int ColEntityType = 0;
		private const int ColKind = 1;
		private const int ColAutoFillMin = 2;
		private const int ColDeathScenarioFile = 3;
		private const int ColDeadRetentionYears = 4;
		private const int ColMinAge = 5;
		private const int ColMaxAge = 6;
		private const int ColDefaultProperties = 7;
		private const int ColGenderWeights = 8;
		private const int ColLocationFollowsHero = 9;
		private const int ColDisplayStringUpper = 10;
		private const int ColDisplayStringLower = 11;
		private const int ColNamePoolFemale = 12;
		private const int ColNamePoolMale = 13;
		private const int ColNamePoolOther = 14;
		private const int ColSkinToneFemale = 15;
		private const int ColSkinToneMale = 16;
		private const int ColSkinToneOther = 17;
		private const int ColMaritalStatusWeights = 18;
		private const int ColNumChildrenWeights = 19;
		private const int ColAgeUpResetProperties = 20;
		private const int ColGodModeProperties = 21;
		private const int MinColumnCount = 8;
		private static List<GenesisEntityDefinition> _definitions; // 0x0
		private static bool _loaded; // 0x8
		private const int SubColNpcId = 0;
		private const int SubColSubtype = 1;
		private const int SubColWeight = 2;
		private const int SubColHeroRelType = 3;
		private const int SubColHeroRelMin = 4;
		private const int SubColHeroRelMax = 5;
		private const int SubColDeathScenarioId = 6;
		private const int SubColStandardAttributes = 7;
		private const int SubColPropertiesBinary = 8;
		private const int SubColPropertiesString = 9;
		private const int SubColPropertiesNumeric = 10;
		private const int SubColAgeUpHeroRelationship = 11;
		private const int SubColAgeUpStandardAttributes = 12;
		private const int SubColAgeUpPropertiesNumeric = 13;
		private const int SubColFilter = 14;
		private const int SubMinColumnCount = 11;

		// Methods

		// RVA: 0x4626FDC Offset: 0x4626FDC VA: 0x4626FDC
		public static void LoadDefinitions(bool forceReload = False) { throw new System.NotImplementedException(); }

		// RVA: 0x46272F4 Offset: 0x46272F4 VA: 0x46272F4
		private static string LoadCsvText(string resourceName, string fileName) { throw new System.NotImplementedException(); }

		// RVA: 0x4627878 Offset: 0x4627878 VA: 0x4627878
		public static void LoadDefinitionsFromText(string csvText) { throw new System.NotImplementedException(); }

		// RVA: 0x4627984 Offset: 0x4627984 VA: 0x4627984
		public static int LoadSubtypesFromText(string csvText) { throw new System.NotImplementedException(); }

		// RVA: 0x46279FC Offset: 0x46279FC VA: 0x46279FC
		public static int LoadObjectSubtypesFromText(string csvText) { throw new System.NotImplementedException(); }

		// RVA: 0x4627A74 Offset: 0x4627A74 VA: 0x4627A74
		public static void ApplyToContainer(GenesisEntityContainer container) { throw new System.NotImplementedException(); }

		// RVA: 0x4627DEC Offset: 0x4627DEC VA: 0x4627DEC
		public static GenesisEntityDefinition GetDefinition(string entityType) { throw new System.NotImplementedException(); }

		// RVA: 0x4627F54 Offset: 0x4627F54 VA: 0x4627F54
		public static List<GenesisEntityDefinition> GetAllDefinitions() { throw new System.NotImplementedException(); }

		// RVA: 0x4628000 Offset: 0x4628000 VA: 0x4628000
		public static void Reset() { throw new System.NotImplementedException(); }

		// RVA: 0x4627590 Offset: 0x4627590 VA: 0x4627590
		private static void ParseCsvText(string csvText) { throw new System.NotImplementedException(); }

		// RVA: 0x4628050 Offset: 0x4628050 VA: 0x4628050
		private static GenesisEntityDefinition ParseRow(string line, int lineNumber) { throw new System.NotImplementedException(); }

		// RVA: 0x4629CDC Offset: 0x4629CDC VA: 0x4629CDC
		private static void SetGodModePropertyIfValid(GenesisEntityDefinition def, string key, string value, int lineNumber) { throw new System.NotImplementedException(); }

		// RVA: 0x4628CA0 Offset: 0x4628CA0 VA: 0x4628CA0
		public static string[] SplitCsvLine(string line) { throw new System.NotImplementedException(); }

		// RVA: 0x4629054 Offset: 0x4629054 VA: 0x4629054
		internal static void ParseDefaultProperties(GenesisEntityDefinition def, string json, int lineNumber) { throw new System.NotImplementedException(); }

		// RVA: 0x46298F0 Offset: 0x46298F0 VA: 0x46298F0
		private static void ParseStringProperties(string json, int lineNumber, string columnName, Action<string, string> setProperty) { throw new System.NotImplementedException(); }

		// RVA: 0x4629FEC Offset: 0x4629FEC VA: 0x4629FEC
		private static string ParseJsonString(string text, ref int pos) { throw new System.NotImplementedException(); }

		// RVA: 0x462910C Offset: 0x462910C VA: 0x462910C
		internal static void ParseWeightedJson(string json, out List<string> keys, out List<int> weights) { throw new System.NotImplementedException(); }

		// RVA: 0x46295DC Offset: 0x46295DC VA: 0x46295DC
		internal static void ParseJsonStringArray(string json, List<string> target) { throw new System.NotImplementedException(); }

		// RVA: 0x4627758 Offset: 0x4627758 VA: 0x4627758
		private static int ParseSubtypesCsvText(string csvText) { throw new System.NotImplementedException(); }

		// RVA: 0x462A19C Offset: 0x462A19C VA: 0x462A19C
		private static GenesisEntitySubtypeDefinition ParseSubtypeRow(string line, int lineNumber) { throw new System.NotImplementedException(); }

		// RVA: 0x462A730 Offset: 0x462A730 VA: 0x462A730
		internal static void ParseSubtypeAttributes(GenesisEntitySubtypeDefinition subtype, string json, int lineNumber) { throw new System.NotImplementedException(); }

		// RVA: 0x462A998 Offset: 0x462A998 VA: 0x462A998
		internal static void ParseSubtypeBinaryProperties(GenesisEntitySubtypeDefinition subtype, string json, int lineNumber) { throw new System.NotImplementedException(); }

		// RVA: 0x462AC00 Offset: 0x462AC00 VA: 0x462AC00
		internal static void ParseSubtypeStringProperties(GenesisEntitySubtypeDefinition subtype, string json, int lineNumber) { throw new System.NotImplementedException(); }

		// RVA: 0x462AFAC Offset: 0x462AFAC VA: 0x462AFAC
		internal static void ParseSubtypeNumericProperties(GenesisEntitySubtypeDefinition subtype, string json, int lineNumber) { throw new System.NotImplementedException(); }

		// RVA: 0x462B7B0 Offset: 0x462B7B0 VA: 0x462B7B0
		internal static List<KeyValuePair<string, string>> ParseNestedJsonObjects(string json) { throw new System.NotImplementedException(); }

		// RVA: 0x462BD2C Offset: 0x462BD2C VA: 0x462BD2C
		internal static int ExtractJsonInt(string json, string key, int fallback) { throw new System.NotImplementedException(); }

		// RVA: 0x462BF24 Offset: 0x462BF24 VA: 0x462BF24
		internal static string ExtractJsonString(string json, string key, string fallback) { throw new System.NotImplementedException(); }

		// RVA: 0x462B214 Offset: 0x462B214 VA: 0x462B214
		internal static void ParseSubtypeAgeUpHeroRelationship(GenesisEntitySubtypeDefinition subtype, string json, int lineNumber) { throw new System.NotImplementedException(); }

		// RVA: 0x462B2E0 Offset: 0x462B2E0 VA: 0x462B2E0
		internal static void ParseSubtypeAgeUpAttributes(GenesisEntitySubtypeDefinition subtype, string json, int lineNumber) { throw new System.NotImplementedException(); }

		// RVA: 0x462B548 Offset: 0x462B548 VA: 0x462B548
		internal static void ParseSubtypeAgeUpNumericProperties(GenesisEntitySubtypeDefinition subtype, string json, int lineNumber) { throw new System.NotImplementedException(); }
	}

}
