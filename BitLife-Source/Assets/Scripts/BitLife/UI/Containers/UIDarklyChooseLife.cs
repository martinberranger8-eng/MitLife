namespace BitLife.UI.Containers
{
	public class UIDarklyChooseLife : UIDarkly // TypeDefIndex: 7136
	{
		// Fields
		private const float TITLE_TO_DETAILES_SPACE = 25;
		[SerializeField]
		private RectTransform stack; // 0x60
		[SerializeField]
		private CandyText continueDetails; // 0x68
		[SerializeField]
		private CandyButton moreInfoButton; // 0x70
		[SerializeField]
		private CandyButton continueAsChildButton; // 0x78
		[SerializeField]
		private GameObject separatorParent; // 0x80
		[SerializeField]
		private CandyImage separator; // 0x88
		[SerializeField]
		private CandyButton newLifeButton; // 0x90
		[SerializeField]
		private CandyButton customLifeButton; // 0x98
		[SerializeField]
		private CandyButton tryAgainButton; // 0xA0
		private ArrayList childArray; // 0xA8
		private bool bitizenOverride; // 0xB0

		// Methods

		// RVA: 0x4801998 Offset: 0x4801998 VA: 0x4801998
		public ArrayList GetChildArray() { throw new System.NotImplementedException(); }


		// RVA: 0x48019A0 Offset: 0x48019A0 VA: 0x48019A0
		public float GetTopOfRect() { throw new System.NotImplementedException(); }


		// RVA: 0x4801AE0 Offset: 0x4801AE0 VA: 0x4801AE0
		public void Setup() { throw new System.NotImplementedException(); }


		// RVA: 0x4802468 Offset: 0x4802468 VA: 0x4802468
		private string GetTextForDetailsLabel() { throw new System.NotImplementedException(); }


		// RVA: 0x4802704 Offset: 0x4802704 VA: 0x4802704
		private void TryAgainButtonPress() { throw new System.NotImplementedException(); }


		// RVA: 0x48027E4 Offset: 0x48027E4 VA: 0x48027E4
		private void NewCustomLifeButtonPress() { throw new System.NotImplementedException(); }


		// RVA: 0x4802808 Offset: 0x4802808 VA: 0x4802808
		private void NewRandomLifeButtonPress() { throw new System.NotImplementedException(); }


		// RVA: 0x48028E8 Offset: 0x48028E8 VA: 0x48028E8
		private void ContinueAsChildButtonPress() { throw new System.NotImplementedException(); }


		// RVA: 0x4802A84 Offset: 0x4802A84 VA: 0x4802A84
		private void MoreInfoButtonPress() { throw new System.NotImplementedException(); }


		// RVA: 0x4802778 Offset: 0x4802778 VA: 0x4802778
		private IEnumerator TryAgainDelay() { throw new System.NotImplementedException(); }


		// RVA: 0x480287C Offset: 0x480287C VA: 0x480287C
		private IEnumerator CreateNewRandomDelay() { throw new System.NotImplementedException(); }


		// RVA: 0x4802A18 Offset: 0x4802A18 VA: 0x4802A18
		private IEnumerator ContinueAsDelay() { throw new System.NotImplementedException(); }


		// RVA: 0x4802B64 Offset: 0x4802B64 VA: 0x4802B64
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
