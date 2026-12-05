namespace Game.Ribbon.UI
{
	public class UIRibbonEffectsList : MonoBehaviour // TypeDefIndex: 8847
	{
		// Fields
		private const float FOCUS_VIEWPORT_OFFSET = 0.3;
		private const int FOCUS_ROW_COUNT = 3;
		private const float SCROLL_MAX_DISTANCE = 400;
		private const float SCROLL_SPEED_AT_TOP = 900;
		private const float SCROLL_SPEED_AT_BOTTOM = 2400;
		private const float SCROLL_MIN_DURATION = 0.25;
		[SerializeField]
		private CandyScroller scroller; // 0x20
		[SerializeField]
		private RectTransform rowContainer; // 0x28
		[SerializeField]
		private UIRibbonEffectRow rowPrefab; // 0x30
		[SerializeField]
		private LayoutElement layoutElement; // 0x38
		private UIListPool<UIRibbonEffectRow> _rows; // 0x40
		private string _ribbonId; // 0x48
		private int _seenLevel; // 0x50
		private Coroutine _scrollRoutine; // 0x58

		// Properties
		public LayoutElement LayoutElement { get; }

		// Methods

		// RVA: 0x4A5F25C Offset: 0x4A5F25C VA: 0x4A5F25C
		public LayoutElement get_LayoutElement() { throw new System.NotImplementedException(); }


		// RVA: 0x4A5F264 Offset: 0x4A5F264 VA: 0x4A5F264
		public void Setup(string ribbonId, int seenLevel) { throw new System.NotImplementedException(); }


		// RVA: 0x4A5F270 Offset: 0x4A5F270 VA: 0x4A5F270
		public void Refresh() { throw new System.NotImplementedException(); }


		// RVA: 0x4A5F630 Offset: 0x4A5F630 VA: 0x4A5F630
		public void PlayScrollToFocus() { throw new System.NotImplementedException(); }


		// RVA: 0x4A5F6D4 Offset: 0x4A5F6D4 VA: 0x4A5F6D4
		public void StopScroll() { throw new System.NotImplementedException(); }


		// RVA: 0x4A5F774 Offset: 0x4A5F774 VA: 0x4A5F774
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x4A5F55C Offset: 0x4A5F55C VA: 0x4A5F55C
		private int ReachedLevel() { throw new System.NotImplementedException(); }


		// RVA: 0x4A5F708 Offset: 0x4A5F708 VA: 0x4A5F708
		private IEnumerator ScrollToFocusRoutine() { throw new System.NotImplementedException(); }


		// RVA: 0x4A5F7A8 Offset: 0x4A5F7A8 VA: 0x4A5F7A8
		private static float PositionFor(ScrollRect scrollRect, UIRibbonEffectRow row) { throw new System.NotImplementedException(); }


		// RVA: 0x4A5FA4C Offset: 0x4A5FA4C VA: 0x4A5FA4C
		private static float PositionForRange(ScrollRect scrollRect, UIRibbonEffectRow first, UIRibbonEffectRow last) { throw new System.NotImplementedException(); }


		// RVA: 0x4A5FBCC Offset: 0x4A5FBCC VA: 0x4A5FBCC
		private static RectTransform ScrollViewport(ScrollRect scrollRect) { throw new System.NotImplementedException(); }


		// RVA: 0x4A5F830 Offset: 0x4A5F830 VA: 0x4A5F830
		private static bool TryMeasure(ScrollRect scrollRect, UIRibbonEffectRow row, out float rowTop, out float rowHeight, out float viewportHeight, out float scrollable) { throw new System.NotImplementedException(); }


		// RVA: 0x4A5FC9C Offset: 0x4A5FC9C VA: 0x4A5FC9C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
