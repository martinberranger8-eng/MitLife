namespace Genesis.Entities
{
	[Serializable]
	public class SimEntity : SimLover, IGenesisEntity, IGenesisListFocusProvider // TypeDefIndex: 6693
	{
		// Fields
		[SerializeField]
		private string _entityType; // 0x308
		[SerializeField]
		private string _entityId; // 0x310
		[SerializeField]
		private List<string> _customPropertyKeys; // 0x318
		[SerializeField]
		private List<string> _customPropertyValues; // 0x320
		private Dictionary<string, string> _customProperties; // 0x328
		[SerializeField]
		private bool _genesisDeathNotificationPending; // 0x330
		private static readonly string[] NativeFirstNameIdentityKeys; // 0x0

		// Properties
		public string EntityType { get; }
		public string EntityId { get; }
		public virtual bool IsAlive { get; }
		public IReadOnlyList<string> CustomPropertyKeys { get; }

		// Methods

		// RVA: 0x462CB74 Offset: 0x462CB74 VA: 0x462CB74
		public void .ctor(string entityType) { throw new System.NotImplementedException(); }

		// RVA: 0x462E97C Offset: 0x462E97C VA: 0x462E97C
		public void .ctor(string entityType, SimPerson source) { throw new System.NotImplementedException(); }

		// RVA: 0x463C404 Offset: 0x463C404 VA: 0x463C404
		public void .ctor(string entityType, string dataName, int dataAge) { throw new System.NotImplementedException(); }

		// RVA: 0x463C540 Offset: 0x463C540 VA: 0x463C540 Slot: 100
		public string get_EntityType() { throw new System.NotImplementedException(); }

		// RVA: 0x463C548 Offset: 0x463C548 VA: 0x463C548 Slot: 110
		public string get_EntityId() { throw new System.NotImplementedException(); }

		// RVA: 0x462CCA8 Offset: 0x462CCA8 VA: 0x462CCA8
		internal bool TryEnsureUnusedId(GenesisEntityContainer store, int retries = 4, Func<string> newId) { throw new System.NotImplementedException(); }

		// RVA: 0x463C550 Offset: 0x463C550 VA: 0x463C550 Slot: 112
		public virtual string GetName() { throw new System.NotImplementedException(); }

		// RVA: 0x463C5BC Offset: 0x463C5BC VA: 0x463C5BC Slot: 113
		public virtual string GetPronoun(int pronounType) { throw new System.NotImplementedException(); }

		// RVA: 0x463C62C Offset: 0x463C62C VA: 0x463C62C Slot: 114
		public virtual float GetCondition() { throw new System.NotImplementedException(); }

		// RVA: 0x463C634 Offset: 0x463C634 VA: 0x463C634 Slot: 115
		public virtual string GetEmoji() { throw new System.NotImplementedException(); }

		// RVA: 0x463C63C Offset: 0x463C63C VA: 0x463C63C Slot: 116
		public virtual bool get_IsAlive() { throw new System.NotImplementedException(); }

		// RVA: 0x463C644 Offset: 0x463C644 VA: 0x463C644
		public static bool IsHiddenFromNativeRelationships(SimPerson person) { throw new System.NotImplementedException(); }

		// RVA: 0x463C6D8 Offset: 0x463C6D8 VA: 0x463C6D8 Slot: 117
		public virtual int GetAge() { throw new System.NotImplementedException(); }

		// RVA: 0x463C6E0 Offset: 0x463C6E0 VA: 0x463C6E0 Slot: 118
		public virtual int GetYearsSinceDeath() { throw new System.NotImplementedException(); }

		// RVA: 0x463C6E8 Offset: 0x463C6E8 VA: 0x463C6E8
		internal bool TrySynchronizeNativeNameFromCustomIdentity() { throw new System.NotImplementedException(); }

		// RVA: 0x463CA3C Offset: 0x463CA3C VA: 0x463CA3C
		internal bool CanSynchronizeNativeNameFromCustomIdentity() { throw new System.NotImplementedException(); }

		// RVA: 0x463A1D0 Offset: 0x463A1D0 VA: 0x463A1D0
		public void SyncCustomIdentityFromNativeName() { throw new System.NotImplementedException(); }

		// RVA: 0x463C7F0 Offset: 0x463C7F0 VA: 0x463C7F0
		private bool TryGetNativeNameFromCustomIdentity(out string firstName, out string lastName, out bool hasCustomIdentity) { throw new System.NotImplementedException(); }

		// RVA: 0x463CA6C Offset: 0x463CA6C VA: 0x463CA6C Slot: 33
		public override void IncrementAge() { throw new System.NotImplementedException(); }

		// RVA: 0x463D638 Offset: 0x463D638 VA: 0x463D638
		private void AgeNativePartners() { throw new System.NotImplementedException(); }

		// RVA: 0x463D4AC Offset: 0x463D4AC VA: 0x463D4AC
		private void ApplyDefinitionAgeUpResets() { throw new System.NotImplementedException(); }

		// RVA: 0x463DA74 Offset: 0x463DA74 VA: 0x463DA74
		internal bool UsesNativeRelationshipLifecycle() { throw new System.NotImplementedException(); }

		// RVA: 0x463DAAC Offset: 0x463DAAC VA: 0x463DAAC
		private bool UsesNativeFriendLifecycle() { throw new System.NotImplementedException(); }

		// RVA: 0x463CB64 Offset: 0x463CB64 VA: 0x463CB64
		private bool UsesNativeLoverLifecycle() { throw new System.NotImplementedException(); }

		// RVA: 0x463DD5C Offset: 0x463DD5C VA: 0x463DD5C
		internal bool TryConsumeGenesisDeathNotification() { throw new System.NotImplementedException(); }

		// RVA: 0x463CE2C Offset: 0x463CE2C VA: 0x463CE2C
		private void ApplySubtypeAgeUp() { throw new System.NotImplementedException(); }

		// RVA: 0x463DD74 Offset: 0x463DD74 VA: 0x463DD74
		private void AdjustAttribute(string attrKey, float adjustment) { throw new System.NotImplementedException(); }

		// RVA: 0x463E830 Offset: 0x463E830 VA: 0x463E830
		internal bool ApplyNativeStatDelta(string statToken, int delta) { throw new System.NotImplementedException(); }

		// RVA: 0x463F250 Offset: 0x463F250 VA: 0x463F250
		internal bool ApplyNativeStatSet(string statToken, int value) { throw new System.NotImplementedException(); }

		// RVA: 0x463F52C Offset: 0x463F52C VA: 0x463F52C
		internal bool TryReadNativeStat(string statToken, out float value) { throw new System.NotImplementedException(); }

		// RVA: 0x463EDF8 Offset: 0x463EDF8 VA: 0x463EDF8
		private float GetAttribute(string attrKey) { throw new System.NotImplementedException(); }

		// RVA: 0x463EA34 Offset: 0x463EA34 VA: 0x463EA34
		private static bool IsKnownStatAttribute(string normalizedAttKey) { throw new System.NotImplementedException(); }

		// RVA: 0x463F6A4 Offset: 0x463F6A4 VA: 0x463F6A4 Slot: 35
		public override void Die() { throw new System.NotImplementedException(); }

		// RVA: 0x463F7A8 Offset: 0x463F7A8 VA: 0x463F7A8 Slot: 64
		public override string OccupationString() { throw new System.NotImplementedException(); }

		// RVA: 0x463F84C Offset: 0x463F84C VA: 0x463F84C Slot: 40
		public override string GetRelationshipString() { throw new System.NotImplementedException(); }

		// RVA: 0x46400F0 Offset: 0x46400F0 VA: 0x46400F0 Slot: 41
		public override string GetFormattedRelationshipString() { throw new System.NotImplementedException(); }

		// RVA: 0x4640190 Offset: 0x4640190 VA: 0x4640190 Slot: 119
		public virtual void ApplyFocus(ScenarioController controller, string focusMemoryKey) { throw new System.NotImplementedException(); }

		// RVA: 0x4640424 Offset: 0x4640424 VA: 0x4640424
		public void ApplyFocusWithoutDefaultBackfill(ScenarioController controller, string focusMemoryKey) { throw new System.NotImplementedException(); }

		// RVA: 0x4640198 Offset: 0x4640198 VA: 0x4640198
		private void ApplyFocusCore(ScenarioController controller, string focusMemoryKey, bool backfillDefinitionDefaults) { throw new System.NotImplementedException(); }

		// RVA: 0x462CFF8 Offset: 0x462CFF8 VA: 0x462CFF8
		public SimEntity SetProperty(string key, string value) { throw new System.NotImplementedException(); }

		// RVA: 0x4640640 Offset: 0x4640640 VA: 0x4640640 Slot: 120
		public virtual string GetProperty(string key, string fallback = "") { throw new System.NotImplementedException(); }

		// RVA: 0x4640704 Offset: 0x4640704 VA: 0x4640704 Slot: 121
		public virtual bool HasProperty(string key) { throw new System.NotImplementedException(); }

		// RVA: 0x463595C Offset: 0x463595C VA: 0x463595C
		public IReadOnlyList<string> get_CustomPropertyKeys() { throw new System.NotImplementedException(); }

		// RVA: 0x46407B4 Offset: 0x46407B4 VA: 0x46407B4
		public bool TryGetExactCustomInt(string key, out int value) { throw new System.NotImplementedException(); }

		// RVA: 0x46407DC Offset: 0x46407DC VA: 0x46407DC
		private bool TryGetExactCustomIntEntry(string key, out int index, out int value) { throw new System.NotImplementedException(); }

		// RVA: 0x4640A04 Offset: 0x4640A04 VA: 0x4640A04
		public bool TrySetExactCustomIntUpdates(IReadOnlyDictionary<string, int> updates) { throw new System.NotImplementedException(); }

		// RVA: 0x4641214 Offset: 0x4641214 VA: 0x4641214
		private static bool IsBlockedExactCustomIntKey(string key) { throw new System.NotImplementedException(); }

		// RVA: 0x4641414 Offset: 0x4641414 VA: 0x4641414
		internal SimEntity.CustomPropertyTransactionSnapshot CaptureCustomPropertyTransactionSnapshot() { throw new System.NotImplementedException(); }

		// RVA: 0x4641540 Offset: 0x4641540 VA: 0x4641540
		internal void RestoreCustomPropertyTransactionSnapshot(SimEntity.CustomPropertyTransactionSnapshot snapshot) { throw new System.NotImplementedException(); }

		// RVA: 0x464042C Offset: 0x464042C VA: 0x464042C
		private Dictionary<string, string> GetCustomProperties() { throw new System.NotImplementedException(); }

		// RVA: 0x464161C Offset: 0x464161C VA: 0x464161C Slot: 3
		public override string ToString() { throw new System.NotImplementedException(); }

		// RVA: 0x46417E0 Offset: 0x46417E0 VA: 0x46417E0
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
