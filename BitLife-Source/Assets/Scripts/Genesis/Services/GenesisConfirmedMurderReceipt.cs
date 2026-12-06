namespace Genesis.Services
{
	public sealed class GenesisConfirmedMurderReceipt // TypeDefIndex: 6433
	{
		// Fields
		[CompilerGenerated]
		private readonly string <VictimId>k__BackingField; // 0x10
		[CompilerGenerated]
		private readonly IReadOnlyList<string> <PriorCollections>k__BackingField; // 0x18
		[CompilerGenerated]
		private readonly IReadOnlyDictionary<string, string> <OwnerStringProperties>k__BackingField; // 0x20
		[CompilerGenerated]
		private readonly Life <OriginalLife>k__BackingField; // 0x28
		[CompilerGenerated]
		private readonly SimPerson <Victim>k__BackingField; // 0x30

		// Properties
		public string VictimId { get; }
		public IReadOnlyList<string> PriorCollections { get; }
		public IReadOnlyDictionary<string, string> OwnerStringProperties { get; }
		internal Life OriginalLife { get; }
		internal SimPerson Victim { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x458BBD4 Offset: 0x458BBD4 VA: 0x458BBD4
		public string get_VictimId() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x458BBDC Offset: 0x458BBDC VA: 0x458BBDC
		public IReadOnlyList<string> get_PriorCollections() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x458BBE4 Offset: 0x458BBE4 VA: 0x458BBE4
		public IReadOnlyDictionary<string, string> get_OwnerStringProperties() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x458BBEC Offset: 0x458BBEC VA: 0x458BBEC
		internal Life get_OriginalLife() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x458BBF4 Offset: 0x458BBF4 VA: 0x458BBF4
		internal SimPerson get_Victim() { throw new System.NotImplementedException(); }


		// RVA: 0x458BBFC Offset: 0x458BBFC VA: 0x458BBFC
		internal void .ctor(Life life, SimPerson victim, string id, IEnumerable<string> collections, IDictionary<string, string> ownerStrings) { throw new System.NotImplementedException(); }
	}

}
