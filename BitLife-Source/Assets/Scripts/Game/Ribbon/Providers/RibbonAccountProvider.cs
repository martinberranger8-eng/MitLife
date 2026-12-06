namespace Game.Ribbon.Providers
{
	public sealed class RibbonAccountProvider : AccountProvider<RibbonAccountProvider> // TypeDefIndex: 8892
	{
		// Fields
		private static RibbonAccountProvider _instance; // 0x0
		private readonly IApiClient _client; // 0x68
		[CompilerGenerated]
		private readonly AccountData[][] <DataGroups>k__BackingField; // 0x70

		// Properties
		protected override AccountData[][] DataGroups { get; }
		protected override ApiRequest LoadRequest { get; }

		// Methods

		// RVA: 0x4A73F80 Offset: 0x4A73F80 VA: 0x4A73F80
		public void .ctor(IApiClient client) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A74154 Offset: 0x4A74154 VA: 0x4A74154 Slot: 6
		protected override AccountData[][] get_DataGroups() { throw new System.NotImplementedException(); }

		// RVA: 0x4A7415C Offset: 0x4A7415C VA: 0x4A7415C Slot: 7
		protected override ApiRequest get_LoadRequest() { throw new System.NotImplementedException(); }

		// RVA: 0x4A742E4 Offset: 0x4A742E4 VA: 0x4A742E4 Slot: 9
		protected override void OnReply(ApiRequest request, string body) { throw new System.NotImplementedException(); }
	}

}
