namespace GameAnalyticsSDK.Setup
{
	public class Settings : ScriptableObject // TypeDefIndex: 6853
	{
		// Fields
		public static string VERSION; // 0x0
		public static bool CheckingForUpdates; // 0x8
		public int TotalMessagesSubmitted; // 0x18
		public int TotalMessagesFailed; // 0x1C
		public int DesignMessagesSubmitted; // 0x20
		public int DesignMessagesFailed; // 0x24
		public int QualityMessagesSubmitted; // 0x28
		public int QualityMessagesFailed; // 0x2C
		public int ErrorMessagesSubmitted; // 0x30
		public int ErrorMessagesFailed; // 0x34
		public int BusinessMessagesSubmitted; // 0x38
		public int BusinessMessagesFailed; // 0x3C
		public int UserMessagesSubmitted; // 0x40
		public int UserMessagesFailed; // 0x44
		public string CustomArea; // 0x48
		[SerializeField]
		private List<string> gameKey; // 0x50
		[SerializeField]
		private List<string> secretKey; // 0x58
		[SerializeField]
		public List<string> Build; // 0x60
		[SerializeField]
		public List<string> SelectedPlatformOrganization; // 0x68
		[SerializeField]
		public List<string> SelectedPlatformStudio; // 0x70
		[SerializeField]
		public List<string> SelectedPlatformGame; // 0x78
		[SerializeField]
		public List<int> SelectedPlatformGameID; // 0x80
		[SerializeField]
		public List<int> SelectedOrganization; // 0x88
		[SerializeField]
		public List<int> SelectedStudio; // 0x90
		[SerializeField]
		public List<int> SelectedGame; // 0x98
		public string NewVersion; // 0xA0
		public string Changes; // 0xA8
		public bool SignUpOpen; // 0xB0
		public string StudioName; // 0xB8
		public string GameName; // 0xC0
		public string OrganizationName; // 0xC8
		public string OrganizationIdentifier; // 0xD0
		public string EmailGA; // 0xD8
		public string PasswordGA; // 0xE0
		public string TokenGA; // 0xE8
		public string ExpireTime; // 0xF0
		public string LoginStatus; // 0xF8
		public bool JustSignedUp; // 0x100
		public bool HideSignupWarning; // 0x101
		public bool IntroScreen; // 0x102
		public List<Organization> Organizations; // 0x108
		public bool InfoLogEditor; // 0x110
		public bool InfoLogBuild; // 0x111
		public bool VerboseLogBuild; // 0x112
		public bool UseManualSessionHandling; // 0x113
		public bool SendExampleGameDataToMyGame; // 0x114
		public bool InternetConnectivity; // 0x115
		public List<string> CustomDimensions01; // 0x118
		public List<string> CustomDimensions02; // 0x120
		public List<string> CustomDimensions03; // 0x128
		public List<string> ResourceItemTypes; // 0x130
		public List<string> ResourceCurrencies; // 0x138
		public RuntimePlatform LastCreatedGamePlatform; // 0x140
		public List<RuntimePlatform> Platforms; // 0x148
		public Settings.InspectorStates CurrentInspectorState; // 0x150
		public List<Settings.HelpTypes> ClosedHints; // 0x158
		public bool DisplayHints; // 0x160
		public Vector2 DisplayHintsScrollState; // 0x164
		public Texture2D Logo; // 0x170
		public Texture2D UpdateIcon; // 0x178
		public Texture2D InfoIcon; // 0x180
		public Texture2D DeleteIcon; // 0x188
		public Texture2D GameIcon; // 0x190
		public Texture2D HomeIcon; // 0x198
		public Texture2D InstrumentIcon; // 0x1A0
		public Texture2D QuestionIcon; // 0x1A8
		public Texture2D UserIcon; // 0x1B0
		public Texture2D AmazonIcon; // 0x1B8
		public Texture2D GooglePlayIcon; // 0x1C0
		public Texture2D iosIcon; // 0x1C8
		public Texture2D macIcon; // 0x1D0
		public Texture2D windowsPhoneIcon; // 0x1D8
		public GUIStyle SignupButton; // 0x1E0
		public bool UsePlayerSettingsBuildNumber; // 0x1E8
		public bool SubmitErrors; // 0x1E9
		public bool NativeErrorReporting; // 0x1EA
		public int MaxErrorCount; // 0x1EC
		public bool SubmitFpsAverage; // 0x1F0
		public bool SubmitFpsCritical; // 0x1F1
		public bool IncludeGooglePlay; // 0x1F2
		public int FpsCriticalThreshold; // 0x1F4
		public int FpsCirticalSubmitInterval; // 0x1F8
		public List<bool> PlatformFoldOut; // 0x200
		public bool CustomDimensions01FoldOut; // 0x208
		public bool CustomDimensions02FoldOut; // 0x209
		public bool CustomDimensions03FoldOut; // 0x20A
		public bool ResourceItemTypesFoldOut; // 0x20B
		public bool ResourceCurrenciesFoldOut; // 0x20C
		public bool EnableMemoryHistogram; // 0x20D
		public bool EnableHealthEvent; // 0x20E
		public bool EnableFPSHistogram; // 0x20F
		public bool EnableSDKInitEvent; // 0x210
		public bool EnableHardwareTracking; // 0x211
		public bool EnableMemoryTracking; // 0x212
		public static readonly RuntimePlatform[] AvailablePlatforms; // 0x10

