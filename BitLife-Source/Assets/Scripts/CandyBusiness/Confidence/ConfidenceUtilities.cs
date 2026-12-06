namespace CandyBusiness.Confidence
{
	[Extension]
	public static class ConfidenceUtilities // TypeDefIndex: 9346
	{
		// Methods

		// RVA: -1 Offset: -1
		public static HashSet<T> GetNestedStaticReadonlyFieldsOfType<T>(Type root) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x56904A4 Offset: 0x56904A4 VA: 0x56904A4
		|-ConfidenceUtilities.GetNestedStaticReadonlyFieldsOfType<object>
		|
		|-RVA: 0x5690880 Offset: 0x5690880 VA: 0x5690880
		|-ConfidenceUtilities.GetNestedStaticReadonlyFieldsOfType<__Il2CppFullySharedGenericType>
		*/

		// RVA: -1 Offset: -1
		public static Dictionary<TValue, TAttr> GetNestedStaticReadonlyFieldsWithAttribute<TValue, TAttr>(Type root) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x5690C70 Offset: 0x5690C70 VA: 0x5690C70
		|-ConfidenceUtilities.GetNestedStaticReadonlyFieldsWithAttribute<object, object>
		|
		|-RVA: 0x5690D00 Offset: 0x5690D00 VA: 0x5690D00
		|-ConfidenceUtilities.GetNestedStaticReadonlyFieldsWithAttribute<__Il2CppFullySharedGenericType, object>
		*/

		// RVA: 0x4B1326C Offset: 0x4B1326C VA: 0x4B1326C
		public static void SafeInvoke(Action action, string context) { throw new System.NotImplementedException(); }


		// RVA: -1 Offset: -1
		public static void SafeInvoke<T>(Action<T> action, T arg, string context) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x5690D98 Offset: 0x5690D98 VA: 0x5690D98
		|-ConfidenceUtilities.SafeInvoke<bool>
		|
		|-RVA: 0x5690F70 Offset: 0x5690F70 VA: 0x5690F70
		|-ConfidenceUtilities.SafeInvoke<object>
		|
		|-RVA: 0x5691148 Offset: 0x5691148 VA: 0x5691148
		|-ConfidenceUtilities.SafeInvoke<__Il2CppFullySharedGenericType>
		*/

		// RVA: -1 Offset: -1
		public static void SafeInvoke<T1, T2>(Action<T1, T2> action, T1 arg1, T2 arg2, string context) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x56913D8 Offset: 0x56913D8 VA: 0x56913D8
		|-ConfidenceUtilities.SafeInvoke<bool, bool>
		|
		|-RVA: 0x56915B8 Offset: 0x56915B8 VA: 0x56915B8
		|-ConfidenceUtilities.SafeInvoke<int, int>
		|
		|-RVA: 0x5691798 Offset: 0x5691798 VA: 0x5691798
		|-ConfidenceUtilities.SafeInvoke<object, object>
		|
		|-RVA: 0x5691978 Offset: 0x5691978 VA: 0x5691978
		|-ConfidenceUtilities.SafeInvoke<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
		*/

		// RVA: 0x4B1479C Offset: 0x4B1479C VA: 0x4B1479C
		private static void ReportListenerException(Exception e, string context) { throw new System.NotImplementedException(); }


		// RVA: -1 Offset: -1
		private static void CollectStaticReadonlyFieldsWithAttribute<TValue, TAttr>(Type root, Dictionary<TValue, TAttr> found) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x5690084 Offset: 0x5690084 VA: 0x5690084
		|-ConfidenceUtilities.CollectStaticReadonlyFieldsWithAttribute<object, object>
		|
		|-RVA: 0x5690258 Offset: 0x5690258 VA: 0x5690258
		|-ConfidenceUtilities.CollectStaticReadonlyFieldsWithAttribute<__Il2CppFullySharedGenericType, object>
		*/

		// RVA: 0x4B148C8 Offset: 0x4B148C8 VA: 0x4B148C8
		public static void DisposeRecursive(Type root, object instance) { throw new System.NotImplementedException(); }


		// RVA: 0x4B14954 Offset: 0x4B14954 VA: 0x4B14954
		private static void DisposeRecursive(Type root, object instance, HashSet<object> visited) { throw new System.NotImplementedException(); }


		// RVA: 0x4B14D64 Offset: 0x4B14D64 VA: 0x4B14D64
		private static IEnumerable<object> EnumerateOwnedMemberValues(Type root, object instance, BindingFlags flags) { throw new System.NotImplementedException(); }


		// RVA: 0x4B14E30 Offset: 0x4B14E30 VA: 0x4B14E30
		private static bool IsOwnedMemberType(Type root, Type memberType) { throw new System.NotImplementedException(); }


		[AsyncStateMachine(typeof(ConfidenceUtilities.<ToTask>d__11))]
		[Extension]
		// RVA: 0x4B14F20 Offset: 0x4B14F20 VA: 0x4B14F20
		public static Task ToTask(Awaitable awaitable) { throw new System.NotImplementedException(); }


		[AsyncStateMachine(typeof(ConfidenceUtilities.<ToTask>d__12<T>))]
		[Extension]
		// RVA: -1 Offset: -1
		public static Task<T> ToTask<T>(Awaitable<T> awaitable) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x5691C5C Offset: 0x5691C5C VA: 0x5691C5C
		|-ConfidenceUtilities.ToTask<__Il2CppFullySharedGenericType>
		*/
	}

}
