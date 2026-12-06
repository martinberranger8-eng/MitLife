namespace Game.GameSystems
{
	public sealed class ApiRequest // TypeDefIndex: 8950
	{
		// Fields
		[CompilerGenerated]
		private readonly string <RequestId>k__BackingField; // 0x10
		[CompilerGenerated]
		private readonly ApiMethod <Method>k__BackingField; // 0x18
		[CompilerGenerated]
		private readonly string <Path>k__BackingField; // 0x20
		[CompilerGenerated]
		private readonly string <Body>k__BackingField; // 0x28

		// Properties
		public string RequestId { get; }
		public ApiMethod Method { get; }
		public string Path { get; }
		public string Body { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4A8ABA0 Offset: 0x4A8ABA0 VA: 0x4A8ABA0
		public string get_RequestId() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A8ABA8 Offset: 0x4A8ABA8 VA: 0x4A8ABA8
		public ApiMethod get_Method() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A8ABB0 Offset: 0x4A8ABB0 VA: 0x4A8ABB0
		public string get_Path() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A8ABB8 Offset: 0x4A8ABB8 VA: 0x4A8ABB8
		public string get_Body() { throw new System.NotImplementedException(); }

		// RVA: 0x4A8ABC0 Offset: 0x4A8ABC0 VA: 0x4A8ABC0
		private void .ctor(ApiMethod method, string path, object body, string requestId) { throw new System.NotImplementedException(); }

		// RVA: 0x4A74D84 Offset: 0x4A74D84 VA: 0x4A74D84
		public static ApiRequest Get(string path) { throw new System.NotImplementedException(); }

		// RVA: 0x4A75318 Offset: 0x4A75318 VA: 0x4A75318
		public static ApiRequest Post(string path, object body) { throw new System.NotImplementedException(); }

		// RVA: 0x4A7555C Offset: 0x4A7555C VA: 0x4A7555C
		public static ApiRequest Post(string path, object body, string requestId) { throw new System.NotImplementedException(); }

		// RVA: -1 Offset: -1
		public T Read<T>() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x58E4118 Offset: 0x58E4118 VA: 0x58E4118
		|-ApiRequest.Read<object>
		|
		|-RVA: 0x58E41B4 Offset: 0x58E41B4 VA: 0x58E41B4
		|-ApiRequest.Read<__Il2CppFullySharedGenericType>
		*/

		// RVA: 0x4A8ADB8 Offset: 0x4A8ADB8 VA: 0x4A8ADB8 Slot: 3
		public override string ToString() { throw new System.NotImplementedException(); }
	}

}
