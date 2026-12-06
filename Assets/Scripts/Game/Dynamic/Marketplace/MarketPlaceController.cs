namespace Game.Dynamic.Marketplace
{
	public class MarketPlaceController // TypeDefIndex: 9038
	{
		// Fields
		private readonly List<IMarketplaceListRule> _rules; // 0x10
		private readonly List<IAP_TYPE> _bundleTypes; // 0x18
		public static Action OnTimeUpdate; // 0x0
		private MarketPlaceModel _model; // 0x20
		private string _currentId; // 0x28
		private List<MarketPlaceModel> _availableModels; // 0x30

		// Properties
		public MarketPlaceModel Model { get; }
		public List<MarketPlaceModel> Models { get; }

		// Methods

		// RVA: 0x4A9DFC4 Offset: 0x4A9DFC4 VA: 0x4A9DFC4
		public static string GetPrice(IAP_ORIGIN exPackType) { throw new System.NotImplementedException(); }

		// RVA: 0x4A9E184 Offset: 0x4A9E184 VA: 0x4A9E184
		public static string GetPrice(EXPANSION_PACK_TYPE exPackType) { throw new System.NotImplementedException(); }

		// RVA: 0x4A9E344 Offset: 0x4A9E344 VA: 0x4A9E344
		public MarketPlaceModel get_Model() { throw new System.NotImplementedException(); }

		// RVA: 0x4A9E34C Offset: 0x4A9E34C VA: 0x4A9E34C
		public List<MarketPlaceModel> get_Models() { throw new System.NotImplementedException(); }

		// RVA: 0x4A9D11C Offset: 0x4A9D11C VA: 0x4A9D11C
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4A9E354 Offset: 0x4A9E354 VA: 0x4A9E354 Slot: 1
		protected override void Finalize() { throw new System.NotImplementedException(); }

		// RVA: 0x4A9E488 Offset: 0x4A9E488 VA: 0x4A9E488
		private void ReportTime() { throw new System.NotImplementedException(); }

		// RVA: 0x4A9E4F0 Offset: 0x4A9E4F0 VA: 0x4A9E4F0
		public List<MarketPlaceEntry> GetEntriesForCategory(MARKTPLACE_TYPE category) { throw new System.NotImplementedException(); }

		// RVA: 0x4AA05A8 Offset: 0x4AA05A8 VA: 0x4AA05A8
		public int GetColorForCategory(MARKTPLACE_TYPE listEntryValue) { throw new System.NotImplementedException(); }

		// RVA: 0x4AA05CC Offset: 0x4AA05CC VA: 0x4AA05CC
		public int GetColorForCategoryLabel(MARKTPLACE_TYPE listEntryValue) { throw new System.NotImplementedException(); }

		// RVA: 0x4AA05F0 Offset: 0x4AA05F0 VA: 0x4AA05F0
		public MarketPlaceEntry GetEntryForIapType(int iapType) { throw new System.NotImplementedException(); }

		// RVA: 0x4AA0708 Offset: 0x4AA0708 VA: 0x4AA0708
		public void LoadContent(List<MarketPlaceModel> data) { throw new System.NotImplementedException(); }

		// RVA: 0x4A9D904 Offset: 0x4A9D904 VA: 0x4A9D904
		public void LoadID(string ID, string appVersion) { throw new System.NotImplementedException(); }

		// RVA: 0x4AA03E4 Offset: 0x4AA03E4 VA: 0x4AA03E4
		private void ApplyOverrideRules() { throw new System.NotImplementedException(); }

		// RVA: 0x4A9E670 Offset: 0x4A9E670 VA: 0x4A9E670
		private void LoadDefault() { throw new System.NotImplementedException(); }

		// RVA: 0x4AA0718 Offset: 0x4AA0718 VA: 0x4AA0718
		private void SetSpecialItems(List<IAP_TYPE> iapTypes) { throw new System.NotImplementedException(); }

		// RVA: 0x4AA08D0 Offset: 0x4AA08D0 VA: 0x4AA08D0
		public static ValueTuple<string, bool> GetUpdatedTimeString(int dataTimeInSeconds) { throw new System.NotImplementedException(); }
	}

}
