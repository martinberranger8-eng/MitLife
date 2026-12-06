namespace Backend
{
	public interface IOnlineSaveMono // TypeDefIndex: 9584
	{
		// Properties
		public abstract Action OnUpdateRequest { get; set; }
		public abstract Action OnDownloadRequest { get; set; }
		public abstract Action OnUnityUpdate { get; set; }
		public abstract Action OnUnityQuit { get; set; }

		// Methods

		// RVA: -1 Offset: -1 Slot: 0
		public abstract void EnableAws(string gameTypeString);

		// RVA: -1 Offset: -1 Slot: 1
		public abstract void SetUpdateMode(bool active);

		// RVA: -1 Offset: -1 Slot: 2
		public abstract void Enqueue(QueueDataModel dataModel);

		// RVA: -1 Offset: -1 Slot: 3
		public abstract void ResetQueue();

		// RVA: -1 Offset: -1 Slot: 4
		public abstract void RestoreSlot(string slot, string userId, bool unzip, Action<bool, string> result);

		// RVA: -1 Offset: -1 Slot: 5
		public abstract void RestoreData(string userId, bool unzip, Action<ResultCode, string, string> result);

		// RVA: -1 Offset: -1 Slot: 6
		public abstract ValueTuple<bool, List<string>> UnzipData(string destinationFolder, string sourceZipFile, bool deleteAtEnd = True);

		// RVA: -1 Offset: -1 Slot: 7
		public abstract void EnableDownloadLives(bool active);

		// RVA: -1 Offset: -1 Slot: 8
		public abstract void CallDelayedFunction(Action action);

		// RVA: -1 Offset: -1 Slot: 9
		public abstract void InvokeWhenHeroReady(Action action);

		// RVA: -1 Offset: -1 Slot: 10
		public abstract void InvokeWhenServerReady(Action action);

		// RVA: -1 Offset: -1 Slot: 11
		public abstract void InvokeWhenGameReady(Action action);

		// RVA: -1 Offset: -1 Slot: 12
		public abstract GameObject GetGameObject();

		// RVA: -1 Offset: -1 Slot: 13
		public abstract Action get_OnUpdateRequest();

		// RVA: -1 Offset: -1 Slot: 14
		public abstract void set_OnUpdateRequest(Action value);

		// RVA: -1 Offset: -1 Slot: 15
		public abstract Action get_OnDownloadRequest();

		// RVA: -1 Offset: -1 Slot: 16
		public abstract void set_OnDownloadRequest(Action value);

		// RVA: -1 Offset: -1 Slot: 17
		public abstract Action get_OnUnityUpdate();

		// RVA: -1 Offset: -1 Slot: 18
		public abstract void set_OnUnityUpdate(Action value);

		// RVA: -1 Offset: -1 Slot: 19
		public abstract Action get_OnUnityQuit();

		// RVA: -1 Offset: -1 Slot: 20
		public abstract void set_OnUnityQuit(Action value);

		// RVA: -1 Offset: -1 Slot: 21
		public abstract void ShowReloadPopup(Action<bool> callback);

		// RVA: -1 Offset: -1 Slot: 22
		public abstract bool HasOperationInQueue();

		// RVA: -1 Offset: -1 Slot: 23
		public abstract void Setup(GetConfigResponse serverConfigData);
	}

}
