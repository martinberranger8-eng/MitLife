namespace Genesis.DebugTools.PlayMode
{
	public sealed class GenesisPlayModeSettings : ScriptableObject // TypeDefIndex: 6742
	{
		// Fields
		public const string ResourcePath = "GenesisPlayModeSettings";
		[Tooltip("HTTPS API Gateway stage/base URL. Leave empty until the IAM routes are deployed.")]
		public string ServerBaseUrl; // 0x18
		public string AwsRegion; // 0x20

		// Methods

		// RVA: 0x4655940 Offset: 0x4655940 VA: 0x4655940
		public bool TryGetEndpoint(out string endpoint, out string error) { throw new System.NotImplementedException(); }


		// RVA: 0x4655954 Offset: 0x4655954 VA: 0x4655954
		internal static bool Validate(string baseUrl, string region, out string endpoint, out string error) { throw new System.NotImplementedException(); }


		// RVA: 0x4655C9C Offset: 0x4655C9C VA: 0x4655C9C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
