namespace Genesis.CSV
{
	public class CSVDocument // TypeDefIndex: 6745
	{
		// Fields
		[CompilerGenerated]
		private CSVHeader[] <Headers>k__BackingField; // 0x10
		[CompilerGenerated]
		private CSVLine[] <Lines>k__BackingField; // 0x18

		// Properties
		public CSVHeader[] Headers { get; set; }
		public CSVLine[] Lines { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4656210 Offset: 0x4656210 VA: 0x4656210
		public CSVHeader[] get_Headers() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4656218 Offset: 0x4656218 VA: 0x4656218
		private void set_Headers(CSVHeader[] value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4656220 Offset: 0x4656220 VA: 0x4656220
		public CSVLine[] get_Lines() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4656228 Offset: 0x4656228 VA: 0x4656228
		private void set_Lines(CSVLine[] value) { throw new System.NotImplementedException(); }

		// RVA: 0x4656230 Offset: 0x4656230 VA: 0x4656230
		private void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4656238 Offset: 0x4656238 VA: 0x4656238
		public string GetHeaderText() { throw new System.NotImplementedException(); }

		// RVA: 0x4656290 Offset: 0x4656290 VA: 0x4656290
		public int GetHeaderIndex(string headerContent) { throw new System.NotImplementedException(); }

		// RVA: 0x465630C Offset: 0x465630C VA: 0x465630C
		public int GetHeaderIndex(CSVHeader header) { throw new System.NotImplementedException(); }

		// RVA: 0x4656358 Offset: 0x4656358 VA: 0x4656358 Slot: 3
		public override string ToString() { throw new System.NotImplementedException(); }

		// RVA: 0x4656450 Offset: 0x4656450 VA: 0x4656450
		public static CSVDocument Load(string path) { throw new System.NotImplementedException(); }

		// RVA: 0x4656908 Offset: 0x4656908 VA: 0x4656908
		public static CSVDocument Read(TextAsset textAsset) { throw new System.NotImplementedException(); }

		// RVA: 0x46565B8 Offset: 0x46565B8 VA: 0x46565B8
		public static CSVDocument Read(Stream stream) { throw new System.NotImplementedException(); }

		// RVA: 0x46569CC Offset: 0x46569CC VA: 0x46569CC
		private static CSVHeader[] CreateCSVHeaders(string csvHeadersText, CSVDocument owningDocument) { throw new System.NotImplementedException(); }

		// RVA: 0x4656BAC Offset: 0x4656BAC VA: 0x4656BAC
		private static CSVLine CreateCSVLine(string lineText, CSVDocument owningDocument) { throw new System.NotImplementedException(); }
	}

}
