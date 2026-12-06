namespace BitLife.UI.CandyObjects
{
	[RequireComponent(typeof(RectTransform))]
	[RequireComponent(typeof(ScrollRect))]
	[RequireComponent(typeof(Canvas))]
	[RequireComponent(typeof(GraphicRaycaster))]
	public class CandyScroller : MonoBehaviour, IguiObject, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IDragHandler, IBeginDragHandler, IEndDragHandler // TypeDefIndex: 7091
	{
		// Fields
		[SerializeField]
		private RectTransform rect; // 0x20
		[SerializeField]
		private ScrollRect scrollRect; // 0x28
		[SerializeField]
		private Image frameBorderImage; // 0x30
		[SerializeField]
		private Scrollbar verticalScrollBar; // 0x38
		[SerializeField]
		private Action onScrollReleaseMethod; // 0x40
		private bool isScrolling; // 0x48
		private Image _blocker; // 0x50
		[SerializeField]
		private bool _overrideDisableBloker; // 0x58

		// Methods

		// RVA: 0x47E2BBC Offset: 0x47E2BBC VA: 0x47E2BBC
		private void Start() { throw new System.NotImplementedException(); }


		// RVA: 0x47E2DDC Offset: 0x47E2DDC VA: 0x47E2DDC
		private bool IsBlockerEnabled() { throw new System.NotImplementedException(); }


		// RVA: 0x47E2C74 Offset: 0x47E2C74 VA: 0x47E2C74
		private void SetupBlocker() { throw new System.NotImplementedException(); }


		// RVA: 0x47E2E0C Offset: 0x47E2E0C VA: 0x47E2E0C
		private void OnValueChangeListener(Vector2 pos) { throw new System.NotImplementedException(); }


		// RVA: 0x47E2E6C Offset: 0x47E2E6C VA: 0x47E2E6C Slot: 5
		public void Constructor(IguiOptions boxedOptions) { throw new System.NotImplementedException(); }


		// RVA: 0x47E3248 Offset: 0x47E3248 VA: 0x47E3248
		public ScrollRect GetScrollRect() { throw new System.NotImplementedException(); }


		// RVA: 0x47DD5BC Offset: 0x47DD5BC VA: 0x47DD5BC Slot: 9
		public void OnPointerUp(PointerEventData eventData) { throw new System.NotImplementedException(); }


		// RVA: 0x47E3250 Offset: 0x47E3250 VA: 0x47E3250 Slot: 8
		public void OnPointerDown(PointerEventData eventData) { throw new System.NotImplementedException(); }


		// RVA: 0x47E3254 Offset: 0x47E3254 VA: 0x47E3254 Slot: 10
		public void OnDrag(PointerEventData eventData) { throw new System.NotImplementedException(); }


		// RVA: 0x47E3270 Offset: 0x47E3270 VA: 0x47E3270 Slot: 12
		public void OnEndDrag(PointerEventData eventData) { throw new System.NotImplementedException(); }


		// RVA: 0x47DD23C Offset: 0x47DD23C VA: 0x47DD23C Slot: 11
		public void OnBeginDrag(PointerEventData eventData) { throw new System.NotImplementedException(); }


		// RVA: 0x47E3444 Offset: 0x47E3444 VA: 0x47E3444
		private void DelayDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x47E3310 Offset: 0x47E3310 VA: 0x47E3310
		private void SetBlocker(bool active) { throw new System.NotImplementedException(); }


		// RVA: 0x47E3474 Offset: 0x47E3474 VA: 0x47E3474
		public void SetScrollReleaseDelegateMethod(Action method) { throw new System.NotImplementedException(); }


		// RVA: 0x47DF4E4 Offset: 0x47DF4E4 VA: 0x47DF4E4
		public void SetBackgroundColor(Color color) { throw new System.NotImplementedException(); }


		// RVA: 0x47E347C Offset: 0x47E347C VA: 0x47E347C
		public float GetVerticalScrollBarPos() { throw new System.NotImplementedException(); }


		// RVA: 0x47E3498 Offset: 0x47E3498 VA: 0x47E3498
		public Scrollbar GetVerticalScrollBar() { throw new System.NotImplementedException(); }


		// RVA: 0x47E34A0 Offset: 0x47E34A0 VA: 0x47E34A0
		public void SetScrollBarPos(float value) { throw new System.NotImplementedException(); }


		// RVA: 0x47E34BC Offset: 0x47E34BC VA: 0x47E34BC
		public bool IsScrolling() { throw new System.NotImplementedException(); }


		// RVA: 0x47E34C4 Offset: 0x47E34C4 VA: 0x47E34C4 Slot: 4
		public Vector2 GetActualSize() { throw new System.NotImplementedException(); }


		// RVA: 0x47E2F7C Offset: 0x47E2F7C VA: 0x47E2F7C Slot: 7
		public void SetSize(Vector2 size) { throw new System.NotImplementedException(); }


		// RVA: 0x47E2F98 Offset: 0x47E2F98 VA: 0x47E2F98
		public void SetScrollingAllowedHorizontal(bool isAllowed) { throw new System.NotImplementedException(); }


		// RVA: 0x47E2FC4 Offset: 0x47E2FC4 VA: 0x47E2FC4
		public void SetScrollingAllowedVertical(bool isAllowed) { throw new System.NotImplementedException(); }


		// RVA: 0x47E2FF0 Offset: 0x47E2FF0 VA: 0x47E2FF0
		public void SetIsShowingScrollbars(bool isShowing) { throw new System.NotImplementedException(); }


		// RVA: 0x47E3044 Offset: 0x47E3044 VA: 0x47E3044
		public void SetContent(GameObject content) { throw new System.NotImplementedException(); }


		// RVA: 0x47E34E0 Offset: 0x47E34E0 VA: 0x47E34E0
		public void SetContentAnchoredPosition(Vector2 pos) { throw new System.NotImplementedException(); }


		// RVA: 0x47E3508 Offset: 0x47E3508 VA: 0x47E3508 Slot: 6
		public void SetHeightConstraint() { throw new System.NotImplementedException(); }


		// RVA: 0x47E350C Offset: 0x47E350C VA: 0x47E350C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
