namespace Game.Genesis.BluePrints.Casting
{
	public sealed class CastSheetTable // TypeDefIndex: 8398
	{
		// Fields
		[CompilerGenerated]
		private readonly string <SheetId>k__BackingField; // 0x10
		private readonly Dictionary<string, CastSheetRow> _rowsById; // 0x18
		private readonly List<CastSheetRow> _allRows; // 0x20

		// Properties
		public string SheetId { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x498E5D8 Offset: 0x498E5D8 VA: 0x498E5D8
		public string get_SheetId() { throw new System.NotImplementedException(); }

		// RVA: 0x498E5E0 Offset: 0x498E5E0 VA: 0x498E5E0
		private void .ctor(string sheetId, Dictionary<string, CastSheetRow> rowsById, List<CastSheetRow> allRows) { throw new System.NotImplementedException(); }

		// RVA: 0x4986590 Offset: 0x4986590 VA: 0x4986590
		public static bool TryLoad(string sheetId, out CastSheetTable table, out string error) { throw new System.NotImplementedException(); }

		// RVA: 0x4986FFC Offset: 0x4986FFC VA: 0x4986FFC
		public bool TryGetRow(string itemId, out CastSheetRow row) { throw new System.NotImplementedException(); }

		// RVA: 0x498EF5C Offset: 0x498EF5C VA: 0x498EF5C
		public bool TryResolveRetortEffect(string overrideId, out string effectToken) { throw new System.NotImplementedException(); }

		// RVA: 0x498CCF4 Offset: 0x498CCF4 VA: 0x498CCF4
		public bool TryResolveRetortRow(string overrideId, out CastSheetRow retortRow) { throw new System.NotImplementedException(); }

		// RVA: 0x498EB40 Offset: 0x498EB40 VA: 0x498EB40
		private static IReadOnlyList<string> SplitList(string raw) { throw new System.NotImplementedException(); }

		// RVA: 0x498E620 Offset: 0x498E620 VA: 0x498E620
		private static bool TryParseKind(string raw, out CastItemKind kind) { throw new System.NotImplementedException(); }

		// RVA: 0x498E71C Offset: 0x498E71C VA: 0x498E71C
		private static bool TryParseAlignment(string raw, out CastAlignment alignment) { throw new System.NotImplementedException(); }
	}

}
