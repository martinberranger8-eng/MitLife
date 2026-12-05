namespace GGS.Util
{
	public sealed class Either<T1, T2> // TypeDefIndex: 6875
	{
		// Fields
		private readonly bool _isFirstType; // 0x0
		private readonly T1 _firstTypeValue; // 0x0
		private readonly T2 _secondTypeValue; // 0x0

		// Methods

		// RVA: -1 Offset: -1
		public void .ctor(T1 value) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x620327C Offset: 0x620327C VA: 0x620327C
		|-Either<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
		|
		|-RVA: 0x62037A0 Offset: 0x62037A0 VA: 0x62037A0
		|-Either<MiniGameCard.NormalCard, MiniGameCard.Joker>..ctor
		*/

		// RVA: -1 Offset: -1
		public void .ctor(T2 value) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x62033B8 Offset: 0x62033B8 VA: 0x62033B8
		|-Either<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
		|
		|-RVA: 0x62037D8 Offset: 0x62037D8 VA: 0x62037D8
		|-Either<MiniGameCard.NormalCard, MiniGameCard.Joker>..ctor
		*/

		// RVA: -1 Offset: -1
		public object GetValue() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x62034F0 Offset: 0x62034F0 VA: 0x62034F0
		|-Either<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetValue
		|
		|-RVA: 0x620380C Offset: 0x620380C VA: 0x620380C
		|-Either<MiniGameCard.NormalCard, MiniGameCard.Joker>.GetValue
		*/

		// RVA: -1 Offset: -1
		public bool Is<T>() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x560BAAC Offset: 0x560BAAC VA: 0x560BAAC
		|-Either<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Is<__Il2CppFullySharedGenericType>
		*/

		// RVA: -1 Offset: -1
		public bool TryGetValueAs(out T1 value) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x6203610 Offset: 0x6203610 VA: 0x6203610
		|-Either<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValueAs
		|
		|-RVA: 0x6203870 Offset: 0x6203870 VA: 0x6203870
		|-Either<MiniGameCard.NormalCard, MiniGameCard.Joker>.TryGetValueAs
		*/

		// RVA: -1 Offset: -1
		public bool TryGetValueAs(out T2 value) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x62036D8 Offset: 0x62036D8 VA: 0x62036D8
		|-Either<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValueAs
		|
		|-RVA: 0x6203894 Offset: 0x6203894 VA: 0x6203894
		|-Either<MiniGameCard.NormalCard, MiniGameCard.Joker>.TryGetValueAs
		*/
	}

}
