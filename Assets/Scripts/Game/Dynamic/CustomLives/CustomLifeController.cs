namespace Game.Dynamic.CustomLives
{
	public class CustomLifeController // TypeDefIndex: 9059
	{
		// Fields
		public static Action<Life> OnUpdateCustomLifeStatus; // 0x0
		private CustomLivesModel _config; // 0x10

		// Methods

		[RuntimeInitializeOnLoadMethod(0)]
		// RVA: 0x4AA9CC8 Offset: 0x4AA9CC8 VA: 0x4AA9CC8
		private static void Init() { throw new System.NotImplementedException(); }

		// RVA: 0x4AA9E74 Offset: 0x4AA9E74 VA: 0x4AA9E74 Slot: 1
		protected override void Finalize() { throw new System.NotImplementedException(); }

		// RVA: 0x4AA9ED8 Offset: 0x4AA9ED8 VA: 0x4AA9ED8
		private void TranslateCustomLife(Life life) { throw new System.NotImplementedException(); }

		// RVA: 0x4AAA084 Offset: 0x4AAA084 VA: 0x4AAA084
		public bool StartLife(string id) { throw new System.NotImplementedException(); }

		// RVA: 0x4AAA560 Offset: 0x4AAA560 VA: 0x4AAA560
		public void LoadContent(CustomLivesModel data) { throw new System.NotImplementedException(); }

		// RVA: 0x4AAA568 Offset: 0x4AAA568 VA: 0x4AAA568
		public bool IsCustomLife(TagItem tagItem) { throw new System.NotImplementedException(); }

		// RVA: 0x4AAA584 Offset: 0x4AAA584 VA: 0x4AAA584
		public CustomLifeState IsCustomLifeAvailable(TagItem tagItem) { throw new System.NotImplementedException(); }

		// RVA: 0x4AAA660 Offset: 0x4AAA660 VA: 0x4AAA660
		public void DownloadLife(TagItem tagItem, Action<bool> action) { throw new System.NotImplementedException(); }

		// RVA: 0x4AAA7C4 Offset: 0x4AAA7C4 VA: 0x4AAA7C4
		public void DownloadLife(string itemId, Action<bool> action) { throw new System.NotImplementedException(); }

		// RVA: 0x4AAA8C4 Offset: 0x4AAA8C4 VA: 0x4AAA8C4
		public void DownloadLife(string itemId, Action<bool, string> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4AAA944 Offset: 0x4AAA944 VA: 0x4AAA944
		public void StartCustomLifeFromOnboarding(string lifeId, Action<bool> callback) { throw new System.NotImplementedException(); }

		// RVA: 0x4AAAB8C Offset: 0x4AAAB8C VA: 0x4AAAB8C
		public bool LoadAndStartLife(string startLiveId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A9D740 Offset: 0x4A9D740 VA: 0x4A9D740
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
