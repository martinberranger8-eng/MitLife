namespace Backend.GoogleSdk
{
	public class GoogleAuthResponse // TypeDefIndex: 9614
	{
		// Fields
		[JsonProperty(PropertyName = "access_token")]
		public string Token; // 0x10
		[JsonProperty(PropertyName = "expires_in")]
		public int Expires; // 0x18
		[JsonProperty(PropertyName = "refresh_token")]
		public string RefreshToken; // 0x20
		[JsonProperty(PropertyName = "login_time")]
		public long LoginTime; // 0x28
		[JsonProperty(PropertyName = "id_token")]
		public string IdToken; // 0x30
		[JsonProperty(PropertyName = "email")]
		public string Email; // 0x38

		// Methods

		// RVA: 0x4B6935C Offset: 0x4B6935C VA: 0x4B6935C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
