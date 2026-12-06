namespace Backend
{
	public interface ILoginMethod // TypeDefIndex: 9582
	{
		// Methods

		// RVA: -1 Offset: -1 Slot: 0
		public abstract Task<ImmutableCredentials> RefreshToken();

		// RVA: -1 Offset: -1 Slot: 1
		public abstract Task<ImmutableCredentials> GetCredentials();

		// RVA: -1 Offset: -1 Slot: 2
		public abstract void Login(bool getReceipts, string userName, AuthDataModel data, Action<LoginResponseModel> callback);

		// RVA: -1 Offset: -1 Slot: 3
		public abstract bool HasValidLoginData();

		// RVA: -1 Offset: -1 Slot: 4
		public abstract void GetUserProfile(Action<LoginResponse, string, string> callback);

		// RVA: -1 Offset: -1 Slot: 5
		public abstract string GetLoginMethodName();
	}

}
