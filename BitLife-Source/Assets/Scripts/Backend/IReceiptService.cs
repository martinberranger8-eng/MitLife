namespace Backend
{
	public interface IReceiptService // TypeDefIndex: 9585
	{
		// Methods

		// RVA: -1 Offset: -1 Slot: 0
		public abstract void StartSavePurchases(string userId, int platform, Action<List<Product>> action);

		// RVA: -1 Offset: -1 Slot: 1
		public abstract void RestoreAllPurchases(string userId, Action<List<TransactionItemModel>> action);

		// RVA: -1 Offset: -1 Slot: 2
		public abstract void SaveReceipt(string userId, Product product);

		// RVA: -1 Offset: -1 Slot: 3
		public abstract void UpdateQueue();
	}

}
