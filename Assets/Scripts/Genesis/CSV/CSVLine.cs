namespace Genesis.CSV
{
	public class CSVLine : IEquatable<CSVLine> // TypeDefIndex: 6747
	{
		// Fields
		[CompilerGenerated]
		private readonly CSVDocument <Owner>k__BackingField; // 0x10
		[CompilerGenerated]
		private readonly CSVValueEntry[] <Values>k__BackingField; // 0x18

		// Properties
		private CSVDocument Owner { get; }
		public CSVValueEntry[] Values { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4657080 Offset: 0x4657080 VA: 0x4657080
		private CSVDocument get_Owner() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4657088 Offset: 0x4657088 VA: 0x4657088
		public CSVValueEntry[] get_Values() { throw new System.NotImplementedException(); }

		// RVA: 0x4656F44 Offset: 0x4656F44 VA: 0x4656F44
		public void .ctor(CSVDocument owningDocument, CSVValueEntry[] entries) { throw new System.NotImplementedException(); }

		// RVA: 0x4657090 Offset: 0x4657090 VA: 0x4657090
		public string GetCSVItemContent(string headerKey) { throw new System.NotImplementedException(); }

		// RVA: 0x46570CC Offset: 0x46570CC VA: 0x46570CC
		public CSVValueEntry GetCSVItem(string headerKey) { throw new System.NotImplementedException(); }

		// RVA: 0x465717C Offset: 0x465717C VA: 0x465717C
		public CSVValueEntry GetCSVItem(CSVHeader headerKey) { throw new System.NotImplementedException(); }

		// RVA: 0x46571FC Offset: 0x46571FC VA: 0x46571FC
		public bool IsEmpty() { throw new System.NotImplementedException(); }

		// RVA: 0x4657278 Offset: 0x4657278 VA: 0x4657278 Slot: 4
		public bool Equals(CSVLine other) { throw new System.NotImplementedException(); }

		// RVA: 0x4657370 Offset: 0x4657370 VA: 0x4657370 Slot: 0
		public override bool Equals(object obj) { throw new System.NotImplementedException(); }

		// RVA: 0x465740C Offset: 0x465740C VA: 0x465740C Slot: 2
		public override int GetHashCode() { throw new System.NotImplementedException(); }

		// RVA: 0x4657494 Offset: 0x4657494 VA: 0x4657494 Slot: 3
		public override string ToString() { throw new System.NotImplementedException(); }
	}

}
