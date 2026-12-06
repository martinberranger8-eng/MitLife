namespace BitLife.UI.Containers
{
	public class UIAchievementBanner : MonoBehaviour // TypeDefIndex: 7113
	{
		// Fields
		private const float POS_ABOVE_SCREEN = 600;
		private const float EMOJI_TO_TITLE_GAP = 45;
		private const float MARGINS = 90;
		private const float ANIM_DURATION = 0.35;
		private const float PAUSE_DURATION = 1.75;
		[SerializeField]
		private RectTransform rect; // 0x20
		[SerializeField]
		private CandyImage background; // 0x28
		[SerializeField]
		private RectTransform container; // 0x30
		[SerializeField]
		private CandyImage emoji; // 0x38
		[SerializeField]
		private CandyText title; // 0x40
		[SerializeField]
		private CandyText description; // 0x48
		private readonly Queue<Action> _pendingBanners; // 0x50
		private bool _isPlaying; // 0x58

		// Properties
		public bool IsShowing { get; }

		// Methods

		// RVA: 0x47F407C Offset: 0x47F407C VA: 0x47F407C
		public bool get_IsShowing() { throw new System.NotImplementedException(); }


		// RVA: 0x47F4084 Offset: 0x47F4084 VA: 0x47F4084
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x47F40EC Offset: 0x47F40EC VA: 0x47F40EC
		public void ShowBanner(string achievement, int type) { throw new System.NotImplementedException(); }


		// RVA: 0x47F4290 Offset: 0x47F4290 VA: 0x47F4290
		public void ShowCustomBanner(Sprite icon, string titleText, string descriptionText, Color titleColor, string accessibilityText) { throw new System.NotImplementedException(); }


		// RVA: 0x47F41C0 Offset: 0x47F41C0 VA: 0x47F41C0
		private void EnqueueBanner(Action setup) { throw new System.NotImplementedException(); }


		// RVA: 0x47F43A0 Offset: 0x47F43A0 VA: 0x47F43A0
		private IEnumerator PlayQueuedBanners() { throw new System.NotImplementedException(); }


		// RVA: 0x47F4438 Offset: 0x47F4438 VA: 0x47F4438
		private void SetupCustomBanner(Sprite icon, string titleText, string descriptionText, Color titleColor, string accessibilityText) { throw new System.NotImplementedException(); }


		// RVA: 0x47F4864 Offset: 0x47F4864 VA: 0x47F4864
		private void SetupAchievementBanner(string achievement, int type) { throw new System.NotImplementedException(); }


		// RVA: 0x47F469C Offset: 0x47F469C VA: 0x47F469C
		private void FitContainerWidth() { throw new System.NotImplementedException(); }


		// RVA: 0x47F4FA4 Offset: 0x47F4FA4 VA: 0x47F4FA4
		private IEnumerator AnimationSequence() { throw new System.NotImplementedException(); }


		// RVA: 0x47F503C Offset: 0x47F503C VA: 0x47F503C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
