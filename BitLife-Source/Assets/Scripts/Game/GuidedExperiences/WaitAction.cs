namespace Game.GuidedExperiences
{
	public sealed class WaitAction : GuidedAction // TypeDefIndex: 8917
	{
		// Fields
		private readonly float _seconds; // 0x20
		private readonly Func<bool> _until; // 0x28
		private float _elapsed; // 0x30

		// Methods

		// RVA: 0x4A7AD80 Offset: 0x4A7AD80 VA: 0x4A7AD80
		public void .ctor(float seconds, Func<bool> until) { throw new System.NotImplementedException(); }

		// RVA: 0x4A7ADBC Offset: 0x4A7ADBC VA: 0x4A7ADBC Slot: 5
		protected override void OnBegin() { throw new System.NotImplementedException(); }

		// RVA: 0x4A7ADC4 Offset: 0x4A7ADC4 VA: 0x4A7ADC4 Slot: 6
		protected override void OnTick(float deltaTime) { throw new System.NotImplementedException(); }
	}

}
