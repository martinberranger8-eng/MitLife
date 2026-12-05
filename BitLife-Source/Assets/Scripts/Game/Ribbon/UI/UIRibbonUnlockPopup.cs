namespace Game.Ribbon.UI
{
	public class UIRibbonUnlockPopup : UIRibbonPopup // TypeDefIndex: 8891
	{
		// Fields
		public const string RESOURCE_PATH = "prefabs/Darklies/Darkly_RibbonUnlockPopup";
		[SerializeField]
		private CandyText titleText; // 0x80
		[Tooltip("Title Row: [icon][title][balance spacer] in a HorizontalLayoutGroup.")]
		[SerializeField]
		private RectTransform titleRow; // 0x88
		[Tooltip("Invisible element, same width as the icon, that mirrors it on the right while the title wraps.")]
		[SerializeField]
		private GameObject titleBalanceSpacer; // 0x90
		[SerializeField]
		private CandyText nameText; // 0x98
		[SerializeField]
		private UIRibbonIcon icon; // 0xA0
		[FormerlySerializedAs("taglineText")]
		[SerializeField]
		private CandyText descriptionText; // 0xA8
		[SerializeField]
		private CandyButton continueButton; // 0xB0

		// Methods

		// RVA: 0x4A737C4 Offset: 0x4A737C4 VA: 0x4A737C4
		public static bool TryShow(string ribbonId, Action onContinue) { throw new System.NotImplementedException(); }


		// RVA: 0x4A738D8 Offset: 0x4A738D8 VA: 0x4A738D8
		private void Setup(string ribbonId, Action onContinue) { throw new System.NotImplementedException(); }


		// RVA: 0x4A73B84 Offset: 0x4A73B84 VA: 0x4A73B84
		private void BalanceTitleRow() { throw new System.NotImplementedException(); }


		// RVA: 0x4A73E44 Offset: 0x4A73E44 VA: 0x4A73E44
		private void RebuildTitleRow() { throw new System.NotImplementedException(); }


		// RVA: 0x4A73F34 Offset: 0x4A73F34 VA: 0x4A73F34 Slot: 21
		public override void RebuildUI() { throw new System.NotImplementedException(); }

		// RVA: 0x4A73F38 Offset: 0x4A73F38 VA: 0x4A73F38 Slot: 22
		protected override void OnRevealed() { throw new System.NotImplementedException(); }

		// RVA: 0x4A73F5C Offset: 0x4A73F5C VA: 0x4A73F5C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
