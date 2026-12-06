namespace Genesis.FeatureContainers
{
	public static class GenesisFeatureContainerAutoPopulator // TypeDefIndex: 6588
	{
		// Fields
		public const string AutoPopulatedMarker = "_gfc_autopopulated";
		public const string DefaultAssignedFlag = "is_assigned_to_hero";
		private const int MaxUniquePropertyAttempts = 128;
		private const int MaxTarget = 20;

		// Methods

		// RVA: 0x45F7304 Offset: 0x45F7304 VA: 0x45F7304
		public static void EnsurePopulated(GenesisFeatureContainer container, GenesisListDefinition definition, string collectionName, GenesisEntityContainer entityContainer, int heroAge, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x45F7308 Offset: 0x45F7308 VA: 0x45F7308
		public static bool TryEnsurePopulated(GenesisFeatureContainer container, GenesisListDefinition definition, string collectionName, GenesisEntityContainer entityContainer, int heroAge, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x45F7CF4 Offset: 0x45F7CF4 VA: 0x45F7CF4
		internal static void EnsurePopulated(GenesisFeatureContainer container, GenesisListDefinition definition, string collectionName, GenesisEntityContainer entityContainer, int heroAge, Func<string, GenesisDataEntity> generator, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x45F74F4 Offset: 0x45F74F4 VA: 0x45F74F4
		internal static bool TryEnsureUniquePool(GenesisFeatureContainer container, GenesisListDefinition definition, string collectionName, GenesisEntityContainer entityContainer, int heroAge, Func<string, GenesisDataEntity> create, Func<GenesisDataEntity, string, ScenarioController, bool> redraw, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x45FB2A8 Offset: 0x45FB2A8 VA: 0x45FB2A8
		private static bool TryEnsureUniquePoolStrict(GenesisFeatureContainer container, GenesisListDefinition definition, string collectionName, GenesisEntityContainer entityContainer, int heroAge, Func<string, GenesisDataEntity> create, Func<GenesisDataEntity, string, ScenarioController, bool> redraw, ScenarioController controller, Func<bool> beforePublication) { throw new System.NotImplementedException(); }


		// RVA: 0x45F8F50 Offset: 0x45F8F50 VA: 0x45F8F50
		internal static bool TryReconcileExistingUniquePool(GenesisFeatureContainer container, GenesisListDefinition definition, string collectionName, GenesisEntityContainer entityContainer, int heroAge, Func<GenesisDataEntity, string, ScenarioController, string> draw, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x45F884C Offset: 0x45F884C VA: 0x45F884C
		internal static bool ValidReconcileKeys(GenesisListDefinition definition) { throw new System.NotImplementedException(); }


		// RVA: 0x45FCD54 Offset: 0x45FCD54 VA: 0x45FCD54
		private static bool OriginalObjectsMatch(GenesisEntityContainer store, GenesisEntityContainer.TransactionSnapshot expected) { throw new System.NotImplementedException(); }


		// RVA: 0x45FD1F0 Offset: 0x45FD1F0 VA: 0x45FD1F0
		private static bool ReconcileFocusMatches(GenesisMemory.TransactionSnapshot expected, GenesisMemory.TransactionSnapshot current) { throw new System.NotImplementedException(); }


		// RVA: 0x45FCC4C Offset: 0x45FCC4C VA: 0x45FCC4C
		private static string UniquePropertyValue(GenesisDataEntity entity, string key) { throw new System.NotImplementedException(); }


		// RVA: 0x45F8EB8 Offset: 0x45F8EB8 VA: 0x45F8EB8
		private static bool UniquePoolFailure(string reason) { throw new System.NotImplementedException(); }


		// RVA: 0x45F8548 Offset: 0x45F8548 VA: 0x45F8548
		private static void ResolveEntityStringTags(GenesisDataEntity entity, ScenarioController controller) { throw new System.NotImplementedException(); }


		// RVA: 0x45FD538 Offset: 0x45FD538 VA: 0x45FD538
		private static GenesisDataEntity DefaultGenerator(string entityType) { throw new System.NotImplementedException(); }


		// RVA: 0x45F4504 Offset: 0x45F4504 VA: 0x45F4504
		public static void CleanupGeneratedForReroll(GenesisFeatureContainer container, string collectionName, GenesisEntityContainer entityContainer, string assignedFlag) { throw new System.NotImplementedException(); }


		// RVA: 0x45F4218 Offset: 0x45F4218 VA: 0x45F4218
		public static bool TryResolveConfigForCachedDrawKey(string cachedDrawKey, string containerId, out GenesisAutoPopulateConfig config) { throw new System.NotImplementedException(); }


		// RVA: 0x45F8240 Offset: 0x45F8240 VA: 0x45F8240
		private static int ClampTarget(int requested) { throw new System.NotImplementedException(); }


		// RVA: 0x45F82B4 Offset: 0x45F82B4 VA: 0x45F82B4
		private static string ResolveAssignedFlag(GenesisListDefinition definition) { throw new System.NotImplementedException(); }


		// RVA: 0x45F8350 Offset: 0x45F8350 VA: 0x45F8350
		private static int CountLiveGeneratedNonAssigned(GenesisFeatureContainer container, string collectionName, GenesisEntityContainer entityContainer, string assignedFlag) { throw new System.NotImplementedException(); }


		// RVA: 0x45FD54C Offset: 0x45FD54C VA: 0x45FD54C
		private static bool IsAutoPopulated(IGenesisEntity entity) { throw new System.NotImplementedException(); }


		// RVA: 0x45FCD0C Offset: 0x45FCD0C VA: 0x45FCD0C
		private static bool IsAssigned(IGenesisEntity entity, string assignedFlag) { throw new System.NotImplementedException(); }


		// RVA: 0x45FD938 Offset: 0x45FD938 VA: 0x45FD938
		private static bool ReadBoolProperty(IGenesisEntity entity, string key) { throw new System.NotImplementedException(); }


		// RVA: 0x45F81DC Offset: 0x45F81DC VA: 0x45F81DC
		private static string BuildCacheKey(string listId, string collectionName) { throw new System.NotImplementedException(); }


		// RVA: 0x45FD5A4 Offset: 0x45FD5A4 VA: 0x45FD5A4
		private static bool TrySplitCacheKey(string key, out string listId, out string collectionName) { throw new System.NotImplementedException(); }


		// RVA: 0x45FD65C Offset: 0x45FD65C VA: 0x45FD65C
		private static GenesisListDefinition TryLoadListDefinition(string listId) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45FD254 Offset: 0x45FD254 VA: 0x45FD254
		internal static bool <ReconcileFocusMatches>g__Match|11_0(Dictionary<string, object> a, Dictionary<string, object> b) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x45FDA68 Offset: 0x45FDA68 VA: 0x45FDA68
		internal static bool <ReconcileFocusMatches>g__Focus|11_1(string key) { throw new System.NotImplementedException(); }
	}

}
