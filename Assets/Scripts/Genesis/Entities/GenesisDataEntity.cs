namespace Genesis.Entities
{
	[Serializable]
	public sealed class GenesisDataEntity : IGenesisEntity, IGenesisListFocusProvider // TypeDefIndex: 6648
	{
		// Fields
		[SerializeField]
		private string _entityType; // 0x10
		[SerializeField]
		private string _entityId; // 0x18
		[SerializeField]
		private List<string> _keys; // 0x20
		[SerializeField]
		private List<string> _values; // 0x28
		private Dictionary<string, string> _cache; // 0x30

		// Properties
		public string EntityType { get; }
		public string EntityId { get; }
		public int Count { get; }
		public IReadOnlyList<string> PropertyKeys { get; }
		public bool IsAlive { get; }

		// Methods

		// RVA: 0x461C6C0 Offset: 0x461C6C0 VA: 0x461C6C0 Slot: 4
		public string get_EntityType() { throw new System.NotImplementedException(); }

		// RVA: 0x461C6E4 Offset: 0x461C6E4 VA: 0x461C6E4 Slot: 14
		public string get_EntityId() { throw new System.NotImplementedException(); }

		// RVA: 0x461C708 Offset: 0x461C708 VA: 0x461C708
		public void .ctor(string entityType) { throw new System.NotImplementedException(); }

		// RVA: 0x4615AA8 Offset: 0x4615AA8 VA: 0x4615AA8
		public GenesisDataEntity Set(string key, string value) { throw new System.NotImplementedException(); }

		// RVA: 0x461CAB4 Offset: 0x461CAB4 VA: 0x461CAB4
		public GenesisDataEntity Set(string key, int value) { throw new System.NotImplementedException(); }

		// RVA: 0x461CAFC Offset: 0x461CAFC VA: 0x461CAFC
		public GenesisDataEntity Set(string key, float value) { throw new System.NotImplementedException(); }

		// RVA: 0x461CB90 Offset: 0x461CB90 VA: 0x461CB90
		public GenesisDataEntity Set(string key, bool value) { throw new System.NotImplementedException(); }

		// RVA: 0x4615828 Offset: 0x4615828 VA: 0x4615828
		public string GetString(string key, string fallback = "") { throw new System.NotImplementedException(); }

		// RVA: 0x461CC18 Offset: 0x461CC18 VA: 0x461CC18
		internal bool TryReadStoredStringWithoutRepair(string key, out string value) { throw new System.NotImplementedException(); }

		// RVA: 0x461CFB0 Offset: 0x461CFB0 VA: 0x461CFB0
		internal bool HasPureStoredPropertyState() { throw new System.NotImplementedException(); }

		// RVA: 0x461D278 Offset: 0x461D278 VA: 0x461D278
		public int GetInt(string key, int fallback = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x461D30C Offset: 0x461D30C VA: 0x461D30C
		public float GetFloat(string key, float fallback = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x461D3E4 Offset: 0x461D3E4 VA: 0x461D3E4
		public bool GetBool(string key, bool fallback = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4615778 Offset: 0x4615778 VA: 0x4615778
		public bool Has(string key) { throw new System.NotImplementedException(); }

		// RVA: 0x461D4A8 Offset: 0x461D4A8 VA: 0x461D4A8
		public int get_Count() { throw new System.NotImplementedException(); }

		// RVA: 0x4616260 Offset: 0x4616260 VA: 0x4616260
		public IReadOnlyList<string> get_PropertyKeys() { throw new System.NotImplementedException(); }

		// RVA: 0x461D500 Offset: 0x461D500 VA: 0x461D500
		internal GenesisDataEntity.TransactionSnapshot CaptureTransactionSnapshot() { throw new System.NotImplementedException(); }

		// RVA: 0x461D654 Offset: 0x461D654 VA: 0x461D654
		internal void RestoreTransactionSnapshot(GenesisDataEntity.TransactionSnapshot snapshot) { throw new System.NotImplementedException(); }

		// RVA: 0x461D704 Offset: 0x461D704 VA: 0x461D704 Slot: 5
		public string GetName() { throw new System.NotImplementedException(); }

		// RVA: 0x461D7B8 Offset: 0x461D7B8 VA: 0x461D7B8 Slot: 6
		public string GetPronoun(int pronounType) { throw new System.NotImplementedException(); }

		// RVA: 0x461D824 Offset: 0x461D824 VA: 0x461D824 Slot: 7
		public float GetCondition() { throw new System.NotImplementedException(); }

		// RVA: 0x461D884 Offset: 0x461D884 VA: 0x461D884 Slot: 8
		public string GetEmoji() { throw new System.NotImplementedException(); }

		// RVA: 0x461D8FC Offset: 0x461D8FC VA: 0x461D8FC Slot: 12
		public int GetAge() { throw new System.NotImplementedException(); }

		// RVA: 0x461D9A8 Offset: 0x461D9A8 VA: 0x461D9A8 Slot: 13
		public int GetYearsSinceDeath() { throw new System.NotImplementedException(); }

		// RVA: 0x461DA54 Offset: 0x461DA54 VA: 0x461DA54 Slot: 9
		public void IncrementAge() { throw new System.NotImplementedException(); }

		// RVA: 0x461DC4C Offset: 0x461DC4C VA: 0x461DC4C Slot: 10
		public void Die() { throw new System.NotImplementedException(); }

		// RVA: 0x461DCF8 Offset: 0x461DCF8 VA: 0x461DCF8 Slot: 11
		public bool get_IsAlive() { throw new System.NotImplementedException(); }

		// RVA: 0x461DDE0 Offset: 0x461DDE0 VA: 0x461DDE0 Slot: 15
		public void ApplyFocus(ScenarioController controller, string focusMemoryKey) { throw new System.NotImplementedException(); }

		// RVA: 0x461C820 Offset: 0x461C820 VA: 0x461C820
		private Dictionary<string, string> GetCache() { throw new System.NotImplementedException(); }

		// RVA: 0x461E0A4 Offset: 0x461E0A4 VA: 0x461E0A4 Slot: 3
		public override string ToString() { throw new System.NotImplementedException(); }
	}

}
