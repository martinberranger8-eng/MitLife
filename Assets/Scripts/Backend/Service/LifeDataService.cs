namespace Backend.Service
{
	public class LifeDataService // TypeDefIndex: 9648
	{
		// Fields
		public List<RemoteSlotModel> Data; // 0x10
		private readonly ConnectorService _service; // 0x18
		private int _deltaMinutes; // 0x20
		private int _deltaSaveLifeMinutes; // 0x24
		private DateTime _lastUpdate; // 0x28

		// Methods

		// RVA: 0x4B6A338 Offset: 0x4B6A338 VA: 0x4B6A338
		public void .ctor(ConnectorService service) { throw new System.NotImplementedException(); }

		// RVA: 0x4B73334 Offset: 0x4B73334 VA: 0x4B73334
		private static Dictionary<string, SaveSlot> GetListOfSavedLives() { throw new System.NotImplementedException(); }

		// RVA: 0x4B6DBB8 Offset: 0x4B6DBB8 VA: 0x4B6DBB8
		public void SaveRemoteSlot(int index, Action<ResultCode> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6FC84 Offset: 0x4B6FC84 VA: 0x4B6FC84
		public void LoadFullDataAndUnzip(int currentSlot, Action<ResultCode> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B7378C Offset: 0x4B7378C VA: 0x4B7378C
		private void SyncSlotsAfterDownload(ArrayList oldSlots, int currentSlot) { throw new System.NotImplementedException(); }

		// RVA: 0x4B73C0C Offset: 0x4B73C0C VA: 0x4B73C0C
		private void EnabledDownloadLives(bool active) { throw new System.NotImplementedException(); }

		// RVA: 0x4B73CC8 Offset: 0x4B73CC8 VA: 0x4B73CC8
		public void UnzipList(List<string> files, Action<ResultCode, List<string>> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B74114 Offset: 0x4B74114 VA: 0x4B74114
		public void LoadSlotRemoteData(string slot, Action<ResultCode> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B71520 Offset: 0x4B71520 VA: 0x4B71520
		public void UpdateSlotsData(Action<bool> result) { throw new System.NotImplementedException(); }

		// RVA: 0x4B70B68 Offset: 0x4B70B68 VA: 0x4B70B68
		public void RemoveLifeSlot(SaveSlot slot) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6EE88 Offset: 0x4B6EE88 VA: 0x4B6EE88
		public void SetDeltaInterval(ConfigDataModel data) { throw new System.NotImplementedException(); }

		// RVA: 0x4B741F4 Offset: 0x4B741F4 VA: 0x4B741F4
		private void AddSlot(SaveSlot slot, string lastPlayed) { throw new System.NotImplementedException(); }

		// RVA: 0x4B72928 Offset: 0x4B72928 VA: 0x4B72928
		public bool CanUpdateSlot(SaveSlot saveSlot) { throw new System.NotImplementedException(); }

		// RVA: 0x4B71238 Offset: 0x4B71238 VA: 0x4B71238
		public void SetSlotUpdated(SaveSlot slot) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6EEA4 Offset: 0x4B6EEA4 VA: 0x4B6EEA4
		public void SetSlotsData(PlayerData data) { throw new System.NotImplementedException(); }

		// RVA: 0x4B70EFC Offset: 0x4B70EFC VA: 0x4B70EFC
		public void AddSlot(int index, string lastPlayed) { throw new System.NotImplementedException(); }

		// RVA: 0x4B74498 Offset: 0x4B74498 VA: 0x4B74498
		public bool HasSlot(SaveSlot slot) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6D484 Offset: 0x4B6D484 VA: 0x4B6D484
		public void DeleteSlot(SaveSlot slot) { throw new System.NotImplementedException(); }

		// RVA: 0x4B6D684 Offset: 0x4B6D684 VA: 0x4B6D684
		public bool CanSaveLife() { throw new System.NotImplementedException(); }

		// RVA: 0x4B71538 Offset: 0x4B71538 VA: 0x4B71538
		public void ResetTimer() { throw new System.NotImplementedException(); }

		// RVA: 0x4B745B0 Offset: 0x4B745B0 VA: 0x4B745B0
		public bool IsSameSlotAndExists(SaveSlot slot) { throw new System.NotImplementedException(); }

		// RVA: 0x4B74754 Offset: 0x4B74754 VA: 0x4B74754
		public void MarkSaveCurrentLife() { throw new System.NotImplementedException(); }
	}

}
