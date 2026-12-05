namespace BitLife.UI.SupportObjects
{
	public class UIStatsBarGraphs : MonoBehaviour, IguiObject // TypeDefIndex: 6947
	{
		// Fields
		[SerializeField]
		private RectTransform rect; // 0x20
		[SerializeField]
		private GameObject barGraphColumnParent; // 0x28
		[SerializeField]
		private CandyImage shadow; // 0x30
		private int lifeEventTheme; // 0x38
		private float barHeight; // 0x3C
		private float spacingBetweenBars; // 0x40
		private float boostOverlayHeight; // 0x44
		private float emojiPosX; // 0x48
		private float warningPosX; // 0x4C
		private float statsPosX; // 0x50
		private float Scale; // 0x54
		private List<UIStatsBar> statBars; // 0x58

		// Properties
		private float TitlePosX { get; }
		private Vector2 EmojiSize { get; }
		private bool IsVampire { get; }
		public RectTransform Rect { get; }

		// Methods

		// RVA: 0x46B26AC Offset: 0x46B26AC VA: 0x46B26AC
		private float get_TitlePosX() { throw new System.NotImplementedException(); }


		// RVA: 0x46B26CC Offset: 0x46B26CC VA: 0x46B26CC
		private Vector2 get_EmojiSize() { throw new System.NotImplementedException(); }


		// RVA: 0x46B26D8 Offset: 0x46B26D8 VA: 0x46B26D8
		private bool get_IsVampire() { throw new System.NotImplementedException(); }


		// RVA: 0x46B2738 Offset: 0x46B2738 VA: 0x46B2738
		public RectTransform get_Rect() { throw new System.NotImplementedException(); }


		// RVA: 0x46B2740 Offset: 0x46B2740 VA: 0x46B2740
		private void Initialize(int numBars) { throw new System.NotImplementedException(); }


		// RVA: 0x46B2798 Offset: 0x46B2798 VA: 0x46B2798 Slot: 5
		public void Constructor(IguiOptions boxedOptions) { throw new System.NotImplementedException(); }


		// RVA: 0x46B3324 Offset: 0x46B3324 VA: 0x46B3324
		public void UpdateStatsBarGraphs(UIStatsDataObject data) { throw new System.NotImplementedException(); }


		// RVA: 0x46B3570 Offset: 0x46B3570 VA: 0x46B3570
		public void SetToGrayScale() { throw new System.NotImplementedException(); }


		// RVA: 0x46B3690 Offset: 0x46B3690 VA: 0x46B3690
		public void TranslateBars() { throw new System.NotImplementedException(); }


		// RVA: 0x46B3298 Offset: 0x46B3298 VA: 0x46B3298
		private void SetBarPosX(bool hasWarning) { throw new System.NotImplementedException(); }


		// RVA: 0x46B2ED0 Offset: 0x46B2ED0 VA: 0x46B2ED0
		private Sprite GetEmoji(UIStatsBar bar) { throw new System.NotImplementedException(); }


		// RVA: 0x46B3810 Offset: 0x46B3810 VA: 0x46B3810
		public void ShowBoost(int attribute, ScenarioBoost boostScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x46B3B78 Offset: 0x46B3B78 VA: 0x46B3B78
		public void HideBoosts() { throw new System.NotImplementedException(); }


		// RVA: 0x46B3988 Offset: 0x46B3988 VA: 0x46B3988
		public void RemoveBoosts() { throw new System.NotImplementedException(); }


		// RVA: 0x46B3D68 Offset: 0x46B3D68 VA: 0x46B3D68 Slot: 4
		public Vector2 GetActualSize() { throw new System.NotImplementedException(); }


		// RVA: 0x46B3DD4 Offset: 0x46B3DD4 VA: 0x46B3DD4 Slot: 6
		public void SetHeightConstraint() { throw new System.NotImplementedException(); }


		// RVA: 0x46B3FB4 Offset: 0x46B3FB4 VA: 0x46B3FB4 Slot: 7
		public void SetSize(Vector2 size) { throw new System.NotImplementedException(); }


		// RVA: 0x46B3FB8 Offset: 0x46B3FB8 VA: 0x46B3FB8
		public void .ctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x46B37D0 Offset: 0x46B37D0 VA: 0x46B37D0
		internal static Sprite <GetEmoji>g__Get|26_0(string name) { throw new System.NotImplementedException(); }
	}

}
