namespace Genesis.Lists.Runtime
{
	[Usage(64, AllowMultiple = True, Inherited = False)]
	public sealed class GenesisListPreBuildHookAttribute : Attribute // TypeDefIndex: 6357
	{
		// Fields
		[CompilerGenerated]
		private readonly IReadOnlyList<string> <ListIds>k__BackingField; // 0x10
		[CompilerGenerated]
		private string <DataSourceKey>k__BackingField; // 0x18

		// Properties
		public IReadOnlyList<string> ListIds { get; }
		public string DataSourceKey { get; set; }

		// Methods

		// RVA: 0x456E574 Offset: 0x456E574 VA: 0x456E574
		public void .ctor(string[] listIds) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x456E67C Offset: 0x456E67C VA: 0x456E67C
		public IReadOnlyList<string> get_ListIds() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x456E684 Offset: 0x456E684 VA: 0x456E684
		public string get_DataSourceKey() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x456E68C Offset: 0x456E68C VA: 0x456E68C
		public void set_DataSourceKey(string value) { throw new System.NotImplementedException(); }
	}

}
