namespace Backend.Service
{
	public class ConnectorServiceBase // TypeDefIndex: 9634
	{
		// Fields
		[CompilerGenerated]
		private LifeDataService <LifeDataService>k__BackingField; // 0x10
		[CompilerGenerated]
		private IReceiptService <ReceiptService>k__BackingField; // 0x18
		[CompilerGenerated]
		private Action<bool> <OnLoginSuccess>k__BackingField; // 0x20
		[CompilerGenerated]
		private Action<LoginErrorState> <OnLoginFailed>k__BackingField; // 0x28
		[CompilerGenerated]
		private Action<AuthDataModel> <OnLoginAtStart>k__BackingField; // 0x30
		[CompilerGenerated]
		private Action <OnUnityUpdateCallback>k__BackingField; // 0x38
		[CompilerGenerated]
		private Action <OnUnityQuit>k__BackingField; // 0x40
		[CompilerGenerated]
		private Action <OnGameIsReady>k__BackingField; // 0x48
		protected IOnlineSaveMono _mono; // 0x50
		protected AuthDataModel _authDataModel; // 0x58
		protected IAuthentication _authentication; // 0x60
		protected bool _activeSaving; // 0x68
		protected bool _activeSavingReceipts; // 0x69
		protected ILoginMethod _method; // 0x70
		protected GetConfigResponse _serverConfigData; // 0x78
		protected int _retriesReconnect; // 0x80
		[CompilerGenerated]
		private static Action<List<TransactionItemModel>> OnConsumeRestoreItems; // 0x0

		// Properties
		public LifeDataService LifeDataService { get; set; }
		public IReceiptService ReceiptService { get; set; }
		public Action<bool> OnLoginSuccess { get; set; }
		public Action<LoginErrorState> OnLoginFailed { get; set; }
		public Action<AuthDataModel> OnLoginAtStart { get; set; }
		public Action OnUnityUpdateCallback { get; set; }
		public Action OnUnityQuit { get; set; }
		public Action OnGameIsReady { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4B71DFC Offset: 0x4B71DFC VA: 0x4B71DFC
		public LifeDataService get_LifeDataService() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B71E04 Offset: 0x4B71E04 VA: 0x4B71E04
		public void set_LifeDataService(LifeDataService value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B71E0C Offset: 0x4B71E0C VA: 0x4B71E0C
		public IReceiptService get_ReceiptService() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B71E14 Offset: 0x4B71E14 VA: 0x4B71E14
		public void set_ReceiptService(IReceiptService value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B71E1C Offset: 0x4B71E1C VA: 0x4B71E1C
		public Action<bool> get_OnLoginSuccess() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B71E24 Offset: 0x4B71E24 VA: 0x4B71E24
		public void set_OnLoginSuccess(Action<bool> value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B71E2C Offset: 0x4B71E2C VA: 0x4B71E2C
		public Action<LoginErrorState> get_OnLoginFailed() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B71E34 Offset: 0x4B71E34 VA: 0x4B71E34
		public void set_OnLoginFailed(Action<LoginErrorState> value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B71E3C Offset: 0x4B71E3C VA: 0x4B71E3C
		public Action<AuthDataModel> get_OnLoginAtStart() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B71E44 Offset: 0x4B71E44 VA: 0x4B71E44
		public void set_OnLoginAtStart(Action<AuthDataModel> value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B71E4C Offset: 0x4B71E4C VA: 0x4B71E4C
		public Action get_OnUnityUpdateCallback() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B71E54 Offset: 0x4B71E54 VA: 0x4B71E54
		public void set_OnUnityUpdateCallback(Action value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B71E5C Offset: 0x4B71E5C VA: 0x4B71E5C
		public Action get_OnUnityQuit() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B71E64 Offset: 0x4B71E64 VA: 0x4B71E64
		public void set_OnUnityQuit(Action value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B71E6C Offset: 0x4B71E6C VA: 0x4B71E6C
		public Action get_OnGameIsReady() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B71E74 Offset: 0x4B71E74 VA: 0x4B71E74
		public void set_OnGameIsReady(Action value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B71E7C Offset: 0x4B71E7C VA: 0x4B71E7C Slot: 1
		protected override void Finalize() { throw new System.NotImplementedException(); }

		// RVA: 0x4B6EF34 Offset: 0x4B6EF34 VA: 0x4B6EF34
		protected void SetSaveReceipts() { throw new System.NotImplementedException(); }

		// RVA: 0x4B71E90 Offset: 0x4B71E90 VA: 0x4B71E90
		protected void RemoveSaveReceiptKey() { throw new System.NotImplementedException(); }

		// RVA: 0x4B6E330 Offset: 0x4B6E330 VA: 0x4B6E330
		protected void BlockSaveReceiptKey() { throw new System.NotImplementedException(); }

		// RVA: 0x4B6CD50 Offset: 0x4B6CD50 VA: 0x4B6CD50
		protected bool ShouldSaveReceipt() { throw new System.NotImplementedException(); }

		// RVA: 0x4B6ECC0 Offset: 0x4B6ECC0 VA: 0x4B6ECC0
		protected void FailedLogin() { throw new System.NotImplementedException(); }

		// RVA: 0x4B71ED8 Offset: 0x4B71ED8 VA: 0x4B71ED8
		protected void UnityUpdateCallback() { throw new System.NotImplementedException(); }

		// RVA: 0x4B71EF4 Offset: 0x4B71EF4 VA: 0x4B71EF4
		protected void UnityQuitCallback() { throw new System.NotImplementedException(); }

		// RVA: 0x4B6BA38 Offset: 0x4B6BA38 VA: 0x4B6BA38
		protected void EnableUpdatesWithLoginSuccess(bool isNewAccount) { throw new System.NotImplementedException(); }

		// RVA: 0x4B71F10 Offset: 0x4B71F10 VA: 0x4B71F10
		protected void GetNextLifeToSave() { throw new System.NotImplementedException(); }

		// RVA: 0x4B6B30C Offset: 0x4B6B30C VA: 0x4B6B30C
		public LoginStatus GetLoginState() { throw new System.NotImplementedException(); }

		// RVA: 0x4B70620 Offset: 0x4B70620 VA: 0x4B70620
		protected void UpdateLocalSlot(PlayerData data) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B72CA4 Offset: 0x4B72CA4 VA: 0x4B72CA4
		public static void add_OnConsumeRestoreItems(Action<List<TransactionItemModel>> value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B72D74 Offset: 0x4B72D74 VA: 0x4B72D74
		public static void remove_OnConsumeRestoreItems(Action<List<TransactionItemModel>> value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B716F0 Offset: 0x4B716F0 VA: 0x4B716F0
		protected int ConsumeRestoreItems(List<TransactionItemModel> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B72E44 Offset: 0x4B72E44 VA: 0x4B72E44
		private void GivePlatformConsumablePurchaseEventsById(string id, string createdAt) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6EBAC Offset: 0x4B6EBAC VA: 0x4B6EBAC
		public bool IsGuestAccount() { throw new System.NotImplementedException(); }

		// RVA: 0x4B72F6C Offset: 0x4B72F6C VA: 0x4B72F6C
		public void ResetLoginState() { throw new System.NotImplementedException(); }

		// RVA: 0x4B6A330 Offset: 0x4B6A330 VA: 0x4B6A330
		public void .ctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B73024 Offset: 0x4B73024 VA: 0x4B73024
		private void <EnableUpdatesWithLoginSuccess>b__48_0() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B73040 Offset: 0x4B73040 VA: 0x4B73040
		private void <GetNextLifeToSave>b__49_2(bool _) { throw new System.NotImplementedException(); }
	}

}
