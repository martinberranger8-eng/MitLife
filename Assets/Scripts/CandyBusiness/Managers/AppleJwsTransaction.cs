namespace CandyBusiness.Managers
{
	public sealed class AppleJwsTransaction : IPurchaseReceipt // TypeDefIndex: 9288
	{
		// Fields
		[CompilerGenerated]
		private string <transactionID>k__BackingField; // 0x10
		[CompilerGenerated]
		private string <productID>k__BackingField; // 0x18
		[CompilerGenerated]
		private DateTime <purchaseDate>k__BackingField; // 0x20
		[CompilerGenerated]
		private Nullable<DateTime> <RevocationDate>k__BackingField; // 0x28

		// Properties
		public string transactionID { get; set; }
		public string productID { get; set; }
		public DateTime purchaseDate { get; set; }
		public Nullable<DateTime> RevocationDate { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4ADAC74 Offset: 0x4ADAC74 VA: 0x4ADAC74 Slot: 4
		public string get_transactionID() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4ADAC7C Offset: 0x4ADAC7C VA: 0x4ADAC7C
		private void set_transactionID(string value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4ADAC84 Offset: 0x4ADAC84 VA: 0x4ADAC84 Slot: 5
		public string get_productID() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4ADAC8C Offset: 0x4ADAC8C VA: 0x4ADAC8C
		private void set_productID(string value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4ADAC94 Offset: 0x4ADAC94 VA: 0x4ADAC94 Slot: 6
		public DateTime get_purchaseDate() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4ADAC9C Offset: 0x4ADAC9C VA: 0x4ADAC9C
		private void set_purchaseDate(DateTime value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4ADACA4 Offset: 0x4ADACA4 VA: 0x4ADACA4
		public Nullable<DateTime> get_RevocationDate() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4ADACB0 Offset: 0x4ADACB0 VA: 0x4ADACB0
		private void set_RevocationDate(Nullable<DateTime> value) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADACB8 Offset: 0x4ADACB8 VA: 0x4ADACB8
		private void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4ADACC0 Offset: 0x4ADACC0 VA: 0x4ADACC0
		public static bool TryParse(string jws, out AppleJwsTransaction transaction) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADB1F0 Offset: 0x4ADB1F0 VA: 0x4ADB1F0
		private static Nullable<DateTime> ReadDate(JToken token) { throw new System.NotImplementedException(); }

		// RVA: 0x4ADB084 Offset: 0x4ADB084 VA: 0x4ADB084
		private static byte[] DecodeBase64Url(string input) { throw new System.NotImplementedException(); }
	}

}
