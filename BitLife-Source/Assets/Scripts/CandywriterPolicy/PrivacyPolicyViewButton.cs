namespace CandywriterPolicy
{
	public class PrivacyPolicyViewButton : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler // TypeDefIndex: 9240
	{
		// Fields
		[SerializeField]
		private Image overlayShade; // 0x20
		public Action callback; // 0x28
		private bool pointerClicked; // 0x30

		// Methods

		// RVA: 0x4AC87B4 Offset: 0x4AC87B4 VA: 0x4AC87B4
		public void SetCallback(Action callback) { throw new System.NotImplementedException(); }


		// RVA: 0x4AC87BC Offset: 0x4AC87BC VA: 0x4AC87BC Slot: 4
		public void OnPointerDown(PointerEventData eventData) { throw new System.NotImplementedException(); }


		// RVA: 0x4AC87F4 Offset: 0x4AC87F4 VA: 0x4AC87F4 Slot: 5
		public void OnPointerUp(PointerEventData eventData) { throw new System.NotImplementedException(); }


		// RVA: 0x4AC8974 Offset: 0x4AC8974 VA: 0x4AC8974
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
