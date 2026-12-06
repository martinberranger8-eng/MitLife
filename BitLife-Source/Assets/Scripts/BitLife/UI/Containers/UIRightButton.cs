namespace BitLife.UI.Containers
{
	public class UIRightButton : MonoBehaviour // TypeDefIndex: 7281
	{
		// Fields
		public const float MARKETPLACE_BUTTON_WIDTH = 360;
		public const float BLACKFRIDAY_BUTTON_WIDTH = 460;
		public const float STPATRICT_BUTTON_WIDTH = 530;
		public const float MARKETPLACE_BUTTON_WIDTH_SALE = 494;
		public const float BITPASS_BUTTON_WIDTH_SALE = 470;
		[SerializeField]
		private RectTransform rect; // 0x20
		[SerializeField]
		private CandyButton button; // 0x28
		[SerializeField]
		private CandyImage background; // 0x30
		[SerializeField]
		private CandyImage icon; // 0x38
		[SerializeField]
		private CandyText title; // 0x40
		private bool isOnScreen; // 0x48
		private bool _hudActive; // 0x49
		private int contentType; // 0x4C
		private Coroutine hide; // 0x50
		private Coroutine show; // 0x58
		private bool _keepUpdating; // 0x60

		// Methods

		// RVA: 0x487F048 Offset: 0x487F048 VA: 0x487F048
		public static float GetWidthByType(RIGHT_SIDE_BUTTON_TYPE buttonType) { throw new System.NotImplementedException(); }


		// RVA: 0x487F070 Offset: 0x487F070 VA: 0x487F070
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x487F078 Offset: 0x487F078 VA: 0x487F078
		public void Setup(int contentType) { throw new System.NotImplementedException(); }


		// RVA: 0x487F5A0 Offset: 0x487F5A0 VA: 0x487F5A0
		private void ButtonPress() { throw new System.NotImplementedException(); }


		// RVA: 0x487F4B4 Offset: 0x487F4B4 VA: 0x487F4B4
		private AccessibleCandyButton UapButton() { throw new System.NotImplementedException(); }


		// RVA: 0x487F69C Offset: 0x487F69C VA: 0x487F69C
		private void RefreshUapAccessibility() { throw new System.NotImplementedException(); }


		// RVA: 0x487F77C Offset: 0x487F77C VA: 0x487F77C
		public void SetHudActive(bool hudActive) { throw new System.NotImplementedException(); }


		// RVA: 0x487F784 Offset: 0x487F784 VA: 0x487F784
		public void Show(float delay = 0, float animTime = 0.35) { throw new System.NotImplementedException(); }

		// RVA: 0x487F84C Offset: 0x487F84C VA: 0x487F84C
		private IEnumerator ShowAnimation(float delay = 0, float animTime = 0.35) { throw new System.NotImplementedException(); }

		// RVA: 0x487F8FC Offset: 0x487F8FC VA: 0x487F8FC
		public void Hide(float width, float delay = 0, float animDuration = 0.35) { throw new System.NotImplementedException(); }

		// RVA: 0x487FA50 Offset: 0x487FA50 VA: 0x487FA50
		private IEnumerator HideAnimation(float width, float delay = 0, float animDuration = 0.35) { throw new System.NotImplementedException(); }

		// RVA: 0x487FB0C Offset: 0x487FB0C VA: 0x487FB0C
		public bool IsOnScreen() { throw new System.NotImplementedException(); }


		// RVA: 0x487FB14 Offset: 0x487FB14 VA: 0x487FB14
		public void UpdateScreen() { throw new System.NotImplementedException(); }


		// RVA: 0x487FC08 Offset: 0x487FC08 VA: 0x487FC08
		public void UpdateScreenForTime(float seconds) { throw new System.NotImplementedException(); }


		// RVA: 0x487FC88 Offset: 0x487FC88 VA: 0x487FC88
		private void EndUpdateTime() { throw new System.NotImplementedException(); }


		// RVA: 0x487FC90 Offset: 0x487FC90 VA: 0x487FC90
		private void Update() { throw new System.NotImplementedException(); }


		// RVA: 0x487FD04 Offset: 0x487FD04 VA: 0x487FD04
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
