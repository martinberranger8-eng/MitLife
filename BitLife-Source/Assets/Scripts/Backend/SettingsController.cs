namespace Backend
{
	public class SettingsController // TypeDefIndex: 9563
	{
		// Fields
		public static Action<bool> OnApplicationPause; // 0x0
		public static Action OnSemaphoreActive; // 0x8
		private Action<GetConfigResponse> _callback; // 0x10
		private SettingsController.ConnectState _initialized; // 0x18
		private string _country; // 0x20

		// Properties
		public string Country { get; }

		// Methods

		// RVA: 0x4B56DA4 Offset: 0x4B56DA4 VA: 0x4B56DA4
		public string get_Country() { throw new System.NotImplementedException(); }


		// RVA: 0x4B56DAC Offset: 0x4B56DAC VA: 0x4B56DAC
		public void Init(Action<GetConfigResponse> callback) { throw new System.NotImplementedException(); }


		// RVA: 0x4B56F1C Offset: 0x4B56F1C VA: 0x4B56F1C
		private void RunOnce(string backendVersion, string devMode) { throw new System.NotImplementedException(); }


		// RVA: 0x4B57014 Offset: 0x4B57014 VA: 0x4B57014
		private bool ProcessRegionAndReturn(GetConfigResponse requestData) { throw new System.NotImplementedException(); }


		// RVA: 0x4B5729C Offset: 0x4B5729C VA: 0x4B5729C
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
