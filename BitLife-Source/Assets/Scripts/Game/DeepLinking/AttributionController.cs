namespace Game.DeepLinking
{
	public class AttributionController // TypeDefIndex: 9064
	{
		// Fields
		private const string RewardIdKey = "rewardid";
		private const string TriggerIdKey = "triggerid";
		private static bool _deferredEvent; // 0x0
		private static readonly List<TagItem> Cache; // 0x8
		public static Action OnTagsProcessed; // 0x10
		[CompilerGenerated]
		private static string <LastRewardReceived>k__BackingField; // 0x18

		// Properties
		public static string LastRewardReceived { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4AAB148 Offset: 0x4AAB148 VA: 0x4AAB148
		public static string get_LastRewardReceived() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4AAB1C4 Offset: 0x4AAB1C4 VA: 0x4AAB1C4
		public static void set_LastRewardReceived(string value) { throw new System.NotImplementedException(); }


		[RuntimeInitializeOnLoadMethod(1)]
		// RVA: 0x4AAB250 Offset: 0x4AAB250 VA: 0x4AAB250
		private static void Init() { throw new System.NotImplementedException(); }


		// RVA: 0x4AAB3A0 Offset: 0x4AAB3A0 VA: 0x4AAB3A0
		public static void ProcessTags(Dictionary<string, object> attributionDataDictionary, bool isConversionData = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4AABFF4 Offset: 0x4AABFF4 VA: 0x4AABFF4
		public static TagItem GetAvailableTags() { throw new System.NotImplementedException(); }


		// RVA: 0x4AAC06C Offset: 0x4AAC06C VA: 0x4AAC06C
		private static void RoutePendingMigrationRewards() { throw new System.NotImplementedException(); }


		// RVA: 0x4AABB0C Offset: 0x4AABB0C VA: 0x4AABB0C
		public static bool IsFirstLaunch(Dictionary<string, object> attributionData) { throw new System.NotImplementedException(); }


		// RVA: 0x4AAC230 Offset: 0x4AAC230 VA: 0x4AAC230
		public static bool RemoveLastTag() { throw new System.NotImplementedException(); }


		// RVA: 0x4AAC334 Offset: 0x4AAC334 VA: 0x4AAC334
		public static void AddRewardTag(string code) { throw new System.NotImplementedException(); }


		// RVA: 0x4AAC430 Offset: 0x4AAC430 VA: 0x4AAC430
		public static void AddTriggerTag(string code) { throw new System.NotImplementedException(); }


		// RVA: 0x4AAC52C Offset: 0x4AAC52C VA: 0x4AAC52C
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4AAC534 Offset: 0x4AAC534 VA: 0x4AAC534
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
