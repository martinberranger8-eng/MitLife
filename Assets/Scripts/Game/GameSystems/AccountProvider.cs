namespace Game.GameSystems
{
	public abstract class AccountProvider<TSelf> : AccountProvider // TypeDefIndex: 8993
	{
		// Fields
		private static readonly Queue<ApiRequest> Pending; // 0x0
		private static TSelf _current; // 0x0

		// Properties
		public static bool HasPending { get; }

		// Methods

		// RVA: -1 Offset: -1
		protected void .ctor(IApiClient client) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x613DB68 Offset: 0x613DB68 VA: 0x613DB68
		|-AccountProvider<object>..ctor
		*/

		// RVA: -1 Offset: -1
		public static void Transact(ApiRequest request, Action<ApiResult> done) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x613DD5C Offset: 0x613DD5C VA: 0x613DD5C
		|-AccountProvider<object>.Transact
		*/

		// RVA: -1 Offset: -1
		public static bool get_HasPending() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x613DF80 Offset: 0x613DF80 VA: 0x613DF80
		|-AccountProvider<object>.get_HasPending
		*/

		// RVA: -1 Offset: -1
		public static bool IsQueued(string requestId) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x613E098 Offset: 0x613E098 VA: 0x613E098
		|-AccountProvider<object>.IsQueued
		*/

		// RVA: -1 Offset: -1
		public static bool Drop(string requestId) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x613E2D4 Offset: 0x613E2D4 VA: 0x613E2D4
		|-AccountProvider<object>.Drop
		*/

		// RVA: -1 Offset: -1
		public static void Queue(ApiRequest request) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x613E668 Offset: 0x613E668 VA: 0x613E668
		|-AccountProvider<object>.Queue
		*/

		// RVA: -1 Offset: -1
		private static void .cctor() { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x613E820 Offset: 0x613E820 VA: 0x613E820
		|-AccountProvider<object>..cctor
		*/
	}

}
