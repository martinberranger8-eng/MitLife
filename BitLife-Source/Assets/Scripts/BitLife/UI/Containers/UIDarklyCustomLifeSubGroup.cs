namespace BitLife.UI.Containers
{
	public class UIDarklyCustomLifeSubGroup : UIDarkly // TypeDefIndex: 7153
	{
		// Fields
		[SerializeField]
		private CandyImage titleEmoji; // 0x60
		[SerializeField]
		private CandyText details; // 0x68
		[SerializeField]
		private Transform contentParent; // 0x70
		[SerializeField]
		private CandyButton darklyButton; // 0x78
		[SerializeField]
		private GameObject separator; // 0x80
		[SerializeField]
		private GameObject endSpace; // 0x88
		[SerializeField]
		private ConstraintContentSizeFitter fitter; // 0x90
		[SerializeField]
		private RectTransform titleContainer; // 0x98
		[SerializeField]
		private CandyScroller scroller; // 0xA0
		private List<string> items; // 0xA8
		private int chosenGender; // 0xB0
		private string chosenCountryName; // 0xB8
		private string chosenCity; // 0xC0
		private int chosenRoyalRank; // 0xC8
		private int chosenSpecialTalent; // 0xCC
		private List<Transform> buttonsForIndex; // 0xD0
		private Dictionary<int, int> childArrayIndexToSiblingIndex; // 0xD8
		private List<GameObject> contents; // 0xE0

		// Properties
		public virtual bool ShouldTranslateUI { get; }

		// Methods

		// RVA: 0x4808090 Offset: 0x4808090 VA: 0x4808090 Slot: 22
		private void Reset() { throw new System.NotImplementedException(); }


		// RVA: 0x48081D4 Offset: 0x48081D4 VA: 0x48081D4
		private void DestroyContents() { throw new System.NotImplementedException(); }


		// RVA: 0x4808310 Offset: 0x4808310 VA: 0x4808310 Slot: 8
		public override void UpdateDarklyLayout() { throw new System.NotImplementedException(); }

		// RVA: 0x480864C Offset: 0x480864C VA: 0x480864C Slot: 7
		public void Setup(int subGroupType, DataCountry country, int gender, string city) { throw new System.NotImplementedException(); }


		// RVA: 0x4809B68 Offset: 0x4809B68 VA: 0x4809B68
		private string EmojiStringForRoyalStatusForIndex(int count, DataCountry country) { throw new System.NotImplementedException(); }


		// RVA: 0x4809C10 Offset: 0x4809C10 VA: 0x4809C10 Slot: 10
		public override int GetChildIndex(int siblingIndex) { throw new System.NotImplementedException(); }

		// RVA: 0x4809FE4 Offset: 0x4809FE4 VA: 0x4809FE4 Slot: 9
		private void ShowCustomCityScenario() { throw new System.NotImplementedException(); }


		// RVA: 0x480A0AC Offset: 0x480A0AC VA: 0x480A0AC Slot: 19
		public int GetChosenGender() { throw new System.NotImplementedException(); }


		// RVA: 0x480A0B4 Offset: 0x480A0B4 VA: 0x480A0B4
		public string GetChosenCountryName() { throw new System.NotImplementedException(); }


		// RVA: 0x480A0BC Offset: 0x480A0BC VA: 0x480A0BC
		public string GetChosenCity() { throw new System.NotImplementedException(); }


		// RVA: 0x480A0C4 Offset: 0x480A0C4 VA: 0x480A0C4
		public int GetChosenRoyalRank() { throw new System.NotImplementedException(); }


		// RVA: 0x480A0CC Offset: 0x480A0CC VA: 0x480A0CC
		public int GetChosenSpecialTalent() { throw new System.NotImplementedException(); }


		// RVA: 0x480A0D4 Offset: 0x480A0D4 VA: 0x480A0D4
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
