namespace Genesis.Services
{
	internal enum GenesisMaintenanceHoldReason // TypeDefIndex: 6463
	{
		// Fields
		public int value__; // 0x0
		public const GenesisMaintenanceHoldReason None = 0;
		public const GenesisMaintenanceHoldReason TooManyFailures = 1;
		public const GenesisMaintenanceHoldReason DeclarationChanged = 2;
	}

}
