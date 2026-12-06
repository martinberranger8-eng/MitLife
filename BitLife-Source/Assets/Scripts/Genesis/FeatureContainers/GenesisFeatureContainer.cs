namespace Genesis.FeatureContainers
{
	[Serializable]
	public class GenesisFeatureContainer // TypeDefIndex: 6581
	{
		// Fields
		[OptionalField]
		private List<GenesisAnnualPrograms.Receipt> _annualProgramReceipts; // 0x10
		[SerializeField]
		private string _containerId; // 0x18
		[SerializeField]
		private List<string> _stringPropertyKeys; // 0x20
		[SerializeField]
		private List<string> _stringPropertyValues; // 0x28
		[SerializeField]
		private List<string> _intPropertyKeys; // 0x30
		[SerializeField]
		private List<int> _intPropertyValues; // 0x38
		[SerializeField]
		private List<string> _floatPropertyKeys; // 0x40
		[SerializeField]
		private List<float> _floatPropertyValues; // 0x48
		[SerializeField]
		private List<string> _boolPropertyKeys; // 0x50
		[SerializeField]
		private List<bool> _boolPropertyValues; // 0x58
		[SerializeField]
		private List<string> _collectionKeys; // 0x60
		[SerializeField]
		private List<string> _collectionEntityIds; // 0x68
		[SerializeField]
		private List<string> _cachedDrawKeys; // 0x70
		[SerializeField]
		private List<string> _cachedDrawEntityIds; // 0x78
		[SerializeField]
		private List<int> _cachedDrawAgeStamp; // 0x80
		[SerializeField]
		private List<string> _cachedDrawRefreshKind; // 0x88
		[SerializeField]
		private List<bool> _cachedDrawResetOnEmigration; // 0x90
		[SerializeField]
		private bool _isInitialized; // 0x98
		[SerializeField]
		private int _initializedAtAge; // 0x9C
		private int _reportedTypedRepairMask; // 0xA0
		private HashSet<string> _reportedSchemaDiagnostics; // 0xA8
		private const string CandidateEntityIdKey = "candidate.entity_id";
		private const string LegacyCandidateActorIdKey = "candidate.actor_id";
		internal const string ReservedOnAgeUpLogicLatchKey = "_on_age_up_logic_ran_age";

		// Properties
		internal bool HasAnnualProgramReceipts { get; }
		internal List<GenesisAnnualPrograms.Receipt> AnnualProgramReceipts { get; }
		public string ContainerId { get; }
		public bool IsInitialized { get; }
		public int InitializedAtAge { get; }
		public IReadOnlyList<string> StringPropertyKeys { get; }

		// Methods

		// RVA: 0x45E624C Offset: 0x45E624C VA: 0x45E624C
		internal bool get_HasAnnualProgramReceipts() { throw new System.NotImplementedException(); }


		// RVA: 0x45D9A04 Offset: 0x45D9A04 VA: 0x45D9A04
		internal List<GenesisAnnualPrograms.Receipt> get_AnnualProgramReceipts() { throw new System.NotImplementedException(); }


		// RVA: 0x45ECFE4 Offset: 0x45ECFE4 VA: 0x45ECFE4
		private static bool IsReservedEngineKey(string key) { throw new System.NotImplementedException(); }


		// RVA: 0x45DA450 Offset: 0x45DA450 VA: 0x45DA450
		public string get_ContainerId() { throw new System.NotImplementedException(); }


		// RVA: 0x45ED058 Offset: 0x45ED058 VA: 0x45ED058
		public bool get_IsInitialized() { throw new System.NotImplementedException(); }


		// RVA: 0x45ED060 Offset: 0x45ED060 VA: 0x45ED060
		public int get_InitializedAtAge() { throw new System.NotImplementedException(); }


		// RVA: 0x45ED068 Offset: 0x45ED068 VA: 0x45ED068
		public void .ctor(string containerId) { throw new System.NotImplementedException(); }

		// RVA: 0x45E2608 Offset: 0x45E2608 VA: 0x45E2608
		public string GetString(string key, string defaultValue = "") { throw new System.NotImplementedException(); }

		// RVA: 0x45ED658 Offset: 0x45ED658 VA: 0x45ED658
		public void SetString(string key, string value) { throw new System.NotImplementedException(); }


		// RVA: 0x45E259C Offset: 0x45E259C VA: 0x45E259C
		public bool HasString(string key) { throw new System.NotImplementedException(); }


		// RVA: 0x45EDB00 Offset: 0x45EDB00 VA: 0x45EDB00
		public IReadOnlyList<string> get_StringPropertyKeys() { throw new System.NotImplementedException(); }


		// RVA: 0x45EDB88 Offset: 0x45EDB88 VA: 0x45EDB88
		internal bool TryReadStoredIntWithoutRepair(string key, out int value) { throw new System.NotImplementedException(); }


		// RVA: 0x45EBF24 Offset: 0x45EBF24 VA: 0x45EBF24
		internal bool TryReadStoredStringWithoutRepair(string key, out string value) { throw new System.NotImplementedException(); }


		// RVA: 0x45EDE28 Offset: 0x45EDE28 VA: 0x45EDE28
		internal bool TryReadStoredBoolWithoutRepair(string key, out bool value) { throw new System.NotImplementedException(); }


		// RVA: 0x45EDD38 Offset: 0x45EDD38 VA: 0x45EDD38
		private bool HasPureTypedStorage() { throw new System.NotImplementedException(); }


		// RVA: 0x45EC1BC Offset: 0x45EC1BC VA: 0x45EC1BC
		internal bool TryReadStoredCollectionWithoutRepair(string key, out string serializedMembers) { throw new System.NotImplementedException(); }


		// RVA: 0x45DF498 Offset: 0x45DF498 VA: 0x45DF498
		public int GetInt(string key, int defaultValue = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x45DF7D4 Offset: 0x45DF7D4 VA: 0x45DF7D4
		public void SetInt(string key, int value) { throw new System.NotImplementedException(); }


		// RVA: 0x45DF548 Offset: 0x45DF548 VA: 0x45DF548
		public bool TrySetInt(string key, int value) { throw new System.NotImplementedException(); }


		// RVA: 0x45DF42C Offset: 0x45DF42C VA: 0x45DF42C
		public bool HasInt(string key) { throw new System.NotImplementedException(); }


		// RVA: 0x45EE49C Offset: 0x45EE49C VA: 0x45EE49C
		public float GetFloat(string key, float defaultValue = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x45EE558 Offset: 0x45EE558 VA: 0x45EE558
		public void SetFloat(string key, float value) { throw new System.NotImplementedException(); }


		// RVA: 0x45EE55C Offset: 0x45EE55C VA: 0x45EE55C
		public bool TrySetFloat(string key, float value) { throw new System.NotImplementedException(); }


		// RVA: 0x45EE9A8 Offset: 0x45EE9A8 VA: 0x45EE9A8
		public bool HasFloat(string key) { throw new System.NotImplementedException(); }


		// RVA: 0x45DFD6C Offset: 0x45DFD6C VA: 0x45DFD6C
		public bool GetBool(string key, bool defaultValue = False) { throw new System.NotImplementedException(); }

		// RVA: 0x45DF7D8 Offset: 0x45DF7D8 VA: 0x45DF7D8
		public void SetBool(string key, bool value) { throw new System.NotImplementedException(); }


		// RVA: 0x45EEA14 Offset: 0x45EEA14 VA: 0x45EEA14
		public bool HasBool(string key) { throw new System.NotImplementedException(); }


		// RVA: 0x45EEA80 Offset: 0x45EEA80 VA: 0x45EEA80
		public bool HasProperty(string key) { throw new System.NotImplementedException(); }


		// RVA: 0x45ED2F0 Offset: 0x45ED2F0 VA: 0x45ED2F0
		internal void EnsureTypedPropertyStorage() { throw new System.NotImplementedException(); }


		// RVA: -1 Offset: -1
		private void RepairTypedPair<T>(List<string> keys, List<T> values, string listKind, int reportMask) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x570D1F4 Offset: 0x570D1F4 VA: 0x570D1F4
		|-GenesisFeatureContainer.RepairTypedPair<bool>
		|
		|-RVA: 0x570D48C Offset: 0x570D48C VA: 0x570D48C
		|-GenesisFeatureContainer.RepairTypedPair<int>
		|
		|-RVA: 0x570D724 Offset: 0x570D724 VA: 0x570D724
		|-GenesisFeatureContainer.RepairTypedPair<object>
		|
		|-RVA: 0x570D9BC Offset: 0x570D9BC VA: 0x570D9BC
		|-GenesisFeatureContainer.RepairTypedPair<float>
		|
		|-RVA: 0x570DC54 Offset: 0x570DC54 VA: 0x570DC54
		|-GenesisFeatureContainer.RepairTypedPair<__Il2CppFullySharedGenericType>
		*/

		// RVA: 0x45EDFD8 Offset: 0x45EDFD8 VA: 0x45EDFD8
		private bool TryAuthorizeNumericWrite(GenesisFeaturePropertyLookupResult lookup, bool expectInt, out GenesisFeaturePropertyDefinition definition) { throw new System.NotImplementedException(); }


		// RVA: 0x45EE168 Offset: 0x45EE168 VA: 0x45EE168
		private bool RejectMalformedLookup(string key, string reason) { throw new System.NotImplementedException(); }


		// RVA: 0x45EEDBC Offset: 0x45EEDBC VA: 0x45EEDBC
		internal void StampReservedEngineInt(string key, int value) { throw new System.NotImplementedException(); }


		// RVA: 0x45ED85C Offset: 0x45ED85C VA: 0x45ED85C
		private void ReportReservedKeyWriteDenied(string key) { throw new System.NotImplementedException(); }


		// RVA: 0x45EE314 Offset: 0x45EE314 VA: 0x45EE314
		private void StoreIntUnchecked(string key, int value) { throw new System.NotImplementedException(); }


		// RVA: 0x45EE810 Offset: 0x45EE810 VA: 0x45EE810
		private void StoreFloatUnchecked(string key, float value) { throw new System.NotImplementedException(); }


		// RVA: 0x45EE7F0 Offset: 0x45EE7F0 VA: 0x45EE7F0
		private static bool IsNonFinite(float value) { throw new System.NotImplementedException(); }


		// RVA: 0x45EEC14 Offset: 0x45EEC14 VA: 0x45EEC14
		private void ReportSchemaDiagnosticOnce(string code, string message) { throw new System.NotImplementedException(); }


		// RVA: 0x45EEFAC Offset: 0x45EEFAC VA: 0x45EEFAC
		public void Initialize(int heroAge, Dictionary<string, string> defaults) { throw new System.NotImplementedException(); }


		// RVA: 0x45EF134 Offset: 0x45EF134 VA: 0x45EF134
		public void InitializeTyped(int heroAge, List<ValueTuple<string, string, string>> defaults) { throw new System.NotImplementedException(); }


		// RVA: 0x45EF6A8 Offset: 0x45EF6A8 VA: 0x45EF6A8
		public void ApplyMissingTypedDefaults(List<ValueTuple<string, string, string>> defaults) { throw new System.NotImplementedException(); }


		// RVA: 0x45EF854 Offset: 0x45EF854 VA: 0x45EF854
		private void MigrateLegacyCandidateActorId(string defaultKey) { throw new System.NotImplementedException(); }


		// RVA: 0x45EFDA0 Offset: 0x45EFDA0 VA: 0x45EFDA0
		public GenesisFeatureContainerSchemaApplyResult ApplyCurrentPropertyDefinitions() { throw new System.NotImplementedException(); }


		// RVA: 0x45F0888 Offset: 0x45F0888 VA: 0x45F0888
		private bool TryValidateStoredPropertyType(GenesisFeaturePropertyDefinition definition, out string diagnostic) { throw new System.NotImplementedException(); }


		// RVA: 0x45F0D40 Offset: 0x45F0D40 VA: 0x45F0D40
		private bool TryNormalizeRestoredFloat(GenesisFeaturePropertyDefinition definition, out bool changed, out string diagnostic) { throw new System.NotImplementedException(); }


		// RVA: 0x45F0AE8 Offset: 0x45F0AE8 VA: 0x45F0AE8
		private GenesisFeatureContainerSchemaApplyResult ResultForRejectedSchemaWrite(string key) { throw new System.NotImplementedException(); }


		// RVA: 0x45F077C Offset: 0x45F077C VA: 0x45F077C
		private string BuildSchemaDiagnostic(string detail) { throw new System.NotImplementedException(); }


		// RVA: 0x45EF2C0 Offset: 0x45EF2C0 VA: 0x45EF2C0
		private bool ApplyTypedDefaultValue(string key, string type, string value, string caller) { throw new System.NotImplementedException(); }


		// RVA: 0x45F1198 Offset: 0x45F1198 VA: 0x45F1198
		internal static int DrawInclusiveIntRange(int min, int max) { throw new System.NotImplementedException(); }


		// RVA: 0x45F0FF8 Offset: 0x45F0FF8 VA: 0x45F0FF8
		internal static bool TryParseIntRange(string value, out int min, out int max) { throw new System.NotImplementedException(); }


		// RVA: 0x45EF928 Offset: 0x45EF928 VA: 0x45EF928
		public string ResolveProperty(string key) { throw new System.NotImplementedException(); }


		// RVA: 0x45F1348 Offset: 0x45F1348 VA: 0x45F1348
		public List<string> GetCollectionNames() { throw new System.NotImplementedException(); }


		// RVA: 0x45F13C8 Offset: 0x45F13C8 VA: 0x45F13C8
		public bool HasCollection(string collectionName) { throw new System.NotImplementedException(); }


		// RVA: 0x45F142C Offset: 0x45F142C VA: 0x45F142C
		public void InitializeCollection(string collectionName) { throw new System.NotImplementedException(); }


		// RVA: 0x45E8FD8 Offset: 0x45E8FD8 VA: 0x45E8FD8
		public List<string> GetEntityIds(string collectionName) { throw new System.NotImplementedException(); }


		// RVA: 0x45E1FD4 Offset: 0x45E1FD4 VA: 0x45E1FD4
		internal bool TryReadStoredEntityIdsWithoutRepair(string collectionName, out List<string> ids) { throw new System.NotImplementedException(); }


		// RVA: 0x45F17E4 Offset: 0x45F17E4 VA: 0x45F17E4
		public void AddEntityToCollection(string collectionName, string entityId) { throw new System.NotImplementedException(); }


		// RVA: 0x45F1BC0 Offset: 0x45F1BC0 VA: 0x45F1BC0
		public void RemoveEntityFromCollection(string collectionName, string entityId) { throw new System.NotImplementedException(); }


		// RVA: 0x45F1288 Offset: 0x45F1288 VA: 0x45F1288
		public int GetCollectionCount(string collectionName) { throw new System.NotImplementedException(); }


		// RVA: 0x45F1CF0 Offset: 0x45F1CF0 VA: 0x45F1CF0
		public bool TryGetCachedDraw(string key, out List<string> ids) { throw new System.NotImplementedException(); }


		// RVA: 0x45F2024 Offset: 0x45F2024 VA: 0x45F2024
		public void SetCachedDraw(string key, List<string> ids, int ageStamp, string refreshKind, bool resetOnEmigration = False) { throw new System.NotImplementedException(); }

		// RVA: 0x45F2418 Offset: 0x45F2418 VA: 0x45F2418
		public void ClearCachedDraw(string key) { throw new System.NotImplementedException(); }


		// RVA: 0x45F253C Offset: 0x45F253C VA: 0x45F253C
		public int GetCachedDrawAge(string key) { throw new System.NotImplementedException(); }


		// RVA: 0x45F25E8 Offset: 0x45F25E8 VA: 0x45F25E8
		public string GetCachedDrawRefreshKind(string key) { throw new System.NotImplementedException(); }


		// RVA: 0x45F26A4 Offset: 0x45F26A4 VA: 0x45F26A4
		public bool GetCachedDrawResetOnEmigration(string key) { throw new System.NotImplementedException(); }


		// RVA: 0x45F2750 Offset: 0x45F2750 VA: 0x45F2750
		public IReadOnlyList<string> GetCachedDrawKeys() { throw new System.NotImplementedException(); }


		// RVA: 0x45F1DE8 Offset: 0x45F1DE8 VA: 0x45F1DE8
		private void EnsureCachedDrawLists() { throw new System.NotImplementedException(); }


		// RVA: 0x45F1588 Offset: 0x45F1588 VA: 0x45F1588
		private static List<string> DeserializeEntityIds(string json) { throw new System.NotImplementedException(); }


		// RVA: 0x45F19AC Offset: 0x45F19AC VA: 0x45F19AC
		private static string SerializeEntityIds(List<string> ids) { throw new System.NotImplementedException(); }

	}

}
