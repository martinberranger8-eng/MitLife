namespace Tracking
{
	public abstract class GameTelemetryConditionalEvent : GameTelemetryEvent // TypeDefIndex: 9146
	{
		// Properties
		public abstract float CoolDownSeconds { get; }

		// Methods

		// RVA: -1 Offset: -1 Slot: 6
		public abstract float get_CoolDownSeconds();

		// RVA: -1 Offset: -1 Slot: 7
		public abstract bool CanSend();

		// RVA: 0x4AC08FC Offset: 0x4AC08FC VA: 0x4AC08FC
		protected void .ctor() { throw new System.NotImplementedException(); }
	}

}
