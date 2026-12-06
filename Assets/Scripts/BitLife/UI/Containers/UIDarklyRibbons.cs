namespace BitLife.UI.Containers
{
	public class UIDarklyRibbons : UIDarkly // TypeDefIndex: 7105
	{
		// Fields
		public static UIDarklyRibbons Screen; // 0x0
		private const int PHONE_COLUMNS = 3;
		private const int TABLET_COLUMNS = 4;
		private const float TILE_ASPECT = 1.2;
		private const float MIN_TOP_INSET = 49;
		[CompilerGenerated]
		private bool <HasEquippedThisVisit>k__BackingField; // 0x60
		[SerializeField]
		private CandyText totalLevelText; // 0x68
		[SerializeField]
		private UIRibbonRewardTrack rewardTrack; // 0x70
		[SerializeField]
		private CandyScroller scroller; // 0x78
		[SerializeField]
		private GridLayoutGroup grid; // 0x80
		[SerializeField]
		private UIRibbonTile tileTemplate; // 0x88
		[SerializeField]
		private RectTransform header; // 0x90
		private UIListPool<UIRibbonTile> _tiles; // 0x98
		private float _lastGridWidth; // 0xA0
		private bool _topInsetBaseCaptured; // 0xA4
		private float _headerBaseY; // 0xA8
		private float _scrollBaseTop; // 0xAC

		// Properties
		public bool HasEquippedThisVisit { get; set; }
		public IReadOnlyList<UIRibbonTile> Tiles { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x47EF64C Offset: 0x47EF64C VA: 0x47EF64C
		public bool get_HasEquippedThisVisit() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x47EF654 Offset: 0x47EF654 VA: 0x47EF654
		private void set_HasEquippedThisVisit(bool value) { throw new System.NotImplementedException(); }

		// RVA: 0x47EF65C Offset: 0x47EF65C VA: 0x47EF65C
		public List<string> GetVisibleRibbonIds() { throw new System.NotImplementedException(); }

		// RVA: 0x47EFA38 Offset: 0x47EFA38 VA: 0x47EFA38
		public IReadOnlyList<UIRibbonTile> get_Tiles() { throw new System.NotImplementedException(); }

		// RVA: 0x47EFB28 Offset: 0x47EFB28 VA: 0x47EFB28
		public void Setup() { throw new System.NotImplementedException(); }

		// RVA: 0x47EFD68 Offset: 0x47EFD68 VA: 0x47EFD68
		private void ApplyTopInset() { throw new System.NotImplementedException(); }

		// RVA: 0x47F0348 Offset: 0x47F0348 VA: 0x47F0348
		private void ScrollToTop() { throw new System.NotImplementedException(); }

		// RVA: 0x47F018C Offset: 0x47F018C VA: 0x47F018C
		public void RefreshData() { throw new System.NotImplementedException(); }

		// RVA: 0x47F04CC Offset: 0x47F04CC VA: 0x47F04CC
		private static List<string> GetDisplayOrder() { throw new System.NotImplementedException(); }

		// RVA: 0x47F0BA4 Offset: 0x47F0BA4 VA: 0x47F0BA4 Slot: 21
		public override void RebuildUI() { throw new System.NotImplementedException(); }

		// RVA: 0x47F0BA8 Offset: 0x47F0BA8 VA: 0x47F0BA8
		private void OnTileCreated(UIRibbonTile tile) { throw new System.NotImplementedException(); }

		// RVA: 0x47F0D14 Offset: 0x47F0D14 VA: 0x47F0D14
		private void OnTileClicked(string id) { throw new System.NotImplementedException(); }

		// RVA: 0x47F0D2C Offset: 0x47F0D2C VA: 0x47F0D2C
		private void Update() { throw new System.NotImplementedException(); }

		// RVA: 0x47F087C Offset: 0x47F087C VA: 0x47F087C
		private void UpdateGridLayout(bool force) { throw new System.NotImplementedException(); }

		// RVA: 0x47F0D34 Offset: 0x47F0D34 VA: 0x47F0D34
		public static bool IsTablet() { throw new System.NotImplementedException(); }

		// RVA: 0x47EFFB0 Offset: 0x47EFFB0 VA: 0x47EFFB0
		private void Subscribe() { throw new System.NotImplementedException(); }

		// RVA: 0x47F0F74 Offset: 0x47F0F74 VA: 0x47F0F74
		private void HandleRibbonUnequiped(string obj) { throw new System.NotImplementedException(); }

		// RVA: 0x47F0F7C Offset: 0x47F0F7C VA: 0x47F0F7C
		private void HandleRibbonEquiped(string obj) { throw new System.NotImplementedException(); }

		// RVA: 0x47F0E20 Offset: 0x47F0E20 VA: 0x47F0E20
		private void Unsubscribe() { throw new System.NotImplementedException(); }

		// RVA: 0x47F0F88 Offset: 0x47F0F88 VA: 0x47F0F88
		private void HandleRibbonChanged(string ribbonId) { throw new System.NotImplementedException(); }

		// RVA: 0x47F0F8C Offset: 0x47F0F8C VA: 0x47F0F8C
		private void HandleRibbonsChanged() { throw new System.NotImplementedException(); }

		// RVA: 0x47F10A8 Offset: 0x47F10A8 VA: 0x47F10A8
		private void OnDestroy() { throw new System.NotImplementedException(); }

		// RVA: 0x47F1108 Offset: 0x47F1108 VA: 0x47F1108
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
