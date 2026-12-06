namespace Backend.Authentication
{
	public class LoginGuestCognito : ILoginMethod // TypeDefIndex: 9760
	{
		// Fields
		private Action<LoginResponseModel> _callback; // 0x10
		private string _userId; // 0x18
		private DateTime _sessionStartTime; // 0x20
		private AmazonCognitoIdentityClient _cognitoCredentials; // 0x28
		private bool _isFirstTime; // 0x30
		private AuthDataModel _data; // 0x38
		private readonly string _deviceId; // 0x40
		private ImmutableCredentials _credentials; // 0x48
		private int _refreshCount; // 0x50
		private bool _deviceIdReady; // 0x54
		private bool _isLoginProcess; // 0x55
		private string _userName; // 0x58

		// Methods

		// RVA: 0x4B84CA0 Offset: 0x4B84CA0 VA: 0x4B84CA0
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4B84DD0 Offset: 0x4B84DD0 VA: 0x4B84DD0 Slot: 6
		public void Login(bool isFirstTime, string userName, AuthDataModel data, Action<LoginResponseModel> callback) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(LoginGuestCognito.<RefreshToken>d__14))]
		// RVA: 0x4B84EE8 Offset: 0x4B84EE8 VA: 0x4B84EE8 Slot: 4
		public Task<ImmutableCredentials> RefreshToken() { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(LoginGuestCognito.<TryRegenerateCredential>d__15))]
		// RVA: 0x4B84FE4 Offset: 0x4B84FE4 VA: 0x4B84FE4
		private Task<ImmutableCredentials> TryRegenerateCredential() { throw new System.NotImplementedException(); }

		// RVA: 0x4B850E0 Offset: 0x4B850E0 VA: 0x4B850E0
		private bool ShouldRefresh() { throw new System.NotImplementedException(); }

		// RVA: 0x4B852F0 Offset: 0x4B852F0 VA: 0x4B852F0
		private bool HasValidCredentials() { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(LoginGuestCognito.<GetCredentials>d__18))]
		// RVA: 0x4B85478 Offset: 0x4B85478 VA: 0x4B85478 Slot: 5
		public Task<ImmutableCredentials> GetCredentials() { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(LoginGuestCognito.<LoginGuest>d__19))]
		// RVA: 0x4B85574 Offset: 0x4B85574 VA: 0x4B85574
		private Task<ValueTuple<bool, string>> LoginGuest() { throw new System.NotImplementedException(); }

		// RVA: 0x4B8566C Offset: 0x4B8566C VA: 0x4B8566C Slot: 7
		public bool HasValidLoginData() { throw new System.NotImplementedException(); }

		// RVA: 0x4B85674 Offset: 0x4B85674 VA: 0x4B85674 Slot: 8
		public void GetUserProfile(Action<LoginResponse, string, string> callback) { throw new System.NotImplementedException(); }

		// RVA: 0x4B85678 Offset: 0x4B85678 VA: 0x4B85678 Slot: 9
		public string GetLoginMethodName() { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(LoginGuestCognito.<RefreshTokenWithServer>d__23))]
		// RVA: 0x4B856BC Offset: 0x4B856BC VA: 0x4B856BC
		private Task<bool> RefreshTokenWithServer() { throw new System.NotImplementedException(); }

		// RVA: 0x4B857B4 Offset: 0x4B857B4 VA: 0x4B857B4
		private bool IsValidToken(string dataJwtToken, string userId) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(LoginGuestCognito.<<Login>b__13_0>d))]
		[CompilerGenerated]
		// RVA: 0x4B85854 Offset: 0x4B85854 VA: 0x4B85854
		private Task <Login>b__13_0() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B85920 Offset: 0x4B85920 VA: 0x4B85920
		private void <Login>b__13_1() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B859C8 Offset: 0x4B859C8 VA: 0x4B859C8
		private void <Login>b__13_2() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B85A70 Offset: 0x4B85A70 VA: 0x4B85A70
		private void <Login>b__13_3() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B85B94 Offset: 0x4B85B94 VA: 0x4B85B94
		private void <Login>b__13_4() { throw new System.NotImplementedException(); }
	}

}
