namespace Backend.Service
{
	public class ConnectorService : ConnectorServiceBase // TypeDefIndex: 9629
	{
		// Methods

		// RVA: 0x4B696E8 Offset: 0x4B696E8 VA: 0x4B696E8
		public void .ctor(IAuthentication authentication, string gameType) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6A3C0 Offset: 0x4B6A3C0 VA: 0x4B6A3C0
		public void GetNextLifeToDownload() { throw new System.NotImplementedException(); }

		// RVA: 0x4B6A3C4 Offset: 0x4B6A3C4 VA: 0x4B6A3C4
		public void Login(AuthDataModel dataModel, ILoginMethod method, bool setRetry = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6A55C Offset: 0x4B6A55C VA: 0x4B6A55C
		public string GetUserId() { throw new System.NotImplementedException(); }

		// RVA: 0x4B6A610 Offset: 0x4B6A610 VA: 0x4B6A610
		public string GetUserGuid() { throw new System.NotImplementedException(); }

		// RVA: 0x4B6A6C8 Offset: 0x4B6A6C8 VA: 0x4B6A6C8
		public void Enqueue(QueueDataModel dataModel) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6A78C Offset: 0x4B6A78C VA: 0x4B6A78C
		public void RestoreSlot(string slot, bool unzip, Action<bool, string> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6A8E4 Offset: 0x4B6A8E4 VA: 0x4B6A8E4
		public void RestoreData(bool unzip, Action<ResultCode, string, string> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6AA2C Offset: 0x4B6AA2C VA: 0x4B6AA2C
		public void SetUpdateMode(bool active) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6AAE4 Offset: 0x4B6AAE4 VA: 0x4B6AAE4
		public void Logout() { throw new System.NotImplementedException(); }

		// RVA: 0x4B6ABFC Offset: 0x4B6ABFC VA: 0x4B6ABFC
		public void UpdateSlotsData(Action<bool> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6AE64 Offset: 0x4B6AE64 VA: 0x4B6AE64
		public ValueTuple<bool, List<string>> UnzipData(string destinationFolder, string sourceZipFile, bool deleteAtEnd = True) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6AF34 Offset: 0x4B6AF34 VA: 0x4B6AF34
		public void EnableDownloadLives(bool active) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6AFEC Offset: 0x4B6AFEC VA: 0x4B6AFEC
		public bool SlotIsAvailable(int lLifeIndexZi) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6B0A4 Offset: 0x4B6B0A4 VA: 0x4B6B0A4
		public void SaveAllPurchases(Action<List<Product>> action) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6B414 Offset: 0x4B6B414 VA: 0x4B6B414
		public void RestorePurchases(Action<List<TransactionItemModel>> action) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6B660 Offset: 0x4B6B660 VA: 0x4B6B660
		public void SaveReceipt(Product aProduct) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6B7C8 Offset: 0x4B6B7C8 VA: 0x4B6B7C8
		public void Init(GetConfigResponse serverConfigData) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6BA30 Offset: 0x4B6BA30 VA: 0x4B6BA30
		public void EnableUpdatesAfterNewDataWarning() { throw new System.NotImplementedException(); }

		// RVA: 0x4B6BC40 Offset: 0x4B6BC40 VA: 0x4B6BC40
		public bool HasNewServerData() { throw new System.NotImplementedException(); }

		// RVA: 0x4B6C13C Offset: 0x4B6C13C VA: 0x4B6C13C
		private void CheckForNewDataUpdate(PlayerData data, Action callback) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6C680 Offset: 0x4B6C680 VA: 0x4B6C680
		private void RemoveAllFoldersExceptCurrent(int currentSlot, PlayerData data) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6CB88 Offset: 0x4B6CB88 VA: 0x4B6CB88
		private void SetFirstTimeLogin() { throw new System.NotImplementedException(); }

		// RVA: 0x4B6A50C Offset: 0x4B6A50C VA: 0x4B6A50C
		public bool IsFirstTimeLogin() { throw new System.NotImplementedException(); }

		// RVA: 0x4B6CBD4 Offset: 0x4B6CBD4 VA: 0x4B6CBD4
		private void RemoveFirstTimeLogin() { throw new System.NotImplementedException(); }

		// RVA: 0x4B6CC1C Offset: 0x4B6CC1C VA: 0x4B6CC1C
		private void ProcessReceipts() { throw new System.NotImplementedException(); }

		// RVA: 0x4B6CE4C Offset: 0x4B6CE4C VA: 0x4B6CE4C
		private IEnumerator ResetReceiptSendProcess() { throw new System.NotImplementedException(); }

		// RVA: 0x4B6CEE4 Offset: 0x4B6CEE4 VA: 0x4B6CEE4
		public void GetUserProfileData(Action<GetResponseData> callback) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6CFA4 Offset: 0x4B6CFA4 VA: 0x4B6CFA4
		public void ReloadData(Action<bool> reloaded) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6D1F8 Offset: 0x4B6D1F8 VA: 0x4B6D1F8
		public void DeleteSaveFile(SaveSlot slot) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6D5A8 Offset: 0x4B6D5A8 VA: 0x4B6D5A8
		public bool CanSaveLife() { throw new System.NotImplementedException(); }

		// RVA: 0x4B6D744 Offset: 0x4B6D744 VA: 0x4B6D744
		public void SaveCurrentLife(Action<bool> callback) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6DECC Offset: 0x4B6DECC VA: 0x4B6DECC
		public void RestorePurchasesAndConsume(Action<int> callback) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6DF90 Offset: 0x4B6DF90 VA: 0x4B6DF90
		public void SetLoginAtStart(bool b) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6E048 Offset: 0x4B6E048 VA: 0x4B6E048
		public void MergeLogout() { throw new System.NotImplementedException(); }

		// RVA: 0x4B6E0B8 Offset: 0x4B6E0B8 VA: 0x4B6E0B8
		public void ResetCredentials() { throw new System.NotImplementedException(); }

		// RVA: 0x4B6E170 Offset: 0x4B6E170 VA: 0x4B6E170
		public bool IsPlayerBanned() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B6E234 Offset: 0x4B6E234 VA: 0x4B6E234
		private void <ProcessReceipts>b__25_0(List<Product> resultReceipts) { throw new System.NotImplementedException(); }
	}

}
