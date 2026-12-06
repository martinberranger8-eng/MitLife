namespace Genesis.Entities.Bridge
{
	[Serializable]
	public sealed class GenesisPersonBridge : SimEntity, IGenesisPropertyBag, IGenesisEntity // TypeDefIndex: 6736
	{
		// Fields
		[SerializeField]
		private SimPerson _canonicalPerson; // 0x338

		// Properties
		public SimPerson CanonicalPerson { get; }
		public string Handle { get; }
		public override bool IsAlive { get; }
		public IReadOnlyList<string> PropKeys { get; }

		// Methods

		// RVA: 0x4653574 Offset: 0x4653574 VA: 0x4653574
		public void .ctor(string npcType, SimPerson canonicalPerson) { throw new System.NotImplementedException(); }

		// RVA: 0x4653650 Offset: 0x4653650 VA: 0x4653650
		public SimPerson get_CanonicalPerson() { throw new System.NotImplementedException(); }

		// RVA: 0x4653658 Offset: 0x4653658 VA: 0x4653658
		internal void RebindCanonicalPerson(SimPerson person) { throw new System.NotImplementedException(); }

		// RVA: 0x464AFC0 Offset: 0x464AFC0 VA: 0x464AFC0
		public static SimPerson ReadThroughToNative(SimPerson candidate) { throw new System.NotImplementedException(); }

		// RVA: 0x4653660 Offset: 0x4653660 VA: 0x4653660 Slot: 122
		public string get_Handle() { throw new System.NotImplementedException(); }

		// RVA: 0x4653684 Offset: 0x4653684 VA: 0x4653684 Slot: 112
		public override string GetName() { throw new System.NotImplementedException(); }

		// RVA: 0x465371C Offset: 0x465371C VA: 0x465371C Slot: 117
		public override int GetAge() { throw new System.NotImplementedException(); }

		// RVA: 0x4653734 Offset: 0x4653734 VA: 0x4653734 Slot: 116
		public override bool get_IsAlive() { throw new System.NotImplementedException(); }

		// RVA: 0x4653748 Offset: 0x4653748 VA: 0x4653748 Slot: 113
		public override string GetPronoun(int pronounType) { throw new System.NotImplementedException(); }

		// RVA: 0x4653854 Offset: 0x4653854 VA: 0x4653854 Slot: 114
		public override float GetCondition() { throw new System.NotImplementedException(); }

		// RVA: 0x465386C Offset: 0x465386C VA: 0x465386C Slot: 115
		public override string GetEmoji() { throw new System.NotImplementedException(); }

		// RVA: 0x465394C Offset: 0x465394C VA: 0x465394C Slot: 118
		public override int GetYearsSinceDeath() { throw new System.NotImplementedException(); }

		// RVA: 0x4653964 Offset: 0x4653964 VA: 0x4653964 Slot: 40
		public override string GetRelationshipString() { throw new System.NotImplementedException(); }

		// RVA: 0x46539B4 Offset: 0x46539B4 VA: 0x46539B4 Slot: 64
		public override string OccupationString() { throw new System.NotImplementedException(); }

		// RVA: 0x4653B34 Offset: 0x4653B34 VA: 0x4653B34 Slot: 33
		public override void IncrementAge() { throw new System.NotImplementedException(); }

		// RVA: 0x4653B38 Offset: 0x4653B38 VA: 0x4653B38 Slot: 35
		public override void Die() { throw new System.NotImplementedException(); }

		// RVA: 0x4653B3C Offset: 0x4653B3C VA: 0x4653B3C Slot: 130
		public string GetNativeName() { throw new System.NotImplementedException(); }

		// RVA: 0x4653B4C Offset: 0x4653B4C VA: 0x4653B4C Slot: 131
		public int GetNativeAge() { throw new System.NotImplementedException(); }

		// RVA: 0x4653B5C Offset: 0x4653B5C VA: 0x4653B5C Slot: 132
		public int GetNativeGender() { throw new System.NotImplementedException(); }

		// RVA: 0x4653B74 Offset: 0x4653B74 VA: 0x4653B74 Slot: 133
		public bool GetNativeAlive() { throw new System.NotImplementedException(); }

		// RVA: 0x464AA64 Offset: 0x464AA64 VA: 0x464AA64 Slot: 123
		public void SetProp(string key, string value) { throw new System.NotImplementedException(); }

		// RVA: 0x464A85C Offset: 0x464A85C VA: 0x464A85C Slot: 124
		public string GetProp(string key, string fallback = "") { throw new System.NotImplementedException(); }

		// RVA: 0x46521C8 Offset: 0x46521C8 VA: 0x46521C8 Slot: 125
		public int GetPropInt(string key, int fallback = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x4653B84 Offset: 0x4653B84 VA: 0x4653B84 Slot: 126
		public float GetPropFloat(string key, float fallback = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x4653C68 Offset: 0x4653C68 VA: 0x4653C68 Slot: 127
		public bool GetPropBool(string key, bool fallback = False) { throw new System.NotImplementedException(); }

		// RVA: 0x464A84C Offset: 0x464A84C VA: 0x464A84C Slot: 128
		public bool HasProp(string key) { throw new System.NotImplementedException(); }

		// RVA: 0x4653D38 Offset: 0x4653D38 VA: 0x4653D38 Slot: 129
		public IReadOnlyList<string> get_PropKeys() { throw new System.NotImplementedException(); }

		// RVA: 0x4653D40 Offset: 0x4653D40 VA: 0x4653D40 Slot: 120
		public override string GetProperty(string key, string fallback = "") { throw new System.NotImplementedException(); }

		// RVA: 0x4653F40 Offset: 0x4653F40 VA: 0x4653F40 Slot: 121
		public override bool HasProperty(string key) { throw new System.NotImplementedException(); }

		// RVA: 0x4653E54 Offset: 0x4653E54 VA: 0x4653E54
		private bool TryResolveRelationshipStringKey(string key, out string value) { throw new System.NotImplementedException(); }

		// RVA: 0x465404C Offset: 0x465404C VA: 0x465404C
		public void ApplyMissingTypedDefaults(IReadOnlyDictionary<string, string> defaults) { throw new System.NotImplementedException(); }

		// RVA: 0x465434C Offset: 0x465434C VA: 0x465434C Slot: 119
		public override void ApplyFocus(ScenarioController controller, string focusMemoryKey) { throw new System.NotImplementedException(); }

		// RVA: 0x4654840 Offset: 0x4654840 VA: 0x4654840 Slot: 3
		public override string ToString() { throw new System.NotImplementedException(); }
	}

}
