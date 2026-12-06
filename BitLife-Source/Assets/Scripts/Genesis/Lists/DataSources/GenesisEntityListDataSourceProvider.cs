namespace Genesis.Lists.DataSources
{
	[GenesisListDataSource("genesis_entities:npcs")]
	public sealed class GenesisEntityListDataSourceProvider : IGenesisListDataSourceProvider // TypeDefIndex: 6382
	{
		// Fields
		public const string ProviderKey = "genesis_entities:npcs";
		[CompilerGenerated]
		private static readonly GenesisEntityListDataSourceProvider <Instance>k__BackingField; // 0x0

		// Properties
		public static GenesisEntityListDataSourceProvider Instance { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4571DF0 Offset: 0x4571DF0 VA: 0x4571DF0
		public static GenesisEntityListDataSourceProvider get_Instance() { throw new System.NotImplementedException(); }


		// RVA: 0x4571E6C Offset: 0x4571E6C VA: 0x4571E6C Slot: 4
		public IEnumerable<GenesisListDataSourceItem> GetItems(ScenarioController controller, GenesisListDefinition definition) { throw new System.NotImplementedException(); }


		// RVA: 0x457237C Offset: 0x457237C VA: 0x457237C
		private static GenesisListDataSourceItem CreateItem(SimEntity npc, GenesisListFallbackRoute fallbackRoute) { throw new System.NotImplementedException(); }


		// RVA: 0x45725C4 Offset: 0x45725C4 VA: 0x45725C4
		private static List<ScenarioAction> BuildActionList(GenesisListFallbackRoute route) { throw new System.NotImplementedException(); }


		// RVA: 0x4572230 Offset: 0x4572230 VA: 0x4572230
		private static GenesisListFallbackRoute SelectFallbackRoute(List<GenesisListFallbackRoute> routes, int index, string entityType) { throw new System.NotImplementedException(); }


		// RVA: 0x45728F0 Offset: 0x45728F0 VA: 0x45728F0
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x45728F8 Offset: 0x45728F8 VA: 0x45728F8
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
