namespace Genesis.CSV.CSVTranslators
{
	public abstract class CSVValueTranslator<T> // TypeDefIndex: 6751
	{
		// Methods

		// RVA: -1 Offset: -1
		public T ConvertTo(CSVValueEntry entry) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x5F4DD04 Offset: 0x5F4DD04 VA: 0x5F4DD04
		|-CSVValueTranslator<bool>.ConvertTo
		|
		|-RVA: 0x5F4E028 Offset: 0x5F4E028 VA: 0x5F4E028
		|-CSVValueTranslator<int>.ConvertTo
		|
		|-RVA: 0x5F4E34C Offset: 0x5F4E34C VA: 0x5F4E34C
		|-CSVValueTranslator<object>.ConvertTo
		|
		|-RVA: 0x5F4E670 Offset: 0x5F4E670 VA: 0x5F4E670
		|-CSVValueTranslator<float>.ConvertTo
		|
		|-RVA: 0x5F4E994 Offset: 0x5F4E994 VA: 0x5F4E994
		|-CSVValueTranslator<__Il2CppFullySharedGenericType>.ConvertTo
		*/

		// RVA: -1 Offset: -1
		public bool TryConvertTo(CSVValueEntry entry, out T value) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x5F4DD24 Offset: 0x5F4DD24 VA: 0x5F4DD24
		|-CSVValueTranslator<bool>.TryConvertTo
		|
		|-RVA: 0x5F4E048 Offset: 0x5F4E048 VA: 0x5F4E048
		|-CSVValueTranslator<int>.TryConvertTo
		|
		|-RVA: 0x5F4E36C Offset: 0x5F4E36C VA: 0x5F4E36C
		|-CSVValueTranslator<object>.TryConvertTo
		|
		|-RVA: 0x5F4E690 Offset: 0x5F4E690 VA: 0x5F4E690
		|-CSVValueTranslator<float>.TryConvertTo
		|
		|-RVA: 0x5F4EA4C Offset: 0x5F4EA4C VA: 0x5F4EA4C
		|-CSVValueTranslator<__Il2CppFullySharedGenericType>.TryConvertTo
		*/

		// RVA: -1 Offset: -1
		public bool TryConvertTo(string rawValue, out T value) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x5F4DD4C Offset: 0x5F4DD4C VA: 0x5F4DD4C
		|-CSVValueTranslator<bool>.TryConvertTo
		|
		|-RVA: 0x5F4E070 Offset: 0x5F4E070 VA: 0x5F4E070
		|-CSVValueTranslator<int>.TryConvertTo
		|
		|-RVA: 0x5F4E394 Offset: 0x5F4E394 VA: 0x5F4E394
		|-CSVValueTranslator<object>.TryConvertTo
		|
		|-RVA: 0x5F4E6B8 Offset: 0x5F4E6B8 VA: 0x5F4E6B8
		|-CSVValueTranslator<float>.TryConvertTo
		|
		|-RVA: 0x5F4EAB8 Offset: 0x5F4EAB8 VA: 0x5F4EAB8
		|-CSVValueTranslator<__Il2CppFullySharedGenericType>.TryConvertTo
		*/

		// RVA: -1 Offset: -1
		public bool CanConvert(CSVValueEntry entry) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x5F4DF68 Offset: 0x5F4DF68 VA: 0x5F4DF68
		|-CSVValueTranslator<bool>.CanConvert
		|
		|-RVA: 0x5F4E28C Offset: 0x5F4E28C VA: 0x5F4E28C
		|-CSVValueTranslator<int>.CanConvert
		|
		|-RVA: 0x5F4E5B0 Offset: 0x5F4E5B0 VA: 0x5F4E5B0
		|-CSVValueTranslator<object>.CanConvert
		|
		|-RVA: 0x5F4E8D4 Offset: 0x5F4E8D4 VA: 0x5F4E8D4
		|-CSVValueTranslator<float>.CanConvert
		|
		|-RVA: 0x5F4EDC8 Offset: 0x5F4EDC8 VA: 0x5F4EDC8
		|-CSVValueTranslator<__Il2CppFullySharedGenericType>.CanConvert
		*/

		// RVA: -1 Offset: -1
		public bool CanConvert(string rawValue) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x5F4DFA0 Offset: 0x5F4DFA0 VA: 0x5F4DFA0
		|-CSVValueTranslator<bool>.CanConvert
		|
		|-RVA: 0x5F4E2C4 Offset: 0x5F4E2C4 VA: 0x5F4E2C4
		|-CSVValueTranslator<int>.CanConvert
		|
		|-RVA: 0x5F4E5E8 Offset: 0x5F4E5E8 VA: 0x5F4E5E8
		|-CSVValueTranslator<object>.CanConvert
		|
		|-RVA: 0x5F4E90C Offset: 0x5F4E90C VA: 0x5F4E90C
		|-CSVValueTranslator<float>.CanConvert
		|
		|-RVA: 0x5F4EE70 Offset: 0x5F4EE70 VA: 0x5F4EE70
		|-CSVValueTranslator<__Il2CppFullySharedGenericType>.CanConvert
		*/

		// RVA: -1 Offset: -1
		protected Exception GetTypeMismatchException(string rawValue) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x5F4DFCC Offset: 0x5F4DFCC VA: 0x5F4DFCC
		|-CSVValueTranslator<bool>.GetTypeMismatchException
		|
		|-RVA: 0x5F4E2F0 Offset: 0x5F4E2F0 VA: 0x5F4E2F0
		|-CSVValueTranslator<int>.GetTypeMismatchException
		|
		|-RVA: 0x5F4E614 Offset: 0x5F4E614 VA: 0x5F4E614
		|-CSVValueTranslator<object>.GetTypeMismatchException
		|
		|-RVA: 0x5F4E938 Offset: 0x5F4E938 VA: 0x5F4E938
		|-CSVValueTranslator<float>.GetTypeMismatchException
		|
		|-RVA: 0x5F4EF10 Offset: 0x5F4EF10 VA: 0x5F4EF10
		|-CSVValueTranslator<__Il2CppFullySharedGenericType>.GetTypeMismatchException
		*/

		// RVA: -1 Offset: -1 Slot: 4
		public abstract T ConvertTo(string rawValue);
		/* GenericInstMethod :
		|
		|-RVA: -1 Offset: -1
		|-CSVValueTranslator<__Il2CppFullySharedGenericType>.ConvertTo
		*/

		// RVA: -1 Offset: -1
		protected void .ctor() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x5F4E020 Offset: 0x5F4E020 VA: 0x5F4E020
		|-CSVValueTranslator<bool>..ctor
		|
		|-RVA: 0x5F4E344 Offset: 0x5F4E344 VA: 0x5F4E344
		|-CSVValueTranslator<int>..ctor
		|
		|-RVA: 0x5F4E668 Offset: 0x5F4E668 VA: 0x5F4E668
		|-CSVValueTranslator<object>..ctor
		|
		|-RVA: 0x5F4E98C Offset: 0x5F4E98C VA: 0x5F4E98C
		|-CSVValueTranslator<float>..ctor
		|
		|-RVA: 0x5F4EF68 Offset: 0x5F4EF68 VA: 0x5F4EF68
		|-CSVValueTranslator<__Il2CppFullySharedGenericType>..ctor
		*/
	}

}
