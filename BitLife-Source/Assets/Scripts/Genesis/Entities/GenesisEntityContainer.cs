namespace Genesis.Entities
{
	[Serializable]
	public class GenesisEntityContainer // TypeDefIndex: 6665
	{
		// Fields
		[OptionalField]
		private List<GenesisEntityDeathReceipt> _committedEntityDeathReceipts; // 0x10
		[OptionalField]
		private List<GenesisRestoredOwnerProgram> _restoredOwnerPrograms; // 0x18
		internal bool MaintenancePreparedForLoad; // 0x20
		[OptionalField]
		private List<GenesisCompletedRestoreProgram> _completedRestorePrograms; // 0x28
		public Action<SimEntity> OnEntityDied; // 0x30
		public Action<GenesisDataEntity> OnObjectEntityExpired; // 0x38
		[SerializeField]
		private List<SimEntity> _npcs; // 0x40
		[SerializeField]
		private List<GenesisDataEntity> _objectEntities; // 0x48
		[SerializeField]
		private int _deadRetentionYears; // 0x50
		[SerializeField]
		private List<string> _autoFillEntityTypes; // 0x58
		[SerializeField]
		private List<int> _autoFillMinCounts; // 0x60
		[SerializeField]
		private List<string> _deathScenarioEntityTypes; // 0x68
		[SerializeField]
		private List<string> _deathScenarioFiles; // 0x70
		[SerializeField]
		private List<string> _deadRetentionEntityTypes; // 0x78
		[SerializeField]
		private List<int> _deadRetentionYears_perType; // 0x80
		private List<GenesisEntityContainer.PendingDeathScenario> _pendingDeathScenarios; // 0x88

		// Properties
		internal List<GenesisCompletedRestoreProgram> CompletedRestorePrograms { get; }
		internal bool HasPendingRestoredOwnerPrograms { get; }
		internal List<GenesisRestoredOwnerProgram> RestoredOwnerPrograms { get; }
		internal bool HasCommittedEntityDeathReceipts { get; }
		internal List<GenesisEntityDeathReceipt> CommittedEntityDeathReceipts { get; }
		public int DeadRetentionYears { get; set; }
		public int NpcCount { get; }
		public int ObjectEntityCount { get; }

		// Methods

		// RVA: 0x461E330 Offset: 0x461E330 VA: 0x461E330
		internal List<GenesisCompletedRestoreProgram> get_CompletedRestorePrograms() { throw new System.NotImplementedException(); }


		// RVA: 0x461E3C0 Offset: 0x461E3C0 VA: 0x461E3C0
		internal bool get_HasPendingRestoredOwnerPrograms() { throw new System.NotImplementedException(); }


		// RVA: 0x461E4F4 Offset: 0x461E4F4 VA: 0x461E4F4
		internal List<GenesisRestoredOwnerProgram> get_RestoredOwnerPrograms() { throw new System.NotImplementedException(); }


		// RVA: 0x461E584 Offset: 0x461E584 VA: 0x461E584
		internal bool get_HasCommittedEntityDeathReceipts() { throw new System.NotImplementedException(); }


		// RVA: 0x461E5E4 Offset: 0x461E5E4 VA: 0x461E5E4
		internal List<GenesisEntityDeathReceipt> get_CommittedEntityDeathReceipts() { throw new System.NotImplementedException(); }


		// RVA: 0x461E674 Offset: 0x461E674 VA: 0x461E674
		public int get_DeadRetentionYears() { throw new System.NotImplementedException(); }


		// RVA: 0x461E67C Offset: 0x461E67C VA: 0x461E67C
		public void set_DeadRetentionYears(int value) { throw new System.NotImplementedException(); }


		// RVA: 0x461E688 Offset: 0x461E688 VA: 0x461E688
		public void SetDeadRetention(string entityType, int years) { throw new System.NotImplementedException(); }


		// RVA: 0x461E8BC Offset: 0x461E8BC VA: 0x461E8BC
		public int GetDeadRetention(string entityType) { throw new System.NotImplementedException(); }


		// RVA: 0x461EA0C Offset: 0x461EA0C VA: 0x461EA0C
		public void AddNpc(SimEntity npc) { throw new System.NotImplementedException(); }


		// RVA: 0x461EB0C Offset: 0x461EB0C VA: 0x461EB0C
		public bool RemoveNpc(SimEntity npc) { throw new System.NotImplementedException(); }


		// RVA: 0x461EB7C Offset: 0x461EB7C VA: 0x461EB7C
		public List<SimEntity> GetNpcs(string entityType) { throw new System.NotImplementedException(); }


		// RVA: 0x461ED80 Offset: 0x461ED80 VA: 0x461ED80
		public List<SimEntity> GetAllNpcs(string entityType) { throw new System.NotImplementedException(); }


		// RVA: 0x461EF84 Offset: 0x461EF84 VA: 0x461EF84
		public List<SimEntity> GetDeadNpcs(string entityType) { throw new System.NotImplementedException(); }


		// RVA: 0x461F188 Offset: 0x461F188 VA: 0x461F188
		public SimEntity GetNpcById(string entityId) { throw new System.NotImplementedException(); }


		// RVA: 0x460F5BC Offset: 0x460F5BC VA: 0x460F5BC
		public IGenesisEntity GetEntityById(string entityId) { throw new System.NotImplementedException(); }


		// RVA: 0x461F390 Offset: 0x461F390 VA: 0x461F390
		internal bool TryGetUniqueOriginalEntity(string id, out IGenesisEntity entity, out bool ambiguous) { throw new System.NotImplementedException(); }


		// RVA: 0x461F678 Offset: 0x461F678 VA: 0x461F678
		public int get_NpcCount() { throw new System.NotImplementedException(); }


		// RVA: 0x461F7F0 Offset: 0x461F7F0 VA: 0x461F7F0
		public List<SimEntity> GetNpcs(Func<SimEntity, bool> predicate, bool includeDeadRecent = False) { throw new System.NotImplementedException(); }

		// RVA: 0x461F948 Offset: 0x461F948 VA: 0x461F948
		public List<SimEntity> GetNpcsByAge(string entityType, int minAge, int maxAge) { throw new System.NotImplementedException(); }


		// RVA: 0x461FAAC Offset: 0x461FAAC VA: 0x461FAAC
		public List<SimEntity> GetNpcsByRelationship(string entityType, float minRelationship) { throw new System.NotImplementedException(); }


		// RVA: 0x461FC0C Offset: 0x461FC0C VA: 0x461FC0C
		public SimEntity GetNpcByProperty(string entityType, string propertyKey, string propertyValue) { throw new System.NotImplementedException(); }


		// RVA: 0x461FD4C Offset: 0x461FD4C VA: 0x461FD4C
		public void AddObjectEntity(GenesisDataEntity entity) { throw new System.NotImplementedException(); }


		// RVA: 0x461FE4C Offset: 0x461FE4C VA: 0x461FE4C
		public bool RemoveObjectEntity(string entityId) { throw new System.NotImplementedException(); }


		// RVA: 0x461FF60 Offset: 0x461FF60 VA: 0x461FF60
		public List<GenesisDataEntity> GetObjectEntities() { throw new System.NotImplementedException(); }


		// RVA: 0x461F290 Offset: 0x461F290 VA: 0x461F290
		public GenesisDataEntity GetObjectEntity(string entityId) { throw new System.NotImplementedException(); }


		// RVA: 0x46200E8 Offset: 0x46200E8 VA: 0x46200E8
		internal bool IsUniqueOriginalObject(GenesisDataEntity target) { throw new System.NotImplementedException(); }


		// RVA: 0x4620414 Offset: 0x4620414 VA: 0x4620414
		public List<GenesisDataEntity> GetObjectEntitiesByType(string entityType) { throw new System.NotImplementedException(); }


		// RVA: 0x4620618 Offset: 0x4620618 VA: 0x4620618
		public int get_ObjectEntityCount() { throw new System.NotImplementedException(); }


		// RVA: 0x4620790 Offset: 0x4620790 VA: 0x4620790
		internal GenesisEntityContainer.TransactionSnapshot CaptureTransactionSnapshot() { throw new System.NotImplementedException(); }


		// RVA: 0x4620D44 Offset: 0x4620D44 VA: 0x4620D44
		internal void RestoreTransactionSnapshot(GenesisEntityContainer.TransactionSnapshot snapshot) { throw new System.NotImplementedException(); }


		// RVA: 0x4621184 Offset: 0x4621184 VA: 0x4621184
		public List<GenesisDataEntity> GetObjectEntities(Func<GenesisDataEntity, bool> predicate) { throw new System.NotImplementedException(); }


		// RVA: 0x46212D4 Offset: 0x46212D4 VA: 0x46212D4
		public List<GenesisDataEntity> GetObjectEntitiesByProperty(string key, string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4621428 Offset: 0x4621428 VA: 0x4621428
		public void IncrementAge() { throw new System.NotImplementedException(); }


		// RVA: 0x4621530 Offset: 0x4621530 VA: 0x4621530
		private void IncrementAgeNpcs() { throw new System.NotImplementedException(); }


		// RVA: 0x46221C4 Offset: 0x46221C4 VA: 0x46221C4
		private void OnNpcDied(SimEntity npc) { throw new System.NotImplementedException(); }


		// RVA: 0x462197C Offset: 0x462197C VA: 0x462197C
		private void IncrementAgeObjectEntities() { throw new System.NotImplementedException(); }


		// RVA: 0x4622754 Offset: 0x4622754 VA: 0x4622754
		private void HandleObjectEntityExpired(GenesisDataEntity entity) { throw new System.NotImplementedException(); }


		// RVA: 0x4622CEC Offset: 0x4622CEC VA: 0x4622CEC
		public void Clear() { throw new System.NotImplementedException(); }


		// RVA: 0x4622DCC Offset: 0x4622DCC VA: 0x4622DCC
		public void SetAutoFill(string entityType, int minPopulation) { throw new System.NotImplementedException(); }


		// RVA: 0x4623018 Offset: 0x4623018 VA: 0x4623018
		public void RemoveAutoFill(string entityType) { throw new System.NotImplementedException(); }


		// RVA: 0x4623198 Offset: 0x4623198 VA: 0x4623198
		public int GetAutoFillMin(string entityType) { throw new System.NotImplementedException(); }


		// RVA: 0x4621DD4 Offset: 0x4621DD4 VA: 0x4621DD4
		private void AutoFillNpcs() { throw new System.NotImplementedException(); }


		// RVA: 0x46232F0 Offset: 0x46232F0 VA: 0x46232F0
		public void SetDeathScenario(string entityType, string scenarioFileName) { throw new System.NotImplementedException(); }


		// RVA: 0x4623520 Offset: 0x4623520 VA: 0x4623520
		public void RemoveDeathScenario(string entityType) { throw new System.NotImplementedException(); }


		// RVA: 0x462260C Offset: 0x462260C VA: 0x462260C
		public string GetDeathScenario(string entityType) { throw new System.NotImplementedException(); }


		// RVA: 0x4623674 Offset: 0x4623674 VA: 0x4623674
		public List<GenesisEntityContainer.PendingDeathScenario> GetAndClearPendingDeathScenarios() { throw new System.NotImplementedException(); }


		// RVA: 0x4623760 Offset: 0x4623760 VA: 0x4623760 Slot: 3
		public override string ToString() { throw new System.NotImplementedException(); }

		// RVA: 0x4623C4C Offset: 0x4623C4C VA: 0x4623C4C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
