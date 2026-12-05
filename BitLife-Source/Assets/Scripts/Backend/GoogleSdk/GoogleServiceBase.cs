namespace Backend.GoogleSdk
{
	public class GoogleServiceBase // TypeDefIndex: 9612
	{
		// Fields
		public static Action<GoogleAuthResponse, int> GoogleLoginStatus; // 0x0
		private const string TokenURL = "https://oauth2.googleapis.com/token";
		private static readonly string ClientID; // 0x8
		private static readonly string RedirectUri; // 0x10
		private const string AuthURL = "https://accounts.google.com/o/oauth2/v2/auth";
		private const string Scope = "openid profile email";
		private static readonly string AuthURLParams; // 0x18
		private static GoogleServiceLifeCycle _lifeCycle; // 0x20
		protected static readonly string AuthURLFull; // 0x28
		protected static GoogleAuthResponse AuthResponse; // 0x30

		// Methods

		// RVA: 0x4B66E04 Offset: 0x4B66E04 VA: 0x4B66E04
		public static bool IsLoggedIn() { throw new System.NotImplementedException(); }


		[RuntimeInitializeOnLoadMethod(1)]
		// RVA: 0x4B670A4 Offset: 0x4B670A4 VA: 0x4B670A4
		protected static void Setup() { throw new System.NotImplementedException(); }


		// RVA: 0x4B662E0 Offset: 0x4B662E0 VA: 0x4B662E0
		public static void AuthenticateCode(string code) { throw new System.NotImplementedException(); }


		// RVA: 0x4B6657C Offset: 0x4B6657C VA: 0x4B6657C
		protected static void InternalLogin() { throw new System.NotImplementedException(); }


		// RVA: 0x4B66664 Offset: 0x4B66664 VA: 0x4B66664
		protected static void InternalLogout() { throw new System.NotImplementedException(); }


		// RVA: 0x4B66804 Offset: 0x4B66804 VA: 0x4B66804
		protected static void RefreshLogin() { throw new System.NotImplementedException(); }


		// RVA: 0x4B66FC8 Offset: 0x4B66FC8 VA: 0x4B66FC8
		private static long GetTimestamp() { throw new System.NotImplementedException(); }


		// RVA: 0x4B66ADC Offset: 0x4B66ADC VA: 0x4B66ADC
		protected static bool InternalShouldRefresh() { throw new System.NotImplementedException(); }


		// RVA: 0x4B66DFC Offset: 0x4B66DFC VA: 0x4B66DFC
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4B67258 Offset: 0x4B67258 VA: 0x4B67258
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
