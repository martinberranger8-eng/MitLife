namespace CandyBusiness.Confidence
{
	public sealed class ConfidenceRuntime : IDisposable // TypeDefIndex: 9357
	{
		// Fields
		[CompilerGenerated]
		private static Action<ConfidenceRuntime> OnFlagsResolved; // 0x0
		[CompilerGenerated]
		private IFeatureClient <Client>k__BackingField; // 0x10
		[CompilerGenerated]
		private bool <HasResolved>k__BackingField; // 0x18
		private ConfidenceProvider _provider; // 0x20
		private bool _disposed; // 0x28
		private int _requestId; // 0x2C
		private int _readinessGeneration; // 0x30
		private string _requestAccount; // 0x38
		private TaskCompletionSource<bool> _pendingResolution; // 0x40

		// Properties
		public IFeatureClient Client { get; set; }
		public bool HasResolved { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4B122E4 Offset: 0x4B122E4 VA: 0x4B122E4
		public static void add_OnFlagsResolved(Action<ConfidenceRuntime> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B127A4 Offset: 0x4B127A4 VA: 0x4B127A4
		public static void remove_OnFlagsResolved(Action<ConfidenceRuntime> value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B1B950 Offset: 0x4B1B950 VA: 0x4B1B950
		public IFeatureClient get_Client() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B1B958 Offset: 0x4B1B958 VA: 0x4B1B958
		private void set_Client(IFeatureClient value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B1B960 Offset: 0x4B1B960 VA: 0x4B1B960
		public bool get_HasResolved() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4B1B968 Offset: 0x4B1B968 VA: 0x4B1B968
		private void set_HasResolved(bool value) { throw new System.NotImplementedException(); }


		// RVA: 0x4B1B970 Offset: 0x4B1B970 VA: 0x4B1B970
		public bool GetBool(string flagKey, bool defaultValue = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4B1BA2C Offset: 0x4B1BA2C VA: 0x4B1BA2C
		public string GetString(string flagKey, string defaultValue = "") { throw new System.NotImplementedException(); }

		// RVA: 0x4B1BAEC Offset: 0x4B1BAEC VA: 0x4B1BAEC
		public int GetInt(string flagKey, int defaultValue = 0) { throw new System.NotImplementedException(); }

		// RVA: 0x4B1BBAC Offset: 0x4B1BBAC VA: 0x4B1BBAC
		public float GetFloat(string flagKey, float defaultValue = 0) { throw new System.NotImplementedException(); }

		// RVA: -1 Offset: -1
		public T GetObject<T>(string flagKey, T defaultValue) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x568F3D4 Offset: 0x568F3D4 VA: 0x568F3D4
		|-ConfidenceRuntime.GetObject<bool>
		|
		|-RVA: 0x568F62C Offset: 0x568F62C VA: 0x568F62C
		|-ConfidenceRuntime.GetObject<int>
		|
		|-RVA: 0x568F884 Offset: 0x568F884 VA: 0x568F884
		|-ConfidenceRuntime.GetObject<Int32Enum>
		|
		|-RVA: 0x568FADC Offset: 0x568FADC VA: 0x568FADC
		|-ConfidenceRuntime.GetObject<object>
		|
		|-RVA: 0x568FD34 Offset: 0x568FD34 VA: 0x568FD34
		|-ConfidenceRuntime.GetObject<__Il2CppFullySharedGenericType>
		*/

		// RVA: -1 Offset: -1
		public Dictionary<string, T> GetDictionary<T>(string flagKey) { throw new System.NotImplementedException(); }
		/* GenericInstMethod :
		|
		|-RVA: 0x568F28C Offset: 0x568F28C VA: 0x568F28C
		|-ConfidenceRuntime.GetDictionary<__Il2CppFullySharedGenericType>
		*/

		// RVA: 0x4B1751C Offset: 0x4B1751C VA: 0x4B1751C
		public Task<bool> ResolveAsync(Dictionary<string, object> attributes, bool allowRepeat = False) { throw new System.NotImplementedException(); }

		// RVA: 0x4B1402C Offset: 0x4B1402C VA: 0x4B1402C
		internal void PublishReadiness() { throw new System.NotImplementedException(); }


		// RVA: 0x4B17DA4 Offset: 0x4B17DA4 VA: 0x4B17DA4
		public void CancelPendingResolution() { throw new System.NotImplementedException(); }


		// RVA: 0x4B16F98 Offset: 0x4B16F98 VA: 0x4B16F98 Slot: 4
		public void Dispose() { throw new System.NotImplementedException(); }


		// RVA: 0x4B1BC7C Offset: 0x4B1BC7C VA: 0x4B1BC7C
		private void ResolveFlags(bool success, string error) { throw new System.NotImplementedException(); }


		// RVA: 0x4B1655C Offset: 0x4B1655C VA: 0x4B1655C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
