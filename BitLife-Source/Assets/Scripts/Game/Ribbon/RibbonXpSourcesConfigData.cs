namespace Game.Ribbon
{
	public class RibbonXpSourcesConfigData : ConfigData<RibbonXpSourcesConfigData> // TypeDefIndex: 8747
	{
		// Fields
		public const string CONFIG_ID = "ribbon-xp-sources";
		[CompilerGenerated]
		private static List<RibbonXpSource> <Sources>k__BackingField; // 0x0

		// Properties
		public override string Id { get; }
		public override ConfidenceFlag Flag { get; }
		[JsonProperty(ObjectCreationHandling = 2)]
		public static List<RibbonXpSource> Sources { get; set; }

		// Methods

		// RVA: 0x4A371FC Offset: 0x4A371FC VA: 0x4A371FC Slot: 8
		public override string get_Id() { throw new System.NotImplementedException(); }

		// RVA: 0x4A37240 Offset: 0x4A37240 VA: 0x4A37240 Slot: 9
		public override ConfidenceFlag get_Flag() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A372BC Offset: 0x4A372BC VA: 0x4A372BC
		public static List<RibbonXpSource> get_Sources() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A37338 Offset: 0x4A37338 VA: 0x4A37338
		private static void set_Sources(List<RibbonXpSource> value) { throw new System.NotImplementedException(); }


		// RVA: 0x4A373C4 Offset: 0x4A373C4 VA: 0x4A373C4
		public static bool IsSource(string ribbonId, string scenarioId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A37674 Offset: 0x4A37674 VA: 0x4A37674
		public static int GetXp(string ribbonId, string scenarioId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A3743C Offset: 0x4A3743C VA: 0x4A3743C
		private static bool TryGet(string ribbonId, string scenarioId, out RibbonXpSource source) { throw new System.NotImplementedException(); }


		// RVA: 0x4A3773C Offset: 0x4A3773C VA: 0x4A3773C
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4A37794 Offset: 0x4A37794 VA: 0x4A37794
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
