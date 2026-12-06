namespace Game.Util
{
	public static class ReflectionPathUtil // TypeDefIndex: 8410
	{
		// Fields
		private const BindingFlags MemberFlags = 125;
		private static readonly Dictionary<string, Type> TypeCache; // 0x0
		private static readonly object TypeCacheLock; // 0x8

		// Methods

		// RVA: 0x4990BD0 Offset: 0x4990BD0 VA: 0x4990BD0
		public static bool TryGetValue(string path, out object value) { throw new System.NotImplementedException(); }


		// RVA: 0x4990FC8 Offset: 0x4990FC8 VA: 0x4990FC8
		public static bool TryGetValue(object root, string memberPath, out object value) { throw new System.NotImplementedException(); }


		// RVA: 0x4991490 Offset: 0x4991490 VA: 0x4991490
		public static bool TryInvoke(string methodPath, out object result, object[] arguments) { throw new System.NotImplementedException(); }


		// RVA: 0x49919A4 Offset: 0x49919A4 VA: 0x49919A4
		public static bool TryInvoke(object root, string methodPath, out object result, object[] arguments) { throw new System.NotImplementedException(); }


		// RVA: 0x4991B70 Offset: 0x4991B70 VA: 0x4991B70
		public static bool TrySetPropertyValue(string propertyPath, object propertyValue) { throw new System.NotImplementedException(); }


		// RVA: 0x4991F3C Offset: 0x4991F3C VA: 0x4991F3C
		public static bool TrySetPropertyValue(string assignmentExpression) { throw new System.NotImplementedException(); }


		// RVA: 0x4992334 Offset: 0x4992334 VA: 0x4992334
		public static bool TrySetPropertyValue(object root, string propertyPath, object propertyValue) { throw new System.NotImplementedException(); }


		// RVA: 0x4990CCC Offset: 0x4990CCC VA: 0x4990CCC
		private static bool TryInitializeFromGlobalPath(string path, out List<string> tokens, out object currentTarget, out Type currentType, out int startIndex) { throw new System.NotImplementedException(); }


		// RVA: 0x499127C Offset: 0x499127C VA: 0x499127C
		private static int GetRootStartIndex(IReadOnlyList<string> tokens, Type rootType) { throw new System.NotImplementedException(); }


		// RVA: 0x4990E2C Offset: 0x4990E2C VA: 0x4990E2C
		private static bool TryTraversePath(IReadOnlyList<string> tokens, int startIndex, int endExclusive, object startTarget, Type startType, out object endTarget, out Type endType) { throw new System.NotImplementedException(); }


		// RVA: 0x4992B08 Offset: 0x4992B08 VA: 0x4992B08
		private static bool TryReadMember(Type type, object target, string token, out object value, out Type valueType) { throw new System.NotImplementedException(); }


		// RVA: 0x4991628 Offset: 0x4991628 VA: 0x4991628
		private static bool TryParseMethodToken(string token, out string methodName) { throw new System.NotImplementedException(); }


		// RVA: 0x4991704 Offset: 0x4991704 VA: 0x4991704
		private static bool TryInvokeMethodInternal(Type targetType, object target, string methodName, object[] arguments, out object result, out Type resultType) { throw new System.NotImplementedException(); }


		// RVA: 0x4992E80 Offset: 0x4992E80 VA: 0x4992E80
		private static bool TryBuildInvocationArguments(MethodInfo method, object[] providedArguments, out object[] preparedArguments) { throw new System.NotImplementedException(); }


		// RVA: 0x4991CE0 Offset: 0x4991CE0 VA: 0x4991CE0
		private static bool TrySetPropertyInternal(Type type, object target, string propertyToken, object propertyValue) { throw new System.NotImplementedException(); }


		// RVA: 0x4992054 Offset: 0x4992054 VA: 0x4992054
		private static bool TryParseAssignmentExpression(string assignmentExpression, out string propertyPath, out string valueExpression) { throw new System.NotImplementedException(); }


		// RVA: 0x4992178 Offset: 0x4992178 VA: 0x4992178
		private static bool TryResolveAssignmentValue(string valueExpression, out object value) { throw new System.NotImplementedException(); }


		// RVA: 0x4993920 Offset: 0x4993920 VA: 0x4993920
		private static bool TryCreateInstanceFromExpression(string valueExpression, out object instance) { throw new System.NotImplementedException(); }


		// RVA: 0x4993C20 Offset: 0x4993C20 VA: 0x4993C20
		private static string UnwrapQuotedString(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4993B78 Offset: 0x4993B78 VA: 0x4993B78
		private static bool IsWrappedInQuotes(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x49934FC Offset: 0x49934FC VA: 0x49934FC
		private static bool TryConvertValue(object rawValue, Type destinationType, out object converted) { throw new System.NotImplementedException(); }


		// RVA: 0x4993E50 Offset: 0x4993E50 VA: 0x4993E50
		private static bool IsNumericType(Type type) { throw new System.NotImplementedException(); }


		// RVA: 0x49910D8 Offset: 0x49910D8 VA: 0x49910D8
		private static List<string> TokenizePath(string path) { throw new System.NotImplementedException(); }


		// RVA: 0x49924DC Offset: 0x49924DC VA: 0x49924DC
		private static Type ResolveType(string typeName) { throw new System.NotImplementedException(); }


		// RVA: 0x4993CC8 Offset: 0x4993CC8 VA: 0x4993CC8
		public static object ConvertType(string value) { throw new System.NotImplementedException(); }


		// RVA: 0x4993EA0 Offset: 0x4993EA0 VA: 0x4993EA0
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
