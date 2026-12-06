namespace Genesis.FeatureContainers
{
	[GenesisListDataSource("gfc")]
	public sealed class GenesisFeatureContainerListDataSourceProvider : IGenesisListDataSourceProvider // TypeDefIndex: 6599
	{
		// Fields
		public const string ProviderKey = "gfc";
		[CompilerGenerated]
		private static readonly GenesisFeatureContainerListDataSourceProvider <Instance>k__BackingField; // 0x0
		private static readonly Random _rng; // 0x8
		private const int MaxDrawCount = 20;

		// Properties
		public static GenesisFeatureContainerListDataSourceProvider Instance { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x45FFD90 Offset: 0x45FFD90 VA: 0x45FFD90
		public static GenesisFeatureContainerListDataSourceProvider get_Instance() { throw new System.NotImplementedException(); }


		// RVA: 0x45FFE0C Offset: 0x45FFE0C VA: 0x45FFE0C Slot: 4
		public IEnumerable<GenesisListDataSourceItem> GetItems(ScenarioController controller, GenesisListDefinition definition) { throw new System.NotImplementedException(); }


		// RVA: 0x4600310 Offset: 0x4600310 VA: 0x4600310
		internal static bool TryAcquireEntityIds(GenesisFeatureContainer container, GenesisListDefinition definition, string collectionName, GenesisEntityContainer entityContainer, int heroAge, ScenarioController controller, out List<string> entityIds) { throw new System.NotImplementedException(); }


		// RVA: 0x4600DB0 Offset: 0x4600DB0 VA: 0x4600DB0
		private static List<GenesisListDataSourceItem> SortItemsByMetric(List<GenesisListDataSourceItem> items, GenesisListDefinition definition) { throw new System.NotImplementedException(); }


		// RVA: 0x4601F2C Offset: 0x4601F2C VA: 0x4601F2C
		private static string ExtractMetricPropertyName(string raw) { throw new System.NotImplementedException(); }


		// RVA: 0x460202C Offset: 0x460202C VA: 0x460202C
		private static bool TryReadEntityMetric(object focusObject, string property, out double value) { throw new System.NotImplementedException(); }


		// RVA: 0x46014BC Offset: 0x46014BC VA: 0x46014BC
		private static List<string> ApplyDrawFilter(List<string> pool, GenesisListDefinition definition, GenesisEntityContainer entityContainer) { throw new System.NotImplementedException(); }


		// RVA: 0x46021CC Offset: 0x46021CC VA: 0x46021CC
		private static bool TryParseDrawFilter(string filter, out string property, out string op, out string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4602250 Offset: 0x4602250 VA: 0x4602250
		private static bool MatchesDrawFilter(IGenesisEntity entity, string property, string op, string rawValue, bool valueIsNumeric, double numericValue) { throw new System.NotImplementedException(); }


		// RVA: 0x46019BC Offset: 0x46019BC VA: 0x46019BC
		private static List<string> ResolveCachedDraw(GenesisFeatureContainer container, GenesisListDefinition definition, string collectionName, List<string> pool, int heroAge) { throw new System.NotImplementedException(); }


		// RVA: 0x45FD808 Offset: 0x45FD808 VA: 0x45FD808
		public static bool TryParseDataSource(string dataSource, out string containerId, out string collectionName) { throw new System.NotImplementedException(); }


		// RVA: 0x46005C4 Offset: 0x46005C4 VA: 0x46005C4
		private static GenesisListDataSourceItem CreateItem(SimEntity entity, GenesisListDefinition definition, string containerId, string collectionName, GenesisListFallbackRoute fallbackRoute) { throw new System.NotImplementedException(); }


		// RVA: 0x46023E8 Offset: 0x46023E8 VA: 0x46023E8
		internal static string FormatBoundSubtitle(string value, GenesisListDefinition definition) { throw new System.NotImplementedException(); }


		// RVA: 0x46022FC Offset: 0x46022FC VA: 0x46022FC
		private static string ResolveBoundProperty(SimEntity entity, string boundProperty) { throw new System.NotImplementedException(); }


		// RVA: 0x4602890 Offset: 0x4602890 VA: 0x4602890
		private static GenesisListBarGraphDefinition BuildEntityBarGraph(SimEntity entity, GenesisListBarGraphDefinition authored) { throw new System.NotImplementedException(); }


		// RVA: 0x4600900 Offset: 0x4600900 VA: 0x4600900
		internal static GenesisListDataSourceItem CreateObjectItem(GenesisDataEntity entity, GenesisListDefinition definition, string containerId, string collectionName, GenesisListFallbackRoute fallbackRoute) { throw new System.NotImplementedException(); }


		// RVA: 0x4602AC8 Offset: 0x4602AC8 VA: 0x4602AC8
		private static string ResolveBoundObjectProperty(GenesisDataEntity entity, string boundProperty) { throw new System.NotImplementedException(); }


		// RVA: 0x4602B50 Offset: 0x4602B50 VA: 0x4602B50
		private static GenesisListBarGraphDefinition BuildObjectBarGraph(GenesisDataEntity entity, GenesisListBarGraphDefinition authored) { throw new System.NotImplementedException(); }


		// RVA: 0x460256C Offset: 0x460256C VA: 0x460256C
		private static List<ScenarioAction> BuildActionList(GenesisListFallbackRoute route) { throw new System.NotImplementedException(); }


		// RVA: 0x4600478 Offset: 0x4600478 VA: 0x4600478
		private static GenesisListFallbackRoute SelectFallbackRoute(List<GenesisListFallbackRoute> routes, int index, string entityType) { throw new System.NotImplementedException(); }


		// RVA: 0x4602C44 Offset: 0x4602C44 VA: 0x4602C44
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4602C4C Offset: 0x4602C4C VA: 0x4602C4C
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
