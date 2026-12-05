namespace BitLife.UI
{
	public sealed class InfoButtonCallout : MonoBehaviour // TypeDefIndex: 6876
	{
		// Fields
		[SerializeField]
		private RectTransform reveal; // 0x20
		[SerializeField]
		private RectTransform capsule; // 0x28
		[SerializeField]
		private TextMeshProUGUI label; // 0x30
		[SerializeField]
		private Image ring; // 0x38
		[SerializeField]
		private float horizontalPadding; // 0x40
		[SerializeField]
		private float verticalPadding; // 0x44
		[SerializeField]
		private float minimumHeight; // 0x48
		[SerializeField]
		private float safeAreaPadding; // 0x4C
		[SerializeField]
		private float revealSeconds; // 0x50
		private bool presented; // 0x54
		private bool acknowledged; // 0x55
		private bool labelSuppressed; // 0x56
		private bool animating; // 0x57
		private bool enabledOnce; // 0x58
		private float progress; // 0x5C
		private double revealStartedAt; // 0x60
		private float fullWidth; // 0x68
		private Rect lastSafeArea; // 0x6C
		private Vector3 lastPosition; // 0x7C
		private Vector3 lastScale; // 0x88
		private Canvas parentCanvas; // 0x98

		// Properties
		private bool HasReferences { get; }

		// Methods

		// RVA: 0x469D36C Offset: 0x469D36C VA: 0x469D36C
		private bool get_HasReferences() { throw new System.NotImplementedException(); }


		// RVA: 0x469D4B8 Offset: 0x469D4B8 VA: 0x469D4B8
		private void Awake() { throw new System.NotImplementedException(); }


		// RVA: 0x469D6A0 Offset: 0x469D6A0 VA: 0x469D6A0
		private void OnEnable() { throw new System.NotImplementedException(); }


		// RVA: 0x469D9DC Offset: 0x469D9DC VA: 0x469D9DC
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x469D9F0 Offset: 0x469D9F0 VA: 0x469D9F0
		public void ShowOnce(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x469DB3C Offset: 0x469DB3C VA: 0x469DB3C
		public void SetText(string text) { throw new System.NotImplementedException(); }


		// RVA: 0x469DC24 Offset: 0x469DC24 VA: 0x469DC24
		public void Dismiss() { throw new System.NotImplementedException(); }


		// RVA: 0x469DC38 Offset: 0x469DC38 VA: 0x469DC38
		public void SetLabelSuppressed(bool suppressed) { throw new System.NotImplementedException(); }


		// RVA: 0x469DD04 Offset: 0x469DD04 VA: 0x469DD04
		private void LateUpdate() { throw new System.NotImplementedException(); }


		// RVA: 0x469D714 Offset: 0x469D714 VA: 0x469D714
		private void RefreshLayout() { throw new System.NotImplementedException(); }


		// RVA: 0x469E03C Offset: 0x469E03C VA: 0x469E03C
		private float AvailableWidth() { throw new System.NotImplementedException(); }


		// RVA: 0x469DFE4 Offset: 0x469DFE4 VA: 0x469DFE4
		private void ApplyReveal() { throw new System.NotImplementedException(); }


		// RVA: 0x469D554 Offset: 0x469D554 VA: 0x469D554
		private void SetVisible(bool visible) { throw new System.NotImplementedException(); }


		// RVA: 0x469E2A8 Offset: 0x469E2A8 VA: 0x469E2A8
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
