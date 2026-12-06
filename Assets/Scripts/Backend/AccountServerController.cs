namespace Backend
{
	public class AccountServerController : AccountServerControllerBase // TypeDefIndex: 9520
	{
		// Fields
		private static bool _isServerActive; // 0x0
		private static bool _accountIsDeleted; // 0x1
		[CompilerGenerated]
		private static Action<GetConfigResponse> <OnGameSettingsAvailable>k__BackingField; // 0x8
		[CompilerGenerated]
		private static Action <OnGameIsReady>k__BackingField; // 0x10
		[CompilerGenerated]
		private static Action <OnLoginSuccess>k__BackingField; // 0x18
		[CompilerGenerated]
		private static Action <OnLoginFailed>k__BackingField; // 0x20
		[CompilerGenerated]
		private static bool <InvalidGuestAccount>k__BackingField; // 0x28
		[CompilerGenerated]
		private static int <ForceBreakAccount>k__BackingField; // 0x2C

		// Properties
		public static Action<GetConfigResponse> OnGameSettingsAvailable { get; set; }
		public static Action OnGameIsReady { get; set; }
		public static Action OnLoginSuccess { get; set; }
		public static Action OnLoginFailed { get; set; }
		public static Action OnUnityUpdateTimer { get; set; }
		public static bool InvalidGuestAccount { get; set; }
		public static int ForceBreakAccount { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4B439E8 Offset: 0x4B439E8 VA: 0x4B439E8
		public static Action<GetConfigResponse> get_OnGameSettingsAvailable() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B43A34 Offset: 0x4B43A34 VA: 0x4B43A34
		public static void set_OnGameSettingsAvailable(Action<GetConfigResponse> value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B43A8C Offset: 0x4B43A8C VA: 0x4B43A8C
		public static Action get_OnGameIsReady() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B43AD8 Offset: 0x4B43AD8 VA: 0x4B43AD8
		public static void set_OnGameIsReady(Action value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B43B30 Offset: 0x4B43B30 VA: 0x4B43B30
		public static Action get_OnLoginSuccess() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B43B7C Offset: 0x4B43B7C VA: 0x4B43B7C
		public static void set_OnLoginSuccess(Action value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B43BD4 Offset: 0x4B43BD4 VA: 0x4B43BD4
		public static Action get_OnLoginFailed() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B43C20 Offset: 0x4B43C20 VA: 0x4B43C20
		public static void set_OnLoginFailed(Action value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B43C78 Offset: 0x4B43C78 VA: 0x4B43C78
		public static Action get_OnUnityUpdateTimer() { throw new System.NotImplementedException(); }

		// RVA: 0x4B43D3C Offset: 0x4B43D3C VA: 0x4B43D3C
		public static void set_OnUnityUpdateTimer(Action value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B43E10 Offset: 0x4B43E10 VA: 0x4B43E10
		public static bool get_InvalidGuestAccount() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B43E5C Offset: 0x4B43E5C VA: 0x4B43E5C
		public static void set_InvalidGuestAccount(bool value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B43EB4 Offset: 0x4B43EB4 VA: 0x4B43EB4
		public static int get_ForceBreakAccount() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B43F00 Offset: 0x4B43F00 VA: 0x4B43F00
		public static void set_ForceBreakAccount(int value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B43F58 Offset: 0x4B43F58 VA: 0x4B43F58
		public static bool TryGetUserId(out string userId) { throw new System.NotImplementedException(); }

		[RuntimeInitializeOnLoadMethod(0)]
		// RVA: 0x4B44034 Offset: 0x4B44034 VA: 0x4B44034
		public static void InitLive() { throw new System.NotImplementedException(); }

		// RVA: 0x4B446D4 Offset: 0x4B446D4 VA: 0x4B446D4
		private static void LeveServiceOnGameIsReady() { throw new System.NotImplementedException(); }

		// RVA: 0x4B4473C Offset: 0x4B4473C VA: 0x4B4473C
		public static bool IsActive() { throw new System.NotImplementedException(); }

		// RVA: 0x4B44808 Offset: 0x4B44808 VA: 0x4B44808
		public static void AddNewDataButton() { throw new System.NotImplementedException(); }

		// RVA: 0x4B448D0 Offset: 0x4B448D0 VA: 0x4B448D0
		public static void AppleLogin(Nullable<bool> isMarketingChecked) { throw new System.NotImplementedException(); }

		// RVA: 0x4B44D18 Offset: 0x4B44D18 VA: 0x4B44D18
		public static void GoogleLogin(Nullable<bool> isMarketingChecked) { throw new System.NotImplementedException(); }

		// RVA: 0x4B450C0 Offset: 0x4B450C0 VA: 0x4B450C0
		public static void GuestLogin() { throw new System.NotImplementedException(); }

		// RVA: 0x4B45410 Offset: 0x4B45410 VA: 0x4B45410
		public static void SetVisibleUI(bool visible) { throw new System.NotImplementedException(); }

		// RVA: 0x4B4549C Offset: 0x4B4549C VA: 0x4B4549C
		public static void ShowProfileScenario() { throw new System.NotImplementedException(); }

		// RVA: 0x4B4554C Offset: 0x4B4554C VA: 0x4B4554C
		public static LoginStatus GetLoginState() { throw new System.NotImplementedException(); }

		// RVA: 0x4B4568C Offset: 0x4B4568C VA: 0x4B4568C
		public static bool IsAccountDeleted() { throw new System.NotImplementedException(); }

		// RVA: 0x4B456D8 Offset: 0x4B456D8 VA: 0x4B456D8
		public static List<RemoteSlotModel> GetUserDataServiceData() { throw new System.NotImplementedException(); }

		// RVA: 0x4B437F8 Offset: 0x4B437F8 VA: 0x4B437F8
		public static string GetUserGuid() { throw new System.NotImplementedException(); }

		// RVA: 0x4B45764 Offset: 0x4B45764 VA: 0x4B45764
		public static void Logout() { throw new System.NotImplementedException(); }

		// RVA: 0x4B45B50 Offset: 0x4B45B50 VA: 0x4B45B50
		private static void MergeLogout() { throw new System.NotImplementedException(); }

		// RVA: 0x4B45C88 Offset: 0x4B45C88 VA: 0x4B45C88
		public static void SaveAllPurchases(Action<List<Product>> callback) { throw new System.NotImplementedException(); }

		// RVA: 0x4B45D18 Offset: 0x4B45D18 VA: 0x4B45D18
		public static void RestorePurchasesAndConsume(Action<int> callback) { throw new System.NotImplementedException(); }

		// RVA: 0x4B45E0C Offset: 0x4B45E0C VA: 0x4B45E0C
		public static void RestorePurchases(Action<List<TransactionItemModel>> callback) { throw new System.NotImplementedException(); }

		// RVA: 0x4B45E9C Offset: 0x4B45E9C VA: 0x4B45E9C
		public static void SaveReceipt(Product product) { throw new System.NotImplementedException(); }

		// RVA: 0x4B45F2C Offset: 0x4B45F2C VA: 0x4B45F2C
		public static bool SlotIsAvailable(int index) { throw new System.NotImplementedException(); }

		// RVA: 0x4B45FBC Offset: 0x4B45FBC VA: 0x4B45FBC
		public static Scenario ShowGoogleLoginCancelButton(bool show) { throw new System.NotImplementedException(); }

		// RVA: 0x4B46120 Offset: 0x4B46120 VA: 0x4B46120
		public static string GetLastProviderName() { throw new System.NotImplementedException(); }

		// RVA: 0x4B461F8 Offset: 0x4B461F8 VA: 0x4B461F8
		public static string GetProviderName(string fallback = "") { throw new System.NotImplementedException(); }

		// RVA: 0x4B46304 Offset: 0x4B46304 VA: 0x4B46304
		public static bool IsRemoteSlot(SaveSlot lLife) { throw new System.NotImplementedException(); }

		// RVA: 0x4B464B4 Offset: 0x4B464B4 VA: 0x4B464B4
		public static bool IsRemoteSlotData(SaveSlot lLife) { throw new System.NotImplementedException(); }

		// RVA: 0x4B4661C Offset: 0x4B4661C VA: 0x4B4661C
		public static bool IsRemoteSlotAvailable(SaveSlot lLife) { throw new System.NotImplementedException(); }

		// RVA: 0x4B4683C Offset: 0x4B4683C VA: 0x4B4683C
		public static void LoadRemoteLife(SaveSlot theSlot) { throw new System.NotImplementedException(); }

		// RVA: 0x4B46B9C Offset: 0x4B46B9C VA: 0x4B46B9C
		public static void DeleteSaveFile(SaveSlot theSlot) { throw new System.NotImplementedException(); }

		// RVA: 0x4B46C90 Offset: 0x4B46C90 VA: 0x4B46C90
		public static void SaveCurrentLife(Action<bool> action) { throw new System.NotImplementedException(); }

		// RVA: 0x4B46E54 Offset: 0x4B46E54 VA: 0x4B46E54
		public static bool CanSaveLife() { throw new System.NotImplementedException(); }

		// RVA: 0x4B46F38 Offset: 0x4B46F38 VA: 0x4B46F38
		public static void EnableUpdatesAfterNewDataWarning() { throw new System.NotImplementedException(); }

		// RVA: 0x4B47018 Offset: 0x4B47018 VA: 0x4B47018
		public static bool HasNewServerData() { throw new System.NotImplementedException(); }

		// RVA: 0x4B470FC Offset: 0x4B470FC VA: 0x4B470FC
		public static void ReloadData(Action<bool> action) { throw new System.NotImplementedException(); }

		// RVA: 0x4B4718C Offset: 0x4B4718C VA: 0x4B4718C
		public static ArrayList CheckForRemoteSlots(ArrayList lives) { throw new System.NotImplementedException(); }

		// RVA: 0x4B47F4C Offset: 0x4B47F4C VA: 0x4B47F4C
		private static void LiveServiceOnLoginSuccess(bool isNewAccount) { throw new System.NotImplementedException(); }

		// RVA: 0x4B45918 Offset: 0x4B45918 VA: 0x4B45918
		public static Dictionary<string, string> GetBackendTrackInformation() { throw new System.NotImplementedException(); }

		// RVA: 0x4B487FC Offset: 0x4B487FC VA: 0x4B487FC
		private static void LiveServiceOnLoginAtStart(AuthDataModel authData) { throw new System.NotImplementedException(); }

		// RVA: 0x4B48F8C Offset: 0x4B48F8C VA: 0x4B48F8C
		private static void LiveServiceOnLoginFailed(LoginErrorState state) { throw new System.NotImplementedException(); }

		// RVA: 0x4B49470 Offset: 0x4B49470 VA: 0x4B49470
		private static void CanDoGuestLogin(Action callback) { throw new System.NotImplementedException(); }

		// RVA: 0x4B49528 Offset: 0x4B49528 VA: 0x4B49528
		public static bool IsSystemBlockedForUpdate() { throw new System.NotImplementedException(); }

		// RVA: 0x4B48750 Offset: 0x4B48750 VA: 0x4B48750
		public static string GetUserCountry() { throw new System.NotImplementedException(); }

		// RVA: 0x4B495D8 Offset: 0x4B495D8 VA: 0x4B495D8
		public static string GetUserEmail() { throw new System.NotImplementedException(); }

		// RVA: 0x4B49618 Offset: 0x4B49618 VA: 0x4B49618
		public static void MarkSaveCurrentLife() { throw new System.NotImplementedException(); }

		// RVA: 0x4B44C68 Offset: 0x4B44C68 VA: 0x4B44C68
		public static bool IsGuestAccount() { throw new System.NotImplementedException(); }

		// RVA: 0x4B497B4 Offset: 0x4B497B4 VA: 0x4B497B4
		public static void ForceDisconnect() { throw new System.NotImplementedException(); }

		// RVA: 0x4B49834 Offset: 0x4B49834 VA: 0x4B49834
		public static void ResetCredentials() { throw new System.NotImplementedException(); }

		// RVA: 0x4B498B4 Offset: 0x4B498B4 VA: 0x4B498B4
		public static void StartAccountDeletion() { throw new System.NotImplementedException(); }

		// RVA: 0x4B499F4 Offset: 0x4B499F4 VA: 0x4B499F4
		public static bool ShowDeleteAccountButton() { throw new System.NotImplementedException(); }

		// RVA: 0x4B49ACC Offset: 0x4B49ACC VA: 0x4B49ACC
		public static GameSettings GetSettings() { throw new System.NotImplementedException(); }

		// RVA: 0x4B49BD4 Offset: 0x4B49BD4 VA: 0x4B49BD4
		public static Scenario DefaultErrorScenario() { throw new System.NotImplementedException(); }

		// RVA: 0x4B49D40 Offset: 0x4B49D40 VA: 0x4B49D40
		public static bool IsReceiptValidationDisabled() { throw new System.NotImplementedException(); }

		// RVA: 0x4B49FF0 Offset: 0x4B49FF0 VA: 0x4B49FF0
		public static string GetValidSeasonId(string activeSeasonId) { throw new System.NotImplementedException(); }

		// RVA: 0x4B4A288 Offset: 0x4B4A288 VA: 0x4B4A288
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
