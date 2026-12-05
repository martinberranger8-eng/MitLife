namespace BitLife.UI.Containers
{
	public class UIDarklyChallengeReward : UIDarkly // TypeDefIndex: 7131
	{
		// Fields
		private static ChallengeRewardState _state; // 0x0
		[SerializeField]
		private RectTransform roundedRectContainer; // 0x60
		[SerializeField]
		private LayoutElement roundedRectContainerLayoutElement; // 0x68
		[SerializeField]
		private CandyImage roundedBackground; // 0x70
		[SerializeField]
		private CandyImage titleEmoji; // 0x78
		[SerializeField]
		private RectTransform titleContainer; // 0x80
		[SerializeField]
		private CandyText details; // 0x88
		[SerializeField]
		private CandyImage animatedBackgroundChest; // 0x90
		[SerializeField]
		private CandyImage accessoryPrize; // 0x98
		[SerializeField]
		private CandyImage animatedForegroundChest; // 0xA0
		[SerializeField]
		private CandyImage fireworks; // 0xA8
		[SerializeField]
		private CandyImage starburst; // 0xB0
		[SerializeField]
		private CandyText accessoryNameLabel; // 0xB8
		[SerializeField]
		private CandyText accessoryColorLabel; // 0xC0
		[SerializeField]
		private CandyImage badge; // 0xC8
		[SerializeField]
		private GameObject continueButtonStandInSpacer; // 0xD0
		[SerializeField]
		private GameObject continueButtonSpacer; // 0xD8
		[SerializeField]
		private CandyButton continueButton; // 0xE0
		[SerializeField]
		private RectTransform chestSetsParent_CornerPositions; // 0xE8
		[SerializeField]
		private List<RectTransform> chestSets; // 0xF0
		[SerializeField]
		private List<CandyImage> glows; // 0xF8
		[SerializeField]
		private List<CandyImage> chests; // 0x100
		[SerializeField]
		private List<CandyButton> buttons; // 0x108
		[SerializeField]
		private CandyButton extraRewardButton; // 0x110
		private List<ValueTuple<int, int>> desiredSequence; // 0x118
		private bool _videoAvailable; // 0x120

		// Methods

		// RVA: 0x47FD848 Offset: 0x47FD848 VA: 0x47FD848
		private void OnDisable() { throw new System.NotImplementedException(); }

		// RVA: 0x47FD850 Offset: 0x47FD850 VA: 0x47FD850
		public void Setup(Vector2 roundedRectSize) { throw new System.NotImplementedException(); }

		// RVA: 0x47FDC78 Offset: 0x47FDC78 VA: 0x47FDC78
		private void SetupDesiredSequence() { throw new System.NotImplementedException(); }

		// RVA: 0x47FE770 Offset: 0x47FE770 VA: 0x47FE770
		private void ContinueButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x47FEA10 Offset: 0x47FEA10 VA: 0x47FEA10
		private void ExtraButtonPress() { throw new System.NotImplementedException(); }

		// RVA: 0x47FEB44 Offset: 0x47FEB44 VA: 0x47FEB44
		private IEnumerator StartRewardGameAnimation() { throw new System.NotImplementedException(); }

		// RVA: 0x47FEBDC Offset: 0x47FEBDC VA: 0x47FEBDC Slot: 6
		public override void DoVirtualOverrideMethodForAfterTransitionOntoScreen() { throw new System.NotImplementedException(); }

		// RVA: 0x47FECF8 Offset: 0x47FECF8 VA: 0x47FECF8
		private void ChestButtonPressed(int index) { throw new System.NotImplementedException(); }

		// RVA: 0x47FED74 Offset: 0x47FED74 VA: 0x47FED74
		private IEnumerator SelectionAnimation(int index) { throw new System.NotImplementedException(); }

		// RVA: 0x47FEE14 Offset: 0x47FEE14 VA: 0x47FEE14
		public static void SetNewRewardState(ChallengeRewardState state) { throw new System.NotImplementedException(); }

		// RVA: 0x47FEE6C Offset: 0x47FEE6C VA: 0x47FEE6C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
