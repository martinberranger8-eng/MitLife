namespace Genesis.FeatureContainers
{
	public static class GenesisSlotReference // TypeDefIndex: 6632
	{
		// Fields
		public const string CandidateReferenceProperty = "candidate.entity_id";
		public const string EntityReferenceLeaf = "entity_id";
		public static readonly IReadOnlyList<string> EntityReferenceLeaves; // 0x0

		// Methods

		// RVA: 0x4614E34 Offset: 0x4614E34 VA: 0x4614E34
		public static IReadOnlyList<string> EnumerateDeclaredReferenceProperties(IGenesisEntity holderEntity, GenesisFeatureContainer holderContainer, string clusterPrefix) { throw new System.NotImplementedException(); }


		// RVA: 0x46153CC Offset: 0x46153CC VA: 0x46153CC
		private static bool HasRecognizedReferenceLeaf(string key) { throw new System.NotImplementedException(); }


		// RVA: 0x46155C0 Offset: 0x46155C0 VA: 0x46155C0
		public static bool TryGetDeclaredReferenceValue(IGenesisEntity holderEntity, GenesisFeatureContainer holderContainer, string referenceProperty, out string value) { throw new System.NotImplementedException(); }


		// RVA: 0x46158EC Offset: 0x46158EC VA: 0x46158EC
		public static bool TrySetDeclaredReferenceValue(IGenesisEntity holderEntity, GenesisFeatureContainer holderContainer, string referenceProperty, string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4615CBC Offset: 0x4615CBC VA: 0x4615CBC
		public static IGenesisEntity ResolveUniqueDirectChildEntityReference(IGenesisEntity holderEntity, string slotPath, Func<string, IGenesisEntity> resolveEntityId) { throw new System.NotImplementedException(); }


		// RVA: 0x46160FC Offset: 0x46160FC VA: 0x46160FC
		private static IEnumerable<string> EnumerateDeclaredPropertyKeys(IGenesisEntity holderEntity) { throw new System.NotImplementedException(); }


		// RVA: 0x4615338 Offset: 0x4615338 VA: 0x4615338
		private static IEnumerable<string> EnumerateDeclaredStringKeys(IGenesisEntity holderEntity, GenesisFeatureContainer holderContainer) { throw new System.NotImplementedException(); }


		// RVA: 0x4616348 Offset: 0x4616348 VA: 0x4616348
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
