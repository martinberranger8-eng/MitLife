namespace Game.Ribbon.UI
{
	[RequireComponent(typeof(CanvasGroup))]
	public abstract class UIRibbonPopup : UIDarkly // TypeDefIndex: 8884
	{
		// Fields
		private const float MAX_CARD_WIDTH = 1050;
		private const float MIN_SIDE_MARGIN = 60;
		private const float SHOW_SECONDS = 0.2;
		private const float HIDE_SECONDS = 0.15;
		private const float CARD_TOP_ABOVE_CENTER = 470;
		private const float MIN_BOTTOM_MARGIN = 60;
		[SerializeField]
		protected RectTransform card; // 0x60
		private CanvasGroup _group; // 0x68
		private Action _onClosed; // 0x70
		private bool _closing; // 0x78
		private bool _counted; // 0x79
		private bool _revealed; // 0x7A
		private bool _managerAcquired; // 0x7B
		private static int _openCount; // 0x0

		// Properties
		public static bool IsAnyOpen { get; }

		// Methods

		// RVA: 0x4A6EF00 Offset: 0x4A6EF00 VA: 0x4A6EF00
		public static bool get_IsAnyOpen() { throw new System.NotImplementedException(); }

		[RuntimeInitializeOnLoadMethod(1)]
		// RVA: 0x4A6EF54 Offset: 0x4A6EF54 VA: 0x4A6EF54
		private static void ResetStatics() { throw new System.NotImplementedException(); }

		// RVA: -1 Offset: -1
		protected static T Spawn<T>(string resourcePath) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x58C1AE0 Offset: 0x58C1AE0 VA: 0x58C1AE0
		|-UIRibbonPopup.Spawn<object>
		*/

		// RVA: 0x4A6EFA0 Offset: 0x4A6EFA0 VA: 0x4A6EFA0
		protected void Open(Action onClosed) { throw new System.NotImplementedException(); }

		// RVA: 0x4A6F520 Offset: 0x4A6F520 VA: 0x4A6F520
		private void Reveal() { throw new System.NotImplementedException(); }

		// RVA: 0x4A6F75C Offset: 0x4A6F75C VA: 0x4A6F75C Slot: 22
		protected virtual void OnRevealed() { throw new System.NotImplementedException(); }

		// RVA: 0x4A6F760 Offset: 0x4A6F760 VA: 0x4A6F760
		protected void Close() { throw new System.NotImplementedException(); }

		// RVA: 0x4A6F858 Offset: 0x4A6F858 VA: 0x4A6F858
		private void LateUpdate() { throw new System.NotImplementedException(); }

		// RVA: 0x4A6F85C Offset: 0x4A6F85C VA: 0x4A6F85C
		private void PinCardTop() { throw new System.NotImplementedException(); }

		// RVA: 0x4A6FAF0 Offset: 0x4A6FAF0 VA: 0x4A6FAF0
		private void OnDestroy() { throw new System.NotImplementedException(); }

		// RVA: 0x4A6F7EC Offset: 0x4A6F7EC VA: 0x4A6F7EC
		private IEnumerator CloseRoutine() { throw new System.NotImplementedException(); }

		// RVA: 0x4A6F6E8 Offset: 0x4A6F6E8 VA: 0x4A6F6E8
		private IEnumerator Animate(bool show) { throw new System.NotImplementedException(); }

		// RVA: 0x4A6F2FC Offset: 0x4A6F2FC VA: 0x4A6F2FC
		private void SetVisual(float p, bool showing) { throw new System.NotImplementedException(); }

		// RVA: 0x4A6F194 Offset: 0x4A6F194 VA: 0x4A6F194
		private void ApplyTabletLayout() { throw new System.NotImplementedException(); }

		// RVA: 0x4A6FC64 Offset: 0x4A6FC64 VA: 0x4A6FC64
		protected void SetShown(Component element, bool shown) { throw new System.NotImplementedException(); }

		// RVA: 0x4A6FE50 Offset: 0x4A6FE50 VA: 0x4A6FE50
		protected static void PlaySound(SOUND sound) { throw new System.NotImplementedException(); }

		// RVA: 0x4A6FF38 Offset: 0x4A6FF38 VA: 0x4A6FF38
		protected static void PlayHaptic(HapticTypes type = 4) { throw new System.NotImplementedException(); }

		// RVA: 0x4A70074 Offset: 0x4A70074 VA: 0x4A70074
		protected void .ctor() { throw new System.NotImplementedException(); }
	}

}
