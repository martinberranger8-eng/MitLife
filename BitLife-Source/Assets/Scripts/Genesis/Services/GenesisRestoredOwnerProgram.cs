namespace Genesis.Services
{
	[Serializable]
	internal sealed class GenesisRestoredOwnerProgram // TypeDefIndex: 6516
	{
		// Fields
		internal Life Life; // 0x10
		internal SimHero Hero; // 0x18
		internal GenesisEntityContainer Store; // 0x20
		internal GenesisFeatureContainer Owner; // 0x28
		internal string OwnerId; // 0x30
		internal string Declaration; // 0x38
		internal bool Completed; // 0x40
		[OptionalField]
		internal bool RecoveryOnly; // 0x41
		internal List<GenesisRestoreDeathClaim> Claims; // 0x48
		internal bool Attempted; // 0x50
		[OptionalField]
		internal GenesisMaintenanceRetry Retry; // 0x58
		internal Dictionary<string, string> Strings; // 0x60
		internal Dictionary<string, IGenesisEntity> References; // 0x68
		internal Dictionary<string, Dictionary<string, string>> PropertiesByReference; // 0x70
		internal HashSet<string> AmbiguousReferences; // 0x78

		// Methods

		// RVA: 0x45CB73C Offset: 0x45CB73C VA: 0x45CB73C
		internal void ReleaseCapture() { throw new System.NotImplementedException(); }


		// RVA: 0x45CB748 Offset: 0x45CB748 VA: 0x45CB748
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
