namespace Backend
{
	public interface IAuthManager // TypeDefIndex: 9580
	{
		// Methods

		// RVA: -1 Offset: -1 Slot: 0
		public abstract void GetCredentialState(string userId, Action<string> result);

		// RVA: -1 Offset: -1 Slot: 1
		public abstract void UpdateAuth();

		// RVA: -1 Offset: -1 Slot: 2
		public abstract void Init();

		// RVA: -1 Offset: -1 Slot: 3
		public abstract void NativeLogin(Action<AuthDataModel> response);
	}

}
