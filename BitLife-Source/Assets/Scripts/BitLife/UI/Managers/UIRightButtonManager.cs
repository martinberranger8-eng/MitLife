namespace BitLife.UI.Managers
{
	public class UIRightButtonManager : MonoBehaviour // TypeDefIndex: 7044
	{
		// Fields
		private static Dictionary<RIGHT_SIDE_BUTTON_TYPE, string> ButtonPrefab; // 0x0
		private static UIRightButtonManager instance; // 0x8
		private UIRightButton marketplaceButton; // 0x20
		private RIGHT_SIDE_BUTTON_TYPE currentMarketplaceType; // 0x28
		private RIGHT_SIDE_BUTTON_TYPE currentShownType; // 0x2C
		private bool _hudActive; // 0x30

		// Methods

		[RuntimeInitializeOnLoadMethod(1)]
		// RVA: 0x47C4A0C Offset: 0x47C4A0C VA: 0x47C4A0C
		private static void InitBeforeSceneLoad() { throw new System.NotImplementedException(); }


		// RVA: 0x47C4AC8 Offset: 0x47C4AC8 VA: 0x47C4AC8
		private static void OnConfidenceHomeScreen() { throw new System.NotImplementedException(); }


		// RVA: 0x47B7F40 Offset: 0x47B7F40 VA: 0x47B7F40
		public void Init() { throw new System.NotImplementedException(); }


		// RVA: 0x47C4C6C Offset: 0x47C4C6C VA: 0x47C4C6C
		private void UpdateMarketplaceType(RIGHT_SIDE_BUTTON_TYPE nextMarketplaceType) { throw new System.NotImplementedException(); }


		// RVA: 0x47C4DCC Offset: 0x47C4DCC VA: 0x47C4DCC
		private UIRightButton LoadMarketplaceButton(RIGHT_SIDE_BUTTON_TYPE buttonType) { throw new System.NotImplementedException(); }


		// RVA: 0x47B9A60 Offset: 0x47B9A60 VA: 0x47B9A60
		public void SetupButtons() { throw new System.NotImplementedException(); }


		// RVA: 0x47C4F9C Offset: 0x47C4F9C VA: 0x47C4F9C
		private void SetupMarketplaceButton() { throw new System.NotImplementedException(); }


		// RVA: 0x47B9A38 Offset: 0x47B9A38 VA: 0x47B9A38
		public void UpdateRightButtonVisibility(float delay = 0.35, float animTime = 0.35) { throw new System.NotImplementedException(); }

		// RVA: 0x47C506C Offset: 0x47C506C VA: 0x47C506C
		private void ShowRightButton(RIGHT_SIDE_BUTTON_TYPE nextShownType, float delay = 0, float animTime = 0.35) { throw new System.NotImplementedException(); }

		// RVA: 0x47B9A98 Offset: 0x47B9A98 VA: 0x47B9A98
		public void HideRightButton() { throw new System.NotImplementedException(); }


		// RVA: 0x47B8E28 Offset: 0x47B8E28 VA: 0x47B8E28
		public void SetMarketplaceButtonHudActive(bool hudActive) { throw new System.NotImplementedException(); }


		// RVA: 0x47C517C Offset: 0x47C517C VA: 0x47C517C
		private void HideMarketplaceButton() { throw new System.NotImplementedException(); }


		// RVA: 0x47C5238 Offset: 0x47C5238 VA: 0x47C5238
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x47C5248 Offset: 0x47C5248 VA: 0x47C5248
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
