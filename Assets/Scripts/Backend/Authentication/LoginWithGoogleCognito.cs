namespace Backend.Authentication
{
	public class LoginWithGoogleCognito : ILoginMethod // TypeDefIndex: 9791
	{
		// Fields
		private Action<LoginResponseModel> _callback; // 0x10
		private string _userId; // 0x18
		private DateTime _sessionStartTime; // 0x20
		private string _googleJwtToken; // 0x28
		private CognitoAWSCredentials _cognitoCredentials; // 0x30
		private bool _isFirstTime; // 0x38
		private ImmutableCredentials _tempCredentials; // 0x40
		private readonly string _identityPool; // 0x48
		private AuthDataModel _data; // 0x50
		private readonly Nullable<bool> _isMarketingChecked; // 0x58
		private readonly bool _mergeCurrentGuest; // 0x5A
		private readonly string _guestUserGuid; // 0x60
		private readonly string _guestUserId; // 0x68
		private string _userName; // 0x70

		// Methods

		// RVA: 0x4B8D2FC Offset: 0x4B8D2FC VA: 0x4B8D2FC
		public void .ctor(Nullable<bool> isMarketingChecked) { throw new System.NotImplementedException(); }

		// RVA: 0x4B8D408 Offset: 0x4B8D408 VA: 0x4B8D408
		public void .ctor(Nullable<bool> isMarketingChecked, bool mergeCurrentGuest, string guestUserGuid, string guestUserId) { throw new System.NotImplementedException(); }

		// RVA: 0x4B8D524 Offset: 0x4B8D524 VA: 0x4B8D524 Slot: 6
		public void Login(bool isFirstTime, string userName, AuthDataModel data, Action<LoginResponseModel> callback) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(LoginWithGoogleCognito.<RefreshToken>d__17))]
		// RVA: 0x4B8D808 Offset: 0x4B8D808 VA: 0x4B8D808 Slot: 4
		public Task<ImmutableCredentials> RefreshToken() { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(LoginWithGoogleCognito.<GetCredentials>d__18))]
		// RVA: 0x4B8D904 Offset: 0x4B8D904 VA: 0x4B8D904 Slot: 5
		public Task<ImmutableCredentials> GetCredentials() { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(LoginWithGoogleCognito.<LoginWithGoogle>d__19))]
		// RVA: 0x4B8D9FC Offset: 0x4B8D9FC VA: 0x4B8D9FC
		private Task LoginWithGoogle() { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(LoginWithGoogleCognito.<RefreshGoogleAwsLogin>d__20))]
		// RVA: 0x4B8DAC8 Offset: 0x4B8DAC8 VA: 0x4B8DAC8
		private Task RefreshGoogleAwsLogin() { throw new System.NotImplementedException(); }

		// RVA: 0x4B8DB94 Offset: 0x4B8DB94 VA: 0x4B8DB94 Slot: 7
		public bool HasValidLoginData() { throw new System.NotImplementedException(); }

		// RVA: 0x4B8DC8C Offset: 0x4B8DC8C VA: 0x4B8DC8C Slot: 8
		public void GetUserProfile(Action<LoginResponse, string, string> callback) { throw new System.NotImplementedException(); }

		// RVA: 0x4B8DF8C Offset: 0x4B8DF8C VA: 0x4B8DF8C Slot: 9
		public string GetLoginMethodName() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B8DFD0 Offset: 0x4B8DFD0 VA: 0x4B8DFD0
		private void <Login>b__16_0(GoogleAuthResponse response, int code) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B8E1B8 Offset: 0x4B8E1B8 VA: 0x4B8E1B8
		private void <Login>b__16_2() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B8E244 Offset: 0x4B8E244 VA: 0x4B8E244
		private void <Login>b__16_3() { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(LoginWithGoogleCognito.<<Login>b__16_4>d))]
		[CompilerGenerated]
		// RVA: 0x4B8E2D0 Offset: 0x4B8E2D0 VA: 0x4B8E2D0
		private Task <Login>b__16_4() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B8E398 Offset: 0x4B8E398 VA: 0x4B8E398
		private void <Login>b__16_5() { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(LoginWithGoogleCognito.<<Login>b__16_1>d))]
		[CompilerGenerated]
		// RVA: 0x4B8E424 Offset: 0x4B8E424 VA: 0x4B8E424
		private Task <Login>b__16_1() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B8E4EC Offset: 0x4B8E4EC VA: 0x4B8E4EC
		private void <LoginWithGoogle>b__19_0() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B8E578 Offset: 0x4B8E578 VA: 0x4B8E578
		private void <LoginWithGoogle>b__19_2() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B8E604 Offset: 0x4B8E604 VA: 0x4B8E604
		private void <LoginWithGoogle>b__19_3() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B8E690 Offset: 0x4B8E690 VA: 0x4B8E690
		private void <RefreshGoogleAwsLogin>b__20_0() { throw new System.NotImplementedException(); }
	}

}
