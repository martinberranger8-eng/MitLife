namespace Game.Ribbon.UI
{
	public class UIRibbonRewardTrack : MonoBehaviour // TypeDefIndex: 8864
	{
		// Fields
		[SerializeField]
		private UIRibbonRewardEntry entryTemplate; // 0x20
		[Tooltip("Holds the level dots; drawn above the track line and below the cards")]
		[SerializeField]
		private RectTransform levelDotLayer; // 0x28
		[Tooltip("Cloned per segment. Fill = banked Total Ribbon Level (green), secondary fill = progress past that: levels the equipped ribbon is gaining this life (pending XP not banked until the life ends) plus partial XP toward the next level (yellow)")]
		[SerializeField]
		private UISpriteFill levelDotsTemplate; // 0x30
		[Tooltip("Dots between every pair of milestone cards, so all cards are evenly spaced whatever their level gap")]
		[SerializeField]
		[Min(1)]
		private int dotsPerSegment; // 0x38
		private const float WIDTH_PER_DOT = 20;
		private const float DOT_GAP = 6;
		private const float DOT_HEIGHT = 30;
		private const float DOT_MARGIN = 8;
		private const float DEFAULT_CARD_WIDTH = 170;
		private const int MIN_SCROLL_INDEX = 2;
		private readonly List<UIRibbonRewardTrack.DotSegment> _segments; // 0x40
		private UIListPool<UIRibbonRewardEntry> _entries; // 0x48
		private RectMask2D _mask; // 0x50
		private ScrollRect[] _parentScrolls; // 0x58
		private UIRibbonRewardEntry _claimTarget; // 0x60
		private readonly Vector3[] _corners; // 0x68

		// Properties
		private float CardWidth { get; }

		// Methods

		// RVA: 0x4A65C84 Offset: 0x4A65C84 VA: 0x4A65C84
		public void Refresh() { throw new System.NotImplementedException(); }


		// RVA: 0x4A66BA8 Offset: 0x4A66BA8 VA: 0x4A66BA8
		public void ScrollToTarget() { throw new System.NotImplementedException(); }


		// RVA: 0x4A66430 Offset: 0x4A66430 VA: 0x4A66430
		private void SyncDotSegments(List<RibbonReward> rewards) { throw new System.NotImplementedException(); }


		// RVA: 0x4A67554 Offset: 0x4A67554 VA: 0x4A67554
		private UIRibbonRewardTrack.DotSegment GetSegment(int index, Transform content) { throw new System.NotImplementedException(); }


		// RVA: 0x4A678D0 Offset: 0x4A678D0 VA: 0x4A678D0
		private void BindSegment(UIRibbonRewardTrack.DotSegment segment, int fromLevel, int toLevel, int banked, float reached) { throw new System.NotImplementedException(); }


		// RVA: 0x4A67E50 Offset: 0x4A67E50 VA: 0x4A67E50
		private float ToSpan(float progress, float gapWidth, float span) { throw new System.NotImplementedException(); }


		// RVA: 0x4A67CE4 Offset: 0x4A67CE4 VA: 0x4A67CE4
		private float get_CardWidth() { throw new System.NotImplementedException(); }


		// RVA: 0x4A67E14 Offset: 0x4A67E14 VA: 0x4A67E14
		private static float Progress(float level, int fromLevel, int levels) { throw new System.NotImplementedException(); }


		// RVA: 0x4A6678C Offset: 0x4A6678C VA: 0x4A6678C
		private void PositionDots(bool force) { throw new System.NotImplementedException(); }


		// RVA: 0x4A67268 Offset: 0x4A67268 VA: 0x4A67268
		private static float GetReachedLevel() { throw new System.NotImplementedException(); }


		// RVA: 0x4A67EAC Offset: 0x4A67EAC VA: 0x4A67EAC
		private static float LevelProgress(Ribbon ribbon, long extraXp) { throw new System.NotImplementedException(); }


		// RVA: 0x4A67FC0 Offset: 0x4A67FC0 VA: 0x4A67FC0
		private void OnEntryCreated(UIRibbonRewardEntry entry) { throw new System.NotImplementedException(); }


		// RVA: 0x4A680AC Offset: 0x4A680AC VA: 0x4A680AC
		private void LateUpdate() { throw new System.NotImplementedException(); }


		// RVA: 0x4A688EC Offset: 0x4A688EC VA: 0x4A688EC
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x4A66240 Offset: 0x4A66240 VA: 0x4A66240
		private void SetClaimTarget(UIRibbonRewardEntry target) { throw new System.NotImplementedException(); }


		// RVA: 0x4A68470 Offset: 0x4A68470 VA: 0x4A68470
		private bool IsFullyVisible(RectTransform rect) { throw new System.NotImplementedException(); }


		// RVA: 0x4A688F4 Offset: 0x4A688F4 VA: 0x4A688F4
		private bool Contains(RectTransform space, Rect area, RectTransform rect) { throw new System.NotImplementedException(); }


		// RVA: 0x4A68C3C Offset: 0x4A68C3C VA: 0x4A68C3C
		public void .ctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A68CF0 Offset: 0x4A68CF0 VA: 0x4A68CF0
		private bool <IsFullyVisible>b__33_0(ScrollRect s) { throw new System.NotImplementedException(); }

	}

}