		// Methods

		// RVA: 0x4696250 Offset: 0x4696250 VA: 0x4696250
		public void SetCustomUserID(string customID) { throw new System.NotImplementedException(); }


		// RVA: 0x4696270 Offset: 0x4696270 VA: 0x4696270
		public void RemovePlatformAtIndex(int index) { throw new System.NotImplementedException(); }


		// RVA: 0x4696420 Offset: 0x4696420 VA: 0x4696420
		public void AddPlatform(RuntimePlatform platform) { throw new System.NotImplementedException(); }


		// RVA: 0x4696908 Offset: 0x4696908 VA: 0x4696908
		public string[] GetAvailablePlatforms() { throw new System.NotImplementedException(); }


		// RVA: 0x4696C50 Offset: 0x4696C50 VA: 0x4696C50
		public bool IsGameKeyValid(int index, string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4696D88 Offset: 0x4696D88 VA: 0x4696D88
		public bool IsSecretKeyValid(int index, string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4696EC0 Offset: 0x4696EC0 VA: 0x4696EC0
		public static void UpdateKeys(int index, string gameKey, string secretKey) { throw new System.NotImplementedException(); }


		// RVA: 0x46970C0 Offset: 0x46970C0 VA: 0x46970C0
		public void UpdateGameKey(int index, string value) { throw new System.NotImplementedException(); }


		// RVA: 0x46971E8 Offset: 0x46971E8 VA: 0x46971E8
		public void UpdateSecretKey(int index, string value) { throw new System.NotImplementedException(); }


		// RVA: 0x468D6D4 Offset: 0x468D6D4 VA: 0x468D6D4
		public string GetGameKey(int index) { throw new System.NotImplementedException(); }


		// RVA: 0x468D738 Offset: 0x468D738 VA: 0x468D738
		public string GetSecretKey(int index) { throw new System.NotImplementedException(); }


		// RVA: 0x4697310 Offset: 0x4697310 VA: 0x4697310
		public void SetCustomArea(string customArea) { throw new System.NotImplementedException(); }


		// RVA: 0x4697314 Offset: 0x4697314 VA: 0x4697314
		public void SetKeys(string gamekey, string secretkey) { throw new System.NotImplementedException(); }


		// RVA: 0x4697318 Offset: 0x4697318 VA: 0x4697318
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x469767C Offset: 0x469767C VA: 0x469767C
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
