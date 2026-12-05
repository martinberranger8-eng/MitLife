namespace Game.GuidedExperiences
{
	public sealed class TextAction : GuidedAction // TypeDefIndex: 8916
	{
		// Fields
		private readonly string _text; // 0x20
		private readonly float _seconds; // 0x28
		private float _elapsed; // 0x2C

		// Properties
		public override bool BlocksStep { get; }

		// Methods

		// RVA: 0x4A7AA44 Offset: 0x4A7AA44 VA: 0x4A7AA44 Slot: 4
		public override bool get_BlocksStep() { throw new System.NotImplementedException(); }

		// RVA: 0x4A7AA54 Offset: 0x4A7AA54 VA: 0x4A7AA54
		public void .ctor(string text, float seconds = -1) { throw new System.NotImplementedException(); }

		// RVA: 0x4A7AA90 Offset: 0x4A7AA90 VA: 0x4A7AA90 Slot: 5
		protected override void OnBegin() { throw new System.NotImplementedException(); }

		// RVA: 0x4A7ABF4 Offset: 0x4A7ABF4 VA: 0x4A7ABF4 Slot: 6
		protected override void OnTick(float deltaTime) { throw new System.NotImplementedException(); }

		// RVA: 0x4A7AC18 Offset: 0x4A7AC18 VA: 0x4A7AC18 Slot: 7
		protected override void OnEnd() { throw new System.NotImplementedException(); }
	}

}
