namespace CandyBusiness.Confidence
{
	public class ConfidencePurchaseReceipt : IPurchaseReceipt // TypeDefIndex: 9331
	{
		// Fields
		[CompilerGenerated]
		private readonly string <transactionID>k__BackingField; // 0x10
		[CompilerGenerated]
		private readonly string <productID>k__BackingField; // 0x18
		[CompilerGenerated]
		private readonly DateTime <purchaseDate>k__BackingField; // 0x20
		[CompilerGenerated]
		private readonly PurchaseMarketplace <Marketplace>k__BackingField; // 0x28
		[CompilerGenerated]
		private readonly Nullable<Decimal> <Price>k__BackingField; // 0x30
		[CompilerGenerated]
		private readonly string <Currency>k__BackingField; // 0x48

		// Properties
		public string transactionID { get; }
		public string productID { get; }
		public DateTime purchaseDate { get; }
		public PurchaseMarketplace Marketplace { get; }
		public Nullable<Decimal> Price { get; }
		public string Currency { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4B0B300 Offset: 0x4B0B300 VA: 0x4B0B300 Slot: 4
		public string get_transactionID() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B0B308 Offset: 0x4B0B308 VA: 0x4B0B308 Slot: 5
		public string get_productID() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B0B310 Offset: 0x4B0B310 VA: 0x4B0B310 Slot: 6
		public DateTime get_purchaseDate() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B0B318 Offset: 0x4B0B318 VA: 0x4B0B318
		public PurchaseMarketplace get_Marketplace() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B0B320 Offset: 0x4B0B320 VA: 0x4B0B320
		public Nullable<Decimal> get_Price() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B0B334 Offset: 0x4B0B334 VA: 0x4B0B334
		public string get_Currency() { throw new System.NotImplementedException(); }

		// RVA: 0x4B0B33C Offset: 0x4B0B33C VA: 0x4B0B33C
		private void .ctor(string transactionId, string productId, DateTime purchaseDate, PurchaseMarketplace marketplace, Nullable<Decimal> price, string currency) { throw new System.NotImplementedException(); }

		// RVA: 0x4B0B3AC Offset: 0x4B0B3AC VA: 0x4B0B3AC
		public void .ctor(string transactionId, string productId, DateTime purchaseDate) { throw new System.NotImplementedException(); }

		// RVA: 0x4B0B560 Offset: 0x4B0B560 VA: 0x4B0B560
		public static ConfidencePurchaseReceipt FromTransaction(TransactionItemModel product) { throw new System.NotImplementedException(); }

		// RVA: 0x4B0B704 Offset: 0x4B0B704 VA: 0x4B0B704
		public static ConfidencePurchaseReceipt FromReceipt(IPurchaseReceipt receipt) { throw new System.NotImplementedException(); }
	}

}
