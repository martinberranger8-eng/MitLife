namespace BitLife.UI.Containers
{
	public sealed class TranslationFailureToast : MonoBehaviour // TypeDefIndex: 7108
	{
		// Fields
		private const string ResourcePath = "TranslationFailureWarning";
		private const string Message = "Couldn\'t translate. Showing English for now.";
		private const float DesignUnit = 3.1846154;
		private const float Width = 945.83075;
		private const float Height = 98.723076;
		private const float IconInset = 12.7384615;
		private const float IconSize = 73.246155;
		private const float FontSize = 35.03077;
		private const float CapsuleOffset = 3.1846154;
		private const float StrokeWidth = 6.3692307;
		private const float CornerRadius = 66.87692;
		private const float ShadowOffset = 6.3692307;
		private const float TextLeft = 130.56923;
		private const float TextRight = 57.32308;
		private const float TextVerticalInset = 25.476923;
		private const float Margin = 38.215385;
		private const float GapBelowHeroBar = 31.846153;
		private const float VisibleSeconds = 10;
		private const float FadeSeconds = 0.25;
		private static TranslationFailureToast instance; // 0x0
		private readonly Vector3[] heroCorners; // 0x20
		private RectTransform parentRect; // 0x28
		private RectTransform heroBarRect; // 0x30
		private RectTransform rect; // 0x38
		private CanvasGroup canvasGroup; // 0x40
		private TextMeshProUGUI label; // 0x48
		private Image capsuleShadow; // 0x50
		private Image capsuleBorder; // 0x58
		private Image capsuleFill; // 0x60
		private Coroutine hideRoutine; // 0x68
		private float layoutWidth; // 0x70

		// Properties
		public static bool IsVisible { get; }

		// Methods

		// RVA: 0x47F1EC0 Offset: 0x47F1EC0 VA: 0x47F1EC0
		public static bool get_IsVisible() { throw new System.NotImplementedException(); }


		// RVA: 0x47F2008 Offset: 0x47F2008 VA: 0x47F2008
		public static void Show(RectTransform parent, RectTransform heroBar) { throw new System.NotImplementedException(); }


		// RVA: 0x47F22F8 Offset: 0x47F22F8 VA: 0x47F22F8
		private bool Initialize() { throw new System.NotImplementedException(); }


		// RVA: 0x47F3220 Offset: 0x47F3220 VA: 0x47F3220
		private static Image CreateCapsuleImage(string name, RectTransform parent, Sprite sprite, Color color) { throw new System.NotImplementedException(); }


		// RVA: 0x47F35D8 Offset: 0x47F35D8 VA: 0x47F35D8
		private static void SetCornerRadius(Image image, float radius) { throw new System.NotImplementedException(); }


		// RVA: 0x47F2DF8 Offset: 0x47F2DF8 VA: 0x47F2DF8
		private void Present(RectTransform parent, RectTransform heroBar) { throw new System.NotImplementedException(); }


		// RVA: 0x47F3BCC Offset: 0x47F3BCC VA: 0x47F3BCC
		private void LateUpdate() { throw new System.NotImplementedException(); }


		// RVA: 0x47F3638 Offset: 0x47F3638 VA: 0x47F3638
		private void UpdateLayout() { throw new System.NotImplementedException(); }


		// RVA: 0x47F3B58 Offset: 0x47F3B58 VA: 0x47F3B58
		private IEnumerator HideAfterDelay() { throw new System.NotImplementedException(); }


		// RVA: 0x47F3CB8 Offset: 0x47F3CB8 VA: 0x47F3CB8
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x47F3D34 Offset: 0x47F3D34 VA: 0x47F3D34
		private void OnDestroy() { throw new System.NotImplementedException(); }


		// RVA: 0x47F3E0C Offset: 0x47F3E0C VA: 0x47F3E0C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
