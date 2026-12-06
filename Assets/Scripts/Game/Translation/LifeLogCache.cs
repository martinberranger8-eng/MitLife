namespace Game.Translation
{
	public static class LifeLogCache // TypeDefIndex: 8462
	{
		// Fields
		private static bool initiaized; // 0x0
		private static bool enabled; // 0x1
		private const string FILE_NAME = "lifelogcache";
		private static Dictionary<string, LifeLogCache.InternalCache> cacheContainer; // 0x8
		private static LifeLogCache.InternalCache currentCache; // 0x10
		[CompilerGenerated]
		private static bool <GameSaving>k__BackingField; // 0x18
		private static bool cacheSaving; // 0x19
		private static bool cacheSavingAfterGameSave; // 0x1A
		private static Life currentLife; // 0x20
		private static int currentSaveSlot; // 0x28
		private static Dictionary<int, string> slotToLifeId; // 0x30

		// Properties
		private static bool Ready { get; }
		public static bool GameSaving { get; set; }

		// Methods

		// RVA: 0x49BAC80 Offset: 0x49BAC80 VA: 0x49BAC80
		private static bool get_Ready() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x49BAD30 Offset: 0x49BAD30 VA: 0x49BAD30
		public static bool get_GameSaving() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x49BADAC Offset: 0x49BADAC VA: 0x49BADAC
		private static void set_GameSaving(bool value) { throw new System.NotImplementedException(); }

		// RVA: 0x49BAE38 Offset: 0x49BAE38 VA: 0x49BAE38
		public static void Initialize() { throw new System.NotImplementedException(); }

		// RVA: 0x49BB6A0 Offset: 0x49BB6A0 VA: 0x49BB6A0
		public static void OffInitialize() { throw new System.NotImplementedException(); }

		// RVA: 0x49BB2A4 Offset: 0x49BB2A4 VA: 0x49BB2A4
		private static void Enable() { throw new System.NotImplementedException(); }

		// RVA: 0x49BB4A8 Offset: 0x49BB4A8 VA: 0x49BB4A8
		private static void Disable() { throw new System.NotImplementedException(); }

		// RVA: 0x49BC154 Offset: 0x49BC154 VA: 0x49BC154
		public static void ClearCache() { throw new System.NotImplementedException(); }

		// RVA: 0x49BC20C Offset: 0x49BC20C VA: 0x49BC20C
		public static bool AddNewEntry(string original, string translated, Nullable<int> year, LifeLog owner, Func<bool> isCurrent) { throw new System.NotImplementedException(); }

		// RVA: 0x49BC6CC Offset: 0x49BC6CC VA: 0x49BC6CC
		private static void AddNewEntry_Internal(string original, string translated, int logIndex, Func<bool> isCurrent) { throw new System.NotImplementedException(); }

		// RVA: 0x49BCD0C Offset: 0x49BCD0C VA: 0x49BCD0C
		private static void OnLanguageChanged(string language) { throw new System.NotImplementedException(); }

		// RVA: 0x49BCDE8 Offset: 0x49BCDE8 VA: 0x49BCDE8
		private static void OnLifeLoaded(Life life) { throw new System.NotImplementedException(); }

		// RVA: 0x49BDBDC Offset: 0x49BDBDC VA: 0x49BDBDC
		private static void OnLifeRemoved(int saveSlotIndex) { throw new System.NotImplementedException(); }

		// RVA: 0x49BDE90 Offset: 0x49BDE90 VA: 0x49BDE90
		private static void OnGameSaveStarted(Life life, int slotIndex) { throw new System.NotImplementedException(); }

		// RVA: 0x49BE310 Offset: 0x49BE310 VA: 0x49BE310
		private static void OnGameSaveFinished(Life life, bool successfulSave) { throw new System.NotImplementedException(); }

		// RVA: 0x49BE96C Offset: 0x49BE96C VA: 0x49BE96C
		private static IEnumerator WaitAndSaveAfterGameSave() { throw new System.NotImplementedException(); }

		// RVA: 0x49BCBB8 Offset: 0x49BCBB8 VA: 0x49BCBB8
		private static IEnumerator SaveAndReplaceLifeLogEntries() { throw new System.NotImplementedException(); }

		// RVA: 0x49BCC14 Offset: 0x49BCC14 VA: 0x49BCC14
		private static ulong GetId(string original, int logIndex) { throw new System.NotImplementedException(); }

		// RVA: 0x49BCEA4 Offset: 0x49BCEA4 VA: 0x49BCEA4
		private static void CheckCurrentLife(Life life) { throw new System.NotImplementedException(); }

		// RVA: 0x49BEBCC Offset: 0x49BEBCC VA: 0x49BEBCC
		private static void CheckAndCleanCache() { throw new System.NotImplementedException(); }

		// RVA: 0x49BD260 Offset: 0x49BD260 VA: 0x49BD260
		private static bool ReplaceLogEntries() { throw new System.NotImplementedException(); }

		// RVA: 0x49BB198 Offset: 0x49BB198 VA: 0x49BB198
		private static void Load() { throw new System.NotImplementedException(); }

		// RVA: 0x49BF344 Offset: 0x49BF344 VA: 0x49BF344
		private static Dictionary<string, LifeLogCache.InternalCache> LoadAndDecrypt(string filePath) { throw new System.NotImplementedException(); }

		// RVA: 0x49BB800 Offset: 0x49BB800 VA: 0x49BB800
		private static void Save() { throw new System.NotImplementedException(); }

		// RVA: 0x49BFB34 Offset: 0x49BFB34 VA: 0x49BFB34
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
