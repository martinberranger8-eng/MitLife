namespace Backend.Authentication
{
	public class GetConfigResponse // TypeDefIndex: 9739
	{
		// Fields
		public string AwsString; // 0x10
		public string AwsC; // 0x18
		public bool IsActive; // 0x20
		public bool Reconnect; // 0x21
		public List<string> AllowedRegions; // 0x28
		public bool ShowUpdateMessage; // 0x30
		public List<string> Providers; // 0x38
		public string OriginalCountry; // 0x40
		public string OriginalRegion; // 0x48
		public List<MarketPlaceModel> MarketPlace; // 0x50
		public CustomLivesModel CustomLives; // 0x58
		public MyStuffDataModel MyStuff; // 0x60
		public bool GuestOnStart; // 0x68
		public string GuestPoolId; // 0x70
		public Dictionary<string, GameSettings> GameSettingsPool; // 0x78
		public WebShopItem WebShop; // 0x80
		[CompilerGenerated]
		private GenesisSettings <GenesisSettings>k__BackingField; // 0x88
		[CompilerGenerated]
		private SeasonsSettings <SeasonsSettings>k__BackingField; // 0x90
		[CompilerGenerated]
		private AgeRangeSettings <AgeRangeSettings>k__BackingField; // 0x98

		// Properties
		public GameSettings GameSettings { get; }
		public GenesisSettings GenesisSettings { get; set; }
		public SeasonsSettings SeasonsSettings { get; set; }
		public AgeRangeSettings AgeRangeSettings { get; set; }

		// Methods

		// RVA: 0x4B83CB0 Offset: 0x4B83CB0 VA: 0x4B83CB0
		public GameSettings get_GameSettings() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B83DD8 Offset: 0x4B83DD8 VA: 0x4B83DD8
		public GenesisSettings get_GenesisSettings() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B83DE0 Offset: 0x4B83DE0 VA: 0x4B83DE0
		public void set_GenesisSettings(GenesisSettings value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B83DE8 Offset: 0x4B83DE8 VA: 0x4B83DE8
		public SeasonsSettings get_SeasonsSettings() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B83DF0 Offset: 0x4B83DF0 VA: 0x4B83DF0
		public void set_SeasonsSettings(SeasonsSettings value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B83DF8 Offset: 0x4B83DF8 VA: 0x4B83DF8
		public AgeRangeSettings get_AgeRangeSettings() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B83E00 Offset: 0x4B83E00 VA: 0x4B83E00
		public void set_AgeRangeSettings(AgeRangeSettings value) { throw new System.NotImplementedException(); }


		// RVA: 0x4B83E08 Offset: 0x4B83E08 VA: 0x4B83E08
		public bool CanEnableWebshopNonUs() { throw new System.NotImplementedException(); }


		// RVA: 0x4B83CB4 Offset: 0x4B83CB4 VA: 0x4B83CB4
		private GameSettings GetGameSettings() { throw new System.NotImplementedException(); }


		// RVA: 0x4B83ED0 Offset: 0x4B83ED0 VA: 0x4B83ED0
		public void .ctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B83ED8 Offset: 0x4B83ED8 VA: 0x4B83ED8
		private bool <CanEnableWebshopNonUs>b__30_0(string t) { throw new System.NotImplementedException(); }

	}

}
