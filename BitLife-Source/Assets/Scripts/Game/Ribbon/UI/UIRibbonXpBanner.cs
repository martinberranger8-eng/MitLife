namespace Game.Ribbon.UI
{
	public class UIRibbonXpBanner : MonoBehaviour // TypeDefIndex: 8872
	{
		// Fields
		public const string RESOURCE_PATH = "prefabs/Components/UIRibbonXpBanner";
		private const float SLIDE_SECONDS = 0.35;
		private const float FILL_DELAY_SECONDS = 0.15;
		private const float FILL_SECONDS = 0.6;
		private const float HOLD_SECONDS = 1.75;
		private const float GAP_SECONDS = 0.2;
		private const float MAX_FRAME_STEP = 0.033333335;
		private const float HIDDEN_EXTRA_OFFSET = 400;
		[SerializeField]
		private RectTransform rect; // 0x20
		[SerializeField]
		private UIRibbonProgressSummary summary; // 0x28
		[SerializeField]
		private RectTransform background; // 0x30
		private static readonly Queue<UIRibbonXpBanner.Request> _queue; // 0x0
		private static UIRibbonXpBanner _instance; // 0x8
		private bool _isPlaying; // 0x38

		// Properties
		public static bool IsShowing { get; }
		private float HiddenY { get; }

		// Methods

		// RVA: 0x4A6A08C Offset: 0x4A6A08C VA: 0x4A6A08C
		public static bool get_IsShowing() { throw new System.NotImplementedException(); }


		// RVA: 0x4A6A1A8 Offset: 0x4A6A1A8 VA: 0x4A6A1A8
		private float get_HiddenY() { throw new System.NotImplementedException(); }


		// RVA: 0x4A6A228 Offset: 0x4A6A228 VA: 0x4A6A228
		public static void Show(string ribbonId, int level, int gained, int lifeExperience, string accessibilityText) { throw new System.NotImplementedException(); }


		// RVA: 0x4A6A8C0 Offset: 0x4A6A8C0 VA: 0x4A6A8C0
		public static void ClearQueue() { throw new System.NotImplementedException(); }


		// RVA: 0x4A6A4D0 Offset: 0x4A6A4D0 VA: 0x4A6A4D0
		private static UIRibbonXpBanner GetOrCreate() { throw new System.NotImplementedException(); }


		// RVA: 0x4A6A854 Offset: 0x4A6A854 VA: 0x4A6A854
		private IEnumerator PlayQueue() { throw new System.NotImplementedException(); }


		// RVA: 0x4A6A980 Offset: 0x4A6A980 VA: 0x4A6A980
		private IEnumerator Play(string ribbonId, int level, int gained, int lifeExperience) { throw new System.NotImplementedException(); }


		// RVA: 0x4A6AA44 Offset: 0x4A6AA44 VA: 0x4A6AA44
		private IEnumerator Slide(float fromY, float toY) { throw new System.NotImplementedException(); }


		// RVA: 0x4A6AAF0 Offset: 0x4A6AAF0 VA: 0x4A6AAF0
		private void ApplyTopBleed() { throw new System.NotImplementedException(); }


		// RVA: 0x4A6A7BC Offset: 0x4A6A7BC VA: 0x4A6A7BC
		private void SetY(float y) { throw new System.NotImplementedException(); }


		// RVA: 0x4A6AC98 Offset: 0x4A6AC98 VA: 0x4A6AC98
		private static void ForceRender() { throw new System.NotImplementedException(); }


		// RVA: 0x4A6AD78 Offset: 0x4A6AD78 VA: 0x4A6AD78
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x4A6AEB4 Offset: 0x4A6AEB4 VA: 0x4A6AEB4
		private void OnDestroy() { throw new System.NotImplementedException(); }


		// RVA: 0x4A6AFD4 Offset: 0x4A6AFD4 VA: 0x4A6AFD4
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4A6AFDC Offset: 0x4A6AFDC VA: 0x4A6AFDC
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
