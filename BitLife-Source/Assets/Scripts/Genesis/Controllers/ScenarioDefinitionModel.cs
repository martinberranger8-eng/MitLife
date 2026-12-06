namespace Genesis.Controllers
{
	public class ScenarioDefinitionModel // TypeDefIndex: 6821
	{
		// Fields
		[CompilerGenerated]
		private string <Title>k__BackingField; // 0x10
		[CompilerGenerated]
		private string <Body>k__BackingField; // 0x18
		[CompilerGenerated]
		private string <ExteriorTitle>k__BackingField; // 0x20
		[CompilerGenerated]
		private bool <HasDismissButton>k__BackingField; // 0x28
		[CompilerGenerated]
		private bool <FeedbackStyleScenario>k__BackingField; // 0x29
		[CompilerGenerated]
		private string <FeedbackScenarioId>k__BackingField; // 0x30
		[CompilerGenerated]
		private string <CustomSoundFileName>k__BackingField; // 0x38
		[CompilerGenerated]
		private string <Narrative>k__BackingField; // 0x40
		[CompilerGenerated]
		private List<ScenarioChoice> <ChoiceList>k__BackingField; // 0x48
		[CompilerGenerated]
		private List<ScenarioAction> <ActionList>k__BackingField; // 0x50
		[CompilerGenerated]
		private string <EmojiString>k__BackingField; // 0x58
		[CompilerGenerated]
		private Dictionary<string, List<string>> <InputList>k__BackingField; // 0x60
		[CompilerGenerated]
		private List<TitleAndContent<string>> <DropDownList>k__BackingField; // 0x68
		[CompilerGenerated]
		private List<TitleAndContent<float>> <SliderList>k__BackingField; // 0x70
		[CompilerGenerated]
		private List<List<double>> <SliderExactValues>k__BackingField; // 0x78
		[CompilerGenerated]
		private List<string> <SliderCurrencyIds>k__BackingField; // 0x80
		[CompilerGenerated]
		private List<string> <SliderPoolIds>k__BackingField; // 0x88
		[CompilerGenerated]
		private List<double> <SliderPoolTotals>k__BackingField; // 0x90
		[CompilerGenerated]
		private List<string> <SliderScoreFields>k__BackingField; // 0x98
		[CompilerGenerated]
		private List<string> <SliderIpFields>k__BackingField; // 0xA0
		[CompilerGenerated]
		private List<string> <SliderPmFields>k__BackingField; // 0xA8
		[CompilerGenerated]
		private List<string> <SliderCategoryIds>k__BackingField; // 0xB0
		[CompilerGenerated]
		private List<string> <SliderMatchAgainstFields>k__BackingField; // 0xB8
		[CompilerGenerated]
		private List<string> <SliderFeedbackReferences>k__BackingField; // 0xC0
		[CompilerGenerated]
		private List<string> <SliderFeedbackCategoryFields>k__BackingField; // 0xC8
		[CompilerGenerated]
		private Dictionary<string, string> <TableList>k__BackingField; // 0xD0
		[CompilerGenerated]
		private Dictionary<string, float> <BarGraphList>k__BackingField; // 0xD8
		[CompilerGenerated]
		private Dictionary<string, BAR_GRAPH_COLOR_SCHEME> <BarGraphStyles>k__BackingField; // 0xE0
		[CompilerGenerated]
		private Dictionary<string, BarGraphSourceType> <BarGraphSources>k__BackingField; // 0xE8
		[CompilerGenerated]
		private int <ColorScheme>k__BackingField; // 0xF0
		[CompilerGenerated]
		private string[] <ImpactHeroChoices>k__BackingField; // 0xF8
		[CompilerGenerated]
		private string[] <ResultNarratives>k__BackingField; // 0x100
		[CompilerGenerated]
		private string <GiveItem>k__BackingField; // 0x108
		[CompilerGenerated]
		private object <FocusObject>k__BackingField; // 0x110
		[CompilerGenerated]
		private string <BigImageString>k__BackingField; // 0x118
		[CompilerGenerated]
		private List<string> <ChoiceImpacts>k__BackingField; // 0x120
		[CompilerGenerated]
		private List<string> <ChoiceLogLine1>k__BackingField; // 0x128
		[CompilerGenerated]
		private List<string> <ChoiceLogLine2>k__BackingField; // 0x130
		[CompilerGenerated]
		private string <RewardsGranted>k__BackingField; // 0x138
		[CompilerGenerated]
		private List<DesignerChoiceData> <DesignerChoiceDataList>k__BackingField; // 0x140
		[CompilerGenerated]
		private List<ChoiceCurrencyDataItem> <ChoiceCurrencyData>k__BackingField; // 0x148
		[CompilerGenerated]
		private Dictionary<string, BluePrintData> <BluePrintPayload>k__BackingField; // 0x150
		[CompilerGenerated]
		private bool <IsAgeUpScenario>k__BackingField; // 0x158
		[CompilerGenerated]
		private AgeUpPlacement <AgeUpPlacement>k__BackingField; // 0x15C
		[CompilerGenerated]
		private bool <DisallowRandomSelection>k__BackingField; // 0x160

		// Properties
		public string Title { get; set; }
		public string Body { get; set; }
		public string ExteriorTitle { get; set; }
		public bool HasDismissButton { get; set; }
		public bool FeedbackStyleScenario { get; set; }
		public string FeedbackScenarioId { get; set; }
		public string CustomSoundFileName { get; set; }
		public string Narrative { get; set; }
		public List<ScenarioChoice> ChoiceList { get; set; }
		public List<ScenarioAction> ActionList { get; set; }
		public string EmojiString { get; set; }
		public Dictionary<string, List<string>> InputList { get; set; }
		public List<TitleAndContent<string>> DropDownList { get; set; }
		public List<TitleAndContent<float>> SliderList { get; set; }
		public List<List<double>> SliderExactValues { get; set; }
		public List<string> SliderCurrencyIds { get; set; }
		public List<string> SliderPoolIds { get; set; }
		public List<double> SliderPoolTotals { get; set; }
		public List<string> SliderScoreFields { get; set; }
		public List<string> SliderIpFields { get; set; }
		public List<string> SliderPmFields { get; set; }
		public List<string> SliderCategoryIds { get; set; }
		public List<string> SliderMatchAgainstFields { get; set; }
		public List<string> SliderFeedbackReferences { get; set; }
		public List<string> SliderFeedbackCategoryFields { get; set; }
		public Dictionary<string, string> TableList { get; set; }
		public Dictionary<string, float> BarGraphList { get; set; }
		public Dictionary<string, BAR_GRAPH_COLOR_SCHEME> BarGraphStyles { get; set; }
		public Dictionary<string, BarGraphSourceType> BarGraphSources { get; set; }
		public int ColorScheme { get; set; }
		public string[] ImpactHeroChoices { get; set; }
		public string[] ResultNarratives { get; set; }
		public string GiveItem { get; set; }
		public object FocusObject { get; set; }
		public string BigImageString { get; set; }
		public List<string> ChoiceImpacts { get; set; }
		public List<string> ChoiceLogLine1 { get; set; }
		public List<string> ChoiceLogLine2 { get; set; }
		public string RewardsGranted { get; set; }
		public List<DesignerChoiceData> DesignerChoiceDataList { get; set; }
		public List<ChoiceCurrencyDataItem> ChoiceCurrencyData { get; set; }
		public Dictionary<string, BluePrintData> BluePrintPayload { get; set; }
		public bool IsAgeUpScenario { get; set; }
		public AgeUpPlacement AgeUpPlacement { get; set; }
		public bool DisallowRandomSelection { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x46859B4 Offset: 0x46859B4 VA: 0x46859B4
		public string get_Title() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x46859BC Offset: 0x46859BC VA: 0x46859BC
		public void set_Title(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x46859C4 Offset: 0x46859C4 VA: 0x46859C4
		public string get_Body() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x46859CC Offset: 0x46859CC VA: 0x46859CC
		public void set_Body(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x46859D4 Offset: 0x46859D4 VA: 0x46859D4
		public string get_ExteriorTitle() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x46859DC Offset: 0x46859DC VA: 0x46859DC
		public void set_ExteriorTitle(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x46859E4 Offset: 0x46859E4 VA: 0x46859E4
		public bool get_HasDismissButton() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x46859EC Offset: 0x46859EC VA: 0x46859EC
		public void set_HasDismissButton(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x46859F4 Offset: 0x46859F4 VA: 0x46859F4
		public bool get_FeedbackStyleScenario() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x46859FC Offset: 0x46859FC VA: 0x46859FC
		public void set_FeedbackStyleScenario(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685A04 Offset: 0x4685A04 VA: 0x4685A04
		public string get_FeedbackScenarioId() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685A0C Offset: 0x4685A0C VA: 0x4685A0C
		public void set_FeedbackScenarioId(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685A14 Offset: 0x4685A14 VA: 0x4685A14
		public string get_CustomSoundFileName() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685A1C Offset: 0x4685A1C VA: 0x4685A1C
		public void set_CustomSoundFileName(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685A24 Offset: 0x4685A24 VA: 0x4685A24
		public string get_Narrative() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685A2C Offset: 0x4685A2C VA: 0x4685A2C
		public void set_Narrative(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685A34 Offset: 0x4685A34 VA: 0x4685A34
		public List<ScenarioChoice> get_ChoiceList() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685A3C Offset: 0x4685A3C VA: 0x4685A3C
		public void set_ChoiceList(List<ScenarioChoice> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685A44 Offset: 0x4685A44 VA: 0x4685A44
		public List<ScenarioAction> get_ActionList() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685A4C Offset: 0x4685A4C VA: 0x4685A4C
		public void set_ActionList(List<ScenarioAction> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685A54 Offset: 0x4685A54 VA: 0x4685A54
		public string get_EmojiString() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685A5C Offset: 0x4685A5C VA: 0x4685A5C
		public void set_EmojiString(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685A64 Offset: 0x4685A64 VA: 0x4685A64
		public Dictionary<string, List<string>> get_InputList() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4685A6C Offset: 0x4685A6C VA: 0x4685A6C
		public void set_InputList(Dictionary<string, List<string>> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685A74 Offset: 0x4685A74 VA: 0x4685A74
		public List<TitleAndContent<string>> get_DropDownList() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685A7C Offset: 0x4685A7C VA: 0x4685A7C
		public void set_DropDownList(List<TitleAndContent<string>> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685A84 Offset: 0x4685A84 VA: 0x4685A84
		public List<TitleAndContent<float>> get_SliderList() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685A8C Offset: 0x4685A8C VA: 0x4685A8C
		public void set_SliderList(List<TitleAndContent<float>> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685A94 Offset: 0x4685A94 VA: 0x4685A94
		public List<List<double>> get_SliderExactValues() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685A9C Offset: 0x4685A9C VA: 0x4685A9C
		public void set_SliderExactValues(List<List<double>> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685AA4 Offset: 0x4685AA4 VA: 0x4685AA4
		public List<string> get_SliderCurrencyIds() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685AAC Offset: 0x4685AAC VA: 0x4685AAC
		public void set_SliderCurrencyIds(List<string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685AB4 Offset: 0x4685AB4 VA: 0x4685AB4
		public List<string> get_SliderPoolIds() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685ABC Offset: 0x4685ABC VA: 0x4685ABC
		public void set_SliderPoolIds(List<string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685AC4 Offset: 0x4685AC4 VA: 0x4685AC4
		public List<double> get_SliderPoolTotals() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685ACC Offset: 0x4685ACC VA: 0x4685ACC
		public void set_SliderPoolTotals(List<double> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685AD4 Offset: 0x4685AD4 VA: 0x4685AD4
		public List<string> get_SliderScoreFields() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685ADC Offset: 0x4685ADC VA: 0x4685ADC
		public void set_SliderScoreFields(List<string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685AE4 Offset: 0x4685AE4 VA: 0x4685AE4
		public List<string> get_SliderIpFields() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685AEC Offset: 0x4685AEC VA: 0x4685AEC
		public void set_SliderIpFields(List<string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685AF4 Offset: 0x4685AF4 VA: 0x4685AF4
		public List<string> get_SliderPmFields() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685AFC Offset: 0x4685AFC VA: 0x4685AFC
		public void set_SliderPmFields(List<string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685B04 Offset: 0x4685B04 VA: 0x4685B04
		public List<string> get_SliderCategoryIds() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685B0C Offset: 0x4685B0C VA: 0x4685B0C
		public void set_SliderCategoryIds(List<string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685B14 Offset: 0x4685B14 VA: 0x4685B14
		public List<string> get_SliderMatchAgainstFields() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685B1C Offset: 0x4685B1C VA: 0x4685B1C
		public void set_SliderMatchAgainstFields(List<string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685B24 Offset: 0x4685B24 VA: 0x4685B24
		public List<string> get_SliderFeedbackReferences() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685B2C Offset: 0x4685B2C VA: 0x4685B2C
		public void set_SliderFeedbackReferences(List<string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685B34 Offset: 0x4685B34 VA: 0x4685B34
		public List<string> get_SliderFeedbackCategoryFields() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685B3C Offset: 0x4685B3C VA: 0x4685B3C
		public void set_SliderFeedbackCategoryFields(List<string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685B44 Offset: 0x4685B44 VA: 0x4685B44
		public Dictionary<string, string> get_TableList() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4685B4C Offset: 0x4685B4C VA: 0x4685B4C
		public void set_TableList(Dictionary<string, string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685B54 Offset: 0x4685B54 VA: 0x4685B54
		public Dictionary<string, float> get_BarGraphList() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4685B5C Offset: 0x4685B5C VA: 0x4685B5C
		public void set_BarGraphList(Dictionary<string, float> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685B64 Offset: 0x4685B64 VA: 0x4685B64
		public Dictionary<string, BAR_GRAPH_COLOR_SCHEME> get_BarGraphStyles() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4685B6C Offset: 0x4685B6C VA: 0x4685B6C
		public void set_BarGraphStyles(Dictionary<string, BAR_GRAPH_COLOR_SCHEME> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685B74 Offset: 0x4685B74 VA: 0x4685B74
		public Dictionary<string, BarGraphSourceType> get_BarGraphSources() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4685B7C Offset: 0x4685B7C VA: 0x4685B7C
		public void set_BarGraphSources(Dictionary<string, BarGraphSourceType> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685B84 Offset: 0x4685B84 VA: 0x4685B84
		public int get_ColorScheme() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685B8C Offset: 0x4685B8C VA: 0x4685B8C
		public void set_ColorScheme(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685B94 Offset: 0x4685B94 VA: 0x4685B94
		public string[] get_ImpactHeroChoices() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685B9C Offset: 0x4685B9C VA: 0x4685B9C
		public void set_ImpactHeroChoices(string[] value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685BA4 Offset: 0x4685BA4 VA: 0x4685BA4
		public string[] get_ResultNarratives() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685BAC Offset: 0x4685BAC VA: 0x4685BAC
		public void set_ResultNarratives(string[] value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685BB4 Offset: 0x4685BB4 VA: 0x4685BB4
		public string get_GiveItem() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685BBC Offset: 0x4685BBC VA: 0x4685BBC
		public void set_GiveItem(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685BC4 Offset: 0x4685BC4 VA: 0x4685BC4
		public object get_FocusObject() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685BCC Offset: 0x4685BCC VA: 0x4685BCC
		public void set_FocusObject(object value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685BD4 Offset: 0x4685BD4 VA: 0x4685BD4
		public string get_BigImageString() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685BDC Offset: 0x4685BDC VA: 0x4685BDC
		public void set_BigImageString(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685BE4 Offset: 0x4685BE4 VA: 0x4685BE4
		public List<string> get_ChoiceImpacts() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685BEC Offset: 0x4685BEC VA: 0x4685BEC
		public void set_ChoiceImpacts(List<string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685BF4 Offset: 0x4685BF4 VA: 0x4685BF4
		public List<string> get_ChoiceLogLine1() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685BFC Offset: 0x4685BFC VA: 0x4685BFC
		public void set_ChoiceLogLine1(List<string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685C04 Offset: 0x4685C04 VA: 0x4685C04
		public List<string> get_ChoiceLogLine2() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685C0C Offset: 0x4685C0C VA: 0x4685C0C
		public void set_ChoiceLogLine2(List<string> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685C14 Offset: 0x4685C14 VA: 0x4685C14
		public string get_RewardsGranted() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685C1C Offset: 0x4685C1C VA: 0x4685C1C
		public void set_RewardsGranted(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685C24 Offset: 0x4685C24 VA: 0x4685C24
		public List<DesignerChoiceData> get_DesignerChoiceDataList() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685C2C Offset: 0x4685C2C VA: 0x4685C2C
		public void set_DesignerChoiceDataList(List<DesignerChoiceData> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685C34 Offset: 0x4685C34 VA: 0x4685C34
		public List<ChoiceCurrencyDataItem> get_ChoiceCurrencyData() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685C3C Offset: 0x4685C3C VA: 0x4685C3C
		public void set_ChoiceCurrencyData(List<ChoiceCurrencyDataItem> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685C44 Offset: 0x4685C44 VA: 0x4685C44
		public Dictionary<string, BluePrintData> get_BluePrintPayload() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4685C4C Offset: 0x4685C4C VA: 0x4685C4C
		public void set_BluePrintPayload(Dictionary<string, BluePrintData> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685C54 Offset: 0x4685C54 VA: 0x4685C54
		public bool get_IsAgeUpScenario() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685C5C Offset: 0x4685C5C VA: 0x4685C5C
		public void set_IsAgeUpScenario(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685C64 Offset: 0x4685C64 VA: 0x4685C64
		public AgeUpPlacement get_AgeUpPlacement() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685C6C Offset: 0x4685C6C VA: 0x4685C6C
		public void set_AgeUpPlacement(AgeUpPlacement value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685C74 Offset: 0x4685C74 VA: 0x4685C74
		public bool get_DisallowRandomSelection() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4685C7C Offset: 0x4685C7C VA: 0x4685C7C
		public void set_DisallowRandomSelection(bool value) { throw new System.NotImplementedException(); }


		// RVA: 0x4685C84 Offset: 0x4685C84 VA: 0x4685C84
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
