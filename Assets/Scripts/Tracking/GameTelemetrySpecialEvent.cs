namespace Tracking
{
	public abstract class GameTelemetrySpecialEvent : GameTelemetryConditionalEvent // TypeDefIndex: 9148
	{
		// Fields
		protected readonly DateTime startUtc; // 0x10
		protected readonly DateTime endUtc; // 0x18

		// Properties
		public override float CoolDownSeconds { get; }

		// Methods

		// RVA: 0x4AC0904 Offset: 0x4AC0904 VA: 0x4AC0904
		public void .ctor(DateTime startUtc, DateTime endUtc) { throw new System.NotImplementedException(); }

		// RVA: 0x4AC093C Offset: 0x4AC093C VA: 0x4AC093C Slot: 6
		public override float get_CoolDownSeconds() { throw new System.NotImplementedException(); }

		// RVA: 0x4AC0944 Offset: 0x4AC0944 VA: 0x4AC0944 Slot: 7
		public override bool CanSend() { throw new System.NotImplementedException(); }
	}

}
