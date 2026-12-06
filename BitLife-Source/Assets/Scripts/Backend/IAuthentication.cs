namespace Backend
{
	public interface IAuthentication // TypeDefIndex: 9579
	{
		// Properties
		public abstract Action<GetResponseData> OnLoginSuccess { get; set; }
		public abstract Action OnLoginFailed { get; set; }
		public abstract Action OnLoginExpired { get; set; }
		public abstract Action OnLogout { get; set; }
		public abstract Action OnLoginAtStart { get; set; }

		// Methods

		// RVA: -1 Offset: -1 Slot: 0
		public abstract string GetUserId();

		// RVA: -1 Offset: -1 Slot: 1
		public abstract string GetUserGuid();

		// RVA: -1 Offset: -1 Slot: 2
		public abstract void Init();

		// RVA: -1 Offset: -1 Slot: 3
		public abstract void Login(bool isFirstTime, AuthDataModel token, ILoginMethod loginMethod);

		// RVA: -1 Offset: -1 Slot: 4
		public abstract void Logout();

		// RVA: -1 Offset: -1 Slot: 5
		public abstract ConfigDataModel GetAwsConfig();

		// RVA: -1 Offset: -1 Slot: 6
		public abstract LoginStatus GetLoginState();

		// RVA: -1 Offset: -1 Slot: 7
		public abstract Action<GetResponseData> get_OnLoginSuccess();

		// RVA: -1 Offset: -1 Slot: 8
		public abstract void set_OnLoginSuccess(Action<GetResponseData> value);

		// RVA: -1 Offset: -1 Slot: 9
		public abstract Action get_OnLoginFailed();

		// RVA: -1 Offset: -1 Slot: 10
		public abstract void set_OnLoginFailed(Action value);

		// RVA: -1 Offset: -1 Slot: 11
		public abstract Action get_OnLoginExpired();

		// RVA: -1 Offset: -1 Slot: 12
		public abstract void set_OnLoginExpired(Action value);

		// RVA: -1 Offset: -1 Slot: 13
		public abstract Action get_OnLogout();

		// RVA: -1 Offset: -1 Slot: 14
		public abstract void set_OnLogout(Action value);

		// RVA: -1 Offset: -1 Slot: 15
		public abstract Action get_OnLoginAtStart();

		// RVA: -1 Offset: -1 Slot: 16
		public abstract void set_OnLoginAtStart(Action value);

		// RVA: -1 Offset: -1 Slot: 17
		public abstract void UpdateSlotsData(ILoginMethod loginMethod, PlayerData data, Action<bool> callback);

		// RVA: -1 Offset: -1 Slot: 18
		public abstract void FailedLogin();

		// RVA: -1 Offset: -1 Slot: 19
		public abstract void ResetCredentials();

		// RVA: -1 Offset: -1 Slot: 20
		public abstract void GetUserProfileData(ILoginMethod loginMethod, Action<GetResponseData> callback);

		// RVA: -1 Offset: -1 Slot: 21
		public abstract void SetLoginAtStart(bool b);

		// RVA: -1 Offset: -1 Slot: 22
		public abstract bool IsBanned();
	}

}
