namespace Genesis.Services
{
	public class LifeDownloader // TypeDefIndex: 6527
	{
		// Fields
		private static readonly Dictionary<string, LifeDataHolderModel> Cache; // 0x0
		private static readonly Dictionary<string, Action<bool, string>> Pending; // 0x8

		// Methods

		// RVA: 0x45D1E30 Offset: 0x45D1E30 VA: 0x45D1E30
		public static void DownloadLife(CustomLivesModel config, string id, Action<bool, string> onComplete) { throw new System.NotImplementedException(); }

		// RVA: 0x45D23DC Offset: 0x45D23DC VA: 0x45D23DC
		private static void CompleteDownload(string id, bool success, string error) { throw new System.NotImplementedException(); }

		// RVA: 0x45D2674 Offset: 0x45D2674 VA: 0x45D2674
		public static void CreateNewLifeInFolder(string newLifePath, string id) { throw new System.NotImplementedException(); }

		// RVA: 0x45D28FC Offset: 0x45D28FC VA: 0x45D28FC
		public static void PreLoadLife(string id, byte[] data, byte[] genesis) { throw new System.NotImplementedException(); }

		// RVA: 0x45D2A4C Offset: 0x45D2A4C VA: 0x45D2A4C
		public static CustomLifeState IsCustomLifeAvailable(string id) { throw new System.NotImplementedException(); }

		// RVA: 0x45D2B14 Offset: 0x45D2B14 VA: 0x45D2B14
		private static Dictionary<string, byte[]> UnzipData(byte[] data) { throw new System.NotImplementedException(); }

		// RVA: 0x45D332C Offset: 0x45D332C VA: 0x45D332C
		public static string GetCsvContent() { throw new System.NotImplementedException(); }

		// RVA: 0x45D352C Offset: 0x45D352C VA: 0x45D352C
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x45D3534 Offset: 0x45D3534 VA: 0x45D3534
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
