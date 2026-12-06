namespace Game.Seasons.Components
{
	public class UIDailyRewardDayBadge : MonoBehaviour // TypeDefIndex: 8665
	{
		// Fields
		[SerializeField]
		private CanvasGroup canvasGroup; // 0x20
		[SerializeField]
		private TextMeshProUGUI dayLabel; // 0x28
		[SerializeField]
		private TextMeshProUGUI amountLabel; // 0x30
		[SerializeField]
		private TextMeshProUGUI nextLabel; // 0x38
		[SerializeField]
		private GameObject claimedStamp; // 0x40
		[SerializeField]
		private GameObject nextRibbon; // 0x48
		[SerializeField]
		private AccessibleLabel accessibleLabel; // 0x50
		[SerializeField]
		private float baseScale; // 0x58
		[SerializeField]
		private Image cardImage; // 0x60
		[SerializeField]
		private Image coinImage; // 0x68
		[SerializeField]
		private GameObject flame; // 0x70
		[SerializeField]
		private Sprite normalCard; // 0x78
		[SerializeField]
		private Sprite lastCard; // 0x80
		[SerializeField]
		private Sprite claimedCard; // 0x88
		[SerializeField]
		private Sprite normalCoin; // 0x90
		[SerializeField]
		private Sprite claimedCoin; // 0x98
		[SerializeField]
		private Sprite bonusCoin; // 0xA0
		[SerializeField]
		private Sprite dimmedNormalCoin; // 0xA8
		[SerializeField]
		private Sprite dimmedClaimedCoin; // 0xB0
		[SerializeField]
		private Sprite normalStamp; // 0xB8
		[SerializeField]
		private Sprite dimmedStamp; // 0xC0
		[SerializeField]
		private Color dimmedDayBackdrop; // 0xC8
		[SerializeField]
		private Color dimmedAmountBackdrop; // 0xD8
		[SerializeField]
		private Material normalDayMaterial; // 0xE8
		[SerializeField]
		private Material dimmedDayMaterial; // 0xF0
		[SerializeField]
		private Material normalAmountMaterial; // 0xF8
		[SerializeField]
		private Material dimmedAmountMaterial; // 0x100
		private float visibleAlpha; // 0x108

		// Methods

		// RVA: 0x4A15BCC Offset: 0x4A15BCC VA: 0x4A15BCC
		public void SetData(int day, int amount, int currentDay, bool rewardedToday, bool isPending = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4A16250 Offset: 0x4A16250 VA: 0x4A16250
		public static string FormatStreakLabel(int day) { throw new System.NotImplementedException(); }


		// RVA: 0x4A15BF8 Offset: 0x4A15BF8 VA: 0x4A15BF8
		public void SetWindowData(int day, int amount, int currentDay, bool rewardedToday, bool isPending, bool highlighted, bool dimmed, bool rolling) { throw new System.NotImplementedException(); }


		// RVA: 0x4A16A48 Offset: 0x4A16A48 VA: 0x4A16A48
		public void SetBonusData(int streakCount, int amount, bool claimed) { throw new System.NotImplementedException(); }


		// RVA: 0x4A16944 Offset: 0x4A16944 VA: 0x4A16944
		private AccessibleLabel EnsureAccessibleLabel() { throw new System.NotImplementedException(); }


		// RVA: 0x4A16350 Offset: 0x4A16350 VA: 0x4A16350
		private void ApplyVisualState(bool lastDay, bool claimed, bool dimmed = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4A16EFC Offset: 0x4A16EFC VA: 0x4A16EFC
		public void Reveal(CanvasGroup decoration) { throw new System.NotImplementedException(); }


		// RVA: 0x4A170A0 Offset: 0x4A170A0 VA: 0x4A170A0
		public void PrepareReveal() { throw new System.NotImplementedException(); }


		// RVA: 0x4A17148 Offset: 0x4A17148 VA: 0x4A17148
		public IEnumerator RevealAnimated(float duration, CanvasGroup decoration) { throw new System.NotImplementedException(); }


		// RVA: 0x4A171D0 Offset: 0x4A171D0 VA: 0x4A171D0
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
