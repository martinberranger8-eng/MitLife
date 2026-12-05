namespace Game.Seasons.Components
{
	public class UISeasonsTrackItem : MonoBehaviour // TypeDefIndex: 8703
	{
		// Fields
		[SerializeField]
		private UISeasonsTrackItem.ItemType itemType; // 0x20
		[SerializeField]
		private CandyButton buttonItem; // 0x28
		[SerializeField]
		private CandyButton buttonClaim; // 0x30
		[SerializeField]
		private Image imageIcon; // 0x38
		[SerializeField]
		private TextMeshProUGUI textInfo; // 0x40
		[SerializeField]
		private Image imageCompleted; // 0x48
		[SerializeField]
		private Image imageLocked; // 0x50
		[SerializeField]
		private SeasonImageComponent imageContent; // 0x58
		[SerializeField]
		private SeasonImageComponent imageContentPressed; // 0x60
		private string itemId; // 0x68
		private int amount; // 0x70
		private string redeemId; // 0x78
		private MYSTUFF_CATEGORY category; // 0x80
		private StuffItem item; // 0x88
		private DataMyStuffCatalog myStuffData; // 0x90
		private int index; // 0x98
		private TrackItemModel itemData; // 0xA0
		[CompilerGenerated]
		private bool <IsUnlockable>k__BackingField; // 0xA8
		[CompilerGenerated]
		private bool <IsRedeemable>k__BackingField; // 0xA9
		[CompilerGenerated]
		private bool <IsRedeemed>k__BackingField; // 0xAA
		[CompilerGenerated]
		private bool <IsLocked>k__BackingField; // 0xAB
		[CompilerGenerated]
		private bool <IsPremium>k__BackingField; // 0xAC
		public static Action<SeasonRedeemModel> OnItemRedeemed; // 0x0

		// Properties
		private UIAlertView Alert { get; }
		private bool HasBitPass { get; }
		public bool IsUnlockable { get; set; }
		public bool IsRedeemable { get; set; }
		public bool IsRedeemed { get; set; }
		public bool IsLocked { get; set; }
		public bool IsPremium { get; set; }

		// Methods

		// RVA: 0x4A23BEC Offset: 0x4A23BEC VA: 0x4A23BEC
		private UIAlertView get_Alert() { throw new System.NotImplementedException(); }


		// RVA: 0x4A23C38 Offset: 0x4A23C38 VA: 0x4A23C38
		private bool get_HasBitPass() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A23CA8 Offset: 0x4A23CA8 VA: 0x4A23CA8
		public bool get_IsUnlockable() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A23CB0 Offset: 0x4A23CB0 VA: 0x4A23CB0
		private void set_IsUnlockable(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A23CB8 Offset: 0x4A23CB8 VA: 0x4A23CB8
		public bool get_IsRedeemable() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A23CC0 Offset: 0x4A23CC0 VA: 0x4A23CC0
		private void set_IsRedeemable(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A23CC8 Offset: 0x4A23CC8 VA: 0x4A23CC8
		public bool get_IsRedeemed() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A23CD0 Offset: 0x4A23CD0 VA: 0x4A23CD0
		private void set_IsRedeemed(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A23CD8 Offset: 0x4A23CD8 VA: 0x4A23CD8
		public bool get_IsLocked() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A23CE0 Offset: 0x4A23CE0 VA: 0x4A23CE0
		private void set_IsLocked(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A23CE8 Offset: 0x4A23CE8 VA: 0x4A23CE8
		public bool get_IsPremium() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A23CF0 Offset: 0x4A23CF0 VA: 0x4A23CF0
		private void set_IsPremium(bool value) { throw new System.NotImplementedException(); }


		// RVA: 0x4A23CF8 Offset: 0x4A23CF8 VA: 0x4A23CF8
		private void Awake() { throw new System.NotImplementedException(); }


		// RVA: 0x4A23DC8 Offset: 0x4A23DC8 VA: 0x4A23DC8
		private void OnItemButtonClicked() { throw new System.NotImplementedException(); }


		// RVA: -1 Offset: -1
		private void ShowInfo<T>(T scenario) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x58C221C Offset: 0x58C221C VA: 0x58C221C
		|-UISeasonsTrackItem.ShowInfo<object>
		*/

		// RVA: 0x4A243DC Offset: 0x4A243DC VA: 0x4A243DC
		public void SetData(int index, ScrollRect parentScroll, List<SeasonRedeemModel> redeemedItems, TrackItemModel itemData, UISeasonsTrackItem.ItemType itemType) { throw new System.NotImplementedException(); }


		// RVA: 0x4A23F50 Offset: 0x4A23F50 VA: 0x4A23F50
		private void OnClaimButtonClicked() { throw new System.NotImplementedException(); }


		// RVA: 0x4A249D8 Offset: 0x4A249D8 VA: 0x4A249D8
		private void ShowClaimInfo() { throw new System.NotImplementedException(); }


		// RVA: 0x4A2498C Offset: 0x4A2498C VA: 0x4A2498C
		private void Show(bool showComplete, bool showClaim, bool showLock) { throw new System.NotImplementedException(); }


		// RVA: 0x4A24C90 Offset: 0x4A24C90 VA: 0x4A24C90
		private void Show(bool showComplete, bool showClaim) { throw new System.NotImplementedException(); }


		// RVA: 0x4A24D10 Offset: 0x4A24D10 VA: 0x4A24D10
		public void .ctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A24D18 Offset: 0x4A24D18 VA: 0x4A24D18
		private bool <SetData>b__46_0(SeasonRedeemModel i) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A24D3C Offset: 0x4A24D3C VA: 0x4A24D3C
		private void <ShowClaimInfo>b__48_0(int index) { throw new System.NotImplementedException(); }

	}

}
