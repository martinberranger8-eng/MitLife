namespace Backend.Authentication
{
	public class LoginWithAppleCognito : ILoginMethod // TypeDefIndex: 9775
	{
		// Fields
		private Action<LoginResponseModel> _callback; // 0x10
		private ImmutableCredentials _credentials; // 0x18
		private string _userId; // 0x20
		private DateTime _sessionStartTime; // 0x28
		public static string appleJwtToken; // 0x0
		private CognitoAWSCredentials _cognitoCredentials; // 0x30
		private readonly string _identityPool; // 0x38
		private string _refreshToken; // 0x40
		private bool _isFirstTime; // 0x48
		private AuthDataModel _data; // 0x50
		private readonly Nullable<bool> _isMarketingChecked; // 0x58
		private readonly bool _mergeCurrentGuest; // 0x5A
		private readonly string _guestUserGuid; // 0x60
		private readonly string _guestUserId; // 0x68
		private Nullable<DateTime> _dateLastLogin; // 0x70
		private string _userName; // 0x80

		// Methods

		// RVA: 0x4B88C58 Offset: 0x4B88C58 VA: 0x4B88C58
		public void .ctor(Nullable<bool> isMarketingChecked) { throw new System.NotImplementedException(); }

		// RVA: 0x4B88D64 Offset: 0x4B88D64 VA: 0x4B88D64
		public void .ctor(Nullable<bool> isMarketingChecked, bool mergeCurrentGuest, string guestUserGuid, string guestUserId) { throw new System.NotImplementedException(); }

		// RVA: 0x4B88E80 Offset: 0x4B88E80 VA: 0x4B88E80 Slot: 6
		public void Login(bool isFirstTime, string userName, AuthDataModel data, Action<LoginResponseModel> callback) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(LoginWithAppleCognito.<RefreshToken>d__19))]
		// RVA: 0x4B88F80 Offset: 0x4B88F80 VA: 0x4B88F80 Slot: 4
		public Task<ImmutableCredentials> RefreshToken() { throw new System.NotImplementedException(); }

		// RVA: 0x4B8907C Offset: 0x4B8907C VA: 0x4B8907C
		private bool ShouldRefresh() { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(LoginWithAppleCognito.<GetCredentials>d__21))]
		// RVA: 0x4B891FC Offset: 0x4B891FC VA: 0x4B891FC Slot: 5
		public Task<ImmutableCredentials> GetCredentials() { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(LoginWithAppleCognito.<LoginWithApple>d__22))]
		// RVA: 0x4B892F4 Offset: 0x4B892F4 VA: 0x4B892F4
		private Task LoginWithApple() { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(LoginWithAppleCognito.<RefreshApple>d__23))]
		// RVA: 0x4B893C0 Offset: 0x4B893C0 VA: 0x4B893C0
		private Task<bool> RefreshApple(GetRefreshTokenResponse data) { throw new System.NotImplementedException(); }

		// RVA: 0x4B894C0 Offset: 0x4B894C0 VA: 0x4B894C0 Slot: 7
		public bool HasValidLoginData() { throw new System.NotImplementedException(); }

		// RVA: 0x4B894E8 Offset: 0x4B894E8 VA: 0x4B894E8 Slot: 8
		public void GetUserProfile(Action<LoginResponse, string, string> callback) { throw new System.NotImplementedException(); }

		// RVA: 0x4B895E0 Offset: 0x4B895E0 VA: 0x4B895E0 Slot: 9
		public string GetLoginMethodName() { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(LoginWithAppleCognito.<<Login>b__18_0>d))]
		[CompilerGenerated]
		// RVA: 0x4B89624 Offset: 0x4B89624 VA: 0x4B89624
		private Task <Login>b__18_0() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B896F0 Offset: 0x4B896F0 VA: 0x4B896F0
		private void <RefreshToken>b__19_0() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B89A48 Offset: 0x4B89A48 VA: 0x4B89A48
		private void <RefreshToken>b__19_1() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B89A60 Offset: 0x4B89A60 VA: 0x4B89A60
		private void <LoginWithApple>b__22_0() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B89AEC Offset: 0x4B89AEC VA: 0x4B89AEC
		private void <LoginWithApple>b__22_2() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B89B78 Offset: 0x4B89B78 VA: 0x4B89B78
		private void <LoginWithApple>b__22_3() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B89C04 Offset: 0x4B89C04 VA: 0x4B89C04
		private void <RefreshApple>b__23_0() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B89D04 Offset: 0x4B89D04 VA: 0x4B89D04
		private void <RefreshApple>b__23_1() { throw new System.NotImplementedException(); }
	}

}
