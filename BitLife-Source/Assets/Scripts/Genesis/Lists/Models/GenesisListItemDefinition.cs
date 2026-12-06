namespace Genesis.Lists.Models
{
	public class GenesisListItemDefinition // TypeDefIndex: 6379
	{
		// Fields
		[CompilerGenerated]
		private string <TileID>k__BackingField; // 0x10
		[CompilerGenerated]
		private string <Title>k__BackingField; // 0x18
		[CompilerGenerated]
		private string <SecondLine>k__BackingField; // 0x20
		[CompilerGenerated]
		private string <Subtitle>k__BackingField; // 0x28
		[CompilerGenerated]
		private string <Icon>k__BackingField; // 0x30
		[CompilerGenerated]
		private string <IsEnabled>k__BackingField; // 0x38
		[CompilerGenerated]
		private string <IsVisible>k__BackingField; // 0x40
		[CompilerGenerated]
		private bool <CollapseAnyOpenListsOnDismiss>k__BackingField; // 0x48
		[CompilerGenerated]
		private bool <RefreshPresentation>k__BackingField; // 0x49
		[CompilerGenerated]
		private bool <RefreshIsEnabled>k__BackingField; // 0x4A
		[CompilerGenerated]
		private string <FocusMemoryKey>k__BackingField; // 0x50
		[CompilerGenerated]
		private string <EntityObjectDataFocusTag>k__BackingField; // 0x58
		[CompilerGenerated]
		private string <FocusEntityReference>k__BackingField; // 0x60
		[CompilerGenerated]
		private GenesisListBarGraphDefinition <BarGraph>k__BackingField; // 0x68
		[CompilerGenerated]
		private string <BridgeNpcType>k__BackingField; // 0x70
		[CompilerGenerated]
		private string <ButtonStyle>k__BackingField; // 0x78
		[CompilerGenerated]
		private string <ButtonStyleEmoji>k__BackingField; // 0x80
		[CompilerGenerated]
		private string <BackgroundColor>k__BackingField; // 0x88
		[CompilerGenerated]
		private string <TextColor>k__BackingField; // 0x90
		[CompilerGenerated]
		private string <IapGate>k__BackingField; // 0x98
		[CompilerGenerated]
		private GenesisListIapNotMetBehavior <IapNotMetBehavior>k__BackingField; // 0xA0
		[CompilerGenerated]
		private string <PaywallIapOrigin>k__BackingField; // 0xA8
		[CompilerGenerated]
		private List<ScenarioAction> <ActionList>k__BackingField; // 0xB0
		[CompilerGenerated]
		private bool <IsSeparator>k__BackingField; // 0xB8
		[CompilerGenerated]
		private GenesisListSpecialItemType <SpecialItem>k__BackingField; // 0xBC
		[CompilerGenerated]
		private string <ConfirmationString>k__BackingField; // 0xC0

		// Properties
		public string TileID { get; set; }
		public string Title { get; set; }
		public string SecondLine { get; set; }
		public string Subtitle { get; set; }
		public string Icon { get; set; }
		public string IsEnabled { get; set; }
		public string IsVisible { get; set; }
		public bool CollapseAnyOpenListsOnDismiss { get; set; }
		public bool RefreshPresentation { get; set; }
		public bool RefreshIsEnabled { get; set; }
		public string FocusMemoryKey { get; set; }
		public string EntityObjectDataFocusTag { get; set; }
		public string FocusEntityReference { get; set; }
		public GenesisListBarGraphDefinition BarGraph { get; set; }
		public string BridgeNpcType { get; set; }
		public string ButtonStyle { get; set; }
		[JsonProperty("TileButtonImageOverride")]
		public string TileButtonImageOverride { set; }
		[JsonProperty("OverrideTileButtonStyle")]
		public string OverrideTileButtonStyle { set; }
		public string ButtonStyleEmoji { get; set; }
		public string BackgroundColor { get; set; }
		public string TextColor { get; set; }
		public string IapGate { get; set; }
		[JsonProperty("TileFilter")]
		public string TileFilter { set; }
		[JsonConverter(typeof(StringEnumConverter))]
		public GenesisListIapNotMetBehavior IapNotMetBehavior { get; set; }
		[JsonProperty("TileFilterExperienceIfNotMet")]
		[JsonConverter(typeof(StringEnumConverter))]
		public GenesisListIapNotMetBehavior TileFilterExperienceIfNotMet { set; }
		public string PaywallIapOrigin { get; set; }
		public List<ScenarioAction> ActionList { get; set; }
		public bool IsSeparator { get; set; }
		[JsonConverter(typeof(StringEnumConverter))]
		public GenesisListSpecialItemType SpecialItem { get; set; }
		public string ConfirmationString { get; set; }
		[JsonProperty("TileConfirmationString")]
		public string TileConfirmationString { set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4571850 Offset: 0x4571850 VA: 0x4571850
		public string get_TileID() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571858 Offset: 0x4571858 VA: 0x4571858
		public void set_TileID(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571860 Offset: 0x4571860 VA: 0x4571860
		public string get_Title() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571868 Offset: 0x4571868 VA: 0x4571868
		public void set_Title(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571870 Offset: 0x4571870 VA: 0x4571870
		public string get_SecondLine() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571878 Offset: 0x4571878 VA: 0x4571878
		public void set_SecondLine(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571880 Offset: 0x4571880 VA: 0x4571880
		public string get_Subtitle() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571888 Offset: 0x4571888 VA: 0x4571888
		public void set_Subtitle(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571890 Offset: 0x4571890 VA: 0x4571890
		public string get_Icon() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571898 Offset: 0x4571898 VA: 0x4571898
		public void set_Icon(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45718A0 Offset: 0x45718A0 VA: 0x45718A0
		public string get_IsEnabled() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45718A8 Offset: 0x45718A8 VA: 0x45718A8
		public void set_IsEnabled(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45718B0 Offset: 0x45718B0 VA: 0x45718B0
		public string get_IsVisible() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45718B8 Offset: 0x45718B8 VA: 0x45718B8
		public void set_IsVisible(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45718C0 Offset: 0x45718C0 VA: 0x45718C0
		public bool get_CollapseAnyOpenListsOnDismiss() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45718C8 Offset: 0x45718C8 VA: 0x45718C8
		public void set_CollapseAnyOpenListsOnDismiss(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45718D0 Offset: 0x45718D0 VA: 0x45718D0
		public bool get_RefreshPresentation() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45718D8 Offset: 0x45718D8 VA: 0x45718D8
		public void set_RefreshPresentation(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45718E0 Offset: 0x45718E0 VA: 0x45718E0
		public bool get_RefreshIsEnabled() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45718E8 Offset: 0x45718E8 VA: 0x45718E8
		public void set_RefreshIsEnabled(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45718F0 Offset: 0x45718F0 VA: 0x45718F0
		public string get_FocusMemoryKey() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45718F8 Offset: 0x45718F8 VA: 0x45718F8
		public void set_FocusMemoryKey(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571900 Offset: 0x4571900 VA: 0x4571900
		public string get_EntityObjectDataFocusTag() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571908 Offset: 0x4571908 VA: 0x4571908
		public void set_EntityObjectDataFocusTag(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571910 Offset: 0x4571910 VA: 0x4571910
		public string get_FocusEntityReference() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571918 Offset: 0x4571918 VA: 0x4571918
		public void set_FocusEntityReference(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571920 Offset: 0x4571920 VA: 0x4571920
		public GenesisListBarGraphDefinition get_BarGraph() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571928 Offset: 0x4571928 VA: 0x4571928
		public void set_BarGraph(GenesisListBarGraphDefinition value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571930 Offset: 0x4571930 VA: 0x4571930
		public string get_BridgeNpcType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571938 Offset: 0x4571938 VA: 0x4571938
		public void set_BridgeNpcType(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571940 Offset: 0x4571940 VA: 0x4571940
		public string get_ButtonStyle() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571948 Offset: 0x4571948 VA: 0x4571948
		public void set_ButtonStyle(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4571950 Offset: 0x4571950 VA: 0x4571950
		public void set_TileButtonImageOverride(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4571958 Offset: 0x4571958 VA: 0x4571958
		public void set_OverrideTileButtonStyle(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571960 Offset: 0x4571960 VA: 0x4571960
		public string get_ButtonStyleEmoji() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571968 Offset: 0x4571968 VA: 0x4571968
		public void set_ButtonStyleEmoji(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571970 Offset: 0x4571970 VA: 0x4571970
		public string get_BackgroundColor() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571978 Offset: 0x4571978 VA: 0x4571978
		public void set_BackgroundColor(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571980 Offset: 0x4571980 VA: 0x4571980
		public string get_TextColor() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571988 Offset: 0x4571988 VA: 0x4571988
		public void set_TextColor(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571990 Offset: 0x4571990 VA: 0x4571990
		public string get_IapGate() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571998 Offset: 0x4571998 VA: 0x4571998
		public void set_IapGate(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x45719A0 Offset: 0x45719A0 VA: 0x45719A0
		public void set_TileFilter(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45719A8 Offset: 0x45719A8 VA: 0x45719A8
		public GenesisListIapNotMetBehavior get_IapNotMetBehavior() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45719B0 Offset: 0x45719B0 VA: 0x45719B0
		public void set_IapNotMetBehavior(GenesisListIapNotMetBehavior value) { throw new System.NotImplementedException(); }


		// RVA: 0x45719B8 Offset: 0x45719B8 VA: 0x45719B8
		public void set_TileFilterExperienceIfNotMet(GenesisListIapNotMetBehavior value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45719C0 Offset: 0x45719C0 VA: 0x45719C0
		public string get_PaywallIapOrigin() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45719C8 Offset: 0x45719C8 VA: 0x45719C8
		public void set_PaywallIapOrigin(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45719D0 Offset: 0x45719D0 VA: 0x45719D0
		public List<ScenarioAction> get_ActionList() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45719D8 Offset: 0x45719D8 VA: 0x45719D8
		public void set_ActionList(List<ScenarioAction> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45719E0 Offset: 0x45719E0 VA: 0x45719E0
		public bool get_IsSeparator() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45719E8 Offset: 0x45719E8 VA: 0x45719E8
		public void set_IsSeparator(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45719F0 Offset: 0x45719F0 VA: 0x45719F0
		public GenesisListSpecialItemType get_SpecialItem() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x45719F8 Offset: 0x45719F8 VA: 0x45719F8
		public void set_SpecialItem(GenesisListSpecialItemType value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571A00 Offset: 0x4571A00 VA: 0x4571A00
		public string get_ConfirmationString() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4571A08 Offset: 0x4571A08 VA: 0x4571A08
		public void set_ConfirmationString(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4571A10 Offset: 0x4571A10 VA: 0x4571A10
		public void set_TileConfirmationString(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4571A18 Offset: 0x4571A18 VA: 0x4571A18
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
