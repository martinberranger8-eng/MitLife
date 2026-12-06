namespace Backend.Aws
{
	public class AwsApi // TypeDefIndex: 9891
	{
		// Fields
		public static RegionEndpoint Region; // 0x0
		private static readonly string region; // 0x8
		private static readonly string service; // 0x10
		private static SettingsService _settings; // 0x18
		private static ILoginMethod _login; // 0x20
		private static bool _telemetryActive; // 0x28
		private const string DevMode = "production";
		private static readonly HttpClient SharedClient; // 0x30
		private const int AccountRequestTimeoutSeconds = 25;
		[CompilerGenerated]
		private static string <VersionNumber>k__BackingField; // 0x38
		[CompilerGenerated]
		private static string <IDFV>k__BackingField; // 0x40
		private static AwsWrappedSettings _wrappedSettings; // 0x48

		// Properties
		public static string VersionNumber { get; set; }
		public static string IDFV { get; set; }

		// Methods

		[AsyncStateMachine(typeof(AwsApi.<GetConfigRequest>d__7))]
		// RVA: 0x4B943F4 Offset: 0x4B943F4 VA: 0x4B943F4
		public static Task<ValueTuple<string, bool>> GetConfigRequest(string version) { throw new System.NotImplementedException(); }

		// RVA: 0x4B944F0 Offset: 0x4B944F0 VA: 0x4B944F0
		public static void SetAwsKeys(string awsc, ConfigDataModel dataModel) { throw new System.NotImplementedException(); }

		// RVA: 0x4B94594 Offset: 0x4B94594 VA: 0x4B94594
		public static void SetAwsLogin(ILoginMethod login) { throw new System.NotImplementedException(); }

		// RVA: 0x4B94620 Offset: 0x4B94620 VA: 0x4B94620
		public static ConfigDataModel GetConfig() { throw new System.NotImplementedException(); }

		// RVA: 0x4B946AC Offset: 0x4B946AC VA: 0x4B946AC
		private static string PlatformHeader() { throw new System.NotImplementedException(); }

		// RVA: 0x4B9471C Offset: 0x4B9471C VA: 0x4B9471C
		private static HttpClient CreateDefault() { throw new System.NotImplementedException(); }

		// RVA: 0x4B948D0 Offset: 0x4B948D0 VA: 0x4B948D0
		private static HttpRequestMessage CreateRequest(HttpMethod method, string url, HttpContent content) { throw new System.NotImplementedException(); }

		// RVA: 0x4B94A64 Offset: 0x4B94A64 VA: 0x4B94A64
		public static UnityWebRequest CreateDefaultGet(string url, Dictionary<string, string> headers) { throw new System.NotImplementedException(); }

		// RVA: 0x4B94CA0 Offset: 0x4B94CA0 VA: 0x4B94CA0
		private static UnityWebRequest CreateDefaultPut(string url, byte[] bodyData, Dictionary<string, string> headers) { throw new System.NotImplementedException(); }

		// RVA: 0x4B94EE4 Offset: 0x4B94EE4 VA: 0x4B94EE4
		private static UnityWebRequest CreateDefaultPost(string url, string bodyData, Dictionary<string, string> headers) { throw new System.NotImplementedException(); }

		// RVA: 0x4B95260 Offset: 0x4B95260 VA: 0x4B95260
		public static void SetTelemetryActive(bool active) { throw new System.NotImplementedException(); }

		// RVA: 0x4B864EC Offset: 0x4B864EC VA: 0x4B864EC
		public static void TrackErrorEvent(Exception ex, string awsId) { throw new System.NotImplementedException(); }

		// RVA: 0x4B89838 Offset: 0x4B89838 VA: 0x4B89838
		public static void TrackErrorEvent(Exception ex, string extra, string awsId) { throw new System.NotImplementedException(); }

		// RVA: 0x4B9535C Offset: 0x4B9535C VA: 0x4B9535C
		public static void GetAllPurchases(string userId, Action<List<TransactionItemModel>> callback) { throw new System.NotImplementedException(); }

		// RVA: 0x4B9544C Offset: 0x4B9544C VA: 0x4B9544C
		public static void PutAllPurchases(string userId, List<Product> products, Action<bool> callback) { throw new System.NotImplementedException(); }

		// RVA: 0x4B959E0 Offset: 0x4B959E0 VA: 0x4B959E0
		public static void PutPurchase(string userId, ProductModel product, bool isPurchase, Action<bool> callback) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(AwsApi.<PutReceiptsCall>d__24))]
		// RVA: 0x4B95C54 Offset: 0x4B95C54 VA: 0x4B95C54
		public static Task<ValueTuple<bool, string>> PutReceiptsCall(PutAllReceiptsRequest request, bool isPurchase) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(AwsApi.<GetUserReceiptsCall>d__25))]
		// RVA: 0x4B95D5C Offset: 0x4B95D5C VA: 0x4B95D5C
		private static Task<ValueTuple<string, bool>> GetUserReceiptsCall(string userId, string method = "", string id = "") { throw new System.NotImplementedException(); }

		// RVA: 0x4B95E58 Offset: 0x4B95E58 VA: 0x4B95E58
		public static string GetGoogleTransactionId(Product product) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(AwsApi.<GetFileRequest>d__27))]
		// RVA: 0x4B95F40 Offset: 0x4B95F40 VA: 0x4B95F40
		public static Task<HttpResponseMessage> GetFileRequest(string fileName) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(AwsApi.<GetFileRequest>d__28))]
		// RVA: 0x4B96038 Offset: 0x4B96038 VA: 0x4B96038
		public static Task<HttpResponseMessage> GetFileRequest(string feature, string fileName) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(AwsApi.<PutFileRequest>d__29))]
		// RVA: 0x4B9613C Offset: 0x4B9613C VA: 0x4B9613C
		public static Task<HttpResponseMessage> PutFileRequest(HttpContent content, string fileName) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(AwsApi.<PutFileRequest>d__30))]
		// RVA: 0x4B96240 Offset: 0x4B96240 VA: 0x4B96240
		public static Task<HttpResponseMessage> PutFileRequest(string feature, HttpContent content, string fileName) { throw new System.NotImplementedException(); }

		// RVA: 0x4B96350 Offset: 0x4B96350 VA: 0x4B96350
		public static void SendAccountRequest(string method, string path, string body, Func<bool> isCurrent, Action<ApiResult> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B9643C Offset: 0x4B9643C VA: 0x4B9643C
		private static void SendSignedAccountRequest(string baseUrl, string method, string path, string body, Func<bool> isCurrent, Action<ApiResult> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B965D4 Offset: 0x4B965D4 VA: 0x4B965D4
		private static void Send(string method, string url, string body, Dictionary<string, string> headers, Func<bool> isCurrent, Action<ApiResult> result) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B969D8 Offset: 0x4B969D8 VA: 0x4B969D8
		public static string get_VersionNumber() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B96A54 Offset: 0x4B96A54 VA: 0x4B96A54
		public static void set_VersionNumber(string value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B96AE0 Offset: 0x4B96AE0 VA: 0x4B96AE0
		public static string get_IDFV() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B96B5C Offset: 0x4B96B5C VA: 0x4B96B5C
		public static void set_IDFV(string value) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(AwsApi.<GetUserSlotsCall>d__43))]
		// RVA: 0x4B96BE8 Offset: 0x4B96BE8 VA: 0x4B96BE8
		private static Task<ValueTuple<string, bool>> GetUserSlotsCall(string method, Dictionary<string, string> headers, ImmutableCredentials optionalCredentials) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(AwsApi.<GetRequest>d__44))]
		// RVA: 0x4B875E0 Offset: 0x4B875E0 VA: 0x4B875E0
		public static Task<ValueTuple<string, bool>> GetRequest(string userId, string userName, ImmutableCredentials credentials) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(AwsApi.<GetRequest>d__45))]
		// RVA: 0x4B8B19C Offset: 0x4B8B19C VA: 0x4B8B19C
		public static Task<ValueTuple<string, bool>> GetRequest(string userId, string userName, Nullable<bool> isMarketingChecked, bool mergeCurrentGuest = False, string guestUserGuid = "", string guestUserId = "", ImmutableCredentials credentials) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(AwsApi.<PutUserEmail>d__46))]
		// RVA: 0x4B82CE8 Offset: 0x4B82CE8 VA: 0x4B82CE8
		public static Task<HttpResponseMessage> PutUserEmail(PutEmailRequest data) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(AwsApi.<PutAccountDelete>d__47))]
		// RVA: 0x4B96CF8 Offset: 0x4B96CF8 VA: 0x4B96CF8
		public static Task<bool> PutAccountDelete(PutEmailRequest data) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(AwsApi.<PostUserSlots>d__48))]
		// RVA: 0x4B834DC Offset: 0x4B834DC VA: 0x4B834DC
		public static Task<HttpResponseMessage> PostUserSlots(PostSlotsRequest data) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(AwsApi.<RefreshTokenCall>d__49))]
		// RVA: 0x4B96DF0 Offset: 0x4B96DF0 VA: 0x4B96DF0
		private static Task<string> RefreshTokenCall(string token, string service, string serviceType, string uri = "") { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(AwsApi.<GetAppleToken>d__50))]
		// RVA: 0x4B92CA0 Offset: 0x4B92CA0 VA: 0x4B92CA0
		public static Task<string> GetAppleToken(string authCode) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(AwsApi.<GetDeviceIdToken>d__51))]
		// RVA: 0x4B8848C Offset: 0x4B8848C VA: 0x4B8848C
		public static Task<string> GetDeviceIdToken(string deviceId) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(AwsApi.<GetAppleRefreshToken>d__52))]
		// RVA: 0x4B8A394 Offset: 0x4B8A394 VA: 0x4B8A394
		public static Task<string> GetAppleRefreshToken(string refreshToken) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(AwsApi.<GetGoogleToken>d__53))]
		// RVA: 0x4B96F0C Offset: 0x4B96F0C VA: 0x4B96F0C
		public static Task<string> GetGoogleToken(string authCode, string uri) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(AwsApi.<GetGoogleRefreshToken>d__54))]
		// RVA: 0x4B97010 Offset: 0x4B97010 VA: 0x4B97010
		public static Task<string> GetGoogleRefreshToken(string refreshToken) { throw new System.NotImplementedException(); }

		// RVA: 0x4B97108 Offset: 0x4B97108 VA: 0x4B97108
		public static void GetRibbons(Func<bool> isCurrent, Action<ApiResult> result, string configuration) { throw new System.NotImplementedException(); }

		// RVA: 0x4B974D8 Offset: 0x4B974D8 VA: 0x4B974D8
		public static void PostRibbonExperience(string requestId, string ribbonId, int experience, string unlockedRibbonId, Func<bool> isCurrent, Action<ApiResult> result, string configuration) { throw new System.NotImplementedException(); }

		// RVA: 0x4B97598 Offset: 0x4B97598 VA: 0x4B97598
		public static void MigrateLegacyRibbons(string requestId, string[] unlockedRibbonIds, Func<bool> isCurrent, Action<ApiResult> result, string configuration) { throw new System.NotImplementedException(); }

		// RVA: 0x4B97640 Offset: 0x4B97640 VA: 0x4B97640
		public static void ClaimRibbonReward(string rewardId, string requestId, Func<bool> isCurrent, Action<ApiResult> result, string configuration) { throw new System.NotImplementedException(); }

		// RVA: 0x4B97194 Offset: 0x4B97194 VA: 0x4B97194
		public static void SendRibbonRequest(ApiRequest request, Func<bool> isCurrent, Action<ApiResult> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B97744 Offset: 0x4B97744 VA: 0x4B97744
		private static bool IsDebugRibbonRoute(string path) { throw new System.NotImplementedException(); }

		// RVA: 0x4B9774C Offset: 0x4B9774C VA: 0x4B9774C
		public static void GetSeasonData(string seasonId, bool needsMyStuffLoading, Action<ValueTuple<string, bool>> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B97888 Offset: 0x4B97888 VA: 0x4B97888
		public static void GetNarrativeContent(string url, Action<ValueTuple<string, bool>> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B979BC Offset: 0x4B979BC VA: 0x4B979BC
		public static void CompleteCommunityGoal(string seasonId, string objectiveId, Action<bool> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B97AF8 Offset: 0x4B97AF8 VA: 0x4B97AF8
		public static void SaveSeasonPlayerData(string seasonId, string data, Action<bool> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B97C34 Offset: 0x4B97C34 VA: 0x4B97C34
		public static void PurchaseSeasonProduct(string seasonId, string productId, int quantity, Action<string> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B97D80 Offset: 0x4B97D80 VA: 0x4B97D80
		public static void RedeemTrackItem(string seasonId, string redeemId, bool isPremium, Action<string> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B97ECC Offset: 0x4B97ECC VA: 0x4B97ECC
		public static void ReturnDailyReward(Action<DailyApiResult> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B98154 Offset: 0x4B98154 VA: 0x4B98154
		public static void GetDailyRewardState(Action<DailyApiResult> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B98208 Offset: 0x4B98208 VA: 0x4B98208
		public static void ClaimDailyRewards(string requestId, int stateVersion, Action<DailyApiResult> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B98330 Offset: 0x4B98330 VA: 0x4B98330
		public static void RedeemDailyLife(string lifeId, Action<DailyApiResult> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B98448 Offset: 0x4B98448 VA: 0x4B98448
		public static void PurchaseDailyMarketplaceOffer(string offerId, Action<DailyApiResult> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B984B8 Offset: 0x4B984B8 VA: 0x4B984B8
		public static void PurchaseDailyMarketplaceOffer(string offerId, string catalogId, int expectedPrice, Action<DailyApiResult> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B98628 Offset: 0x4B98628 VA: 0x4B98628
		public static void PurchaseDailyTimeMachine(string requestId, string lifeId, int years, int expectedPrice, Action<DailyApiResult> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B97F80 Offset: 0x4B97F80 VA: 0x4B97F80
		private static void SendDailyRequest(string method, string path, string body, Action<DailyApiResult> result, Nullable<int> debugMinutesOverride) { throw new System.NotImplementedException(); }

		// RVA: 0x4B98768 Offset: 0x4B98768 VA: 0x4B98768
		private static ValueTuple<string, string> ConfigureDailyRequest(string method, string path, string body, string configuration) { throw new System.NotImplementedException(); }

		// RVA: 0x4B989A4 Offset: 0x4B989A4 VA: 0x4B989A4
		public static void AddCurrentStreak(Action<string> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B98ACC Offset: 0x4B98ACC VA: 0x4B98ACC
		public static void SetSeasonsBattlePass(string seasonId, Action<bool> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B98C00 Offset: 0x4B98C00 VA: 0x4B98C00
		public static void DebugSeasons(string seasonId, string commandString, Action<bool> result) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(AwsApi.<GetItemsFromStorage>d__79))]
		// RVA: 0x4B98D3C Offset: 0x4B98D3C VA: 0x4B98D3C
		public static Task<ValueTuple<string, bool>> GetItemsFromStorage(string gameVersion) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(AwsApi.<UseItemFromStorage>d__80))]
		// RVA: 0x4B98E38 Offset: 0x4B98E38 VA: 0x4B98E38
		public static Task<bool> UseItemFromStorage(string itemId) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(AwsApi.<RedeemItem>d__81))]
		// RVA: 0x4B98F30 Offset: 0x4B98F30 VA: 0x4B98F30
		public static Task<ValueTuple<bool, string>> RedeemItem(string itemId, string transactionId) { throw new System.NotImplementedException(); }

		// RVA: 0x4B99038 Offset: 0x4B99038 VA: 0x4B99038
		public static void GetTranslation(string url, string jsonPayload, Action<string, HttpStatusCode> callback, CancellationToken cancellationToken, int timeoutSeconds = 15) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(AwsApi.<GetCheckoutUrl>d__83))]
		// RVA: 0x4B99140 Offset: 0x4B99140 VA: 0x4B99140
		public static Task<ValueTuple<string, bool>> GetCheckoutUrl(string offerAlias) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(AwsApi.<GetCatalog>d__84))]
		// RVA: 0x4B99240 Offset: 0x4B99240 VA: 0x4B99240
		public static Task GetCatalog(string userId, string catalogVersion, Action<ValueTuple<string, bool>> result) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(AwsApi.<SetRedeemed>d__85))]
		// RVA: 0x4B99320 Offset: 0x4B99320 VA: 0x4B99320
		public static Task<bool> SetRedeemed(string transactionId) { throw new System.NotImplementedException(); }

		// RVA: 0x4B99418 Offset: 0x4B99418 VA: 0x4B99418
		public static void SendUserStatsToBackend(string jsonData, Action<JObject, bool> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B99594 Offset: 0x4B99594 VA: 0x4B99594
		public static void CheckWrappedVideoStatus(string jsonData, Action<JObject, bool> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B994B8 Offset: 0x4B994B8 VA: 0x4B994B8
		private static void PostWrappedJsonToUrl(string method, string jsonData, Action<JObject, bool> result, string callerMemberName) { throw new System.NotImplementedException(); }

		// RVA: 0x4B99634 Offset: 0x4B99634 VA: 0x4B99634
		private static void PostJsonToUrl(string jsonData, string url, string apiKey, Action<JObject, bool> result, string callerMemberName) { throw new System.NotImplementedException(); }

		// RVA: 0x4B99738 Offset: 0x4B99738 VA: 0x4B99738
		private static JObject TrackErrorJObject(string reason) { throw new System.NotImplementedException(); }

		// RVA: 0x4B9993C Offset: 0x4B9993C VA: 0x4B9993C
		private static JObject FormatStatusReason(HttpResponseMessage response, string details) { throw new System.NotImplementedException(); }

		// RVA: 0x4B99878 Offset: 0x4B99878 VA: 0x4B99878
		private static JObject CreateReasonJObject(string reason) { throw new System.NotImplementedException(); }

		// RVA: 0x4B99B84 Offset: 0x4B99B84 VA: 0x4B99B84
		private static void InvokeOnMainThread(Action<JObject, bool> result, JObject jObject, bool success) { throw new System.NotImplementedException(); }

		[Conditional("CW_DEBUG")]
		// RVA: 0x4B99C68 Offset: 0x4B99C68 VA: 0x4B99C68
		private static void Log(string message) { throw new System.NotImplementedException(); }

		// RVA: 0x4B99CF0 Offset: 0x4B99CF0 VA: 0x4B99CF0
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4B99CF8 Offset: 0x4B99CF8 VA: 0x4B99CF8
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
