namespace BitLife.UI.Containers
{
	public class UIDarklySeasonsTrack : UIDarkly // TypeDefIndex: 7208
	{
		// Fields
		private static UIDarklySeasonsTrack _instance; // 0x0
		[SerializeField]
		private TextMeshProUGUI textTier; // 0x60
		[SerializeField]
		private TextMeshProUGUI textTierProgress; // 0x68
		[SerializeField]
		private TextMeshProUGUI textSeasonTimeLeft; // 0x70
		[SerializeField]
		private UISeasonsTrackItemGroup itemTemplate; // 0x78
		[SerializeField]
		private Button buttonBattlePass; // 0x80
		[SerializeField]
		private Button buttonInfo; // 0x88
		[SerializeField]
		private GameObject stack; // 0x90
		[SerializeField]
		private UIDarklySeasonsTrack.UpdateType postRedeemUpdateType; // 0x98
		private List<UISeasonsTrackItemGroup> items; // 0xA0
		private bool _coolDown; // 0xA8
		private CandyScroller scroller; // 0xB0

		// Methods

		// RVA: 0x4839D94 Offset: 0x4839D94 VA: 0x4839D94 Slot: 5
		protected override void Awake() { throw new System.NotImplementedException(); }

		// RVA: 0x4839F28 Offset: 0x4839F28 VA: 0x4839F28
		private void OnEnable() { throw new System.NotImplementedException(); }

		// RVA: 0x483A0C0 Offset: 0x483A0C0 VA: 0x483A0C0
		private void OnDisable() { throw new System.NotImplementedException(); }

		// RVA: 0x483A258 Offset: 0x483A258 VA: 0x483A258
		private void OnTrackItemRedeemed(SeasonRedeemModel data) { throw new System.NotImplementedException(); }

		// RVA: 0x483AC00 Offset: 0x483AC00 VA: 0x483AC00
		private void OnSeasonTimeChanged(SeasonTimeInfo info) { throw new System.NotImplementedException(); }

		// RVA: 0x483AC30 Offset: 0x483AC30 VA: 0x483AC30
		public void RefreshData() { throw new System.NotImplementedException(); }

		// RVA: 0x483AD40 Offset: 0x483AD40 VA: 0x483AD40
		public IEnumerator SetData(SeasonModel data) { throw new System.NotImplementedException(); }

		// RVA: 0x483A5D8 Offset: 0x483A5D8 VA: 0x483A5D8
		private void UpdateScrollPosition(bool initialize = False) { throw new System.NotImplementedException(); }

		// RVA: 0x483A884 Offset: 0x483A884 VA: 0x483A884
		private int UpdateHighlightedFramePosition() { throw new System.NotImplementedException(); }

		// RVA: 0x483ADDC Offset: 0x483ADDC VA: 0x483ADDC
		private IEnumerator AnimateSetStartingScrollPosition(ScrollRect scrollRect, float endPos, float time = 0.5) { throw new System.NotImplementedException(); }

		// RVA: 0x483AE8C Offset: 0x483AE8C VA: 0x483AE8C
		private void BattlePassClick() { throw new System.NotImplementedException(); }

		// RVA: 0x483B0F4 Offset: 0x483B0F4 VA: 0x483B0F4
		private void ClickInfoPanel() { throw new System.NotImplementedException(); }

		// RVA: 0x483A3D8 Offset: 0x483A3D8 VA: 0x483A3D8
		private void ShowProgress() { throw new System.NotImplementedException(); }

		// RVA: 0x483AFF4 Offset: 0x483AFF4 VA: 0x483AFF4
		public static bool IsCoolDown() { throw new System.NotImplementedException(); }

		// RVA: 0x483B04C Offset: 0x483B04C VA: 0x483B04C
		public static void ActivateCoolDown() { throw new System.NotImplementedException(); }

		// RVA: 0x483B258 Offset: 0x483B258 VA: 0x483B258
		private void MonoCoolDown() { throw new System.NotImplementedException(); }

		// RVA: 0x483B2C4 Offset: 0x483B2C4 VA: 0x483B2C4
		private void DeactivateCoolDown() { throw new System.NotImplementedException(); }

		// RVA: 0x483B2CC Offset: 0x483B2CC VA: 0x483B2CC
		public static void Exit() { throw new System.NotImplementedException(); }

		// RVA: 0x483B32C Offset: 0x483B32C VA: 0x483B32C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
