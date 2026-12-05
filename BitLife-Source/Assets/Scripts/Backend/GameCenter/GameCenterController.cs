namespace Backend.GameCenter
{
	public class GameCenterController // TypeDefIndex: 9668
	{
		// Fields
		private static GameCenterAchievements _achievements; // 0x0
		private static GKLocalPlayer _localPlayer; // 0x8
		private static bool _authInProgress; // 0x10
		private static Action _onAuthenticated; // 0x18
		private static bool _hasHookedAuthenticateEvents; // 0x20

		// Methods

		// RVA: 0x4B77A6C Offset: 0x4B77A6C VA: 0x4B77A6C
		public static void CompleteAchievementByBitLifeId(string bitLifeAchievementId) { throw new System.NotImplementedException(); }


		// RVA: 0x4B77C9C Offset: 0x4B77C9C VA: 0x4B77C9C
		public static bool ToggleIsDebug() { throw new System.NotImplementedException(); }


		[RuntimeInitializeOnLoadMethod(0)]
		// RVA: 0x4B77D04 Offset: 0x4B77D04 VA: 0x4B77D04
		private static void Init() { throw new System.NotImplementedException(); }


		[AsyncStateMachine(typeof(GameCenterController.<EnsureAuthenticated>d__8))]
		// RVA: 0x4B77C00 Offset: 0x4B77C00 VA: 0x4B77C00
		private static void EnsureAuthenticated(Action onAuthenticated) { throw new System.NotImplementedException(); }


		// RVA: 0x4B77D7C Offset: 0x4B77D7C VA: 0x4B77D7C
		private static void OnAuthenticateUpdate(GKLocalPlayer localPlayer) { throw new System.NotImplementedException(); }


		// RVA: 0x4B77F50 Offset: 0x4B77F50 VA: 0x4B77F50
		private static void OnAuthenticateError(NSError error) { throw new System.NotImplementedException(); }


		// RVA: 0x4B77E08 Offset: 0x4B77E08 VA: 0x4B77E08
		private static void ProcessAuthentication(bool success) { throw new System.NotImplementedException(); }


		// RVA: 0x4B78078 Offset: 0x4B78078 VA: 0x4B78078
		public static void OpenGameCenterAchievements() { throw new System.NotImplementedException(); }


		// RVA: 0x4B78168 Offset: 0x4B78168 VA: 0x4B78168
		private static void ShowAchievementsUI() { throw new System.NotImplementedException(); }


		[Conditional("CW_DEBUG")]
		// RVA: 0x4B78190 Offset: 0x4B78190 VA: 0x4B78190
		public static void Log(string message) { throw new System.NotImplementedException(); }


		// RVA: 0x4B78234 Offset: 0x4B78234 VA: 0x4B78234
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
