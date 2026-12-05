namespace Game.GameSystems
{
	public interface IApiClient // TypeDefIndex: 8945
	{
		// Methods

		// RVA: -1 Offset: -1 Slot: 0
		public abstract IEnumerator Send(ApiRequest request, AccountScope scope, Action<ApiResult> done);
	}

}
