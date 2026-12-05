namespace Backend.Service
{
	public class ReceiptService : IReceiptService // TypeDefIndex: 9657
	{
		// Fields
		private readonly QueueService _queueService; // 0x10

		// Methods

		// RVA: 0x4B7657C Offset: 0x4B7657C VA: 0x4B7657C Slot: 4
		public void StartSavePurchases(string userId, int platform, Action<List<Product>> action) { throw new System.NotImplementedException(); }


		// RVA: 0x4B767E4 Offset: 0x4B767E4 VA: 0x4B767E4 Slot: 5
		public void RestoreAllPurchases(string userId, Action<List<TransactionItemModel>> action) { throw new System.NotImplementedException(); }


		// RVA: 0x4B768D8 Offset: 0x4B768D8 VA: 0x4B768D8 Slot: 6
		public void SaveReceipt(string userId, Product product) { throw new System.NotImplementedException(); }


		// RVA: 0x4B768F0 Offset: 0x4B768F0 VA: 0x4B768F0 Slot: 7
		public void UpdateQueue() { throw new System.NotImplementedException(); }


		// RVA: 0x4B76908 Offset: 0x4B76908 VA: 0x4B76908
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
