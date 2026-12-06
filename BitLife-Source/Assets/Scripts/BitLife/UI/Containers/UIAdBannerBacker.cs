namespace BitLife.UI.Containers
{
	public class UIAdBannerBacker : MonoBehaviour // TypeDefIndex: 7114
	{
		// Fields
		private const float ANIM_DUR = 0.2;
		private const float WIDTH = 1242;
		[SerializeField]
		private RectTransform rect; // 0x20
		[SerializeField]
		private LayoutElement spacer; // 0x28
		[SerializeField]
		private CandyButton dismissButton; // 0x30
		[SerializeField]
		private CandyImage topLine; // 0x38
		[SerializeField]
		private AccessibleUIGroupRoot uapGroup; // 0x40
		private bool isShowingAds; // 0x48
		private bool AdsAreOff; // 0x49
		private float height; // 0x4C

		// Properties
		public AccessibleUIGroupRoot UapGroup { get; }
		public RectTransform VisibleRect { get; }

		// Methods

		// RVA: 0x47F54E8 Offset: 0x47F54E8 VA: 0x47F54E8
		public AccessibleUIGroupRoot get_UapGroup() { throw new System.NotImplementedException(); }


		// RVA: 0x47F54F0 Offset: 0x47F54F0 VA: 0x47F54F0
		public RectTransform get_VisibleRect() { throw new System.NotImplementedException(); }


		// RVA: 0x47F5550 Offset: 0x47F5550 VA: 0x47F5550
		private void Start() { throw new System.NotImplementedException(); }


		// RVA: 0x47F5610 Offset: 0x47F5610 VA: 0x47F5610
		public void SetTheme() { throw new System.NotImplementedException(); }


		// RVA: 0x47F56F0 Offset: 0x47F56F0 VA: 0x47F56F0
		private float UpdateHeight() { throw new System.NotImplementedException(); }


		// RVA: 0x47F571C Offset: 0x47F571C VA: 0x47F571C
		private void DoPurchaseIAP() { throw new System.NotImplementedException(); }


		// RVA: 0x47F57B8 Offset: 0x47F57B8 VA: 0x47F57B8
		public void TurnOff() { throw new System.NotImplementedException(); }


		// RVA: 0x47F581C Offset: 0x47F581C VA: 0x47F581C
		public void TurnOn() { throw new System.NotImplementedException(); }


		// RVA: 0x47F5878 Offset: 0x47F5878 VA: 0x47F5878
		public float GetHeight() { throw new System.NotImplementedException(); }


		// RVA: 0x47F58A8 Offset: 0x47F58A8 VA: 0x47F58A8
		public void Hide() { throw new System.NotImplementedException(); }


		// RVA: 0x47F58D4 Offset: 0x47F58D4 VA: 0x47F58D4
		public void Show() { throw new System.NotImplementedException(); }


		// RVA: 0x47F57C8 Offset: 0x47F57C8 VA: 0x47F57C8
		private void Remove() { throw new System.NotImplementedException(); }


		// RVA: 0x47F5914 Offset: 0x47F5914 VA: 0x47F5914
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
