namespace Game.Genesis.BluePrints
{
	public sealed class Pot28AllJobsTermination : Scenario, IGenesisOwnedNativeScenario // TypeDefIndex: 8274
	{
		// Fields
		private readonly Life _life; // 0x188
		private readonly SimHero _hero; // 0x190
		private readonly int _receipt; // 0x198
		private bool _handled; // 0x19C

		// Properties
		public bool RequiresOriginalScenarioOwner { get; }

		// Methods

		// RVA: 0x494F9D0 Offset: 0x494F9D0 VA: 0x494F9D0
		internal void .ctor(Life life, SimHero hero, SimOccupation occupation, ArrayList partTimeJobs, int receipt) { throw new System.NotImplementedException(); }

		// RVA: 0x49502B4 Offset: 0x49502B4 VA: 0x49502B4
		private static string BuildBody(SimOccupation occupation, ArrayList partTimeJobs) { throw new System.NotImplementedException(); }

		// RVA: 0x494F808 Offset: 0x494F808 VA: 0x494F808
		internal static bool IsSupportedOccupation(SimOccupation occupation) { throw new System.NotImplementedException(); }

		// RVA: 0x494FBA4 Offset: 0x494FBA4 VA: 0x494FBA4
		internal static bool SameOriginalPartTimeJobs(ArrayList current, ArrayList expected) { throw new System.NotImplementedException(); }

		// RVA: 0x495041C Offset: 0x495041C VA: 0x495041C Slot: 19
		public bool get_RequiresOriginalScenarioOwner() { throw new System.NotImplementedException(); }

		// RVA: 0x4950424 Offset: 0x4950424 VA: 0x4950424 Slot: 20
		public bool IsOriginalScenarioActionAvailable(Nullable<int> choiceIndex) { throw new System.NotImplementedException(); }

		// RVA: 0x4950714 Offset: 0x4950714 VA: 0x4950714 Slot: 6
		public override void DismissSelected() { throw new System.NotImplementedException(); }

		// RVA: 0x4950744 Offset: 0x4950744 VA: 0x4950744 Slot: 7
		public override void ChoiceSelectedAtIndex(int indexZI) { throw new System.NotImplementedException(); }
	}

}
