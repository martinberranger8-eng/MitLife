namespace Genesis.Lists.DataSources
{
	[GenesisListDataSource("senior_center:seniors")]
	public sealed class SeniorCenterListDataSourceProvider : IGenesisListDataSourceProvider // TypeDefIndex: 6395
	{
		// Fields
		public const string ProviderKey = "senior_center:seniors";
		[CompilerGenerated]
		private static readonly SeniorCenterListDataSourceProvider <Instance>k__BackingField; // 0x0

		// Properties
		public static SeniorCenterListDataSourceProvider Instance { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4574888 Offset: 0x4574888 VA: 0x4574888
		public static SeniorCenterListDataSourceProvider get_Instance() { throw new System.NotImplementedException(); }

		[GenesisListPreBuildHook(new[] { "senior_center_main" }, DataSourceKey = "senior_center:seniors")]
		// RVA: 0x4574904 Offset: 0x4574904 VA: 0x4574904
		public static void SeedOverviewMetrics(GenesisListDefinition definition, ScenarioController controller) { throw new System.NotImplementedException(); }

		// RVA: 0x4574C0C Offset: 0x4574C0C VA: 0x4574C0C
		private void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4574C14 Offset: 0x4574C14 VA: 0x4574C14 Slot: 4
		public IEnumerable<GenesisListDataSourceItem> GetItems(ScenarioController controller, GenesisListDefinition definition) { throw new System.NotImplementedException(); }

		// RVA: 0x4575398 Offset: 0x4575398 VA: 0x4575398
		private static GenesisListDataSourceItem CreateMember(SimSeniorPerson senior, GenesisListFallbackRoute fallbackRoute) { throw new System.NotImplementedException(); }

		// RVA: 0x45749D0 Offset: 0x45749D0 VA: 0x45749D0
		private static Nullable<float> TryCalculateLiveAverageRelationshipStrength() { throw new System.NotImplementedException(); }

		// RVA: 0x4575110 Offset: 0x4575110 VA: 0x4575110
		private static List<GenesisListFallbackRoute> GetFallbackRoutes(GenesisListDefinition definition) { throw new System.NotImplementedException(); }

		// RVA: 0x4575308 Offset: 0x4575308 VA: 0x4575308
		private static GenesisListFallbackRoute SelectFallbackRoute(List<GenesisListFallbackRoute> routes, int index) { throw new System.NotImplementedException(); }

		// RVA: 0x457574C Offset: 0x457574C VA: 0x457574C
		private static List<ScenarioAction> BuildActionList(GenesisListFallbackRoute fallbackRoute, Nullable<SeniorCenterListDataSourceProvider.StubSeniorData> fallbackScenario) { throw new System.NotImplementedException(); }

		// RVA: 0x4575A5C Offset: 0x4575A5C VA: 0x4575A5C
		private static ScenarioCondition ConvertFallbackRouteToCondition(GenesisListFallbackRoute fallbackRoute) { throw new System.NotImplementedException(); }

		// RVA: 0x457562C Offset: 0x457562C VA: 0x457562C
		private static string GetIconForSenior(SimSeniorPerson senior) { throw new System.NotImplementedException(); }

		// RVA: 0x4575B58 Offset: 0x4575B58 VA: 0x4575B58
		private static string BuildRelationshipStatus(SimPerson senior) { throw new System.NotImplementedException(); }

		// RVA: 0x4575CB8 Offset: 0x4575CB8 VA: 0x4575CB8
		private static string BuildMaritalStatus(SimLover senior) { throw new System.NotImplementedException(); }

		// RVA: 0x4575F1C Offset: 0x4575F1C VA: 0x4575F1C
		private static string BuildChildrenSummary(SimLover senior) { throw new System.NotImplementedException(); }

		// RVA: 0x45763F0 Offset: 0x45763F0 VA: 0x45763F0
		private static string BuildEducationSummary(SimPerson senior) { throw new System.NotImplementedException(); }

		// RVA: 0x45764C8 Offset: 0x45764C8 VA: 0x45764C8
		private static string BuildOccupationSummary(SimPerson senior) { throw new System.NotImplementedException(); }

		// RVA: 0x45765A4 Offset: 0x45765A4 VA: 0x45765A4
		private static int ClampProfileStat(float value) { throw new System.NotImplementedException(); }

		// RVA: 0x4575690 Offset: 0x4575690 VA: 0x4575690
		private static int GetDisplayedRelationshipStrength(SimSeniorPerson senior) { throw new System.NotImplementedException(); }

		// RVA: 0x45766C0 Offset: 0x45766C0 VA: 0x45766C0
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
