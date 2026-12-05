namespace Game.Genesis.BluePrints.Effects
{
	public sealed class ChaosOutcomeTable // TypeDefIndex: 8338
	{
		// Fields
		[CompilerGenerated]
		private readonly string <SheetId>k__BackingField; // 0x10
		private readonly List<ChaosOutcomeRow> _rows; // 0x18

		// Properties
		public string SheetId { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x496C420 Offset: 0x496C420 VA: 0x496C420
		public string get_SheetId() { throw new System.NotImplementedException(); }

		// RVA: 0x496C428 Offset: 0x496C428 VA: 0x496C428
		private void .ctor(string sheetId, List<ChaosOutcomeRow> rows) { throw new System.NotImplementedException(); }

		// RVA: 0x496C460 Offset: 0x496C460 VA: 0x496C460
		public static bool TryLoad(string sheetId, out ChaosOutcomeTable table, out string error) { throw new System.NotImplementedException(); }

		// RVA: 0x496CBA0 Offset: 0x496CBA0 VA: 0x496CBA0
		public bool TryGetRowsForLevel(int level, out List<ChaosOutcomeRow> rows, out string error) { throw new System.NotImplementedException(); }

		// RVA: 0x496C9D8 Offset: 0x496C9D8 VA: 0x496C9D8
		private static bool TryParseClass(string raw, out ChaosOutcomeClass outcomeClass) { throw new System.NotImplementedException(); }
	}

}
