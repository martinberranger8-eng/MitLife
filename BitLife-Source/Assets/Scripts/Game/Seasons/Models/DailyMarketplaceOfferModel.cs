namespace Game.Seasons.Models
{
	[Serializable]
	public class DailyMarketplaceOfferModel // TypeDefIndex: 8549
	{
		// Fields
		[CompilerGenerated]
		private string <CatalogId>k__BackingField; // 0x10
		[CompilerGenerated]
		private string <PermanentItemId>k__BackingField; // 0x18
		[CompilerGenerated]
		private Nullable<bool> <ServerCanPurchase>k__BackingField; // 0x20
		[CompilerGenerated]
		private string <OfferId>k__BackingField; // 0x28
		[CompilerGenerated]
		private string <ItemId>k__BackingField; // 0x30
		[CompilerGenerated]
		private string <DisplayName>k__BackingField; // 0x38
		[CompilerGenerated]
		private int <SortIndex>k__BackingField; // 0x40
		[CompilerGenerated]
		private int <TrialDurationMinutes>k__BackingField; // 0x44
		[CompilerGenerated]
		private int <RegularPrice>k__BackingField; // 0x48
		[CompilerGenerated]
		private int <EffectivePrice>k__BackingField; // 0x4C
		[CompilerGenerated]
		private bool <Discounted>k__BackingField; // 0x50
		[CompilerGenerated]
		private int <PurchaseCount>k__BackingField; // 0x54
		[CompilerGenerated]
		private int <MaximumPurchases>k__BackingField; // 0x58
		[CompilerGenerated]
		private bool <PermanentOwned>k__BackingField; // 0x5C
		[CompilerGenerated]
		private string <ActiveExpiration>k__BackingField; // 0x60
		[CompilerGenerated]
		private string <RentalWindowId>k__BackingField; // 0x68
		[CompilerGenerated]
		private bool <RetainedActive>k__BackingField; // 0x70
		[CompilerGenerated]
		private string <State>k__BackingField; // 0x78

		// Properties
		[JsonProperty("catalogId")]
		public string CatalogId { get; set; }
		[JsonProperty("permanentItemId")]
		public string PermanentItemId { get; set; }
		[JsonProperty("canPurchase")]
		public Nullable<bool> ServerCanPurchase { get; set; }
		[JsonProperty("offerId")]
		public string OfferId { get; set; }
		[JsonProperty("itemId")]
		public string ItemId { get; set; }
		[JsonProperty("displayName")]
		public string DisplayName { get; set; }
		[JsonProperty("sortIndex")]
		public int SortIndex { get; set; }
		[JsonProperty("trialDurationMinutes")]
		public int TrialDurationMinutes { get; set; }
		[JsonProperty("regularPrice")]
		public int RegularPrice { get; set; }
		[JsonProperty("effectivePrice")]
		public int EffectivePrice { get; set; }
		[JsonProperty("discounted")]
		public bool Discounted { get; set; }
		[JsonProperty("purchaseCount")]
		public int PurchaseCount { get; set; }
		[JsonProperty("maximumPurchases")]
		public int MaximumPurchases { get; set; }
		[JsonProperty("permanentOwned")]
		public bool PermanentOwned { get; set; }
		[JsonProperty("activeExpiration")]
		public string ActiveExpiration { get; set; }
		[JsonProperty("rentalWindowId")]
		public string RentalWindowId { get; set; }
		[JsonProperty("retainedActive")]
		public bool RetainedActive { get; set; }
		[JsonProperty("state")]
		public string State { get; set; }
		[JsonIgnore]
		public bool IsPermanentlyOwned { get; }
		[JsonIgnore]
		public bool CanPurchase { get; }
		[JsonIgnore]
		public string DisplaySection { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x49E2170 Offset: 0x49E2170 VA: 0x49E2170
		public string get_CatalogId() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2178 Offset: 0x49E2178 VA: 0x49E2178
		public void set_CatalogId(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2180 Offset: 0x49E2180 VA: 0x49E2180
		public string get_PermanentItemId() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2188 Offset: 0x49E2188 VA: 0x49E2188
		public void set_PermanentItemId(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2190 Offset: 0x49E2190 VA: 0x49E2190
		public Nullable<bool> get_ServerCanPurchase() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2198 Offset: 0x49E2198 VA: 0x49E2198
		public void set_ServerCanPurchase(Nullable<bool> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E21A0 Offset: 0x49E21A0 VA: 0x49E21A0
		public string get_OfferId() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E21A8 Offset: 0x49E21A8 VA: 0x49E21A8
		public void set_OfferId(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E21B0 Offset: 0x49E21B0 VA: 0x49E21B0
		public string get_ItemId() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E21B8 Offset: 0x49E21B8 VA: 0x49E21B8
		public void set_ItemId(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E21C0 Offset: 0x49E21C0 VA: 0x49E21C0
		public string get_DisplayName() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E21C8 Offset: 0x49E21C8 VA: 0x49E21C8
		public void set_DisplayName(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E21D0 Offset: 0x49E21D0 VA: 0x49E21D0
		public int get_SortIndex() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E21D8 Offset: 0x49E21D8 VA: 0x49E21D8
		public void set_SortIndex(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E21E0 Offset: 0x49E21E0 VA: 0x49E21E0
		public int get_TrialDurationMinutes() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E21E8 Offset: 0x49E21E8 VA: 0x49E21E8
		public void set_TrialDurationMinutes(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E21F0 Offset: 0x49E21F0 VA: 0x49E21F0
		public int get_RegularPrice() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E21F8 Offset: 0x49E21F8 VA: 0x49E21F8
		public void set_RegularPrice(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2200 Offset: 0x49E2200 VA: 0x49E2200
		public int get_EffectivePrice() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2208 Offset: 0x49E2208 VA: 0x49E2208
		public void set_EffectivePrice(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2210 Offset: 0x49E2210 VA: 0x49E2210
		public bool get_Discounted() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2218 Offset: 0x49E2218 VA: 0x49E2218
		public void set_Discounted(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2220 Offset: 0x49E2220 VA: 0x49E2220
		public int get_PurchaseCount() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2228 Offset: 0x49E2228 VA: 0x49E2228
		public void set_PurchaseCount(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2230 Offset: 0x49E2230 VA: 0x49E2230
		public int get_MaximumPurchases() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2238 Offset: 0x49E2238 VA: 0x49E2238
		public void set_MaximumPurchases(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2240 Offset: 0x49E2240 VA: 0x49E2240
		public bool get_PermanentOwned() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2248 Offset: 0x49E2248 VA: 0x49E2248
		public void set_PermanentOwned(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2250 Offset: 0x49E2250 VA: 0x49E2250
		public string get_ActiveExpiration() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2258 Offset: 0x49E2258 VA: 0x49E2258
		public void set_ActiveExpiration(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2260 Offset: 0x49E2260 VA: 0x49E2260
		public string get_RentalWindowId() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2268 Offset: 0x49E2268 VA: 0x49E2268
		public void set_RentalWindowId(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2270 Offset: 0x49E2270 VA: 0x49E2270
		public bool get_RetainedActive() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2278 Offset: 0x49E2278 VA: 0x49E2278
		public void set_RetainedActive(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2280 Offset: 0x49E2280 VA: 0x49E2280
		public string get_State() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E2288 Offset: 0x49E2288 VA: 0x49E2288
		public void set_State(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x49E2290 Offset: 0x49E2290 VA: 0x49E2290
		public bool get_IsPermanentlyOwned() { throw new System.NotImplementedException(); }


		// RVA: 0x49E22F8 Offset: 0x49E22F8 VA: 0x49E22F8
		public bool get_CanPurchase() { throw new System.NotImplementedException(); }


		// RVA: 0x49E2418 Offset: 0x49E2418 VA: 0x49E2418
		public string get_DisplaySection() { throw new System.NotImplementedException(); }


		// RVA: 0x49E2534 Offset: 0x49E2534 VA: 0x49E2534
		public bool HasActiveTrial(DateTime serverNow) { throw new System.NotImplementedException(); }


		// RVA: 0x49E2698 Offset: 0x49E2698 VA: 0x49E2698
		public bool NeedsExpiryRefresh(DateTime serverNow) { throw new System.NotImplementedException(); }


		// RVA: 0x49E27FC Offset: 0x49E27FC VA: 0x49E27FC
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
