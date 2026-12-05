namespace Genesis.Controllers
{
	[Serializable]
	public sealed class GenesisObjectDataFocus // TypeDefIndex: 6814
	{
		// Fields
		[OptionalField]
		private readonly string[] _projectedReferenceProperties; // 0x10
		[OptionalField]
		private readonly string[] _projectedReferenceEntityIds; // 0x18
		[CompilerGenerated]
		private readonly string <RootEntityId>k__BackingField; // 0x20
		[CompilerGenerated]
		private readonly string <RootEntityType>k__BackingField; // 0x28
		[CompilerGenerated]
		private readonly string <RootAlias>k__BackingField; // 0x30
		[CompilerGenerated]
		private readonly string <PathPrefix>k__BackingField; // 0x38

		// Properties
		public string RootEntityId { get; }
		public string RootEntityType { get; }
		public string RootAlias { get; }
		public string PathPrefix { get; }

		// Methods

		// RVA: 0x4682960 Offset: 0x4682960 VA: 0x4682960
		public void .ctor(string rootEntityId, string rootEntityType, string rootAlias, string pathPrefix, string[] projectedReferenceProperties, string[] projectedReferenceEntityIds) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4682D68 Offset: 0x4682D68 VA: 0x4682D68
		public string get_RootEntityId() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4682D70 Offset: 0x4682D70 VA: 0x4682D70
		public string get_RootEntityType() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4682D78 Offset: 0x4682D78 VA: 0x4682D78
		public string get_RootAlias() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4682D80 Offset: 0x4682D80 VA: 0x4682D80
		public string get_PathPrefix() { throw new System.NotImplementedException(); }


		// RVA: 0x4682D88 Offset: 0x4682D88 VA: 0x4682D88
		internal bool MatchesProjectedReferences(string[] properties, string[] entityIds) { throw new System.NotImplementedException(); }


		// RVA: 0x4682D04 Offset: 0x4682D04 VA: 0x4682D04
		private static string NormalizePathPart(string value) { throw new System.NotImplementedException(); }

	}

}
