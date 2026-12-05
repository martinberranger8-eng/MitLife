namespace Backend.Aws
{
	public class AwsSigV4Signer // TypeDefIndex: 9894
	{
		// Fields
		private readonly string _region; // 0x10
		private readonly string _service; // 0x18
		private readonly ImmutableCredentials _credentials; // 0x20

		// Methods

		// RVA: 0x4B9BB20 Offset: 0x4B9BB20 VA: 0x4B9BB20
		public void .ctor(ImmutableCredentials credentials, string region, string service) { throw new System.NotImplementedException(); }

		// RVA: 0x4B9BB60 Offset: 0x4B9BB60 VA: 0x4B9BB60
		public Dictionary<string, string> SignRequest(string method, string url, string body = "", Dictionary<string, string> extraHeaders) { throw new System.NotImplementedException(); }

		// RVA: 0x4BB0F4C Offset: 0x4BB0F4C VA: 0x4BB0F4C
		private static string Hash(string data) { throw new System.NotImplementedException(); }

		// RVA: 0x4BB11D8 Offset: 0x4BB11D8 VA: 0x4BB11D8
		private static byte[] HmacSHA256(string data, byte[] key) { throw new System.NotImplementedException(); }

		// RVA: 0x4BB10FC Offset: 0x4BB10FC VA: 0x4BB10FC
		private static byte[] GetSignatureKey(string key, string dateStamp, string regionName, string serviceName) { throw new System.NotImplementedException(); }

		// RVA: 0x4BB1384 Offset: 0x4BB1384 VA: 0x4BB1384
		private static string ToHexString(byte[] bytes, bool lowercase) { throw new System.NotImplementedException(); }
	}

}
