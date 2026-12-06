namespace CandyBusiness.Confidence.Properties
{
	[JsonConverter(typeof(ConfidencePropertyJsonConverter))]
	public class ConfidenceProperty<T> : IConfidenceProperty, IDisposable // TypeDefIndex: 9399
	{
		// Fields
		private bool _loaded; // 0x0
		private bool _disposed; // 0x0
		private bool _resolved; // 0x0
		private T _value; // 0x0
		[CompilerGenerated]
		private Action<ConfidenceProperty<T>> OnValueChanged; // 0x0
		[CompilerGenerated]
		private readonly ConfidenceFlag <FlagRelation>k__BackingField; // 0x0
		[CompilerGenerated]
		private readonly ConfidencePropertyName <PropertyName>k__BackingField; // 0x0
		[CompilerGenerated]
		private bool <ForceDefault>k__BackingField; // 0x0
		[CompilerGenerated]
		private T <DefaultValue>k__BackingField; // 0x0

		// Properties
		public ConfidenceFlag FlagRelation { get; }
		public ConfidencePropertyName PropertyName { get; }
		public bool ForceDefault { get; set; }
		public T PropertyValue { get; set; }
		public string CacheKey { get; }
		public object CacheValue { get; }
		public T DefaultValue { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: -1 Offset: -1
		public void add_OnValueChanged(Action<ConfidenceProperty<T>> value) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x60231B0 Offset: 0x60231B0 VA: 0x60231B0
		|-ConfidenceProperty<bool>.add_OnValueChanged
		|
		|-RVA: 0x60243EC Offset: 0x60243EC VA: 0x60243EC
		|-ConfidenceProperty<int>.add_OnValueChanged
		|
		|-RVA: 0x60255CC Offset: 0x60255CC VA: 0x60255CC
		|-ConfidenceProperty<Int32Enum>.add_OnValueChanged
		|
		|-RVA: 0x60267F0 Offset: 0x60267F0 VA: 0x60267F0
		|-ConfidenceProperty<object>.add_OnValueChanged
		|
		|-RVA: 0x6027994 Offset: 0x6027994 VA: 0x6027994
		|-ConfidenceProperty<__Il2CppFullySharedGenericType>.add_OnValueChanged
		*/

		[CompilerGenerated]
		// RVA: -1 Offset: -1
		public void remove_OnValueChanged(Action<ConfidenceProperty<T>> value) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x6023264 Offset: 0x6023264 VA: 0x6023264
		|-ConfidenceProperty<bool>.remove_OnValueChanged
		|
		|-RVA: 0x60244A0 Offset: 0x60244A0 VA: 0x60244A0
		|-ConfidenceProperty<int>.remove_OnValueChanged
		|
		|-RVA: 0x6025680 Offset: 0x6025680 VA: 0x6025680
		|-ConfidenceProperty<Int32Enum>.remove_OnValueChanged
		|
		|-RVA: 0x60268A4 Offset: 0x60268A4 VA: 0x60268A4
		|-ConfidenceProperty<object>.remove_OnValueChanged
		|
		|-RVA: 0x6027A84 Offset: 0x6027A84 VA: 0x6027A84
		|-ConfidenceProperty<__Il2CppFullySharedGenericType>.remove_OnValueChanged
		*/

		[CompilerGenerated]
		// RVA: -1 Offset: -1
		public ConfidenceFlag get_FlagRelation() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x6023318 Offset: 0x6023318 VA: 0x6023318
		|-ConfidenceProperty<bool>.get_FlagRelation
		|
		|-RVA: 0x6024554 Offset: 0x6024554 VA: 0x6024554
		|-ConfidenceProperty<int>.get_FlagRelation
		|
		|-RVA: 0x6025734 Offset: 0x6025734 VA: 0x6025734
		|-ConfidenceProperty<Int32Enum>.get_FlagRelation
		|
		|-RVA: 0x6026958 Offset: 0x6026958 VA: 0x6026958
		|-ConfidenceProperty<object>.get_FlagRelation
		|
		|-RVA: 0x6027B74 Offset: 0x6027B74 VA: 0x6027B74
		|-ConfidenceProperty<__Il2CppFullySharedGenericType>.get_FlagRelation
		*/

		[CompilerGenerated]
		// RVA: -1 Offset: -1
		public ConfidencePropertyName get_PropertyName() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x6023320 Offset: 0x6023320 VA: 0x6023320
		|-ConfidenceProperty<bool>.get_PropertyName
		|
		|-RVA: 0x602455C Offset: 0x602455C VA: 0x602455C
		|-ConfidenceProperty<int>.get_PropertyName
		|
		|-RVA: 0x602573C Offset: 0x602573C VA: 0x602573C
		|-ConfidenceProperty<Int32Enum>.get_PropertyName
		|
		|-RVA: 0x6026960 Offset: 0x6026960 VA: 0x6026960
		|-ConfidenceProperty<object>.get_PropertyName
		|
		|-RVA: 0x6027BA0 Offset: 0x6027BA0 VA: 0x6027BA0
		|-ConfidenceProperty<__Il2CppFullySharedGenericType>.get_PropertyName
		*/

		[CompilerGenerated]
		// RVA: -1 Offset: -1
		public bool get_ForceDefault() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x6023328 Offset: 0x6023328 VA: 0x6023328
		|-ConfidenceProperty<bool>.get_ForceDefault
		|
		|-RVA: 0x6024564 Offset: 0x6024564 VA: 0x6024564
		|-ConfidenceProperty<int>.get_ForceDefault
		|
		|-RVA: 0x6025744 Offset: 0x6025744 VA: 0x6025744
		|-ConfidenceProperty<Int32Enum>.get_ForceDefault
		|
		|-RVA: 0x6026968 Offset: 0x6026968 VA: 0x6026968
		|-ConfidenceProperty<object>.get_ForceDefault
		|
		|-RVA: 0x6027BCC Offset: 0x6027BCC VA: 0x6027BCC
		|-ConfidenceProperty<__Il2CppFullySharedGenericType>.get_ForceDefault
		*/

		[CompilerGenerated]
		// RVA: -1 Offset: -1
		public void set_ForceDefault(bool value) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x6023330 Offset: 0x6023330 VA: 0x6023330
		|-ConfidenceProperty<bool>.set_ForceDefault
		|
		|-RVA: 0x602456C Offset: 0x602456C VA: 0x602456C
		|-ConfidenceProperty<int>.set_ForceDefault
		|
		|-RVA: 0x602574C Offset: 0x602574C VA: 0x602574C
		|-ConfidenceProperty<Int32Enum>.set_ForceDefault
		|
		|-RVA: 0x6026970 Offset: 0x6026970 VA: 0x6026970
		|-ConfidenceProperty<object>.set_ForceDefault
		|
		|-RVA: 0x6027BF8 Offset: 0x6027BF8 VA: 0x6027BF8
		|-ConfidenceProperty<__Il2CppFullySharedGenericType>.set_ForceDefault
		*/

		// RVA: -1 Offset: -1
		public T get_PropertyValue() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x6023338 Offset: 0x6023338 VA: 0x6023338
		|-ConfidenceProperty<bool>.get_PropertyValue
		|
		|-RVA: 0x6024574 Offset: 0x6024574 VA: 0x6024574
		|-ConfidenceProperty<int>.get_PropertyValue
		|
		|-RVA: 0x6025754 Offset: 0x6025754 VA: 0x6025754
		|-ConfidenceProperty<Int32Enum>.get_PropertyValue
		|
		|-RVA: 0x6026978 Offset: 0x6026978 VA: 0x6026978
		|-ConfidenceProperty<object>.get_PropertyValue
		|
		|-RVA: 0x6027C4C Offset: 0x6027C4C VA: 0x6027C4C
		|-ConfidenceProperty<__Il2CppFullySharedGenericType>.get_PropertyValue
		*/

		// RVA: -1 Offset: -1
		private void set_PropertyValue(T value) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x6023364 Offset: 0x6023364 VA: 0x6023364
		|-ConfidenceProperty<bool>.set_PropertyValue
		|
		|-RVA: 0x60245A0 Offset: 0x60245A0 VA: 0x60245A0
		|-ConfidenceProperty<int>.set_PropertyValue
		|
		|-RVA: 0x6025780 Offset: 0x6025780 VA: 0x6025780
		|-ConfidenceProperty<Int32Enum>.set_PropertyValue
		|
		|-RVA: 0x60269A4 Offset: 0x60269A4 VA: 0x60269A4
		|-ConfidenceProperty<object>.set_PropertyValue
		|
		|-RVA: 0x6027DA0 Offset: 0x6027DA0 VA: 0x6027DA0
		|-ConfidenceProperty<__Il2CppFullySharedGenericType>.set_PropertyValue
		*/

		// RVA: -1 Offset: -1 Slot: 6
		public string get_CacheKey() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x6023408 Offset: 0x6023408 VA: 0x6023408
		|-ConfidenceProperty<bool>.get_CacheKey
		|
		|-RVA: 0x6024644 Offset: 0x6024644 VA: 0x6024644
		|-ConfidenceProperty<int>.get_CacheKey
		|
		|-RVA: 0x6025824 Offset: 0x6025824 VA: 0x6025824
		|-ConfidenceProperty<Int32Enum>.get_CacheKey
		|
		|-RVA: 0x6026A48 Offset: 0x6026A48 VA: 0x6026A48
		|-ConfidenceProperty<object>.get_CacheKey
		|
		|-RVA: 0x6027F10 Offset: 0x6027F10 VA: 0x6027F10
		|-ConfidenceProperty<__Il2CppFullySharedGenericType>.get_CacheKey
		*/

		// RVA: -1 Offset: -1 Slot: 7
		public object get_CacheValue() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x6023460 Offset: 0x6023460 VA: 0x6023460
		|-ConfidenceProperty<bool>.get_CacheValue
		|
		|-RVA: 0x602469C Offset: 0x602469C VA: 0x602469C
		|-ConfidenceProperty<int>.get_CacheValue
		|
		|-RVA: 0x602587C Offset: 0x602587C VA: 0x602587C
		|-ConfidenceProperty<Int32Enum>.get_CacheValue
		|
		|-RVA: 0x6026AA0 Offset: 0x6026AA0 VA: 0x6026AA0
		|-ConfidenceProperty<object>.get_CacheValue
		|
		|-RVA: 0x6027F24 Offset: 0x6027F24 VA: 0x6027F24
		|-ConfidenceProperty<__Il2CppFullySharedGenericType>.get_CacheValue
		*/

		[CompilerGenerated]
		// RVA: -1 Offset: -1
		public T get_DefaultValue() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x60234B4 Offset: 0x60234B4 VA: 0x60234B4
		|-ConfidenceProperty<bool>.get_DefaultValue
		|
		|-RVA: 0x60246F0 Offset: 0x60246F0 VA: 0x60246F0
		|-ConfidenceProperty<int>.get_DefaultValue
		|
		|-RVA: 0x60258D0 Offset: 0x60258D0 VA: 0x60258D0
		|-ConfidenceProperty<Int32Enum>.get_DefaultValue
		|
		|-RVA: 0x6026ACC Offset: 0x6026ACC VA: 0x6026ACC
		|-ConfidenceProperty<object>.get_DefaultValue
		|
		|-RVA: 0x6027FCC Offset: 0x6027FCC VA: 0x6027FCC
		|-ConfidenceProperty<__Il2CppFullySharedGenericType>.get_DefaultValue
		*/

		[CompilerGenerated]
		// RVA: -1 Offset: -1
		public void set_DefaultValue(T value) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x60234BC Offset: 0x60234BC VA: 0x60234BC
		|-ConfidenceProperty<bool>.set_DefaultValue
		|
		|-RVA: 0x60246F8 Offset: 0x60246F8 VA: 0x60246F8
		|-ConfidenceProperty<int>.set_DefaultValue
		|
		|-RVA: 0x60258D8 Offset: 0x60258D8 VA: 0x60258D8
		|-ConfidenceProperty<Int32Enum>.set_DefaultValue
		|
		|-RVA: 0x6026AD4 Offset: 0x6026AD4 VA: 0x6026AD4
		|-ConfidenceProperty<object>.set_DefaultValue
		|
		|-RVA: 0x6028014 Offset: 0x6028014 VA: 0x6028014
		|-ConfidenceProperty<__Il2CppFullySharedGenericType>.set_DefaultValue
		*/

		// RVA: -1 Offset: -1
		public void .ctor(ConfidenceFlag relatedTo, string propertyName) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x60234C4 Offset: 0x60234C4 VA: 0x60234C4
		|-ConfidenceProperty<bool>..ctor
		|
		|-RVA: 0x6024700 Offset: 0x6024700 VA: 0x6024700
		|-ConfidenceProperty<int>..ctor
		|
		|-RVA: 0x60258E0 Offset: 0x60258E0 VA: 0x60258E0
		|-ConfidenceProperty<Int32Enum>..ctor
		|
		|-RVA: 0x6026ADC Offset: 0x6026ADC VA: 0x6026ADC
		|-ConfidenceProperty<object>..ctor
		|
		|-RVA: 0x60280CC Offset: 0x60280CC VA: 0x60280CC
		|-ConfidenceProperty<__Il2CppFullySharedGenericType>..ctor
		*/

		// RVA: -1 Offset: -1
		private void .ctor(ConfidenceFlag relatedTo, ConfidencePropertyName propertyName) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x6023588 Offset: 0x6023588 VA: 0x6023588
		|-ConfidenceProperty<bool>..ctor
		|
		|-RVA: 0x60247C4 Offset: 0x60247C4 VA: 0x60247C4
		|-ConfidenceProperty<int>..ctor
		|
		|-RVA: 0x60259A4 Offset: 0x60259A4 VA: 0x60259A4
		|-ConfidenceProperty<Int32Enum>..ctor
		|
		|-RVA: 0x6026BA0 Offset: 0x6026BA0 VA: 0x6026BA0
		|-ConfidenceProperty<object>..ctor
		|
		|-RVA: 0x6028160 Offset: 0x6028160 VA: 0x6028160
		|-ConfidenceProperty<__Il2CppFullySharedGenericType>..ctor
		*/

		// RVA: -1 Offset: -1 Slot: 5
		public void Load(ConfidenceSnapshot snapshot) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x602360C Offset: 0x602360C VA: 0x602360C
		|-ConfidenceProperty<bool>.Load
		|
		|-RVA: 0x6024848 Offset: 0x6024848 VA: 0x6024848
		|-ConfidenceProperty<int>.Load
		|
		|-RVA: 0x6025A28 Offset: 0x6025A28 VA: 0x6025A28
		|-ConfidenceProperty<Int32Enum>.Load
		|
		|-RVA: 0x6026C24 Offset: 0x6026C24 VA: 0x6026C24
		|-ConfidenceProperty<object>.Load
		|
		|-RVA: 0x602823C Offset: 0x602823C VA: 0x602823C
		|-ConfidenceProperty<__Il2CppFullySharedGenericType>.Load
		*/

		// RVA: -1 Offset: -1 Slot: 4
		public void Resolve(ConfidenceRuntime runtime) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x60237A4 Offset: 0x60237A4 VA: 0x60237A4
		|-ConfidenceProperty<bool>.Resolve
		|
		|-RVA: 0x60249E0 Offset: 0x60249E0 VA: 0x60249E0
		|-ConfidenceProperty<int>.Resolve
		|
		|-RVA: 0x6025BC0 Offset: 0x6025BC0 VA: 0x6025BC0
		|-ConfidenceProperty<Int32Enum>.Resolve
		|
		|-RVA: 0x6026DBC Offset: 0x6026DBC VA: 0x6026DBC
		|-ConfidenceProperty<object>.Resolve
		|
		|-RVA: 0x6028468 Offset: 0x6028468 VA: 0x6028468
		|-ConfidenceProperty<__Il2CppFullySharedGenericType>.Resolve
		*/

		// RVA: -1 Offset: -1
		private T ResolveEnum(ConfidenceRuntime runtime, string key) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x6024024 Offset: 0x6024024 VA: 0x6024024
		|-ConfidenceProperty<bool>.ResolveEnum
		|
		|-RVA: 0x6025260 Offset: 0x6025260 VA: 0x6025260
		|-ConfidenceProperty<int>.ResolveEnum
		|
		|-RVA: 0x6026440 Offset: 0x6026440 VA: 0x6026440
		|-ConfidenceProperty<Int32Enum>.ResolveEnum
		|
		|-RVA: 0x6027618 Offset: 0x6027618 VA: 0x6027618
		|-ConfidenceProperty<object>.ResolveEnum
		|
		|-RVA: 0x6028E10 Offset: 0x6028E10 VA: 0x6028E10
		|-ConfidenceProperty<__Il2CppFullySharedGenericType>.ResolveEnum
		*/

		// RVA: -1 Offset: -1
		public string GetPropertyKey() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x60241E4 Offset: 0x60241E4 VA: 0x60241E4
		|-ConfidenceProperty<bool>.GetPropertyKey
		|
		|-RVA: 0x6025410 Offset: 0x6025410 VA: 0x6025410
		|-ConfidenceProperty<int>.GetPropertyKey
		|
		|-RVA: 0x602660C Offset: 0x602660C VA: 0x602660C
		|-ConfidenceProperty<Int32Enum>.GetPropertyKey
		|
		|-RVA: 0x60277EC Offset: 0x60277EC VA: 0x60277EC
		|-ConfidenceProperty<object>.GetPropertyKey
		|
		|-RVA: 0x6029144 Offset: 0x6029144 VA: 0x6029144
		|-ConfidenceProperty<__Il2CppFullySharedGenericType>.GetPropertyKey
		*/

		// RVA: -1 Offset: -1 Slot: 3
		public override string ToString() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x602423C Offset: 0x602423C VA: 0x602423C
		|-ConfidenceProperty<bool>.ToString
		|
		|-RVA: 0x6025468 Offset: 0x6025468 VA: 0x6025468
		|-ConfidenceProperty<int>.ToString
		|
		|-RVA: 0x6026664 Offset: 0x6026664 VA: 0x6026664
		|-ConfidenceProperty<Int32Enum>.ToString
		|
		|-RVA: 0x6027844 Offset: 0x6027844 VA: 0x6027844
		|-ConfidenceProperty<object>.ToString
		|
		|-RVA: 0x60291D8 Offset: 0x60291D8 VA: 0x60291D8
		|-ConfidenceProperty<__Il2CppFullySharedGenericType>.ToString
		*/

		// RVA: -1 Offset: -1
		public static T op_Implicit(ConfidenceProperty<T> property) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x60242EC Offset: 0x60242EC VA: 0x60242EC
		|-ConfidenceProperty<bool>.op_Implicit
		|
		|-RVA: 0x60254E0 Offset: 0x60254E0 VA: 0x60254E0
		|-ConfidenceProperty<int>.op_Implicit
		|
		|-RVA: 0x6026704 Offset: 0x6026704 VA: 0x6026704
		|-ConfidenceProperty<Int32Enum>.op_Implicit
		|
		|-RVA: 0x60278A8 Offset: 0x60278A8 VA: 0x60278A8
		|-ConfidenceProperty<object>.op_Implicit
		|
		|-RVA: 0x602939C Offset: 0x602939C VA: 0x602939C
		|-ConfidenceProperty<__Il2CppFullySharedGenericType>.op_Implicit
		*/

		// RVA: -1 Offset: -1 Slot: 8
		public void Dispose() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x6024360 Offset: 0x6024360 VA: 0x6024360
		|-ConfidenceProperty<bool>.Dispose
		|
		|-RVA: 0x6025540 Offset: 0x6025540 VA: 0x6025540
		|-ConfidenceProperty<int>.Dispose
		|
		|-RVA: 0x6026764 Offset: 0x6026764 VA: 0x6026764
		|-ConfidenceProperty<Int32Enum>.Dispose
		|
		|-RVA: 0x6027908 Offset: 0x6027908 VA: 0x6027908
		|-ConfidenceProperty<object>.Dispose
		|
		|-RVA: 0x60294F4 Offset: 0x60294F4 VA: 0x60294F4
		|-ConfidenceProperty<__Il2CppFullySharedGenericType>.Dispose
		*/
	}

}
