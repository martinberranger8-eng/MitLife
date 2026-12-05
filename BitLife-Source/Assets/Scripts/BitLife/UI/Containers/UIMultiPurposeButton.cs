namespace BitLife.UI.Containers
{
	public class UIMultiPurposeButton : MonoBehaviour // TypeDefIndex: 7272
	{
		// Fields
		private const string BitLifeCommunityText = "BitLife Community...";
		private const string NewHeirloomText = "New Heirloom!";
		private const string PrayText = "Pray";
		private const string AddYourFriendsText = "Add your friends...";
		private const string NewPurchaseText = "New Purchase!";
		[SerializeField]
		private CandyButton button; // 0x20
		[SerializeField]
		private CandyImage background; // 0x28
		[SerializeField]
		private CandyImage icon; // 0x30
		[SerializeField]
		private CandyText title; // 0x38
		private bool isOnScreen; // 0x40
		private int contentType; // 0x44

		// Methods

		// RVA: 0x48799B4 Offset: 0x48799B4 VA: 0x48799B4
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x48799BC Offset: 0x48799BC VA: 0x48799BC
		public void Setup(int contentType) { throw new System.NotImplementedException(); }


		// RVA: 0x487A298 Offset: 0x487A298 VA: 0x487A298
		private void ButtonPress() { throw new System.NotImplementedException(); }


		// RVA: 0x487A768 Offset: 0x487A768 VA: 0x487A768
		private IEnumerator ShowScenarioHeirloom(SimHeirloom heirloom, int numRetries, float intervalSeconds = 1) { throw new System.NotImplementedException(); }

		// RVA: 0x487A7F4 Offset: 0x487A7F4 VA: 0x487A7F4
		private void ShowScenarioHeirloomTextOnly(SimHeirloom heirloom) { throw new System.NotImplementedException(); }


		// RVA: 0x487A978 Offset: 0x487A978 VA: 0x487A978
		public void Show(float delay = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x487AA18 Offset: 0x487AA18 VA: 0x487AA18
		private IEnumerator ShowAnimation(float delay = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x487A6C8 Offset: 0x487A6C8 VA: 0x487A6C8
		public void Hide(float delay = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x487AA9C Offset: 0x487AA9C VA: 0x487AA9C
		private IEnumerator HideAnimation(float delay = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x487AB20 Offset: 0x487AB20 VA: 0x487AB20
		public string BuildRandomName() { throw new System.NotImplementedException(); }


		// RVA: 0x487ACD4 Offset: 0x487ACD4 VA: 0x487ACD4
		public bool IsOnScreen() { throw new System.NotImplementedException(); }


		// RVA: 0x487ACDC Offset: 0x487ACDC VA: 0x487ACDC
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
