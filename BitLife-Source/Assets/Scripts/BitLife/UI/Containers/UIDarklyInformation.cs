namespace BitLife.UI.Containers
{
	public class UIDarklyInformation : UIDarkly // TypeDefIndex: 7162
	{
		// Fields
		private const string COLOR_WHITE = "FFFFFF";
		private const string COLOR_YELLOW_CANARY = "FCF672";
		private const string COLOR_BLUE_ICE = "61D6FD";
		private const string COLOR_ORANGE_PEACH = "FFAD51";
		private const string BULLET_NAME_DEFAULT = "a16_darkBullet";
		private const float MAX_TEXT_WIDTH = 750;
		private const float GAP_SIZE_SMALL = 33;
		private const float ENTRY_TOTAL_MARGIN_VERTICAL = 60;
		private const float EVEN_ENTRY_BG_COLOR_ALPHA = 0.28;
		private readonly Vector2 EMOJI_SIZE_SMALL; // 0x60
		[SerializeField]
		private CandyImage border; // 0x68
		[SerializeField]
		private GameObject banner; // 0x70
		[SerializeField]
		private CandyText bannerText; // 0x78
		[SerializeField]
		private CandyImage titleEmoji; // 0x80
		[SerializeField]
		private CandyImage titleEmojiBorder; // 0x88
		[SerializeField]
		private CandyImage titleFX; // 0x90
		[SerializeField]
		private GameObject noFxTitleSpace; // 0x98
		[SerializeField]
		private CandyText details; // 0xA0
		[SerializeField]
		private RectTransform entryTemplate; // 0xA8
		[SerializeField]
		private CandyImage entryTemplateEmoji; // 0xB0
		[SerializeField]
		private CandyText entryTemplateText; // 0xB8
		[SerializeField]
		private RectTransform entryTemplateCmdRect; // 0xC0
		[SerializeField]
		private CandyImage entryTemplateCmdImage; // 0xC8
		[SerializeField]
		private RectTransform contentParent; // 0xD0
		[SerializeField]
		private CandyButton actionButton; // 0xD8
		[SerializeField]
		private CandyImage actionButtonEmoji; // 0xE0
		[SerializeField]
		private HorizontalLayoutGroup actionButtonTitleGroup; // 0xE8
		[SerializeField]
		private GameObject bottomSection; // 0xF0
		[SerializeField]
		private TextMeshProUGUI actionButtonText; // 0xF8
		[SerializeField]
		private Sprite customBackgroundImage; // 0x100
		private int infoType; // 0x108
		public static string LiveDarklyID; // 0x0
		public static string OriginID; // 0x8

		// Methods

		// RVA: 0x4810CAC Offset: 0x4810CAC VA: 0x4810CAC
		public void Setup(int infoType) { throw new System.NotImplementedException(); }


		// RVA: 0x4811B04 Offset: 0x4811B04 VA: 0x4811B04
		private void SetupBulletPoint(string bulletColor, string emojiName, ref Sprite bulletImage, ref string currentEmojiName, ref float runningHeight, string text) { throw new System.NotImplementedException(); }


		// RVA: 0x4811E40 Offset: 0x4811E40 VA: 0x4811E40
		private void ActionButtonPress() { throw new System.NotImplementedException(); }


		// RVA: 0x4811A18 Offset: 0x4811A18 VA: 0x4811A18
		private void Exit() { throw new System.NotImplementedException(); }


		// RVA: 0x4812090 Offset: 0x4812090 VA: 0x4812090
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
