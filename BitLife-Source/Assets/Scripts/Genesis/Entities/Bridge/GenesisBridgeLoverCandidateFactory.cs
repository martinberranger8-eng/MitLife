namespace Genesis.Entities.Bridge
{
	public static class GenesisBridgeLoverCandidateFactory // TypeDefIndex: 6704
	{
		// Fields
		private const int AgeWindow = 5;
		private const int MinimumAge = 18;
		private const int MaxAgeRolls = 32;
		private static Func<SimPerson, int, int, int, SimLover> _generatorOverride; // 0x0

		// Methods

		// RVA: 0x46451DC Offset: 0x46451DC VA: 0x46451DC
		public static SimLover BuildCandidateForPerson(SimPerson target, bool useHeroSexuality = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4645384 Offset: 0x4645384 VA: 0x4645384
		private static int RollCandidateAge(int targetAge) { throw new System.NotImplementedException(); }

	}

}
