namespace Genesis.Controllers
{
	public class TextureController // TypeDefIndex: 6828
	{
		// Fields
		public static Action<string> OnTextureDownloaded; // 0x0
		private readonly Dictionary<string, TextureLoaderItem> _loadedTextures; // 0x10
		private readonly TimerComponent _timer; // 0x18

		// Methods

		// RVA: 0x46881E0 Offset: 0x46881E0 VA: 0x46881E0
		public void .ctor(TimerComponent timer) { throw new System.NotImplementedException(); }

		// RVA: 0x4688300 Offset: 0x4688300 VA: 0x4688300
		private void OnDestroy() { throw new System.NotImplementedException(); }

		// RVA: 0x46883E4 Offset: 0x46883E4 VA: 0x46883E4
		private void CheckQueue() { throw new System.NotImplementedException(); }

		// RVA: 0x4688674 Offset: 0x4688674 VA: 0x4688674
		public void LoadTexture(string baseUrl, string id) { throw new System.NotImplementedException(); }

		// RVA: 0x4688554 Offset: 0x4688554 VA: 0x4688554
		private void StartDownload(string baseUrl, TextureLoaderItem newItem) { throw new System.NotImplementedException(); }

		// RVA: 0x4688784 Offset: 0x4688784 VA: 0x4688784
		public bool IsTextureReady(string id) { throw new System.NotImplementedException(); }

		// RVA: 0x4688860 Offset: 0x4688860 VA: 0x4688860
		public Texture2D GetTexture2D(string id) { throw new System.NotImplementedException(); }
	}

}
