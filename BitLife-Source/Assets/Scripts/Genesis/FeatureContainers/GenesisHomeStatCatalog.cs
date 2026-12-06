namespace Genesis.FeatureContainers
{
	[Serializable]
	public sealed class GenesisHomeStatCatalog // TypeDefIndex: 6623
	{
		// Fields
		public int SchemaVersion; // 0x10
		public List<GenesisHomeStatDefinition> Stats; // 0x18
		private static readonly Regex ContainerKey; // 0x0
		private static readonly Regex PropertyKey; // 0x8
		private static readonly Regex HexColor; // 0x10

		// Methods

		// RVA: 0x4609EA4 Offset: 0x4609EA4 VA: 0x4609EA4
		public static GenesisHomeStatCatalog Parse(string json) { throw new System.NotImplementedException(); }


		// RVA: 0x460AF10 Offset: 0x460AF10 VA: 0x460AF10
		public static IReadOnlyList<GenesisHomeStatValue> Select(IEnumerable<GenesisHomeStatDefinition> definitions, IGenesisHomeStatReader reader) { throw new System.NotImplementedException(); }


		// RVA: 0x460E970 Offset: 0x460E970 VA: 0x460E970
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x460E978 Offset: 0x460E978 VA: 0x460E978
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
