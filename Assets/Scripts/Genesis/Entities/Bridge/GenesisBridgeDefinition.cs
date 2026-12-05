namespace Genesis.Entities.Bridge
{
	public sealed class GenesisBridgeDefinition // TypeDefIndex: 6696
	{
		// Fields
		[CompilerGenerated]
		private readonly string <NpcType>k__BackingField; // 0x10
		private readonly Dictionary<string, string> _defaultProperties; // 0x18
		private readonly HashSet<string> _interactionGating; // 0x20

		// Properties
		public string NpcType { get; }
		public IReadOnlyCollection<string> InteractionGating { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x464241C Offset: 0x464241C VA: 0x464241C
		public string get_NpcType() { throw new System.NotImplementedException(); }

		// RVA: 0x4642424 Offset: 0x4642424 VA: 0x4642424
		public void .ctor(string npcType, Dictionary<string, string> defaultProperties, HashSet<string> interactionGating) { throw new System.NotImplementedException(); }

		// RVA: 0x4642564 Offset: 0x4642564 VA: 0x4642564
		public IReadOnlyDictionary<string, string> GetDefaultProperties() { throw new System.NotImplementedException(); }

		// RVA: 0x464256C Offset: 0x464256C VA: 0x464256C
		public IReadOnlyCollection<string> get_InteractionGating() { throw new System.NotImplementedException(); }

		// RVA: 0x4642574 Offset: 0x4642574 VA: 0x4642574
		public bool AllowsInteraction(string interactionFlag) { throw new System.NotImplementedException(); }
	}

}
