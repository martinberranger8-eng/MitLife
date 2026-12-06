namespace Genesis.Telemetry
{
	public enum GenesisTelemetrySendDecision // TypeDefIndex: 6275
	{
		// Fields
		public int value__; // 0x0
		public const GenesisTelemetrySendDecision Send = 0;
		public const GenesisTelemetrySendDecision DropExpired = 1;
		public const GenesisTelemetrySendDecision DropNotYetActive = 2;
		public const GenesisTelemetrySendDecision DropIneligibleStatus = 3;
		public const GenesisTelemetrySendDecision NotRegistered = 4;
	}

}
