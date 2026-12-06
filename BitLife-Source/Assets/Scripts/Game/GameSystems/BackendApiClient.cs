namespace Game.GameSystems
{
	public class BackendApiClient : IApiClient // TypeDefIndex: 8944
	{
		// Fields
		private const float TimeoutSeconds = 35;

		// Methods

		// RVA: 0x4A89974 Offset: 0x4A89974 VA: 0x4A89974 Slot: 4
		public IEnumerator Send(ApiRequest request, AccountScope scope, Action<ApiResult> done) { throw new System.NotImplementedException(); }


		// RVA: 0x4A89A34 Offset: 0x4A89A34 VA: 0x4A89A34 Slot: 5
		protected virtual void SendRequest(ApiRequest request, AccountScope scope, Action<ApiResult> done) { throw new System.NotImplementedException(); }

		// RVA: 0x4A89C48 Offset: 0x4A89C48 VA: 0x4A89C48 Slot: 6
		protected virtual ApiResult Validate(ApiRequest request, ApiResult result) { throw new System.NotImplementedException(); }

		// RVA: 0x4A76664 Offset: 0x4A76664 VA: 0x4A76664
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
