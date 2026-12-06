namespace Genesis.CSV
{
	public class CSVValueEntry : IEquatable<CSVValueEntry> // TypeDefIndex: 6748
	{
		// Fields
		[CompilerGenerated]
		private readonly CSVDocument <Owner>k__BackingField; // 0x10
		[CompilerGenerated]
		private readonly string <Text>k__BackingField; // 0x18

		// Properties
		public CSVDocument Owner { get; }
		public string Text { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x46574EC Offset: 0x46574EC VA: 0x46574EC
		public CSVDocument get_Owner() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x46574F4 Offset: 0x46574F4 VA: 0x46574F4
		public string get_Text() { throw new System.NotImplementedException(); }

		// RVA: 0x4656F0C Offset: 0x4656F0C VA: 0x4656F0C
		public void .ctor(CSVDocument owner, string text) { throw new System.NotImplementedException(); }

		// RVA: -1 Offset: -1
		public T ConvertTo<T>(CSVValueTranslator<T> translator) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x567FF64 Offset: 0x567FF64 VA: 0x567FF64
		|-CSVValueEntry.ConvertTo<bool>
		|
		|-RVA: 0x567FFB8 Offset: 0x567FFB8 VA: 0x567FFB8
		|-CSVValueEntry.ConvertTo<int>
		|
		|-RVA: 0x568000C Offset: 0x568000C VA: 0x568000C
		|-CSVValueEntry.ConvertTo<object>
		|
		|-RVA: 0x5680060 Offset: 0x5680060 VA: 0x5680060
		|-CSVValueEntry.ConvertTo<__Il2CppFullySharedGenericType>
		*/

		// RVA: -1 Offset: -1
		public bool TryConvertTo<T>(CSVValueTranslator<T> translator, out T value) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x5680134 Offset: 0x5680134 VA: 0x5680134
		|-CSVValueEntry.TryConvertTo<__Il2CppFullySharedGenericType>
		*/

		// RVA: -1 Offset: -1
		public bool CanConvertTo<T>(CSVValueTranslator<T> translator) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x567FF0C Offset: 0x567FF0C VA: 0x567FF0C
		|-CSVValueEntry.CanConvertTo<__Il2CppFullySharedGenericType>
		*/

		// RVA: 0x4657344 Offset: 0x4657344 VA: 0x4657344 Slot: 4
		public bool Equals(CSVValueEntry other) { throw new System.NotImplementedException(); }

		// RVA: 0x46574FC Offset: 0x46574FC VA: 0x46574FC Slot: 0
		public override bool Equals(object obj) { throw new System.NotImplementedException(); }

		// RVA: 0x46575A4 Offset: 0x46575A4 VA: 0x46575A4 Slot: 2
		public override int GetHashCode() { throw new System.NotImplementedException(); }

		// RVA: 0x46575BC Offset: 0x46575BC VA: 0x46575BC Slot: 3
		public override string ToString() { throw new System.NotImplementedException(); }
	}

}
