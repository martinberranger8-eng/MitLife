namespace CandyBusiness.NativeAds
{
	public sealed class GadsmeNativePlacementInteraction : MonoBehaviour, IPointerClickHandler, IEventSystemHandler // TypeDefIndex: 9270
	{
		// Fields
		private const float InteractionTimeoutSeconds = 5;
		private GadsmePlacementBanner _placement; // 0x20
		private bool _interactionInProgress; // 0x28
		private Coroutine _interactionTimeoutCoroutine; // 0x30

		// Methods

		// RVA: 0x4AD648C Offset: 0x4AD648C VA: 0x4AD648C
		public void Initialize(GadsmePlacementBanner placement) { throw new System.NotImplementedException(); }


		// RVA: 0x4AD64F8 Offset: 0x4AD64F8 VA: 0x4AD64F8 Slot: 4
		public void OnPointerClick(PointerEventData eventData) { throw new System.NotImplementedException(); }


		// RVA: 0x4AD6630 Offset: 0x4AD6630 VA: 0x4AD6630
		private IEnumerator ResetInteractionAfterTimeout() { throw new System.NotImplementedException(); }


		// RVA: 0x4AD64C4 Offset: 0x4AD64C4 VA: 0x4AD64C4
		private void ResetInteractionState() { throw new System.NotImplementedException(); }


		// RVA: 0x4AD66C8 Offset: 0x4AD66C8 VA: 0x4AD66C8
		private void OnApplicationFocus(bool hasFocus) { throw new System.NotImplementedException(); }


		// RVA: 0x4AD6700 Offset: 0x4AD6700 VA: 0x4AD6700
		private void OnApplicationPause(bool pauseStatus) { throw new System.NotImplementedException(); }


		// RVA: 0x4AD6738 Offset: 0x4AD6738 VA: 0x4AD6738
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
