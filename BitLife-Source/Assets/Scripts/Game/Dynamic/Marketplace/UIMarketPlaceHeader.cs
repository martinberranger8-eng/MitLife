namespace Game.Dynamic.Marketplace
{
	public class UIMarketPlaceHeader : MonoBehaviour // TypeDefIndex: 9049
	{
		// Fields
		[SerializeField]
		private Image background; // 0x20
		[SerializeField]
		private GameObject tabParent; // 0x28
		[SerializeField]
		private CandyButtonToggle webShopTab; // 0x30
		[SerializeField]
		private CandyButtonToggle platformTab; // 0x38
		[SerializeField]
		private GameObject tabParentBanner; // 0x40
		[SerializeField]
		private CandyButtonToggle webShopTabBanner; // 0x48
		[SerializeField]
		private CandyButtonToggle platformTabBanner; // 0x50
		[SerializeField]
		private UIMarketPlaceHeader.OriginalShop original; // 0x58
		[SerializeField]
		private UIMarketPlaceHeader.Shop webShop; // 0x60
		[SerializeField]
		private UIMarketPlaceHeader.Shop platform; // 0x68
		private const string AppStoreMessage = "<b><size=+14>Higher Prices</size></b>\nPayments processed via the {0} Store";
		[CompilerGenerated]
		private static Action<UIShopType> NotifyShopTypeTabClicked; // 0x0
		[CompilerGenerated]
		private static UIShopType <ShopType>k__BackingField; // 0x8
		[CompilerGenerated]
		private static bool <ShowBanner>k__BackingField; // 0xC

		// Properties
		public static UIShopType ShopType { get; set; }
		public static bool ShowBanner { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4AA80E0 Offset: 0x4AA80E0 VA: 0x4AA80E0
		private static void add_NotifyShopTypeTabClicked(Action<UIShopType> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4AA81F0 Offset: 0x4AA81F0 VA: 0x4AA81F0
		private static void remove_NotifyShopTypeTabClicked(Action<UIShopType> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4AA8300 Offset: 0x4AA8300 VA: 0x4AA8300
		public static UIShopType get_ShopType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4AA837C Offset: 0x4AA837C VA: 0x4AA837C
		private static void set_ShopType(UIShopType value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4AA8408 Offset: 0x4AA8408 VA: 0x4AA8408
		public static bool get_ShowBanner() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4AA8484 Offset: 0x4AA8484 VA: 0x4AA8484
		private static void set_ShowBanner(bool value) { throw new System.NotImplementedException(); }


		// RVA: 0x4AA8510 Offset: 0x4AA8510 VA: 0x4AA8510
		public static UIShopType GetShopType(Action<UIShopType> notifyShopTypeTabClicked) { throw new System.NotImplementedException(); }


		// RVA: 0x4AA85DC Offset: 0x4AA85DC VA: 0x4AA85DC
		public static void RemoveListener(Action<UIShopType> notifyShopTypeTabClicked) { throw new System.NotImplementedException(); }


		// RVA: 0x4AA865C Offset: 0x4AA865C VA: 0x4AA865C
		private void OnEnable() { throw new System.NotImplementedException(); }


		// RVA: 0x4AA8E84 Offset: 0x4AA8E84 VA: 0x4AA8E84
		private void OnDisable() { throw new System.NotImplementedException(); }


		// RVA: 0x4AA910C Offset: 0x4AA910C VA: 0x4AA910C
		private void OnWebShopTab(bool isOn) { throw new System.NotImplementedException(); }


		// RVA: 0x4AA91E8 Offset: 0x4AA91E8 VA: 0x4AA91E8
		private void OnPlatformTab(bool isOn) { throw new System.NotImplementedException(); }


		// RVA: 0x4AA8A1C Offset: 0x4AA8A1C VA: 0x4AA8A1C
		private void SetShopType(UIShopType shopType, bool showBanner, bool forceRefresh = False, bool notifyClicked = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4AA9314 Offset: 0x4AA9314 VA: 0x4AA9314
		private void SetupTabs(UIShopType shopType, bool showBanner) { throw new System.NotImplementedException(); }


		// RVA: 0x4AA8D6C Offset: 0x4AA8D6C VA: 0x4AA8D6C
		private void RefreshHeight(float height) { throw new System.NotImplementedException(); }


		// RVA: 0x4AA96C0 Offset: 0x4AA96C0 VA: 0x4AA96C0
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4AA96C8 Offset: 0x4AA96C8 VA: 0x4AA96C8
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
