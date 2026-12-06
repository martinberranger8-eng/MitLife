namespace Genesis.Entities.Bridge
{
	[Serializable]
	public sealed class GenesisPersonBridgeStore // TypeDefIndex: 6737
	{
		// Fields
		[SerializeField]
		private List<string> _handleKeys; // 0x10
		[SerializeField]
		private List<GenesisPersonBridge> _bridges; // 0x18

		// Properties
		public int Count { get; }
		public IReadOnlyList<string> Handles { get; }

		// Methods

		// RVA: 0x4654A04 Offset: 0x4654A04 VA: 0x4654A04
		public int get_Count() { throw new System.NotImplementedException(); }


		// RVA: 0x4654A5C Offset: 0x4654A5C VA: 0x4654A5C
		public IReadOnlyList<string> get_Handles() { throw new System.NotImplementedException(); }


		// RVA: 0x4654B90 Offset: 0x4654B90 VA: 0x4654B90
		public bool HasHandle(string handle) { throw new System.NotImplementedException(); }


		// RVA: 0x464E4D4 Offset: 0x464E4D4 VA: 0x464E4D4
		public GenesisPersonBridge GetByHandle(string handle) { throw new System.NotImplementedException(); }


		// RVA: 0x464CCB8 Offset: 0x464CCB8 VA: 0x464CCB8
		public GenesisPersonBridge GetBridgeForPerson(SimPerson person) { throw new System.NotImplementedException(); }


		// RVA: 0x4654C14 Offset: 0x4654C14 VA: 0x4654C14
		public bool TryGetBridge(SimPerson person, out GenesisPersonBridge bridge) { throw new System.NotImplementedException(); }


		// RVA: 0x4654C40 Offset: 0x4654C40 VA: 0x4654C40
		public GenesisPersonBridge GetOrCreateBridge(SimPerson person, string npcType, GenesisEntityContainer container, IReadOnlyDictionary<string, string> typedDefaults) { throw new System.NotImplementedException(); }


		// RVA: 0x4654F54 Offset: 0x4654F54 VA: 0x4654F54
		public GenesisPersonBridge GetOrCreateBridgeFromDefinition(SimPerson person, string npcType, GenesisEntityContainer container) { throw new System.NotImplementedException(); }


		// RVA: 0x4654FC0 Offset: 0x4654FC0 VA: 0x4654FC0
		public bool RemoveByHandle(string handle) { throw new System.NotImplementedException(); }


		// RVA: 0x46550E0 Offset: 0x46550E0 VA: 0x46550E0
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
