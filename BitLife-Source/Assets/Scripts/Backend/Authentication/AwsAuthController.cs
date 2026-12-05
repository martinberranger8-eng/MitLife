namespace Backend.Authentication
{
	public class AwsAuthController : IAuthentication // TypeDefIndex: 9737
	{
		// Fields
		[CompilerGenerated]
		private static Action <OnSessionExpired>k__BackingField; // 0x0
		[CompilerGenerated]
		private Action<GetResponseData> <OnLoginSuccess>k__BackingField; // 0x10
		[CompilerGenerated]
		private Action <OnLoginFailed>k__BackingField; // 0x18
		[CompilerGenerated]
		private Action <OnLoginExpired>k__BackingField; // 0x20
		[CompilerGenerated]
		private Action <OnLogout>k__BackingField; // 0x28
		[CompilerGenerated]
		private Action <OnLoginAtStart>k__BackingField; // 0x30
		private bool _initialized; // 0x38
		private string _awsPlayerId; // 0x40
		private string _sessionTicket; // 0x48
		private ConfigDataModel _aws; // 0x50
		private bool _inLoginTransit; // 0x58
		private bool _isLoggedIn; // 0x59
		private string _userGuid; // 0x60
		private bool _isBanned; // 0x68

		// Properties
		public static Action OnSessionExpired { get; set; }
		public Action<GetResponseData> OnLoginSuccess { get; set; }
		public Action OnLoginFailed { get; set; }
		public Action OnLoginExpired { get; set; }
		public Action OnLogout { get; set; }
		public Action OnLoginAtStart { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4B81200 Offset: 0x4B81200 VA: 0x4B81200
		public static Action get_OnSessionExpired() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B8124C Offset: 0x4B8124C VA: 0x4B8124C
		public static void set_OnSessionExpired(Action value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B812A4 Offset: 0x4B812A4 VA: 0x4B812A4 Slot: 11
		public Action<GetResponseData> get_OnLoginSuccess() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B812AC Offset: 0x4B812AC VA: 0x4B812AC Slot: 12
		public void set_OnLoginSuccess(Action<GetResponseData> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B812B4 Offset: 0x4B812B4 VA: 0x4B812B4 Slot: 13
		public Action get_OnLoginFailed() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B812BC Offset: 0x4B812BC VA: 0x4B812BC Slot: 14
		public void set_OnLoginFailed(Action value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B812C4 Offset: 0x4B812C4 VA: 0x4B812C4 Slot: 15
		public Action get_OnLoginExpired() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B812CC Offset: 0x4B812CC VA: 0x4B812CC Slot: 16
		public void set_OnLoginExpired(Action value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B812D4 Offset: 0x4B812D4 VA: 0x4B812D4 Slot: 17
		public Action get_OnLogout() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B812DC Offset: 0x4B812DC VA: 0x4B812DC Slot: 18
		public void set_OnLogout(Action value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B812E4 Offset: 0x4B812E4 VA: 0x4B812E4 Slot: 19
		public Action get_OnLoginAtStart() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B812EC Offset: 0x4B812EC VA: 0x4B812EC Slot: 20
		public void set_OnLoginAtStart(Action value) { throw new System.NotImplementedException(); }


		// RVA: 0x4B812F4 Offset: 0x4B812F4 VA: 0x4B812F4 Slot: 4
		public string GetUserId() { throw new System.NotImplementedException(); }


		// RVA: 0x4B812FC Offset: 0x4B812FC VA: 0x4B812FC Slot: 5
		public string GetUserGuid() { throw new System.NotImplementedException(); }


		// RVA: 0x4B81304 Offset: 0x4B81304 VA: 0x4B81304 Slot: 6
		public void Init() { throw new System.NotImplementedException(); }


		// RVA: 0x4B81478 Offset: 0x4B81478 VA: 0x4B81478 Slot: 7
		public void Login(bool isFirstTime, AuthDataModel dataModel, ILoginMethod loginMethod) { throw new System.NotImplementedException(); }


		// RVA: 0x4B81694 Offset: 0x4B81694 VA: 0x4B81694
		private void RecoverAndUpdateEmail(AuthDataModel dataModel, GetResponseData response) { throw new System.NotImplementedException(); }


		// RVA: 0x4B81810 Offset: 0x4B81810 VA: 0x4B81810 Slot: 8
		public void Logout() { throw new System.NotImplementedException(); }


		// RVA: 0x4B81C68 Offset: 0x4B81C68 VA: 0x4B81C68 Slot: 22
		public void FailedLogin() { throw new System.NotImplementedException(); }


		// RVA: 0x4B81C70 Offset: 0x4B81C70 VA: 0x4B81C70 Slot: 23
		public void ResetCredentials() { throw new System.NotImplementedException(); }


		// RVA: 0x4B81A18 Offset: 0x4B81A18 VA: 0x4B81A18
		private void DeleteMonetizationData() { throw new System.NotImplementedException(); }


		// RVA: 0x4B81C94 Offset: 0x4B81C94 VA: 0x4B81C94 Slot: 10
		public LoginStatus GetLoginState() { throw new System.NotImplementedException(); }


		// RVA: 0x4B81BD0 Offset: 0x4B81BD0 VA: 0x4B81BD0 Slot: 25
		public void SetLoginAtStart(bool active) { throw new System.NotImplementedException(); }


		// RVA: 0x4B81CB8 Offset: 0x4B81CB8 VA: 0x4B81CB8 Slot: 26
		public bool IsBanned() { throw new System.NotImplementedException(); }


		// RVA: 0x4B81CC0 Offset: 0x4B81CC0 VA: 0x4B81CC0 Slot: 21
		public void UpdateSlotsData(ILoginMethod loginMethod, PlayerData data, Action<bool> callback) { throw new System.NotImplementedException(); }


		// RVA: 0x4B81FDC Offset: 0x4B81FDC VA: 0x4B81FDC Slot: 9
		public ConfigDataModel GetAwsConfig() { throw new System.NotImplementedException(); }


		// RVA: 0x4B81D94 Offset: 0x4B81D94 VA: 0x4B81D94
		private void ClientSavePlayerData(ILoginMethod loginMethod, PlayerData data, Action<bool> callback) { throw new System.NotImplementedException(); }


		// RVA: 0x4B8204C Offset: 0x4B8204C VA: 0x4B8204C Slot: 24
		public void GetUserProfileData(ILoginMethod loginMethod, Action<GetResponseData> callback) { throw new System.NotImplementedException(); }


		// RVA: 0x4B82180 Offset: 0x4B82180 VA: 0x4B82180
		public void .ctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B82188 Offset: 0x4B82188 VA: 0x4B82188
		private void <Init>b__34_0() { throw new System.NotImplementedException(); }

	}

}
