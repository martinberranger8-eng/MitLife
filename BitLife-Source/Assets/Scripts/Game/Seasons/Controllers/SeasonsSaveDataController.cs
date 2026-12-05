namespace Game.Seasons.Controllers
{
	public class SeasonsSaveDataController // TypeDefIndex: 8630
	{
		// Fields
		private static int _blockedJeopardyDate; // 0x0
		private static int _blockedDate; // 0x4
		private static SeasonTimeInfo _currentData; // 0x8
		private const int DailyDays = 1;
		private static List<QueueSaveData> _queue; // 0x10
		private static int _secondsToRead; // 0x18
		private static bool _processing; // 0x1C
		private const string kCacheSeasonData = "seasons_data_cache";
		private static SeasonsSettings _settings; // 0x20

		// Methods

		// RVA: 0x4A041AC Offset: 0x4A041AC VA: 0x4A041AC
		public static void Init(SeasonsSettings settings) { throw new System.NotImplementedException(); }


		// RVA: 0x4A0450C Offset: 0x4A0450C VA: 0x4A0450C
		private static void CheckEndOfDay() { throw new System.NotImplementedException(); }


		// RVA: 0x4A04C1C Offset: 0x4A04C1C VA: 0x4A04C1C
		private static void RefreshPlayerData() { throw new System.NotImplementedException(); }


		// RVA: 0x4A03044 Offset: 0x4A03044 VA: 0x4A03044
		public static void SaveSeasonsPlayerData() { throw new System.NotImplementedException(); }


		// RVA: 0x4A0558C Offset: 0x4A0558C VA: 0x4A0558C
		private static void SavePlayerDataToServer(string jsonText, Action<bool> callback) { throw new System.NotImplementedException(); }


		// RVA: 0x4A04EB4 Offset: 0x4A04EB4 VA: 0x4A04EB4
		private static void SavePlayerCache() { throw new System.NotImplementedException(); }


		// RVA: 0x4A04344 Offset: 0x4A04344 VA: 0x4A04344
		private static void LoadCache() { throw new System.NotImplementedException(); }


		// RVA: 0x4A057EC Offset: 0x4A057EC VA: 0x4A057EC
		public static void SaveSeasonsStreakData(Action<bool> onResult) { throw new System.NotImplementedException(); }


		// RVA: 0x4A0503C Offset: 0x4A0503C VA: 0x4A0503C
		private static bool SendNextCallToServer() { throw new System.NotImplementedException(); }


		// RVA: 0x4A05990 Offset: 0x4A05990 VA: 0x4A05990
		private static void RequestSaveStreaks(Action<bool> callback) { throw new System.NotImplementedException(); }


		// RVA: 0x4A05ECC Offset: 0x4A05ECC VA: 0x4A05ECC
		public static void RedeemTrackItem(string seasonId, SeasonRedeemModel redeemItem, Action<bool> callback) { throw new System.NotImplementedException(); }


		// RVA: 0x4A05FEC Offset: 0x4A05FEC VA: 0x4A05FEC
		public static void PurchaseItem(string seasonId, string itemItemId, int quantity, Action<bool> callback) { throw new System.NotImplementedException(); }


		// RVA: 0x4A06100 Offset: 0x4A06100 VA: 0x4A06100
		public static void ContributeToCommunityGoal(string seasonId, string goalId) { throw new System.NotImplementedException(); }


		// RVA: 0x4A05AF8 Offset: 0x4A05AF8 VA: 0x4A05AF8
		public static void RegisterPremiumRewards() { throw new System.NotImplementedException(); }


		// RVA: 0x4A06284 Offset: 0x4A06284 VA: 0x4A06284
		private static bool ExistInQueue(QUEUE_TYPE queueType) { throw new System.NotImplementedException(); }


		// RVA: 0x4A063CC Offset: 0x4A063CC VA: 0x4A063CC
		public static bool CheckIfNeedSaveAfterUnlock() { throw new System.NotImplementedException(); }


		// RVA: 0x4A0669C Offset: 0x4A0669C VA: 0x4A0669C
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4A066A4 Offset: 0x4A066A4 VA: 0x4A066A4
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
