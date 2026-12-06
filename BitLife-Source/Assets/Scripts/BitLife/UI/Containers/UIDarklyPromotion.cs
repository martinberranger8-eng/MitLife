namespace BitLife.UI.Containers
{
	public class UIDarklyPromotion : UIDarkly // TypeDefIndex: 7193
	{
		// Fields
		public const string TEMPLATE_ID_LARGE_PRIMARY_BUTTON_ONLY = "large_primary_button_only";
		public const string TEMPLATE_ID_MEDIUM_PRIMARY_BUTTON_ONLY = "medium_primary_button_only";
		public const string TEMPLATE_ID_LARGE_TWO_BUTTONS = "large_two_buttons";
		[SerializeField]
		private PromotionalButtonOverlay _large_primary_button_only; // 0x60
		[SerializeField]
		private PromotionalButtonOverlay _medium_primary_button_only; // 0x68
		[SerializeField]
		private PromotionalButtonOverlay _large_two_buttons; // 0x70
		[SerializeField]
		private Transform _contentParent; // 0x78
		private PromotionalButtonOverlay _currentOverlay; // 0x80
		private ConfidenceVisualPromoTelemetryContext _telemetryContext; // 0x88
		private bool _viewTracked; // 0x90
		private bool _interactionTracked; // 0x91

		// Methods

		// RVA: 0x4831D2C Offset: 0x4831D2C VA: 0x4831D2C
		public bool SetData(TriggerPromotionVariant data, ConfidenceVisualPromoTelemetryContext telemetryContext) { throw new System.NotImplementedException(); }


		// RVA: 0x4832098 Offset: 0x4832098 VA: 0x4832098
		public void TrackViewed() { throw new System.NotImplementedException(); }


		// RVA: 0x4832158 Offset: 0x4832158 VA: 0x4832158
		public void TrackDismissal() { throw new System.NotImplementedException(); }


		// RVA: 0x4832280 Offset: 0x4832280 VA: 0x4832280
		private void CurrentOverlayOnOnButtonPressed(ConfidenceVisualPromoClickedOn clickedOn, ConfidenceAction actionToPerform) { throw new System.NotImplementedException(); }


		// RVA: 0x4832438 Offset: 0x4832438 VA: 0x4832438
		private void CurrentOverlayOnExitButtonPressed() { throw new System.NotImplementedException(); }


		// RVA: 0x48321A4 Offset: 0x48321A4 VA: 0x48321A4
		private void TrackInteraction(ConfidenceVisualPromoClickedOn clickedOn) { throw new System.NotImplementedException(); }


		// RVA: 0x4832384 Offset: 0x4832384 VA: 0x4832384
		private void Exit() { throw new System.NotImplementedException(); }


		// RVA: 0x483254C Offset: 0x483254C VA: 0x483254C
		private void OnDestroy() { throw new System.NotImplementedException(); }


		// RVA: 0x48326AC Offset: 0x48326AC VA: 0x48326AC
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
