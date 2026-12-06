namespace BitLife.UI.Containers
{
	public class UIDarklyChallenge : UIDarkly // TypeDefIndex: 7126
	{
		// Fields
		[SerializeField]
		private RectTransform roundedRectContainer; // 0x60
		[SerializeField]
		private LayoutElement roundedRectContainerLayoutElement; // 0x68
		[SerializeField]
		private CandyImage roundedBackground; // 0x70
		[SerializeField]
		private CandyImage logo; // 0x78
		[SerializeField]
		private CandyImage titleEmoji; // 0x80
		[SerializeField]
		private RectTransform titleContainer; // 0x88
		[SerializeField]
		private CandyText details; // 0x90
		[SerializeField]
		private RectTransform entry; // 0x98
		[SerializeField]
		private CandyImage entryTemplateBackground; // 0xA0
		[SerializeField]
		private CandyText entryTemplateText; // 0xA8
		[SerializeField]
		private CandyImage entryTemplateEmoji; // 0xB0
		[SerializeField]
		private RectTransform shrinkableAreaRect; // 0xB8
		[SerializeField]
		private VerticalLayoutGroup shrinkableAreaVerticalLayoutGroup; // 0xC0
		[SerializeField]
		private RectTransform requirementContainer; // 0xC8
		[SerializeField]
		private RectTransform completedContainer; // 0xD0
		[SerializeField]
		private CandyText completedLabel; // 0xD8
		[SerializeField]
		private CandyImage completedCheckbox; // 0xE0
		[SerializeField]
		private GameObject statusBannerPlusSafeAreaBg; // 0xE8
		[SerializeField]
		private GameObject statusBanner; // 0xF0
		[SerializeField]
		private GameObject continueButtonSpacer; // 0xF8
		[SerializeField]
		private CandyButton continueButton; // 0x100
		[SerializeField]
		private GameObject treasureChest; // 0x108
		[SerializeField]
		private CandyImage stamp; // 0x110
		[SerializeField]
		private GameObject stampSpacer; // 0x118
		[SerializeField]
		private GameObject starburst; // 0x120
		[SerializeField]
		private GameObject starburstTreasure; // 0x128
		[SerializeField]
		private CandyText challengeEndsLabel; // 0x130
		[SerializeField]
		private CandyText countdownLabel; // 0x138
		private ChallengeMetadata challengeMetadata; // 0x140
		private CompletedChallenge completedChallenge; // 0x148
		private bool shouldOfferReward; // 0x150
		private float containerMinHeight; // 0x154
		private float stampSpace; // 0x158
		private Coroutine updateTimer; // 0x160

		// Properties
		public bool ShouldOfferReward { get; }

		// Methods

		// RVA: 0x47FB8A0 Offset: 0x47FB8A0 VA: 0x47FB8A0
		public bool get_ShouldOfferReward() { throw new System.NotImplementedException(); }


		// RVA: 0x47FB8A8 Offset: 0x47FB8A8 VA: 0x47FB8A8
		public void Setup(int challengeID) { throw new System.NotImplementedException(); }


		// RVA: 0x47FD1C0 Offset: 0x47FD1C0 VA: 0x47FD1C0
		private int DevOverrideGlobalRank(int globalRank) { throw new System.NotImplementedException(); }


		// RVA: 0x47FD0F4 Offset: 0x47FD0F4 VA: 0x47FD0F4
		private bool DevOverrideRanked(bool ranked) { throw new System.NotImplementedException(); }


		// RVA: 0x47FCECC Offset: 0x47FCECC VA: 0x47FCECC
		private bool DevOverrideActive(bool active) { throw new System.NotImplementedException(); }


		// RVA: 0x47FCE04 Offset: 0x47FCE04 VA: 0x47FCE04
		private bool DevOverrideChallengeCompleted(bool challengeCompleted) { throw new System.NotImplementedException(); }


		// RVA: 0x47FCD4C Offset: 0x47FCD4C VA: 0x47FCD4C
		private void DevOverrideShouldOfferReward() { throw new System.NotImplementedException(); }


		// RVA: 0x47FD270 Offset: 0x47FD270 VA: 0x47FD270
		private IEnumerator StampAnimation() { throw new System.NotImplementedException(); }


		// RVA: 0x47FD088 Offset: 0x47FD088 VA: 0x47FD088
		private IEnumerator UpdateCountdownTimer() { throw new System.NotImplementedException(); }


		// RVA: 0x47FCF7C Offset: 0x47FCF7C VA: 0x47FCF7C
		private void UpdateCountdown() { throw new System.NotImplementedException(); }


		// RVA: 0x47FD334 Offset: 0x47FD334 VA: 0x47FD334
		private void ContinueButtonPress() { throw new System.NotImplementedException(); }


		// RVA: 0x47FD424 Offset: 0x47FD424 VA: 0x47FD424
		public Vector2 GetRoundedRectContainerSize() { throw new System.NotImplementedException(); }


		// RVA: 0x47FD440 Offset: 0x47FD440 VA: 0x47FD440
		public Vector2 GetRoundedRectPosition() { throw new System.NotImplementedException(); }


		// RVA: 0x47FD45C Offset: 0x47FD45C VA: 0x47FD45C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
