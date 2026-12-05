namespace Game.Genesis.BluePrints
{
	public abstract class BluePrintHeroPrisonRouteBase : IBluePrint // TypeDefIndex: 8247
	{
		// Fields
		protected string CrimeName; // 0x10
		protected int SentenceYears; // 0x18
		protected string PrisonName; // 0x20
		[CompilerGenerated]
		private BluePrintType <BluePrintType>k__BackingField; // 0x28

		// Properties
		public BluePrintType BluePrintType { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x49415B4 Offset: 0x49415B4 VA: 0x49415B4 Slot: 5
		public BluePrintType get_BluePrintType() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x49415BC Offset: 0x49415BC VA: 0x49415BC Slot: 6
		public void set_BluePrintType(BluePrintType value) { throw new System.NotImplementedException(); }

		// RVA: 0x49415C4 Offset: 0x49415C4 VA: 0x49415C4 Slot: 9
		public virtual void Setup(BluePrintData data) { throw new System.NotImplementedException(); }

		// RVA: 0x49418E8 Offset: 0x49418E8 VA: 0x49418E8 Slot: 7
		public bool ConditionSelected() { throw new System.NotImplementedException(); }

		// RVA: -1 Offset: -1 Slot: 10
		public abstract Scenario GetNextScenario(string followupScenario);

		// RVA: 0x4941B28 Offset: 0x4941B28 VA: 0x4941B28
		protected ArrayList BuildCrimeArray() { throw new System.NotImplementedException(); }

		// RVA: 0x4941988 Offset: 0x4941988 VA: 0x4941988
		private static int ResolveCrimeType(string crimeName) { throw new System.NotImplementedException(); }

		// RVA: 0x49416BC Offset: 0x49416BC VA: 0x49416BC
		private static bool TryParseSentenceYears(string rawValue, out int sentenceYears) { throw new System.NotImplementedException(); }

		// RVA: 0x4941CA8 Offset: 0x4941CA8 VA: 0x4941CA8
		protected void .ctor() { throw new System.NotImplementedException(); }
	}

}
