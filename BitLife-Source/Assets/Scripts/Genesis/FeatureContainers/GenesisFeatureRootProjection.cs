namespace Genesis.FeatureContainers
{
	public static class GenesisFeatureRootProjection // TypeDefIndex: 6618
	{
		// Fields
		private static readonly Regex Identifier; // 0x0
		private static readonly Regex Property; // 0x8

		// Methods

		// RVA: 0x460BBC0 Offset: 0x460BBC0 VA: 0x460BBC0
		public static bool IsDeclared(GenesisFeatureContainerDefinition definition) { throw new System.NotImplementedException(); }


		// RVA: 0x460BBE4 Offset: 0x460BBE4 VA: 0x460BBE4
		public static bool TryPrepare(Life life, GenesisFeatureContainerDefinition definition, GenesisFeatureContainer container, out GenesisDataEntity root, out string diagnostic) { throw new System.NotImplementedException(); }


		// RVA: 0x460DA04 Offset: 0x460DA04 VA: 0x460DA04
		private static bool TryAddSource(GenesisEntityContainer members, string id, string expectedType, HashSet<string> candidates, out string diagnostic) { throw new System.NotImplementedException(); }


		// RVA: 0x460DCE4 Offset: 0x460DCE4 VA: 0x460DCE4
		internal static bool TryCaptureViewReferences(GenesisFeatureContainerDefinition definition, GenesisDataEntity root, string pathPrefix, out string[] properties, out string[] entityIds) { throw new System.NotImplementedException(); }


		// RVA: 0x460D8C0 Offset: 0x460D8C0 VA: 0x460D8C0
		private static bool IsDeclaredCollection(string declarations, string collection, string type) { throw new System.NotImplementedException(); }


		// RVA: 0x460CCB4 Offset: 0x460CCB4 VA: 0x460CCB4
		private static bool TryParse(GenesisFeatureContainerDefinition definition, out List<GenesisFeatureRootProjection.Binding> bindings, out string diagnostic) { throw new System.NotImplementedException(); }


		// RVA: 0x460E380 Offset: 0x460E380 VA: 0x460E380
		private static bool ExactKeys(JObject value, string[] names) { throw new System.NotImplementedException(); }


		// RVA: 0x460E4A4 Offset: 0x460E4A4 VA: 0x460E4A4
		private static string ReadString(JObject row, string key) { throw new System.NotImplementedException(); }


		// RVA: 0x460E57C Offset: 0x460E57C VA: 0x460E57C
		private static bool ValidPath(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x460E2F0 Offset: 0x460E2F0 VA: 0x460E2F0
		private static bool ValidIdentifier(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x460CC4C Offset: 0x460CC4C VA: 0x460CC4C
		private static bool Fail(string message, out string diagnostic) { throw new System.NotImplementedException(); }


		// RVA: 0x460E61C Offset: 0x460E61C VA: 0x460E61C
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
