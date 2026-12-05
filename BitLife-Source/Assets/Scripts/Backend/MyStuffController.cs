namespace Backend
{
	public class MyStuffController // TypeDefIndex: 9553
	{
		// Fields
		private const int TIMER_COUNT = 5;
		private static readonly Regex _regexStartLives; // 0x0
		public static readonly Dictionary<MYSTUFF_CATEGORY, string> CategoryNames; // 0x8
		private static bool _markReset; // 0x10
		private static readonly Dictionary<string, Sprite> _spriteCache; // 0x18
		private static List<StuffItem> _cached; // 0x20
		private static bool _isWaitingRedeem; // 0x28
		private static DateTime _lastDateRefresh; // 0x30
		private static ConcurrentQueue<FailedProduct> _queueFailed; // 0x38
		private const string QueueKey = "failed_queue";
		public const string ContentArsonId = "CONTENT_ARSON";
		public const string ContentSeniorCenterId = "CONTENT_SENIOR_CENTER";
		[ThreadStatic]
		private static int _timedIapExclusionDepth; // 0x80000000

		// Properties
		public static DateTime LastDateRefresh { get; }
		public static List<StuffItem> Cached { get; }
		public static bool RequiredUpdate { get; }

		// Methods

		// RVA: 0x4B4C9AC Offset: 0x4B4C9AC VA: 0x4B4C9AC
		public static DateTime get_LastDateRefresh() { throw new System.NotImplementedException(); }


		// RVA: 0x4B4CA28 Offset: 0x4B4CA28 VA: 0x4B4CA28
		public static List<StuffItem> get_Cached() { throw new System.NotImplementedException(); }


		// RVA: 0x4B4CAA4 Offset: 0x4B4CAA4 VA: 0x4B4CAA4
		public static bool get_RequiredUpdate() { throw new System.NotImplementedException(); }


		// RVA: 0x4B4CB64 Offset: 0x4B4CB64 VA: 0x4B4CB64
		public static void StartSpecialLife(StuffItem item, Action<bool, string> finished) { throw new System.NotImplementedException(); }


		// RVA: 0x4B4CD60 Offset: 0x4B4CD60 VA: 0x4B4CD60
		public static void GetItems(string gameVersion, Action<List<StuffItem>> action, bool reset = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4B4CF94 Offset: 0x4B4CF94 VA: 0x4B4CF94
		public static void UseItem(StuffItem item, Action<MYSTUFF_USE_STATE> action) { throw new System.NotImplementedException(); }


		// RVA: 0x4B4D13C Offset: 0x4B4D13C VA: 0x4B4D13C
		private static bool CanUseItem(StuffItem item) { throw new System.NotImplementedException(); }


		// RVA: 0x4B4D160 Offset: 0x4B4D160 VA: 0x4B4D160
		private static IMyStuffUseCheck GetExecuteItem(string itemId) { throw new System.NotImplementedException(); }


		// RVA: 0x4B4D40C Offset: 0x4B4D40C VA: 0x4B4D40C
		public static void ExecutePowerUp(IMyStuffUseCheck check, Action<bool> onComplete) { throw new System.NotImplementedException(); }


		// RVA: 0x4B4D668 Offset: 0x4B4D668 VA: 0x4B4D668
		public static string GetErrorMessage(StuffItem item) { throw new System.NotImplementedException(); }


		// RVA: 0x4B4D77C Offset: 0x4B4D77C VA: 0x4B4D77C
		public static void PreExecutePowerUp(StuffItem item, Action<IMyStuffUseCheck> onComplete) { throw new System.NotImplementedException(); }


		// RVA: 0x4B4DA20 Offset: 0x4B4DA20 VA: 0x4B4DA20
		public static void ShowMyStuffMenu() { throw new System.NotImplementedException(); }


		// RVA: 0x4B4DBDC Offset: 0x4B4DBDC VA: 0x4B4DBDC
		private static IEnumerator ShowList(List list) { throw new System.NotImplementedException(); }


		[RuntimeInitializeOnLoadMethod(0)]
		// RVA: 0x4B4DC74 Offset: 0x4B4DC74 VA: 0x4B4DC74
		private static void Init() { throw new System.NotImplementedException(); }


		// RVA: 0x4B4C1D0 Offset: 0x4B4C1D0 VA: 0x4B4C1D0
		public static void Logout() { throw new System.NotImplementedException(); }


		// RVA: 0x4B4DF80 Offset: 0x4B4DF80 VA: 0x4B4DF80
		public static void RedeemItem(string itemId, string transactionId, Action<MYSTUFF_REDEEM> onComplete) { throw new System.NotImplementedException(); }


		// RVA: 0x4B4E358 Offset: 0x4B4E358 VA: 0x4B4E358
		private static void RemoveQueue(string itemId, string transactionId) { throw new System.NotImplementedException(); }


		// RVA: 0x4B4E6F4 Offset: 0x4B4E6F4 VA: 0x4B4E6F4
		private static void ProcessRedeemItems() { throw new System.NotImplementedException(); }


		// RVA: 0x4B4E564 Offset: 0x4B4E564 VA: 0x4B4E564
		private static void SaveQueue() { throw new System.NotImplementedException(); }


		// RVA: 0x4B4E824 Offset: 0x4B4E824 VA: 0x4B4E824
		private static void LoadQueue() { throw new System.NotImplementedException(); }


		// RVA: 0x4B4DEC8 Offset: 0x4B4DEC8 VA: 0x4B4DEC8
		private static void ResetQueue() { throw new System.NotImplementedException(); }


		// RVA: 0x4B4EA80 Offset: 0x4B4EA80 VA: 0x4B4EA80
		private static string GetQueueKey() { throw new System.NotImplementedException(); }


		// RVA: 0x4B4EAD0 Offset: 0x4B4EAD0 VA: 0x4B4EAD0
		public static StuffItem GetItemById(string id) { throw new System.NotImplementedException(); }


		// RVA: 0x4B4EC0C Offset: 0x4B4EC0C VA: 0x4B4EC0C
		public static DataMyStuffCatalog GetDataItemById(string id) { throw new System.NotImplementedException(); }


		// RVA: 0x4B4EC94 Offset: 0x4B4EC94 VA: 0x4B4EC94
		public static StuffItem GetItemByRedeemId(string id) { throw new System.NotImplementedException(); }


		// RVA: 0x4B4EDFC Offset: 0x4B4EDFC VA: 0x4B4EDFC
		public static DataMyStuffCatalog GetDataItemByActivationCode(string id) { throw new System.NotImplementedException(); }


		// RVA: 0x4B4EEC8 Offset: 0x4B4EEC8 VA: 0x4B4EEC8
		public static List<string> GetDataItemExtraEmojisById(string id) { throw new System.NotImplementedException(); }


		// RVA: 0x4B4EFB0 Offset: 0x4B4EFB0 VA: 0x4B4EFB0
		public static void RedeemIap(string iap, string transactionId, Action<MYSTUFF_REDEEM> callback) { throw new System.NotImplementedException(); }


		// RVA: 0x4B4F0A8 Offset: 0x4B4F0A8 VA: 0x4B4F0A8
		public static Sprite GetSpriteForItem(string itemId) { throw new System.NotImplementedException(); }


		// RVA: 0x4B4F30C Offset: 0x4B4F30C VA: 0x4B4F30C
		public static string GetEmojiForItem(string itemId) { throw new System.NotImplementedException(); }


		// RVA: 0x4B4F3E0 Offset: 0x4B4F3E0 VA: 0x4B4F3E0
		public static string GetEmojiForItem(DataMyStuffCatalog item) { throw new System.NotImplementedException(); }


		// RVA: 0x4B4F504 Offset: 0x4B4F504 VA: 0x4B4F504
		public static bool WithoutTimedIapAccess(Func<bool> evaluate) { throw new System.NotImplementedException(); }


		// RVA: 0x4B4F67C Offset: 0x4B4F67C VA: 0x4B4F67C
		public static bool IsIapActive(IAP_TYPE iapType) { throw new System.NotImplementedException(); }


		// RVA: 0x4B4FB98 Offset: 0x4B4FB98 VA: 0x4B4FB98
		public static void LoadStuffItemsExternalSource(List<StuffItem> items) { throw new System.NotImplementedException(); }


		// RVA: 0x4B4FDEC Offset: 0x4B4FDEC VA: 0x4B4FDEC
		public static void MarkResetCache() { throw new System.NotImplementedException(); }


		// RVA: 0x4B4FE70 Offset: 0x4B4FE70 VA: 0x4B4FE70
		public static void ShowScenarioCustomLifeLocked(string itemId) { throw new System.NotImplementedException(); }


		// RVA: 0x4B4FFA4 Offset: 0x4B4FFA4 VA: 0x4B4FFA4
		public static bool IsCustomLifeLocked(string lifeId) { throw new System.NotImplementedException(); }


		// RVA: 0x4B503E8 Offset: 0x4B503E8 VA: 0x4B503E8
		public static bool IsContentUnlocked(string contentId) { throw new System.NotImplementedException(); }


		// RVA: 0x4B5053C Offset: 0x4B5053C VA: 0x4B5053C
		public static string GetCustomLifeStatus(string lifeId) { throw new System.NotImplementedException(); }


		// RVA: 0x4B50808 Offset: 0x4B50808 VA: 0x4B50808
		public static string GetDataFeedbackForId(string itemId) { throw new System.NotImplementedException(); }


		// RVA: 0x4B508B8 Offset: 0x4B508B8 VA: 0x4B508B8
		public static string GetCategoryName(MYSTUFF_CATEGORY category) { throw new System.NotImplementedException(); }


		// RVA: 0x4B50990 Offset: 0x4B50990 VA: 0x4B50990
		public static string GetFormattedQuantityForHours(int hours) { throw new System.NotImplementedException(); }


		// RVA: 0x4B50C24 Offset: 0x4B50C24 VA: 0x4B50C24
		public static string GetStreakSaverCount() { throw new System.NotImplementedException(); }


		// RVA: 0x4B50E34 Offset: 0x4B50E34 VA: 0x4B50E34
		public static string GetItemsCount(bool onlyTimed) { throw new System.NotImplementedException(); }


		// RVA: 0x4B513EC Offset: 0x4B513EC VA: 0x4B513EC
		public static bool IsStartLife(string lifeId) { throw new System.NotImplementedException(); }


		// RVA: 0x4B5147C Offset: 0x4B5147C VA: 0x4B5147C
		public static bool IsContentItem(string itemId) { throw new System.NotImplementedException(); }


		// RVA: 0x4B5156C Offset: 0x4B5156C VA: 0x4B5156C
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4B51574 Offset: 0x4B51574 VA: 0x4B51574
		private static void .cctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B5186C Offset: 0x4B5186C VA: 0x4B5186C
		internal static List <ShowMyStuffMenu>g__GetList|26_1(ref MyStuffController.<>c__DisplayClass26_0 ) { throw new System.NotImplementedException(); }
	}

}
