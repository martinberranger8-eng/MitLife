namespace Genesis.Lists.Models
{
	public class GenesisListDefinition // TypeDefIndex: 6372
	{
		// Fields
		[CompilerGenerated]
		private string <ListID>k__BackingField; // 0x10
		[CompilerGenerated]
		private string <Title>k__BackingField; // 0x18
		[CompilerGenerated]
		private string <IsVisible>k__BackingField; // 0x20
		[CompilerGenerated]
		private bool <RecordBreadCrumb>k__BackingField; // 0x28
		[CompilerGenerated]
		private GenesisListPresentationMode <PresentationMode>k__BackingField; // 0x2C
		[CompilerGenerated]
		private List<GenesisListItemDefinition> <Items>k__BackingField; // 0x30
		[CompilerGenerated]
		private string <DataSource>k__BackingField; // 0x38
		[CompilerGenerated]
		private bool <RefreshPresentation>k__BackingField; // 0x40
		[CompilerGenerated]
		private string <RetainedObjectFilter>k__BackingField; // 0x48
		[CompilerGenerated]
		private List<string> <RequiredObjectReferences>k__BackingField; // 0x50
		[CompilerGenerated]
		private List<string> <RequiredObjectCollections>k__BackingField; // 0x58
		[CompilerGenerated]
		private string <EntityTypeFilter>k__BackingField; // 0x60
		[CompilerGenerated]
		private List<string> <StubTargets>k__BackingField; // 0x68
		[CompilerGenerated]
		private List<GenesisListFallbackRoute> <FallbackRoutes>k__BackingField; // 0x70
		[CompilerGenerated]
		private string <TitleProperty>k__BackingField; // 0x78
		[CompilerGenerated]
		private string <SubtitleProperty>k__BackingField; // 0x80
		[CompilerGenerated]
		private string <SubtitlePrefix>k__BackingField; // 0x88
		[CompilerGenerated]
		private string <SubtitleSuffix>k__BackingField; // 0x90
		[CompilerGenerated]
		private bool <SubtitleIntegerGrouping>k__BackingField; // 0x98
		[CompilerGenerated]
		private string <SecondLineProperty>k__BackingField; // 0xA0
		[CompilerGenerated]
		private string <SecondLine>k__BackingField; // 0xA8
		[CompilerGenerated]
		private string <IconProperty>k__BackingField; // 0xB0
		[CompilerGenerated]
		private GenesisListBarGraphDefinition <BarGraph>k__BackingField; // 0xB8
		[CompilerGenerated]
		private string <ButtonStyle>k__BackingField; // 0xC0
		[CompilerGenerated]
		private string <ConfirmationString>k__BackingField; // 0xC8
		[CompilerGenerated]
		private string <ButtonStyleEmoji>k__BackingField; // 0xD0
		[CompilerGenerated]
		private string <IapGate>k__BackingField; // 0xD8
		[CompilerGenerated]
		private GenesisListIapNotMetBehavior <IapNotMetBehavior>k__BackingField; // 0xE0
		[CompilerGenerated]
		private string <PaywallIapOrigin>k__BackingField; // 0xE8
		[CompilerGenerated]
		private int <DrawCount>k__BackingField; // 0xF0
		[CompilerGenerated]
		private string <RerollPolicy>k__BackingField; // 0xF8
		[CompilerGenerated]
		private bool <ResetOnEmigration>k__BackingField; // 0x100
		[CompilerGenerated]
		private string <SortTilesByMetric>k__BackingField; // 0x108
		[CompilerGenerated]
		private bool <SortTilesIsAscending>k__BackingField; // 0x110
		[CompilerGenerated]
		private string <DrawFilter>k__BackingField; // 0x118
		[CompilerGenerated]
		private bool <AutoPopulate>k__BackingField; // 0x120
		[CompilerGenerated]
		private string <AutoPopulateEntityType>k__BackingField; // 0x128
		[CompilerGenerated]
		private List<string> <AutoPopulateUniqueProperties>k__BackingField; // 0x130
		[CompilerGenerated]
		private List<string> <AutoPopulateReconcileUniqueProperties>k__BackingField; // 0x138
		[CompilerGenerated]
		private int <PoolSize>k__BackingField; // 0x140
		[CompilerGenerated]
		private string <AssignedFlagProperty>k__BackingField; // 0x148
		[CompilerGenerated]
		private List<GenesisListSection> <Sections>k__BackingField; // 0x150

		// Properties
		public string ListID { get; set; }
		public string Title { get; set; }
		public string IsVisible { get; set; }
		public bool RecordBreadCrumb { get; set; }
		[JsonConverter(typeof(StringEnumConverter))]
		public GenesisListPresentationMode PresentationMode { get; set; }
		public List<GenesisListItemDefinition> Items { get; set; }
		public string DataSource { get; set; }
		public bool RefreshPresentation { get; set; }
		public string RetainedObjectFilter { get; set; }
		public List<string> RequiredObjectReferences { get; set; }
		public List<string> RequiredObjectCollections { get; set; }
		public string EntityTypeFilter { get; set; }
		[Obsolete("Use FallbackRoutes instead.")]
		public List<string> StubTargets { get; set; }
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
		[JsonIgnore]
		public bool IsDrawEnabled { get; }
		public bool AutoPopulate { get; set; }
		public string AutoPopulateEntityType { get; set; }
		public List<string> AutoPopulateUniqueProperties { get; set; }
		public List<string> AutoPopulateReconcileUniqueProperties { get; set; }
		public int PoolSize { get; set; }
		public string AssignedFlagProperty { get; set; }
		[JsonIgnore]
		public int EffectiveDrawTarget { get; }
		[JsonIgnore]
		public bool IsAutoPopulateEnabled { get; }
		public List<GenesisListSection> Sections { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x45707A0 Offset: 0x45707A0 VA: 0x45707A0
		public string get_ListID() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45707A8 Offset: 0x45707A8 VA: 0x45707A8
		public void set_ListID(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45707B0 Offset: 0x45707B0 VA: 0x45707B0
		public string get_Title() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45707B8 Offset: 0x45707B8 VA: 0x45707B8
		public void set_Title(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45707C0 Offset: 0x45707C0 VA: 0x45707C0
		public string get_IsVisible() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45707C8 Offset: 0x45707C8 VA: 0x45707C8
		public void set_IsVisible(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45707D0 Offset: 0x45707D0 VA: 0x45707D0
		public bool get_RecordBreadCrumb() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45707D8 Offset: 0x45707D8 VA: 0x45707D8
		public void set_RecordBreadCrumb(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45707E0 Offset: 0x45707E0 VA: 0x45707E0
		public GenesisListPresentationMode get_PresentationMode() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45707E8 Offset: 0x45707E8 VA: 0x45707E8
		public void set_PresentationMode(GenesisListPresentationMode value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45707F0 Offset: 0x45707F0 VA: 0x45707F0
		public List<GenesisListItemDefinition> get_Items() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45707F8 Offset: 0x45707F8 VA: 0x45707F8
		public void set_Items(List<GenesisListItemDefinition> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570800 Offset: 0x4570800 VA: 0x4570800
		public string get_DataSource() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570808 Offset: 0x4570808 VA: 0x4570808
		public void set_DataSource(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570810 Offset: 0x4570810 VA: 0x4570810
		public bool get_RefreshPresentation() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570818 Offset: 0x4570818 VA: 0x4570818
		public void set_RefreshPresentation(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570820 Offset: 0x4570820 VA: 0x4570820
		public string get_RetainedObjectFilter() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570828 Offset: 0x4570828 VA: 0x4570828
		public void set_RetainedObjectFilter(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570830 Offset: 0x4570830 VA: 0x4570830
		public List<string> get_RequiredObjectReferences() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570838 Offset: 0x4570838 VA: 0x4570838
		public void set_RequiredObjectReferences(List<string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570840 Offset: 0x4570840 VA: 0x4570840
		public List<string> get_RequiredObjectCollections() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570848 Offset: 0x4570848 VA: 0x4570848
		public void set_RequiredObjectCollections(List<string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570850 Offset: 0x4570850 VA: 0x4570850
		public string get_EntityTypeFilter() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570858 Offset: 0x4570858 VA: 0x4570858
		public void set_EntityTypeFilter(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570860 Offset: 0x4570860 VA: 0x4570860
		public List<string> get_StubTargets() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570868 Offset: 0x4570868 VA: 0x4570868
		public void set_StubTargets(List<string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570870 Offset: 0x4570870 VA: 0x4570870
		public List<GenesisListFallbackRoute> get_FallbackRoutes() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570878 Offset: 0x4570878 VA: 0x4570878
		public void set_FallbackRoutes(List<GenesisListFallbackRoute> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570880 Offset: 0x4570880 VA: 0x4570880
		public string get_TitleProperty() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570888 Offset: 0x4570888 VA: 0x4570888
		public void set_TitleProperty(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570890 Offset: 0x4570890 VA: 0x4570890
		public string get_SubtitleProperty() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570898 Offset: 0x4570898 VA: 0x4570898
		public void set_SubtitleProperty(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45708A0 Offset: 0x45708A0 VA: 0x45708A0
		public string get_SubtitlePrefix() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45708A8 Offset: 0x45708A8 VA: 0x45708A8
		public void set_SubtitlePrefix(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45708B0 Offset: 0x45708B0 VA: 0x45708B0
		public string get_SubtitleSuffix() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45708B8 Offset: 0x45708B8 VA: 0x45708B8
		public void set_SubtitleSuffix(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45708C0 Offset: 0x45708C0 VA: 0x45708C0
		public bool get_SubtitleIntegerGrouping() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45708C8 Offset: 0x45708C8 VA: 0x45708C8
		public void set_SubtitleIntegerGrouping(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45708D0 Offset: 0x45708D0 VA: 0x45708D0
		public string get_SecondLineProperty() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45708D8 Offset: 0x45708D8 VA: 0x45708D8
		public void set_SecondLineProperty(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45708E0 Offset: 0x45708E0 VA: 0x45708E0
		public string get_SecondLine() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45708E8 Offset: 0x45708E8 VA: 0x45708E8
		public void set_SecondLine(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45708F0 Offset: 0x45708F0 VA: 0x45708F0
		public string get_IconProperty() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45708F8 Offset: 0x45708F8 VA: 0x45708F8
		public void set_IconProperty(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570900 Offset: 0x4570900 VA: 0x4570900
		public GenesisListBarGraphDefinition get_BarGraph() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570908 Offset: 0x4570908 VA: 0x4570908
		public void set_BarGraph(GenesisListBarGraphDefinition value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570910 Offset: 0x4570910 VA: 0x4570910
		public string get_ButtonStyle() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570918 Offset: 0x4570918 VA: 0x4570918
		public void set_ButtonStyle(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570920 Offset: 0x4570920 VA: 0x4570920
		public string get_ConfirmationString() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570928 Offset: 0x4570928 VA: 0x4570928
		public void set_ConfirmationString(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4570930 Offset: 0x4570930 VA: 0x4570930
		public void set_TileConfirmationString(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4570938 Offset: 0x4570938 VA: 0x4570938
		public void set_TileButtonImageOverride(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4570940 Offset: 0x4570940 VA: 0x4570940
		public void set_OverrideTileButtonStyle(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570948 Offset: 0x4570948 VA: 0x4570948
		public string get_ButtonStyleEmoji() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570950 Offset: 0x4570950 VA: 0x4570950
		public void set_ButtonStyleEmoji(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570958 Offset: 0x4570958 VA: 0x4570958
		public string get_IapGate() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570960 Offset: 0x4570960 VA: 0x4570960
		public void set_IapGate(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4570968 Offset: 0x4570968 VA: 0x4570968
		public void set_TileFilter(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570970 Offset: 0x4570970 VA: 0x4570970
		public GenesisListIapNotMetBehavior get_IapNotMetBehavior() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570978 Offset: 0x4570978 VA: 0x4570978
		public void set_IapNotMetBehavior(GenesisListIapNotMetBehavior value) { throw new System.NotImplementedException(); }


		// RVA: 0x4570980 Offset: 0x4570980 VA: 0x4570980
		public void set_TileFilterExperienceIfNotMet(GenesisListIapNotMetBehavior value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570988 Offset: 0x4570988 VA: 0x4570988
		public string get_PaywallIapOrigin() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570990 Offset: 0x4570990 VA: 0x4570990
		public void set_PaywallIapOrigin(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570998 Offset: 0x4570998 VA: 0x4570998
		public int get_DrawCount() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45709A0 Offset: 0x45709A0 VA: 0x45709A0
		public void set_DrawCount(int value) { throw new System.NotImplementedException(); }


		// RVA: 0x45709A8 Offset: 0x45709A8 VA: 0x45709A8
		public void set_DrawCountAlias(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45709B0 Offset: 0x45709B0 VA: 0x45709B0
		public string get_RerollPolicy() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45709B8 Offset: 0x45709B8 VA: 0x45709B8
		public void set_RerollPolicy(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x45709C0 Offset: 0x45709C0 VA: 0x45709C0
		public void set_RerollPolicyAlias(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45709C8 Offset: 0x45709C8 VA: 0x45709C8
		public bool get_ResetOnEmigration() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45709D0 Offset: 0x45709D0 VA: 0x45709D0
		public void set_ResetOnEmigration(bool value) { throw new System.NotImplementedException(); }


		// RVA: 0x45709D8 Offset: 0x45709D8 VA: 0x45709D8
		public void set_ResetOnEmigrationAlias(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45709E0 Offset: 0x45709E0 VA: 0x45709E0
		public string get_SortTilesByMetric() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45709E8 Offset: 0x45709E8 VA: 0x45709E8
		public void set_SortTilesByMetric(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45709F0 Offset: 0x45709F0 VA: 0x45709F0
		public bool get_SortTilesIsAscending() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45709F8 Offset: 0x45709F8 VA: 0x45709F8
		public void set_SortTilesIsAscending(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570A00 Offset: 0x4570A00 VA: 0x4570A00
		public string get_DrawFilter() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570A08 Offset: 0x4570A08 VA: 0x4570A08
		public void set_DrawFilter(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4570A10 Offset: 0x4570A10 VA: 0x4570A10
		public bool get_IsDrawEnabled() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570A70 Offset: 0x4570A70 VA: 0x4570A70
		public bool get_AutoPopulate() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570A78 Offset: 0x4570A78 VA: 0x4570A78
		public void set_AutoPopulate(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570A80 Offset: 0x4570A80 VA: 0x4570A80
		public string get_AutoPopulateEntityType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570A88 Offset: 0x4570A88 VA: 0x4570A88
		public void set_AutoPopulateEntityType(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570A90 Offset: 0x4570A90 VA: 0x4570A90
		public List<string> get_AutoPopulateUniqueProperties() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570A98 Offset: 0x4570A98 VA: 0x4570A98
		public void set_AutoPopulateUniqueProperties(List<string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570AA0 Offset: 0x4570AA0 VA: 0x4570AA0
		public List<string> get_AutoPopulateReconcileUniqueProperties() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570AA8 Offset: 0x4570AA8 VA: 0x4570AA8
		public void set_AutoPopulateReconcileUniqueProperties(List<string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570AB0 Offset: 0x4570AB0 VA: 0x4570AB0
		public int get_PoolSize() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570AB8 Offset: 0x4570AB8 VA: 0x4570AB8
		public void set_PoolSize(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570AC0 Offset: 0x4570AC0 VA: 0x4570AC0
		public string get_AssignedFlagProperty() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570AC8 Offset: 0x4570AC8 VA: 0x4570AC8
		public void set_AssignedFlagProperty(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4570AD0 Offset: 0x4570AD0 VA: 0x4570AD0
		public int get_EffectiveDrawTarget() { throw new System.NotImplementedException(); }


		// RVA: 0x4570AEC Offset: 0x4570AEC VA: 0x4570AEC
		public bool get_IsAutoPopulateEnabled() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570B20 Offset: 0x4570B20 VA: 0x4570B20
		public List<GenesisListSection> get_Sections() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4570B28 Offset: 0x4570B28 VA: 0x4570B28
		public void set_Sections(List<GenesisListSection> value) { throw new System.NotImplementedException(); }


		// RVA: 0x4570B30 Offset: 0x4570B30 VA: 0x4570B30
		public void NormalizeFallbackRoutes(string resourceName) { throw new System.NotImplementedException(); }


		// RVA: 0x4571080 Offset: 0x4571080 VA: 0x4571080
		public void AddFallbackRoute(GenesisListFallbackRoute route) { throw new System.NotImplementedException(); }


		// RVA: 0x4571230 Offset: 0x4571230 VA: 0x4571230
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
