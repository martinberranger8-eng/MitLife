namespace Game.Ribbon
{
	public class RibbonDefinitionsConfigData : ConfigData<RibbonDefinitionsConfigData> // TypeDefIndex: 8735
	{
		// Fields
		public const string CONFIG_ID = "ribbon-definitions";
		[CompilerGenerated]
		private static List<RibbonDefinition> <Ribbons>k__BackingField; // 0x0

		// Properties
		public override string Id { get; }
		public override ConfidenceFlag Flag { get; }
		[JsonProperty(ObjectCreationHandling = 2)]
		public static List<RibbonDefinition> Ribbons { get; set; }

		// Methods

		// RVA: 0x4A31FB4 Offset: 0x4A31FB4 VA: 0x4A31FB4 Slot: 8
		public override string get_Id() { throw new System.NotImplementedException(); }

		// RVA: 0x4A31FF8 Offset: 0x4A31FF8 VA: 0x4A31FF8 Slot: 9
		public override ConfidenceFlag get_Flag() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A32074 Offset: 0x4A32074 VA: 0x4A32074
		public static List<RibbonDefinition> get_Ribbons() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A320F0 Offset: 0x4A320F0 VA: 0x4A320F0
		private static void set_Ribbons(List<RibbonDefinition> value) { throw new System.NotImplementedException(); }

		// RVA: 0x4A3217C Offset: 0x4A3217C VA: 0x4A3217C
		public static bool Exists(string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A32384 Offset: 0x4A32384 VA: 0x4A32384
		public static RibbonDefinition Get(string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A324B0 Offset: 0x4A324B0 VA: 0x4A324B0
		public static bool IsLegacy(string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A32550 Offset: 0x4A32550 VA: 0x4A32550
		public static string GetUnlockDescription(string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A326D0 Offset: 0x4A326D0 VA: 0x4A326D0
		public static string GetLegacyTagline(string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A3298C Offset: 0x4A3298C VA: 0x4A3298C
		public static string GetTagline(string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A32B7C Offset: 0x4A32B7C VA: 0x4A32B7C
		public static string GetUnlockedTagline(string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A32C60 Offset: 0x4A32C60 VA: 0x4A32C60
		public static bool IsObfuscated(int badge) { throw new System.NotImplementedException(); }

		// RVA: 0x4A32CAC Offset: 0x4A32CAC VA: 0x4A32CAC
		public static bool IsObfuscated(string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A31A50 Offset: 0x4A31A50 VA: 0x4A31A50
		public static string GetName(string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A32E5C Offset: 0x4A32E5C VA: 0x4A32E5C
		public static string GetDisplayLabel(string ribbonId, int level) { throw new System.NotImplementedException(); }

		// RVA: 0x4A32F50 Offset: 0x4A32F50 VA: 0x4A32F50
		public static string GetDisplayName(string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A33040 Offset: 0x4A33040 VA: 0x4A33040
		public static bool IsLegacyBadgeEarned(string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A32798 Offset: 0x4A32798 VA: 0x4A32798
		private static bool TryGetLegacyBadge(string ribbonId, out int badge) { throw new System.NotImplementedException(); }

		// RVA: 0x4A330F4 Offset: 0x4A330F4 VA: 0x4A330F4 Slot: 12
		public override bool OnUpdated() { throw new System.NotImplementedException(); }

		// RVA: 0x4A33174 Offset: 0x4A33174 VA: 0x4A33174
		private static void UnescapeLineBreaks() { throw new System.NotImplementedException(); }

		// RVA: 0x4A33D58 Offset: 0x4A33D58 VA: 0x4A33D58
		private static string UnescapeLineBreaks(string text) { throw new System.NotImplementedException(); }

		// RVA: 0x4A334E4 Offset: 0x4A334E4 VA: 0x4A334E4
		private static void AddLegacyBadges() { throw new System.NotImplementedException(); }

		// RVA: 0x4A33DD4 Offset: 0x4A33DD4 VA: 0x4A33DD4
		private static string NormalizeKey(string value) { throw new System.NotImplementedException(); }

		// RVA: 0x4A33FA0 Offset: 0x4A33FA0 VA: 0x4A33FA0
		public static int GetPriority(string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A321E8 Offset: 0x4A321E8 VA: 0x4A321E8
		private static int IndexOf(string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A307E4 Offset: 0x4A307E4 VA: 0x4A307E4
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4A34020 Offset: 0x4A34020 VA: 0x4A34020
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
