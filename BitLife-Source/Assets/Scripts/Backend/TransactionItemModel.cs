namespace Backend
{
	public class TransactionItemModel // TypeDefIndex: 9589
	{
		// Fields
		[JsonProperty("TRANSACTION_ID")]
		public string TransactionId; // 0x10
		[JsonProperty("PRODUCT_ID")]
		public string ProductId; // 0x18
		public string Title; // 0x20
		public string Currency; // 0x28
		public int Price; // 0x30
		[JsonProperty("createdAt")]
		public string CreatedAt; // 0x38
		[CompilerGenerated]
		private string <IsRedeemed>k__BackingField; // 0x40

		// Properties
		public string IsRedeemed { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4B5FACC Offset: 0x4B5FACC VA: 0x4B5FACC
		public string get_IsRedeemed() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B5FAD4 Offset: 0x4B5FAD4 VA: 0x4B5FAD4
		public void set_IsRedeemed(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4B5FADC Offset: 0x4B5FADC VA: 0x4B5FADC
		public DateTime GetDateTime() { throw new System.NotImplementedException(); }


		// RVA: 0x4B5E838 Offset: 0x4B5E838 VA: 0x4B5E838
		public bool IsMissingRedeem() { throw new System.NotImplementedException(); }


		// RVA: 0x4B5FC88 Offset: 0x4B5FC88 VA: 0x4B5FC88
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
