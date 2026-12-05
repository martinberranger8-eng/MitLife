namespace Game.Ribbon
{
	public class RibbonProgressionConfigData : ConfigData<RibbonProgressionConfigData> // TypeDefIndex: 8742
	{
		// Fields
		public const string CONFIG_ID = "ribbon-progression";
		[CompilerGenerated]
		private static List<RibbonProgression> <Ribbons>k__BackingField; // 0x0

		// Properties
		public override string Id { get; }
		public override ConfidenceFlag Flag { get; }
		[JsonProperty(ObjectCreationHandling = 2)]
		public static List<RibbonProgression> Ribbons { get; set; }

		// Methods

		// RVA: 0x4A35EE8 Offset: 0x4A35EE8 VA: 0x4A35EE8 Slot: 8
		public override string get_Id() { throw new System.NotImplementedException(); }

		// RVA: 0x4A35F2C Offset: 0x4A35F2C VA: 0x4A35F2C Slot: 9
		public override ConfidenceFlag get_Flag() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A35FA8 Offset: 0x4A35FA8 VA: 0x4A35FA8
		public static List<RibbonProgression> get_Ribbons() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A36024 Offset: 0x4A36024 VA: 0x4A36024
		private static void set_Ribbons(List<RibbonProgression> value) { throw new System.NotImplementedException(); }

		// RVA: 0x4A360B0 Offset: 0x4A360B0 VA: 0x4A360B0 Slot: 12
		public override bool OnUpdated() { throw new System.NotImplementedException(); }

		// RVA: 0x4A365DC Offset: 0x4A365DC VA: 0x4A365DC
		public static bool TryGet(string ribbonId, out RibbonProgression progression) { throw new System.NotImplementedException(); }

		// RVA: 0x4A367F8 Offset: 0x4A367F8 VA: 0x4A367F8
		public static bool Exists(string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A36868 Offset: 0x4A36868 VA: 0x4A36868
		public static bool IsMaxLevel(string ribbonId, int level) { throw new System.NotImplementedException(); }

		// RVA: 0x4A36A80 Offset: 0x4A36A80 VA: 0x4A36A80
		public static int GetXpForNextLevel(string ribbonId, int level) { throw new System.NotImplementedException(); }

		// RVA: 0x4A36C84 Offset: 0x4A36C84 VA: 0x4A36C84
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4A36CDC Offset: 0x4A36CDC VA: 0x4A36CDC
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
