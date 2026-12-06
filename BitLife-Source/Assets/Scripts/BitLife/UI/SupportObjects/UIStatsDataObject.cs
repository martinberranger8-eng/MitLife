namespace BitLife.UI.SupportObjects
{
	public class UIStatsDataObject // TypeDefIndex: 6954
	{
		// Fields
		[CompilerGenerated]
		private List<ScenarioBarGraph> <Bars>k__BackingField; // 0x10
		[CompilerGenerated]
		private readonly List<UIStatsBarPresentation> <Presentations>k__BackingField; // 0x18
		private static Dictionary<StatType, string> StatLabels; // 0x0

		// Properties
		public List<ScenarioBarGraph> Bars { get; set; }
		public List<UIStatsBarPresentation> Presentations { get; }
		public string PresentationSignature { get; }
		private Life Life { get; }
		private LifeInterface LifeInterface { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x46B4428 Offset: 0x46B4428 VA: 0x46B4428
		public List<ScenarioBarGraph> get_Bars() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x46B4430 Offset: 0x46B4430 VA: 0x46B4430
		private void set_Bars(List<ScenarioBarGraph> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x46B4438 Offset: 0x46B4438 VA: 0x46B4438
		public List<UIStatsBarPresentation> get_Presentations() { throw new System.NotImplementedException(); }


		// RVA: 0x46B4440 Offset: 0x46B4440 VA: 0x46B4440
		public string get_PresentationSignature() { throw new System.NotImplementedException(); }


		// RVA: 0x46B459C Offset: 0x46B459C VA: 0x46B459C
		private Life get_Life() { throw new System.NotImplementedException(); }


		// RVA: 0x46B45F4 Offset: 0x46B45F4 VA: 0x46B45F4
		private LifeInterface get_LifeInterface() { throw new System.NotImplementedException(); }


		// RVA: 0x46B4654 Offset: 0x46B4654 VA: 0x46B4654
		public UIStatsDataObject GetMainStats(LIFE_EVENT_THEME_NAME lifeEventTheme, out StatType statType, out int numBars) { throw new System.NotImplementedException(); }


		// RVA: 0x46B5304 Offset: 0x46B5304 VA: 0x46B5304
		public UIStatsBarGraphsOptions Create(UIManager gameManager, LIFE_EVENT_THEME_NAME lifeEventTheme) { throw new System.NotImplementedException(); }


		// RVA: 0x46B5770 Offset: 0x46B5770 VA: 0x46B5770
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x46B5838 Offset: 0x46B5838 VA: 0x46B5838
		private static void .cctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x46B5090 Offset: 0x46B5090 VA: 0x46B5090
		private void <GetMainStats>g__Add|14_0(StatType type, float value, BAR_GRAPH_COLOR_SCHEME colorScheme, BOOST_ATTRIBUTE boostAttribute = 0, ref UIStatsDataObject.<>c__DisplayClass14_0 ) { throw new System.NotImplementedException(); }
	}

}
