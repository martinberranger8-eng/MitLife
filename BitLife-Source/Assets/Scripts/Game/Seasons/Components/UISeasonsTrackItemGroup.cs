namespace Game.Seasons.Components
{
	public class UISeasonsTrackItemGroup : MonoBehaviour // TypeDefIndex: 8705
	{
		// Fields
		[SerializeField]
		private Toggle toggleOrdinal; // 0x20
		[SerializeField]
		private TextMeshProUGUI textOrdinal; // 0x28
		[SerializeField]
		private List<UISeasonsTrackItem> items; // 0x30
		[SerializeField]
		private Image imageTrackRowDivider; // 0x38
		[SerializeField]
		private Image imageTrackRowDividerActive; // 0x40
		[SerializeField]
		private Image imageDivider; // 0x48
		[SerializeField]
		private Image imageDividerActive; // 0x50
		[SerializeField]
		private Image imageDividerActiveBot; // 0x58
		[CompilerGenerated]
		private bool <IsUnlockable>k__BackingField; // 0x60
		[CompilerGenerated]
		private bool <IsRedeemable>k__BackingField; // 0x61
		[CompilerGenerated]
		private bool <HasBitsRequired>k__BackingField; // 0x62

		// Properties
		public bool IsUnlockable { get; set; }
		public bool IsRedeemable { get; set; }
		public bool HasBitsRequired { get; set; }
		public RectTransform rectform { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4A25524 Offset: 0x4A25524 VA: 0x4A25524
		public bool get_IsUnlockable() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A2552C Offset: 0x4A2552C VA: 0x4A2552C
		private void set_IsUnlockable(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A25534 Offset: 0x4A25534 VA: 0x4A25534
		public bool get_IsRedeemable() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A2553C Offset: 0x4A2553C VA: 0x4A2553C
		private void set_IsRedeemable(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A25544 Offset: 0x4A25544 VA: 0x4A25544
		public bool get_HasBitsRequired() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A2554C Offset: 0x4A2554C VA: 0x4A2554C
		private void set_HasBitsRequired(bool value) { throw new System.NotImplementedException(); }


		// RVA: 0x4A25554 Offset: 0x4A25554 VA: 0x4A25554
		public RectTransform get_rectform() { throw new System.NotImplementedException(); }


		// RVA: 0x4A255BC Offset: 0x4A255BC VA: 0x4A255BC
		public void SetData(int index, ScrollRect parentScroll, SeasonModel data, TrackItemModel itemData) { throw new System.NotImplementedException(); }


		// RVA: 0x4A25824 Offset: 0x4A25824 VA: 0x4A25824
		public void ShowDivider(bool normal, bool active) { throw new System.NotImplementedException(); }


		// RVA: 0x4A258B0 Offset: 0x4A258B0 VA: 0x4A258B0
		public void RefreshData() { throw new System.NotImplementedException(); }


		// RVA: 0x4A259F4 Offset: 0x4A259F4 VA: 0x4A259F4
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
