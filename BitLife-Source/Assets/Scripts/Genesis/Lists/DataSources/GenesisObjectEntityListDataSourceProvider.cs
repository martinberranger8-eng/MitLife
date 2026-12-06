namespace Genesis.Lists.DataSources
{
	[GenesisListDataSource("genesis_entities:objects")]
	public sealed class GenesisObjectEntityListDataSourceProvider : IGenesisListDataSourceProvider // TypeDefIndex: 6389
	{
		// Fields
		public const string ProviderKey = "genesis_entities:objects";
		[CompilerGenerated]
		private static readonly GenesisObjectEntityListDataSourceProvider <Instance>k__BackingField; // 0x0

		// Properties
		public static GenesisObjectEntityListDataSourceProvider Instance { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4573D4C Offset: 0x4573D4C VA: 0x4573D4C
		public static GenesisObjectEntityListDataSourceProvider get_Instance() { throw new System.NotImplementedException(); }


		// RVA: 0x4573DC8 Offset: 0x4573DC8 VA: 0x4573DC8 Slot: 4
		public IEnumerable<GenesisListDataSourceItem> GetItems(ScenarioController controller, GenesisListDefinition definition) { throw new System.NotImplementedException(); }


		// RVA: 0x45742A8 Offset: 0x45742A8 VA: 0x45742A8
		private static GenesisListDataSourceItem CreateItem(GenesisDataEntity entity, GenesisListFallbackRoute fallbackRoute) { throw new System.NotImplementedException(); }


		// RVA: 0x45744D4 Offset: 0x45744D4 VA: 0x45744D4
		private static List<ScenarioAction> BuildActionList(GenesisListFallbackRoute route) { throw new System.NotImplementedException(); }


		// RVA: 0x457415C Offset: 0x457415C VA: 0x457415C
		private static GenesisListFallbackRoute SelectFallbackRoute(List<GenesisListFallbackRoute> routes, int index, string entityType) { throw new System.NotImplementedException(); }


		// RVA: 0x4574800 Offset: 0x4574800 VA: 0x4574800
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4574808 Offset: 0x4574808 VA: 0x4574808
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
