namespace Genesis.Lists.Models
{
	public class GenesisListSection // TypeDefIndex: 6380
	{
		// Fields
		[CompilerGenerated]
		private string <Header>k__BackingField; // 0x10
		[CompilerGenerated]
		private string <IsVisible>k__BackingField; // 0x18
		[CompilerGenerated]
		private List<GenesisListItemDefinition> <Items>k__BackingField; // 0x20
		[CompilerGenerated]
		private string <DataSource>k__BackingField; // 0x28
		[CompilerGenerated]
		private bool <RefreshPresentation>k__BackingField; // 0x30
		[CompilerGenerated]
		private string <RetainedObjectFilter>k__BackingField; // 0x38
		[CompilerGenerated]
		private List<string> <RequiredObjectReferences>k__BackingField; // 0x40
		[CompilerGenerated]
		private List<string> <RequiredObjectCollections>k__BackingField; // 0x48
		[CompilerGenerated]
		private string <EntityTypeFilter>k__BackingField; // 0x50
		[CompilerGenerated]
		private List<GenesisListFallbackRoute> <FallbackRoutes>k__BackingField; // 0x58
		[CompilerGenerated]
		private string <TitleProperty>k__BackingField; // 0x60
		[CompilerGenerated]
		private string <SubtitleProperty>k__BackingField; // 0x68
		[CompilerGenerated]
		private string <SubtitlePrefix>k__BackingField; // 0x70
		[CompilerGenerated]
		private string <SubtitleSuffix>k__BackingField; // 0x78
		[CompilerGenerated]
		private bool <SubtitleIntegerGrouping>k__BackingField; // 0x80
		[CompilerGenerated]
		private string <SecondLineProperty>k__BackingField; // 0x88
		[CompilerGenerated]
		private string <SecondLine>k__BackingField; // 0x90
		[CompilerGenerated]
		private string <IconProperty>k__BackingField; // 0x98
		[CompilerGenerated]
		private GenesisListBarGraphDefinition <BarGraph>k__BackingField; // 0xA0
		[CompilerGenerated]
		private string <ButtonStyle>k__BackingField; // 0xA8
		[CompilerGenerated]
		private string <ConfirmationString>k__BackingField; // 0xB0
		[CompilerGenerated]
		private string <ButtonStyleEmoji>k__BackingField; // 0xB8
		[CompilerGenerated]
		private string <IapGate>k__BackingField; // 0xC0
		[CompilerGenerated]
		private GenesisListIapNotMetBehavior <IapNotMetBehavior>k__BackingField; // 0xC8
		[CompilerGenerated]
		private string <PaywallIapOrigin>k__BackingField; // 0xD0
		[CompilerGenerated]
		private int <DrawCount>k__BackingField; // 0xD8
		[CompilerGenerated]
		private string <RerollPolicy>k__BackingField; // 0xE0
		[CompilerGenerated]
		private bool <ResetOnEmigration>k__BackingField; // 0xE8
		[CompilerGenerated]
		private string <SortTilesByMetric>k__BackingField; // 0xF0
		[CompilerGenerated]
		private bool <SortTilesIsAscending>k__BackingField; // 0xF8
		[CompilerGenerated]
		private string <DrawFilter>k__BackingField; // 0x100
		[CompilerGenerated]
		private bool <AutoPopulate>k__BackingField; // 0x108
		[CompilerGenerated]
		private string <AutoPopulateEntityType>k__BackingField; // 0x110
		[CompilerGenerated]
		private List<string> <AutoPopulateUniqueProperties>k__BackingField; // 0x118
		[CompilerGenerated]
		private List<string> <AutoPopulateReconcileUniqueProperties>k__BackingField; // 0x120
		[CompilerGenerated]
		private int <PoolSize>k__BackingField; // 0x128
		[CompilerGenerated]
		private string <AssignedFlagProperty>k__BackingField; // 0x130

