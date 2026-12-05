namespace Game.GameSystems
{
	public static class GameStartupSignals // TypeDefIndex: 8978
	{
		// Fields
		[CompilerGenerated]
		private static bool <LoginSuccess>k__BackingField; // 0x0
		[CompilerGenerated]
		private static bool <LoginFailed>k__BackingField; // 0x1
		[CompilerGenerated]
		private static bool <GameIsReady>k__BackingField; // 0x2
		[CompilerGenerated]
		private static bool <GameSettingsReady>k__BackingField; // 0x3
		[CompilerGenerated]
		private static bool <OnboardingFinished>k__BackingField; // 0x4
		[CompilerGenerated]
		private static Action GameReady; // 0x8
		private static bool _gameReadyRaised; // 0x10

		// Properties
		public static bool LoginSuccess { get; set; }
		public static bool LoginFailed { get; set; }
		public static bool LoginResolved { get; }
		public static bool GameIsReady { get; set; }
		public static bool GameSettingsReady { get; set; }
		public static bool OnboardingFinished { get; set; }
		public static bool IsGameReady { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4A91704 Offset: 0x4A91704 VA: 0x4A91704
		public static bool get_LoginSuccess() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A91750 Offset: 0x4A91750 VA: 0x4A91750
		private static void set_LoginSuccess(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A917A8 Offset: 0x4A917A8 VA: 0x4A917A8
		public static bool get_LoginFailed() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A917F4 Offset: 0x4A917F4 VA: 0x4A917F4
		private static void set_LoginFailed(bool value) { throw new System.NotImplementedException(); }


		// RVA: 0x4A9184C Offset: 0x4A9184C VA: 0x4A9184C
		public static bool get_LoginResolved() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A918DC Offset: 0x4A918DC VA: 0x4A918DC
		public static bool get_GameIsReady() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A91928 Offset: 0x4A91928 VA: 0x4A91928
		private static void set_GameIsReady(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A91980 Offset: 0x4A91980 VA: 0x4A91980
		public static bool get_GameSettingsReady() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A919CC Offset: 0x4A919CC VA: 0x4A919CC
		private static void set_GameSettingsReady(bool value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A91A24 Offset: 0x4A91A24 VA: 0x4A91A24
		public static bool get_OnboardingFinished() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A91A70 Offset: 0x4A91A70 VA: 0x4A91A70
		private static void set_OnboardingFinished(bool value) { throw new System.NotImplementedException(); }


		// RVA: 0x4A91AC8 Offset: 0x4A91AC8 VA: 0x4A91AC8
		public static bool get_IsGameReady() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A91BBC Offset: 0x4A91BBC VA: 0x4A91BBC
		public static void add_GameReady(Action value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A91C80 Offset: 0x4A91C80 VA: 0x4A91C80
		public static void remove_GameReady(Action value) { throw new System.NotImplementedException(); }


		[RuntimeInitializeOnLoadMethod(1)]
		// RVA: 0x4A91D44 Offset: 0x4A91D44 VA: 0x4A91D44
		private static void Subscribe() { throw new System.NotImplementedException(); }


		// RVA: 0x4A92520 Offset: 0x4A92520 VA: 0x4A92520
		private static void OnLoginSuccess() { throw new System.NotImplementedException(); }


		// RVA: 0x4A926A8 Offset: 0x4A926A8 VA: 0x4A926A8
		private static void OnLoginFailed() { throw new System.NotImplementedException(); }


		// RVA: 0x4A926F8 Offset: 0x4A926F8 VA: 0x4A926F8
		private static void OnGameSettingsAvailable() { throw new System.NotImplementedException(); }


		// RVA: 0x4A92748 Offset: 0x4A92748 VA: 0x4A92748
		private static void OnOnboardingFinished() { throw new System.NotImplementedException(); }


		// RVA: 0x4A92798 Offset: 0x4A92798 VA: 0x4A92798
		private static void OnGameIsReady() { throw new System.NotImplementedException(); }


		// RVA: 0x4A92570 Offset: 0x4A92570 VA: 0x4A92570
		private static void TryRaiseGameReady() { throw new System.NotImplementedException(); }

	}

}
