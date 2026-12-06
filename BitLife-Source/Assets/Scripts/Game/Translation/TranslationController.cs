namespace Game.Translation
{
	public class TranslationController // TypeDefIndex: 8478
	{
		// Fields
		private const string MASTER_PREF_KEY = "TRANSLATION_ENABLED";
		[CompilerGenerated]
		private static bool <IsMasterEnabled>k__BackingField; // 0x0
		private static TranslationConfig _config; // 0x8
		public static readonly UnityEvent<int> OnCacheHit; // 0x10
		public static readonly UnityEvent<int> OnCacheMiss; // 0x18
		public static readonly UnityEvent<string> TranslationMiss; // 0x20
		public static readonly UnityEvent<List<TranslationEntry>> ServerTranslationComplete; // 0x28
		private static bool pendingOfflineNotice; // 0x30
		private static bool pendingServiceNotice; // 0x31
		private static bool presentingNotice; // 0x32
		private static bool recoverySubscribed; // 0x33

		// Properties
		public static bool IsMasterEnabled { get; set; }
		public static bool IsTranslationInFlight { get; }
		public static bool IsShowingAlert { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x49C73DC Offset: 0x49C73DC VA: 0x49C73DC
		public static bool get_IsMasterEnabled() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49C7458 Offset: 0x49C7458 VA: 0x49C7458
		private static void set_IsMasterEnabled(bool value) { throw new System.NotImplementedException(); }


		// RVA: 0x49C74E4 Offset: 0x49C74E4 VA: 0x49C74E4
		public static void InitMasterSwitchFromCache() { throw new System.NotImplementedException(); }


		// RVA: 0x49C7598 Offset: 0x49C7598 VA: 0x49C7598
		public static void ApplyMasterSwitch(bool enabled, bool cache = True) { throw new System.NotImplementedException(); }

		// RVA: 0x49BFDF8 Offset: 0x49BFDF8 VA: 0x49BFDF8
		public static bool get_IsTranslationInFlight() { throw new System.NotImplementedException(); }


		// RVA: 0x49C78C0 Offset: 0x49C78C0 VA: 0x49C78C0
		public static bool get_IsShowingAlert() { throw new System.NotImplementedException(); }


		// RVA: 0x49C793C Offset: 0x49C793C VA: 0x49C793C
		public static void GetTranslatedText(List<TranslationEntry> entries, Action<List<string>> result, bool bypassLoader = False, SimPerson currentNpc, Func<bool> isCurrent, Action<List<TranslationEntry>> onTranslationsAvailable) { throw new System.NotImplementedException(); }

		// RVA: 0x49C8248 Offset: 0x49C8248 VA: 0x49C8248
		public static void GetUIElementTranslation(GameObject dataObject, Action<bool> result, bool useIndicator = True, bool onlyCache = False, Func<bool> isCurrent) { throw new System.NotImplementedException(); }

		// RVA: 0x49C87A8 Offset: 0x49C87A8 VA: 0x49C87A8
		private static void SetNewData(GameObject dataObject, List<CandyText> textElements, List<TranslationEntry> newEntries) { throw new System.NotImplementedException(); }


		// RVA: 0x49C89B8 Offset: 0x49C89B8 VA: 0x49C89B8
		public static void GetScenarioMinigameTextRegistryTranslation(ScenarioMinigameTextRegistry registry, Action<bool> result) { throw new System.NotImplementedException(); }


		// RVA: 0x49C8D1C Offset: 0x49C8D1C VA: 0x49C8D1C
		public static void GetScenarioTranslation(Scenario dataObject, Action<bool> result, Func<bool> isCurrent) { throw new System.NotImplementedException(); }


		// RVA: 0x49CCDD4 Offset: 0x49CCDD4 VA: 0x49CCDD4
		public static string GetTranslationOrOriginal(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x49CCEDC Offset: 0x49CCEDC VA: 0x49CCEDC
		public static string[] GetTranslationOrOriginal(string[] list) { throw new System.NotImplementedException(); }


		// RVA: 0x49CB118 Offset: 0x49CB118 VA: 0x49CB118
		private static void SetNewData(Scenario dataObject) { throw new System.NotImplementedException(); }


		// RVA: 0x49CD19C Offset: 0x49CD19C VA: 0x49CD19C
		public static void TranslateListRoot(List list, bool recursive, Action onComplete, Func<bool> isCurrent) { throw new System.NotImplementedException(); }


		// RVA: 0x49CD5EC Offset: 0x49CD5EC VA: 0x49CD5EC
		private static void GetItemsFromListItem(List sourceList, bool recursive, List<string> targetList) { throw new System.NotImplementedException(); }


		// RVA: 0x49CDB60 Offset: 0x49CDB60 VA: 0x49CDB60
		private static void RepopulateListItems(List sourceList) { throw new System.NotImplementedException(); }


		// RVA: 0x49CDF58 Offset: 0x49CDF58 VA: 0x49CDF58
		public static void PopulateList(List list) { throw new System.NotImplementedException(); }


		// RVA: 0x49CE01C Offset: 0x49CE01C VA: 0x49CE01C
		public static void GetTranslationConfig() { throw new System.NotImplementedException(); }


		// RVA: 0x49CE6A0 Offset: 0x49CE6A0 VA: 0x49CE6A0
		public static void OpenTranslationConfig(bool showSystem = False, string overrideSelectedLanguage = "", string overrideSelectedSystem = "", bool isFTUE = False, bool trackPreferredLanguageConfirmation = False) { throw new System.NotImplementedException(); }

		// RVA: 0x49CEB10 Offset: 0x49CEB10 VA: 0x49CEB10
		public static void LoadDomain(string domainName) { throw new System.NotImplementedException(); }


		// RVA: 0x49CEC2C Offset: 0x49CEC2C VA: 0x49CEC2C
		public static void ClearRecoveryNotice(bool preservePending = False) { throw new System.NotImplementedException(); }

		// RVA: 0x49CECEC Offset: 0x49CECEC VA: 0x49CECEC
		private static void QueueRecoveryNotice(bool offline) { throw new System.NotImplementedException(); }


		// RVA: 0x49CED84 Offset: 0x49CED84 VA: 0x49CED84
		private static bool CanPresentRecoveryNotice(bool offline) { throw new System.NotImplementedException(); }


		// RVA: 0x49CEEC0 Offset: 0x49CEEC0 VA: 0x49CEEC0
		public static void InitializeRecovery() { throw new System.NotImplementedException(); }


		// RVA: 0x49CF0D4 Offset: 0x49CF0D4 VA: 0x49CF0D4
		public static void TickRecoveryPresentation() { throw new System.NotImplementedException(); }


		// RVA: 0x49CF598 Offset: 0x49CF598 VA: 0x49CF598
		public static bool IsUserAllowedToUseTranslations() { throw new System.NotImplementedException(); }


		// RVA: 0x49CF654 Offset: 0x49CF654 VA: 0x49CF654
		public static void TryAddTranslation(string originalText, string translatedText) { throw new System.NotImplementedException(); }


		// RVA: 0x49CF750 Offset: 0x49CF750 VA: 0x49CF750
		public static void TickTranslationButton() { throw new System.NotImplementedException(); }


		// RVA: 0x49CF9B0 Offset: 0x49CF9B0 VA: 0x49CF9B0
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x49CF9B8 Offset: 0x49CF9B8 VA: 0x49CF9B8
		private static void .cctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x49CDA5C Offset: 0x49CDA5C VA: 0x49CDA5C
		internal static void <GetItemsFromListItem>g__AddNewItem|25_0(string text, ref TranslationController.<>c__DisplayClass25_0 ) { throw new System.NotImplementedException(); }
	}

}
