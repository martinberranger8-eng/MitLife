namespace Game.Genesis.BluePrints
{
	public sealed class GenesisOwnedNpcJobFeedbackScenario : Scenario, IGenesisOwnedNativeScenario // TypeDefIndex: 8265
	{
		// Fields
		private readonly Life _life; // 0x188
		private readonly SimHero _hero; // 0x190
		private readonly ScenarioController _controller; // 0x198
		private readonly GenesisPersonBridge _bridge; // 0x1A0
		private readonly string _kind; // 0x1A8
		private readonly string _receipt; // 0x1B0
		private bool _handled; // 0x1B8

		// Properties
		public bool RequiresOriginalScenarioOwner { get; }

		// Methods

		// RVA: 0x494CF84 Offset: 0x494CF84 VA: 0x494CF84
		public void .ctor(Life life, SimHero hero, ScenarioController controller, GenesisPersonBridge bridge, string kind, string receipt, string body) { throw new System.NotImplementedException(); }

		// RVA: 0x494D0A0 Offset: 0x494D0A0 VA: 0x494D0A0 Slot: 19
		public bool get_RequiresOriginalScenarioOwner() { throw new System.NotImplementedException(); }

		// RVA: 0x494D0A8 Offset: 0x494D0A8 VA: 0x494D0A8 Slot: 20
		public bool IsOriginalScenarioActionAvailable(Nullable<int> choiceIndex) { throw new System.NotImplementedException(); }

		// RVA: 0x494D374 Offset: 0x494D374 VA: 0x494D374 Slot: 6
		public override void DismissSelected() { throw new System.NotImplementedException(); }

		// RVA: 0x494D3A4 Offset: 0x494D3A4 VA: 0x494D3A4 Slot: 7
		public override void ChoiceSelectedAtIndex(int indexZI) { throw new System.NotImplementedException(); }
	}

}
