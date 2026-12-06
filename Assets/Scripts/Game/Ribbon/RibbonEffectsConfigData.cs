namespace Game.Ribbon
{
	public class RibbonEffectsConfigData : ConfigData<RibbonEffectsConfigData> // TypeDefIndex: 8738
	{
		// Fields
		public const string CONFIG_ID = "ribbon-effects";
		[CompilerGenerated]
		private static List<RibbonEffect> <Effects>k__BackingField; // 0x0

		// Properties
		public override string Id { get; }
		public override ConfidenceFlag Flag { get; }
		[JsonProperty(ObjectCreationHandling = 2)]
		public static List<RibbonEffect> Effects { get; set; }

		// Methods

		// RVA: 0x4A340B0 Offset: 0x4A340B0 VA: 0x4A340B0 Slot: 8
		public override string get_Id() { throw new System.NotImplementedException(); }

		// RVA: 0x4A340F4 Offset: 0x4A340F4 VA: 0x4A340F4 Slot: 9
		public override ConfidenceFlag get_Flag() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A34170 Offset: 0x4A34170 VA: 0x4A34170
		public static List<RibbonEffect> get_Effects() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A341EC Offset: 0x4A341EC VA: 0x4A341EC
		private static void set_Effects(List<RibbonEffect> value) { throw new System.NotImplementedException(); }

		// RVA: 0x4A34278 Offset: 0x4A34278 VA: 0x4A34278
		public static List<RibbonEffect> GetForRibbon(string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A34620 Offset: 0x4A34620 VA: 0x4A34620
		public static string GetText(string ribbonId, int level) { throw new System.NotImplementedException(); }

		// RVA: 0x4A348F8 Offset: 0x4A348F8 VA: 0x4A348F8 Slot: 12
		public override bool OnUpdated() { throw new System.NotImplementedException(); }

		// RVA: 0x4A34900 Offset: 0x4A34900 VA: 0x4A34900
		public static bool TryGet(RibbonEffectId effectId, out RibbonEffect effect) { throw new System.NotImplementedException(); }

		// RVA: 0x4A34B88 Offset: 0x4A34B88 VA: 0x4A34B88
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4A34BE0 Offset: 0x4A34BE0 VA: 0x4A34BE0
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
