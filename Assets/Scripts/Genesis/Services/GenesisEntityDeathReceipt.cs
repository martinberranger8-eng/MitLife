namespace Genesis.Services
{
	[Serializable]
	internal sealed class GenesisEntityDeathReceipt // TypeDefIndex: 6422
	{
		// Fields
		internal Life Life; // 0x10
		internal SimHero Hero; // 0x18
		internal GenesisEntityContainer Store; // 0x20
		internal SimEntity Original; // 0x28
		internal string EntityId; // 0x30
		internal List<GenesisEntityDeathReceipt.Owner> Owners; // 0x38

		// Methods

		// RVA: 0x4585B98 Offset: 0x4585B98 VA: 0x4585B98
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