		// Properties
		public string Header { get; set; }
		public string IsVisible { get; set; }
		public List<GenesisListItemDefinition> Items { get; set; }
		public string DataSource { get; set; }
		public bool RefreshPresentation { get; set; }
		public string RetainedObjectFilter { get; set; }
		public List<string> RequiredObjectReferences { get; set; }
		public List<string> RequiredObjectCollections { get; set; }
		public string EntityTypeFilter { get; set; }
		public List<GenesisListFallbackRoute> FallbackRoutes { get; set; }
		public string TitleProperty { get; set; }
		public string SubtitleProperty { get; set; }
		public string SubtitlePrefix { get; set; }
		public string SubtitleSuffix { get; set; }
		public bool SubtitleIntegerGrouping { get; set; }
		public string SecondLineProperty { get; set; }
		public string SecondLine { get; set; }
		public string IconProperty { get; set; }
		public GenesisListBarGraphDefinition BarGraph { get; set; }
		public string ButtonStyle { get; set; }
		public string ConfirmationString { get; set; }
		[JsonProperty("TileConfirmationString")]
		public string TileConfirmationString { set; }
		[JsonProperty("TileButtonImageOverride")]
		public string TileButtonImageOverride { set; }
		[JsonProperty("OverrideTileButtonStyle")]
		public string OverrideTileButtonStyle { set; }
		public string ButtonStyleEmoji { get; set; }
		public string IapGate { get; set; }
		[JsonProperty("TileFilter")]
		public string TileFilter { set; }
		[JsonConverter(typeof(StringEnumConverter))]
		public GenesisListIapNotMetBehavior IapNotMetBehavior { get; set; }
		[JsonProperty("TileFilterExperienceIfNotMet")]
		[JsonConverter(typeof(StringEnumConverter))]
		public GenesisListIapNotMetBehavior TileFilterExperienceIfNotMet { set; }
		public string PaywallIapOrigin { get; set; }
		public int DrawCount { get; set; }
		[JsonProperty("HowManyTilesToPopulate")]
		public int DrawCountAlias { set; }
		public string RerollPolicy { get; set; }
		[JsonProperty("WhenIsTilePopulationRerolled")]
		public string RerollPolicyAlias { set; }
		public bool ResetOnEmigration { get; set; }
		[JsonProperty("IsTilePopulationResetOnEmigration")]
		public bool ResetOnEmigrationAlias { set; }
		public string SortTilesByMetric { get; set; }
		public bool SortTilesIsAscending { get; set; }
		public string DrawFilter { get; set; }
		public bool AutoPopulate { get; set; }
		public string AutoPopulateEntityType { get; set; }
		public List<string> AutoPopulateUniqueProperties { get; set; }
		public List<string> AutoPopulateReconcileUniqueProperties { get; set; }
		public int PoolSize { get; set; }
		public string AssignedFlagProperty { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4571A98 Offset: 0x4571A98 VA: 0x4571A98
		public string get_Header() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571AA0 Offset: 0x4571AA0 VA: 0x4571AA0
		public void set_Header(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571AA8 Offset: 0x4571AA8 VA: 0x4571AA8
		public string get_IsVisible() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571AB0 Offset: 0x4571AB0 VA: 0x4571AB0
		public void set_IsVisible(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571AB8 Offset: 0x4571AB8 VA: 0x4571AB8
		public List<GenesisListItemDefinition> get_Items() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571AC0 Offset: 0x4571AC0 VA: 0x4571AC0
		public void set_Items(List<GenesisListItemDefinition> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571AC8 Offset: 0x4571AC8 VA: 0x4571AC8
		public string get_DataSource() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571AD0 Offset: 0x4571AD0 VA: 0x4571AD0
		public void set_DataSource(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571AD8 Offset: 0x4571AD8 VA: 0x4571AD8
		public bool get_RefreshPresentation() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571AE0 Offset: 0x4571AE0 VA: 0x4571AE0
		public void set_RefreshPresentation(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571AE8 Offset: 0x4571AE8 VA: 0x4571AE8
		public string get_RetainedObjectFilter() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571AF0 Offset: 0x4571AF0 VA: 0x4571AF0
		public void set_RetainedObjectFilter(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571AF8 Offset: 0x4571AF8 VA: 0x4571AF8
		public List<string> get_RequiredObjectReferences() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571B00 Offset: 0x4571B00 VA: 0x4571B00
		public void set_RequiredObjectReferences(List<string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571B08 Offset: 0x4571B08 VA: 0x4571B08
		public List<string> get_RequiredObjectCollections() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571B10 Offset: 0x4571B10 VA: 0x4571B10
		public void set_RequiredObjectCollections(List<string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571B18 Offset: 0x4571B18 VA: 0x4571B18
		public string get_EntityTypeFilter() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571B20 Offset: 0x4571B20 VA: 0x4571B20
		public void set_EntityTypeFilter(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571B28 Offset: 0x4571B28 VA: 0x4571B28
		public List<GenesisListFallbackRoute> get_FallbackRoutes() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571B30 Offset: 0x4571B30 VA: 0x4571B30
		public void set_FallbackRoutes(List<GenesisListFallbackRoute> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571B38 Offset: 0x4571B38 VA: 0x4571B38
		public string get_TitleProperty() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571B40 Offset: 0x4571B40 VA: 0x4571B40
		public void set_TitleProperty(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571B48 Offset: 0x4571B48 VA: 0x4571B48
		public string get_SubtitleProperty() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571B50 Offset: 0x4571B50 VA: 0x4571B50
		public void set_SubtitleProperty(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571B58 Offset: 0x4571B58 VA: 0x4571B58
		public string get_SubtitlePrefix() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571B60 Offset: 0x4571B60 VA: 0x4571B60
		public void set_SubtitlePrefix(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571B68 Offset: 0x4571B68 VA: 0x4571B68
		public string get_SubtitleSuffix() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571B70 Offset: 0x4571B70 VA: 0x4571B70
		public void set_SubtitleSuffix(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571B78 Offset: 0x4571B78 VA: 0x4571B78
		public bool get_SubtitleIntegerGrouping() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571B80 Offset: 0x4571B80 VA: 0x4571B80
		public void set_SubtitleIntegerGrouping(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571B88 Offset: 0x4571B88 VA: 0x4571B88
		public string get_SecondLineProperty() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571B90 Offset: 0x4571B90 VA: 0x4571B90
		public void set_SecondLineProperty(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571B98 Offset: 0x4571B98 VA: 0x4571B98
		public string get_SecondLine() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571BA0 Offset: 0x4571BA0 VA: 0x4571BA0
		public void set_SecondLine(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571BA8 Offset: 0x4571BA8 VA: 0x4571BA8
		public string get_IconProperty() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571BB0 Offset: 0x4571BB0 VA: 0x4571BB0
		public void set_IconProperty(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571BB8 Offset: 0x4571BB8 VA: 0x4571BB8
		public GenesisListBarGraphDefinition get_BarGraph() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571BC0 Offset: 0x4571BC0 VA: 0x4571BC0
		public void set_BarGraph(GenesisListBarGraphDefinition value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571BC8 Offset: 0x4571BC8 VA: 0x4571BC8
		public string get_ButtonStyle() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571BD0 Offset: 0x4571BD0 VA: 0x4571BD0
		public void set_ButtonStyle(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571BD8 Offset: 0x4571BD8 VA: 0x4571BD8
		public string get_ConfirmationString() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571BE0 Offset: 0x4571BE0 VA: 0x4571BE0
		public void set_ConfirmationString(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4571BE8 Offset: 0x4571BE8 VA: 0x4571BE8
		public void set_TileConfirmationString(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4571BF0 Offset: 0x4571BF0 VA: 0x4571BF0
		public void set_TileButtonImageOverride(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4571BF8 Offset: 0x4571BF8 VA: 0x4571BF8
		public void set_OverrideTileButtonStyle(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571C00 Offset: 0x4571C00 VA: 0x4571C00
		public string get_ButtonStyleEmoji() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571C08 Offset: 0x4571C08 VA: 0x4571C08
		public void set_ButtonStyleEmoji(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571C10 Offset: 0x4571C10 VA: 0x4571C10
		public string get_IapGate() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571C18 Offset: 0x4571C18 VA: 0x4571C18
		public void set_IapGate(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4571C20 Offset: 0x4571C20 VA: 0x4571C20
		public void set_TileFilter(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571C28 Offset: 0x4571C28 VA: 0x4571C28
		public GenesisListIapNotMetBehavior get_IapNotMetBehavior() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571C30 Offset: 0x4571C30 VA: 0x4571C30
		public void set_IapNotMetBehavior(GenesisListIapNotMetBehavior value) { throw new System.NotImplementedException(); }


		// RVA: 0x4571C38 Offset: 0x4571C38 VA: 0x4571C38
		public void set_TileFilterExperienceIfNotMet(GenesisListIapNotMetBehavior value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571C40 Offset: 0x4571C40 VA: 0x4571C40
		public string get_PaywallIapOrigin() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571C48 Offset: 0x4571C48 VA: 0x4571C48
		public void set_PaywallIapOrigin(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571C50 Offset: 0x4571C50 VA: 0x4571C50
		public int get_DrawCount() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571C58 Offset: 0x4571C58 VA: 0x4571C58
		public void set_DrawCount(int value) { throw new System.NotImplementedException(); }


		// RVA: 0x4571C60 Offset: 0x4571C60 VA: 0x4571C60
		public void set_DrawCountAlias(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571C68 Offset: 0x4571C68 VA: 0x4571C68
		public string get_RerollPolicy() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571C70 Offset: 0x4571C70 VA: 0x4571C70
		public void set_RerollPolicy(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4571C78 Offset: 0x4571C78 VA: 0x4571C78
		public void set_RerollPolicyAlias(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571C80 Offset: 0x4571C80 VA: 0x4571C80
		public bool get_ResetOnEmigration() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571C88 Offset: 0x4571C88 VA: 0x4571C88
		public void set_ResetOnEmigration(bool value) { throw new System.NotImplementedException(); }


		// RVA: 0x4571C90 Offset: 0x4571C90 VA: 0x4571C90
		public void set_ResetOnEmigrationAlias(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571C98 Offset: 0x4571C98 VA: 0x4571C98
		public string get_SortTilesByMetric() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571CA0 Offset: 0x4571CA0 VA: 0x4571CA0
		public void set_SortTilesByMetric(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571CA8 Offset: 0x4571CA8 VA: 0x4571CA8
		public bool get_SortTilesIsAscending() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571CB0 Offset: 0x4571CB0 VA: 0x4571CB0
		public void set_SortTilesIsAscending(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571CB8 Offset: 0x4571CB8 VA: 0x4571CB8
		public string get_DrawFilter() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571CC0 Offset: 0x4571CC0 VA: 0x4571CC0
		public void set_DrawFilter(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571CC8 Offset: 0x4571CC8 VA: 0x4571CC8
		public bool get_AutoPopulate() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571CD0 Offset: 0x4571CD0 VA: 0x4571CD0
		public void set_AutoPopulate(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571CD8 Offset: 0x4571CD8 VA: 0x4571CD8
		public string get_AutoPopulateEntityType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571CE0 Offset: 0x4571CE0 VA: 0x4571CE0
		public void set_AutoPopulateEntityType(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571CE8 Offset: 0x4571CE8 VA: 0x4571CE8
		public List<string> get_AutoPopulateUniqueProperties() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571CF0 Offset: 0x4571CF0 VA: 0x4571CF0
		public void set_AutoPopulateUniqueProperties(List<string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571CF8 Offset: 0x4571CF8 VA: 0x4571CF8
		public List<string> get_AutoPopulateReconcileUniqueProperties() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571D00 Offset: 0x4571D00 VA: 0x4571D00
		public void set_AutoPopulateReconcileUniqueProperties(List<string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571D08 Offset: 0x4571D08 VA: 0x4571D08
		public int get_PoolSize() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571D10 Offset: 0x4571D10 VA: 0x4571D10
		public void set_PoolSize(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571D18 Offset: 0x4571D18 VA: 0x4571D18
		public string get_AssignedFlagProperty() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571D20 Offset: 0x4571D20 VA: 0x4571D20
		public void set_AssignedFlagProperty(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4571D28 Offset: 0x4571D28 VA: 0x4571D28
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
