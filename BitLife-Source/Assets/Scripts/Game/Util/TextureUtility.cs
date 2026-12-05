namespace Game.Util
{
	public static class TextureUtility // TypeDefIndex: 8408
	{
		// Fields
		public const int WARN_BASE64_LENGTH = 1000000;

		// Methods

		// RVA: 0x498FC38 Offset: 0x498FC38 VA: 0x498FC38
		public static string ToBase64Png(Texture2D texture, int maxDimension = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x498FF50 Offset: 0x498FF50 VA: 0x498FF50
		public static string ToBase64Jpg(Texture2D texture, int quality = 75, int maxDimension = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x498FCA0 Offset: 0x498FCA0 VA: 0x498FCA0
		private static string Encode(Texture2D texture, bool isJpg, int jpgQuality, int maxDimension, string label) { throw new System.NotImplementedException(); }


		// RVA: 0x4990490 Offset: 0x4990490 VA: 0x4990490
		public static bool FromBase64Png(string base64, out Texture2D texture) { throw new System.NotImplementedException(); }


		// RVA: 0x4990750 Offset: 0x4990750 VA: 0x4990750
		private static string SanitizeBase64(string raw) { throw new System.NotImplementedException(); }


		// RVA: 0x498FFD4 Offset: 0x498FFD4 VA: 0x498FFD4
		private static Texture2D GetEncodableTexture(Texture2D texture, int maxDimension, out bool madeTemp) { throw new System.NotImplementedException(); }

	}

}
