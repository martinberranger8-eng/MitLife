namespace Backend
{
	public class OnlineSaveMono : MonoBehaviour, IOnlineSaveMono // TypeDefIndex: 9603
	{
		// Fields
		private static OnlineSaveMono _instance; // 0x0
		[CompilerGenerated]
		private Action <OnUpdateRequest>k__BackingField; // 0x20
		[CompilerGenerated]
		private Action <OnDownloadRequest>k__BackingField; // 0x28
		[CompilerGenerated]
		private Action <OnUnityUpdate>k__BackingField; // 0x30
		[CompilerGenerated]
		private Action <OnUnityQuit>k__BackingField; // 0x38
		private string _gameType; // 0x40
		private ConcurrentQueue<QueueDataModel> _list; // 0x48
		private readonly ConcurrentQueue<Action> _unityActions; // 0x50
		private bool _activeLoading; // 0x58
		private bool _isAutoUpdate; // 0x59
		private bool _isAutoDownload; // 0x5A
		private string _dataPath; // 0x60
		[SerializeField]
		private GameObject _googleLogin; // 0x68
		[SerializeField]
		private GameObject _reloadWarning; // 0x70
		private bool _activeSync; // 0x78
		private Action<bool> _callbackReloadLogin; // 0x80
		private bool _uploadGraves; // 0x88

		// Properties
		public Action OnUpdateRequest { get; set; }
		public Action OnDownloadRequest { get; set; }
		public Action OnUnityUpdate { get; set; }
		public Action OnUnityQuit { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4B5FC90 Offset: 0x4B5FC90 VA: 0x4B5FC90 Slot: 17
		public Action get_OnUpdateRequest() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B5FC98 Offset: 0x4B5FC98 VA: 0x4B5FC98 Slot: 18
		public void set_OnUpdateRequest(Action value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B5FCA0 Offset: 0x4B5FCA0 VA: 0x4B5FCA0 Slot: 19
		public Action get_OnDownloadRequest() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B5FCA8 Offset: 0x4B5FCA8 VA: 0x4B5FCA8 Slot: 20
		public void set_OnDownloadRequest(Action value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B5FCB0 Offset: 0x4B5FCB0 VA: 0x4B5FCB0 Slot: 21
		public Action get_OnUnityUpdate() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B5FCB8 Offset: 0x4B5FCB8 VA: 0x4B5FCB8 Slot: 22
		public void set_OnUnityUpdate(Action value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B5FCC0 Offset: 0x4B5FCC0 VA: 0x4B5FCC0 Slot: 23
		public Action get_OnUnityQuit() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B5FCC8 Offset: 0x4B5FCC8 VA: 0x4B5FCC8 Slot: 24
		public void set_OnUnityQuit(Action value) { throw new System.NotImplementedException(); }

		// RVA: 0x4B5FCD0 Offset: 0x4B5FCD0 VA: 0x4B5FCD0 Slot: 4
		public void EnableAws(string gameTypeString) { throw new System.NotImplementedException(); }

		// RVA: 0x4B5FD64 Offset: 0x4B5FD64 VA: 0x4B5FD64
		private void Awake() { throw new System.NotImplementedException(); }

		// RVA: 0x4B5FDE4 Offset: 0x4B5FDE4 VA: 0x4B5FDE4
		private void Start() { throw new System.NotImplementedException(); }

		// RVA: 0x4B5FEA8 Offset: 0x4B5FEA8 VA: 0x4B5FEA8
		private void OnApplicationPause(bool pauseStatus) { throw new System.NotImplementedException(); }

		// RVA: 0x4B5FF24 Offset: 0x4B5FF24 VA: 0x4B5FF24
		private void OnApplicationFocus(bool pauseStatus) { throw new System.NotImplementedException(); }

		// RVA: 0x4B5FFA0 Offset: 0x4B5FFA0 VA: 0x4B5FFA0
		private void OnApplicationQuit() { throw new System.NotImplementedException(); }

		// RVA: 0x4B60028 Offset: 0x4B60028 VA: 0x4B60028
		private void OnDestroy() { throw new System.NotImplementedException(); }

		// RVA: 0x4B60030 Offset: 0x4B60030 VA: 0x4B60030 Slot: 5
		public void SetUpdateMode(bool active) { throw new System.NotImplementedException(); }

		// RVA: 0x4B60038 Offset: 0x4B60038 VA: 0x4B60038
		private void FileRequests() { throw new System.NotImplementedException(); }

		// RVA: 0x4B600E4 Offset: 0x4B600E4 VA: 0x4B600E4
		private void CheckQueue() { throw new System.NotImplementedException(); }

		// RVA: 0x4B600C8 Offset: 0x4B600C8 VA: 0x4B600C8
		private void CheckForAutoDownload() { throw new System.NotImplementedException(); }

		// RVA: 0x4B600AC Offset: 0x4B600AC VA: 0x4B600AC
		private void CheckForAutoUpdate() { throw new System.NotImplementedException(); }

		// RVA: 0x4B60310 Offset: 0x4B60310 VA: 0x4B60310 Slot: 6
		public void Enqueue(QueueDataModel dataModel) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6061C Offset: 0x4B6061C VA: 0x4B6061C Slot: 7
		public void ResetQueue() { throw new System.NotImplementedException(); }

		// RVA: 0x4B60228 Offset: 0x4B60228 VA: 0x4B60228
		private void UploadFile(QueueDataModel dataModel) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6069C Offset: 0x4B6069C VA: 0x4B6069C Slot: 8
		public void RestoreSlot(string slot, string userId, bool unzip, Action<bool, string> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B607AC Offset: 0x4B607AC VA: 0x4B607AC Slot: 9
		public void RestoreData(string userId, bool unzip, Action<ResultCode, string, string> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B608B4 Offset: 0x4B608B4 VA: 0x4B608B4 Slot: 10
		public ValueTuple<bool, List<string>> UnzipData(string destinationFolder, string sourceZipFile, bool deleteAtEnd = True) { throw new System.NotImplementedException(); }

		[AsyncStateMachine(typeof(OnlineSaveMono.<DownloadFile>d__47))]
		// RVA: 0x4B60FF8 Offset: 0x4B60FF8 VA: 0x4B60FF8
		private Task<ValueTuple<bool, bool>> DownloadFile(string slotName, string destinationPath) { throw new System.NotImplementedException(); }

		// RVA: 0x4B61100 Offset: 0x4B61100 VA: 0x4B61100 Slot: 11
		public void EnableDownloadLives(bool active) { throw new System.NotImplementedException(); }

		// RVA: 0x4B61108 Offset: 0x4B61108 VA: 0x4B61108 Slot: 12
		public void CallDelayedFunction(Action action) { throw new System.NotImplementedException(); }

		// RVA: 0x4B61180 Offset: 0x4B61180 VA: 0x4B61180
		private IEnumerator DelayedFunctionCo(Action action) { throw new System.NotImplementedException(); }

		// RVA: 0x4B61218 Offset: 0x4B61218 VA: 0x4B61218 Slot: 13
		public void InvokeWhenHeroReady(Action action) { throw new System.NotImplementedException(); }

		// RVA: 0x4B61360 Offset: 0x4B61360 VA: 0x4B61360 Slot: 14
		public void InvokeWhenServerReady(Action action) { throw new System.NotImplementedException(); }

		// RVA: 0x4B61438 Offset: 0x4B61438 VA: 0x4B61438 Slot: 15
		public void InvokeWhenGameReady(Action action) { throw new System.NotImplementedException(); }

		// RVA: 0x4B61510 Offset: 0x4B61510 VA: 0x4B61510 Slot: 16
		public GameObject GetGameObject() { throw new System.NotImplementedException(); }

		// RVA: 0x4B612F0 Offset: 0x4B612F0 VA: 0x4B612F0
		private IEnumerator CheckIsGameIsReady(Func<bool> condition, Action action) { throw new System.NotImplementedException(); }

		// RVA: 0x4B61544 Offset: 0x4B61544 VA: 0x4B61544
		public static void AddUnityAction(Action newAction) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6154C Offset: 0x4B6154C VA: 0x4B6154C
		public void OnClickReload(bool doReload) { throw new System.NotImplementedException(); }

		// RVA: 0x4B615A4 Offset: 0x4B615A4 VA: 0x4B615A4 Slot: 25
		public void ShowReloadPopup(Action<bool> callback) { throw new System.NotImplementedException(); }

		// RVA: 0x4B615E0 Offset: 0x4B615E0 VA: 0x4B615E0 Slot: 26
		public bool HasOperationInQueue() { throw new System.NotImplementedException(); }

		// RVA: 0x4B61654 Offset: 0x4B61654 VA: 0x4B61654 Slot: 27
		public void Setup(GetConfigResponse serverConfigData) { throw new System.NotImplementedException(); }

		// RVA: 0x4B61690 Offset: 0x4B61690 VA: 0x4B61690
		public static void ExecuteDelayed(Action action) { throw new System.NotImplementedException(); }

		// RVA: 0x4B5926C Offset: 0x4B5926C VA: 0x4B5926C
		public static void ExecuteDelayed(float time, Action action) { throw new System.NotImplementedException(); }

		// RVA: 0x4B61748 Offset: 0x4B61748 VA: 0x4B61748
		private IEnumerator ExecuteActionWithDelay(float time, Action action) { throw new System.NotImplementedException(); }

		// RVA: 0x4B617F0 Offset: 0x4B617F0 VA: 0x4B617F0
		public void .ctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B618D0 Offset: 0x4B618D0 VA: 0x4B618D0
		internal static bool <InvokeWhenHeroReady>g__Condition|51_0() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B619C0 Offset: 0x4B619C0 VA: 0x4B619C0
		internal static bool <InvokeWhenServerReady>g__Condition|52_0() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4B619C8 Offset: 0x4B619C8 VA: 0x4B619C8
		internal static bool <InvokeWhenGameReady>g__Condition|53_0() { throw new System.NotImplementedException(); }
	}

}
