namespace Game.Seasons.Controllers
{
	public class SeasonsAssetsController // TypeDefIndex: 8563
	{
		// Fields
		private readonly Dictionary<SeasonsAssetTypes, Sprite> _seasonAssets; // 0x10
		private readonly Dictionary<string, Sprite> _seasonSearchAssets; // 0x18
		private readonly Dictionary<SeasonsAudioAssetTypes, AudioClip> _seasonAudioAssets; // 0x20

		// Methods

		// RVA: 0x49E4180 Offset: 0x49E4180 VA: 0x49E4180
		public void SetData(List<Object> allAssets) { throw new System.NotImplementedException(); }


		// RVA: 0x49E448C Offset: 0x49E448C VA: 0x49E448C
		private SeasonsAssetTypes TranslateType(string name) { throw new System.NotImplementedException(); }


		// RVA: 0x49E4ADC Offset: 0x49E4ADC VA: 0x49E4ADC
		private SeasonsAudioAssetTypes TranslateAudioType(string name) { throw new System.NotImplementedException(); }


		// RVA: 0x49E4DD4 Offset: 0x49E4DD4 VA: 0x49E4DD4
		public Sprite GetSprite(SeasonsAssetTypes assetType, SeasonsAssetTypes fallbackType) { throw new System.NotImplementedException(); }


		// RVA: 0x49E4E80 Offset: 0x49E4E80 VA: 0x49E4E80
		public Sprite GetSprite(SeasonsAssetTypes assetType) { throw new System.NotImplementedException(); }


		// RVA: 0x49E4EDC Offset: 0x49E4EDC VA: 0x49E4EDC
		public Sprite GetSprite(string assetName) { throw new System.NotImplementedException(); }


		// RVA: 0x49E4F38 Offset: 0x49E4F38 VA: 0x49E4F38
		public Sprite FindSprite(string itemId) { throw new System.NotImplementedException(); }


		// RVA: 0x49E5114 Offset: 0x49E5114 VA: 0x49E5114
		public AudioClip GetAudio(SeasonsAudioAssetTypes assetType) { throw new System.NotImplementedException(); }


		// RVA: 0x49E5170 Offset: 0x49E5170 VA: 0x49E5170
		public void PlayAudio(SeasonsAudioAssetTypes audioName) { throw new System.NotImplementedException(); }


		// RVA: 0x49E509C Offset: 0x49E509C VA: 0x49E509C
		public bool HasAsset(string itemId) { throw new System.NotImplementedException(); }


		// RVA: 0x49E5280 Offset: 0x49E5280 VA: 0x49E5280
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
