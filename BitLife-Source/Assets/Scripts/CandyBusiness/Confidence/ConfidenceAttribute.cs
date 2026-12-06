namespace CandyBusiness.Confidence
{
	public sealed class ConfidenceAttribute<T> : ConfidenceAttribute // TypeDefIndex: 9313
	{
		// Fields
		[CompilerGenerated]
		private Action<T, T> OnValueChanged; // 0x0
		private readonly IEqualityComparer<T> _comparer; // 0x0
		private readonly Func<T, bool> _isUnknown; // 0x0
		private readonly bool _hasInitialValue; // 0x0
		private readonly T _initialValue; // 0x0
		private T _backingValue; // 0x0

		// Properties
		public T Value { get; set; }
		public override object ValueObject { get; }
		public override Type ValueType { get; }

		// Methods

		[CompilerGenerated]
		// RVA: -1 Offset: -1
		public void add_OnValueChanged(Action<T, T> value) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x601E394 Offset: 0x601E394 VA: 0x601E394
		|-ConfidenceAttribute<bool>.add_OnValueChanged
		|
		|-RVA: 0x601F2D4 Offset: 0x601F2D4 VA: 0x601F2D4
		|-ConfidenceAttribute<int>.add_OnValueChanged
		|
		|-RVA: 0x6020214 Offset: 0x6020214 VA: 0x6020214
		|-ConfidenceAttribute<object>.add_OnValueChanged
		|
		|-RVA: 0x602106C Offset: 0x602106C VA: 0x602106C
		|-ConfidenceAttribute<__Il2CppFullySharedGenericType>.add_OnValueChanged
		*/

		[CompilerGenerated]
		// RVA: -1 Offset: -1
		public void remove_OnValueChanged(Action<T, T> value) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x601E448 Offset: 0x601E448 VA: 0x601E448
		|-ConfidenceAttribute<bool>.remove_OnValueChanged
		|
		|-RVA: 0x601F388 Offset: 0x601F388 VA: 0x601F388
		|-ConfidenceAttribute<int>.remove_OnValueChanged
		|
		|-RVA: 0x60202C8 Offset: 0x60202C8 VA: 0x60202C8
		|-ConfidenceAttribute<object>.remove_OnValueChanged
		|
		|-RVA: 0x6021154 Offset: 0x6021154 VA: 0x6021154
		|-ConfidenceAttribute<__Il2CppFullySharedGenericType>.remove_OnValueChanged
		*/

		// RVA: -1 Offset: -1
		public T get_Value() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x601E4FC Offset: 0x601E4FC VA: 0x601E4FC
		|-ConfidenceAttribute<bool>.get_Value
		|
		|-RVA: 0x601F43C Offset: 0x601F43C VA: 0x601F43C
		|-ConfidenceAttribute<int>.get_Value
		|
		|-RVA: 0x602037C Offset: 0x602037C VA: 0x602037C
		|-ConfidenceAttribute<object>.get_Value
		|
		|-RVA: 0x602123C Offset: 0x602123C VA: 0x602123C
		|-ConfidenceAttribute<__Il2CppFullySharedGenericType>.get_Value
		*/

		// RVA: -1 Offset: -1
		public void set_Value(T value) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x601E504 Offset: 0x601E504 VA: 0x601E504
		|-ConfidenceAttribute<bool>.set_Value
		|
		|-RVA: 0x601F444 Offset: 0x601F444 VA: 0x601F444
		|-ConfidenceAttribute<int>.set_Value
		|
		|-RVA: 0x6020384 Offset: 0x6020384 VA: 0x6020384
		|-ConfidenceAttribute<object>.set_Value
		|
		|-RVA: 0x6021284 Offset: 0x6021284 VA: 0x6021284
		|-ConfidenceAttribute<__Il2CppFullySharedGenericType>.set_Value
		*/

		// RVA: -1 Offset: -1 Slot: 5
		public override object get_ValueObject() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x601E514 Offset: 0x601E514 VA: 0x601E514
		|-ConfidenceAttribute<bool>.get_ValueObject
		|
		|-RVA: 0x601F454 Offset: 0x601F454 VA: 0x601F454
		|-ConfidenceAttribute<int>.get_ValueObject
		|
		|-RVA: 0x6020394 Offset: 0x6020394 VA: 0x6020394
		|-ConfidenceAttribute<object>.get_ValueObject
		|
		|-RVA: 0x6021344 Offset: 0x6021344 VA: 0x6021344
		|-ConfidenceAttribute<__Il2CppFullySharedGenericType>.get_ValueObject
		*/

		// RVA: -1 Offset: -1 Slot: 6
		public override Type get_ValueType() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x601E548 Offset: 0x601E548 VA: 0x601E548
		|-ConfidenceAttribute<bool>.get_ValueType
		|
		|-RVA: 0x601F488 Offset: 0x601F488 VA: 0x601F488
		|-ConfidenceAttribute<int>.get_ValueType
		|
		|-RVA: 0x602039C Offset: 0x602039C VA: 0x602039C
		|-ConfidenceAttribute<object>.get_ValueType
		|
		|-RVA: 0x60213F4 Offset: 0x60213F4 VA: 0x60213F4
		|-ConfidenceAttribute<__Il2CppFullySharedGenericType>.get_ValueType
		*/

		// RVA: -1 Offset: -1
		public void .ctor(string attributeName, IEqualityComparer<T> comparer, Func<T, bool> isUnknown) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x601E5A0 Offset: 0x601E5A0 VA: 0x601E5A0
		|-ConfidenceAttribute<bool>..ctor
		|
		|-RVA: 0x601F4E0 Offset: 0x601F4E0 VA: 0x601F4E0
		|-ConfidenceAttribute<int>..ctor
		|
		|-RVA: 0x60203F4 Offset: 0x60203F4 VA: 0x60203F4
		|-ConfidenceAttribute<object>..ctor
		|
		|-RVA: 0x602144C Offset: 0x602144C VA: 0x602144C
		|-ConfidenceAttribute<__Il2CppFullySharedGenericType>..ctor
		*/

		// RVA: -1 Offset: -1
		public void .ctor(ConfidenceAttributeName attributeName, IEqualityComparer<T> comparer, Func<T, bool> isUnknown) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x601E664 Offset: 0x601E664 VA: 0x601E664
		|-ConfidenceAttribute<bool>..ctor
		|
		|-RVA: 0x601F5A4 Offset: 0x601F5A4 VA: 0x601F5A4
		|-ConfidenceAttribute<int>..ctor
		|
		|-RVA: 0x60204B8 Offset: 0x60204B8 VA: 0x60204B8
		|-ConfidenceAttribute<object>..ctor
		|
		|-RVA: 0x60214F0 Offset: 0x60214F0 VA: 0x60214F0
		|-ConfidenceAttribute<__Il2CppFullySharedGenericType>..ctor
		*/

		// RVA: -1 Offset: -1
		public void .ctor(string attributeName, T initialValue, IEqualityComparer<T> comparer, Func<T, bool> isUnknown) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x601E6C0 Offset: 0x601E6C0 VA: 0x601E6C0
		|-ConfidenceAttribute<bool>..ctor
		|
		|-RVA: 0x601F600 Offset: 0x601F600 VA: 0x601F600
		|-ConfidenceAttribute<int>..ctor
		|
		|-RVA: 0x6020514 Offset: 0x6020514 VA: 0x6020514
		|-ConfidenceAttribute<object>..ctor
		|
		|-RVA: 0x60215AC Offset: 0x60215AC VA: 0x60215AC
		|-ConfidenceAttribute<__Il2CppFullySharedGenericType>..ctor
		*/

		// RVA: -1 Offset: -1
		public void .ctor(ConfidenceAttributeName attributeName, T initialValue, IEqualityComparer<T> comparer, Func<T, bool> isUnknown) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x601E768 Offset: 0x601E768 VA: 0x601E768
		|-ConfidenceAttribute<bool>..ctor
		|
		|-RVA: 0x601F6A8 Offset: 0x601F6A8 VA: 0x601F6A8
		|-ConfidenceAttribute<int>..ctor
		|
		|-RVA: 0x6020648 Offset: 0x6020648 VA: 0x6020648
		|-ConfidenceAttribute<object>..ctor
		|
		|-RVA: 0x60216EC Offset: 0x60216EC VA: 0x60216EC
		|-ConfidenceAttribute<__Il2CppFullySharedGenericType>..ctor
		*/

		// RVA: -1 Offset: -1
		public bool IsUnknown(T value) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x601E878 Offset: 0x601E878 VA: 0x601E878
		|-ConfidenceAttribute<bool>.IsUnknown
		|
		|-RVA: 0x601F7B8 Offset: 0x601F7B8 VA: 0x601F7B8
		|-ConfidenceAttribute<int>.IsUnknown
		|
		|-RVA: 0x6020718 Offset: 0x6020718 VA: 0x6020718
		|-ConfidenceAttribute<object>.IsUnknown
		|
		|-RVA: 0x6021828 Offset: 0x6021828 VA: 0x6021828
		|-ConfidenceAttribute<__Il2CppFullySharedGenericType>.IsUnknown
		*/

		// RVA: -1 Offset: -1
		public bool TrySet(T newValue) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x601E8F8 Offset: 0x601E8F8 VA: 0x601E8F8
		|-ConfidenceAttribute<bool>.TrySet
		|
		|-RVA: 0x601F838 Offset: 0x601F838 VA: 0x601F838
		|-ConfidenceAttribute<int>.TrySet
		|
		|-RVA: 0x602076C Offset: 0x602076C VA: 0x602076C
		|-ConfidenceAttribute<object>.TrySet
		|
		|-RVA: 0x6021A44 Offset: 0x6021A44 VA: 0x6021A44
		|-ConfidenceAttribute<__Il2CppFullySharedGenericType>.TrySet
		*/

		// RVA: -1 Offset: -1
		public void SetValueWithoutNotify(T newValue) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x601EB0C Offset: 0x601EB0C VA: 0x601EB0C
		|-ConfidenceAttribute<bool>.SetValueWithoutNotify
		|
		|-RVA: 0x601FA4C Offset: 0x601FA4C VA: 0x601FA4C
		|-ConfidenceAttribute<int>.SetValueWithoutNotify
		|
		|-RVA: 0x6020964 Offset: 0x6020964 VA: 0x6020964
		|-ConfidenceAttribute<object>.SetValueWithoutNotify
		|
		|-RVA: 0x6021E08 Offset: 0x6021E08 VA: 0x6021E08
		|-ConfidenceAttribute<__Il2CppFullySharedGenericType>.SetValueWithoutNotify
		*/

		// RVA: -1 Offset: -1
		public bool Hydrate(T value) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x601EBC0 Offset: 0x601EBC0 VA: 0x601EBC0
		|-ConfidenceAttribute<bool>.Hydrate
		|
		|-RVA: 0x601FB00 Offset: 0x601FB00 VA: 0x601FB00
		|-ConfidenceAttribute<int>.Hydrate
		|
		|-RVA: 0x60209E4 Offset: 0x60209E4 VA: 0x60209E4
		|-ConfidenceAttribute<object>.Hydrate
		|
		|-RVA: 0x6021F58 Offset: 0x6021F58 VA: 0x6021F58
		|-ConfidenceAttribute<__Il2CppFullySharedGenericType>.Hydrate
		*/

		// RVA: -1 Offset: -1 Slot: 8
		public override bool Hydrate(ConfidenceSnapshot.LocalState state) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x601EC94 Offset: 0x601EC94 VA: 0x601EC94
		|-ConfidenceAttribute<bool>.Hydrate
		|
		|-RVA: 0x601FBD4 Offset: 0x601FBD4 VA: 0x601FBD4
		|-ConfidenceAttribute<int>.Hydrate
		|
		|-RVA: 0x6020AAC Offset: 0x6020AAC VA: 0x6020AAC
		|-ConfidenceAttribute<object>.Hydrate
		|
		|-RVA: 0x60220D0 Offset: 0x60220D0 VA: 0x60220D0
		|-ConfidenceAttribute<__Il2CppFullySharedGenericType>.Hydrate
		*/

		// RVA: -1 Offset: -1 Slot: 7
		public override object CopyValueObject() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x601EDDC Offset: 0x601EDDC VA: 0x601EDDC
		|-ConfidenceAttribute<bool>.CopyValueObject
		|
		|-RVA: 0x601FD1C Offset: 0x601FD1C VA: 0x601FD1C
		|-ConfidenceAttribute<int>.CopyValueObject
		|
		|-RVA: 0x6020BB4 Offset: 0x6020BB4 VA: 0x6020BB4
		|-ConfidenceAttribute<object>.CopyValueObject
		|
		|-RVA: 0x6022210 Offset: 0x6022210 VA: 0x6022210
		|-ConfidenceAttribute<__Il2CppFullySharedGenericType>.CopyValueObject
		*/

		// RVA: -1 Offset: -1 Slot: 9
		public override void ResetState() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x601EE64 Offset: 0x601EE64 VA: 0x601EE64
		|-ConfidenceAttribute<bool>.ResetState
		|
		|-RVA: 0x601FDA4 Offset: 0x601FDA4 VA: 0x601FDA4
		|-ConfidenceAttribute<int>.ResetState
		|
		|-RVA: 0x6020C5C Offset: 0x6020C5C VA: 0x6020C5C
		|-ConfidenceAttribute<object>.ResetState
		|
		|-RVA: 0x60223C8 Offset: 0x60223C8 VA: 0x60223C8
		|-ConfidenceAttribute<__Il2CppFullySharedGenericType>.ResetState
		*/

		// RVA: -1 Offset: -1
		private void ApplyInitialState() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x601EF6C Offset: 0x601EF6C VA: 0x601EF6C
		|-ConfidenceAttribute<bool>.ApplyInitialState
		|
		|-RVA: 0x601FEAC Offset: 0x601FEAC VA: 0x601FEAC
		|-ConfidenceAttribute<int>.ApplyInitialState
		|
		|-RVA: 0x6020D40 Offset: 0x6020D40 VA: 0x6020D40
		|-ConfidenceAttribute<object>.ApplyInitialState
		|
		|-RVA: 0x60223F0 Offset: 0x60223F0 VA: 0x60223F0
		|-ConfidenceAttribute<__Il2CppFullySharedGenericType>.ApplyInitialState
		*/

		// RVA: -1 Offset: -1
		private void InvokeValueChanged(T oldValue, T newValue) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x601F060 Offset: 0x601F060 VA: 0x601F060
		|-ConfidenceAttribute<bool>.InvokeValueChanged
		|
		|-RVA: 0x601FFA0 Offset: 0x601FFA0 VA: 0x601FFA0
		|-ConfidenceAttribute<int>.InvokeValueChanged
		|
		|-RVA: 0x6020DF8 Offset: 0x6020DF8 VA: 0x6020DF8
		|-ConfidenceAttribute<object>.InvokeValueChanged
		|
		|-RVA: 0x60225A8 Offset: 0x60225A8 VA: 0x60225A8
		|-ConfidenceAttribute<__Il2CppFullySharedGenericType>.InvokeValueChanged
		*/

		// RVA: -1 Offset: -1
		private static IEqualityComparer<T> CreateDefaultComparer() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x601F0FC Offset: 0x601F0FC VA: 0x601F0FC
		|-ConfidenceAttribute<bool>.CreateDefaultComparer
		|
		|-RVA: 0x602003C Offset: 0x602003C VA: 0x602003C
		|-ConfidenceAttribute<int>.CreateDefaultComparer
		|
		|-RVA: 0x6020E94 Offset: 0x6020E94 VA: 0x6020E94
		|-ConfidenceAttribute<object>.CreateDefaultComparer
		|
		|-RVA: 0x6022730 Offset: 0x6022730 VA: 0x6022730
		|-ConfidenceAttribute<__Il2CppFullySharedGenericType>.CreateDefaultComparer
		*/
	}

}
