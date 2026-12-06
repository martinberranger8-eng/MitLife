namespace Game.Seasons.Telemetry
{
	public sealed class DailyRewardTelemetryProcessor // TypeDefIndex: 8513
	{
		// Fields
		private readonly Func<string, bool> hasSeen; // 0x10
		private readonly Action<string> remember; // 0x18
		private readonly Action<IGameTelemetryEvent> emit; // 0x20

		// Methods

		// RVA: 0x49DCFB0 Offset: 0x49DCFB0 VA: 0x49DCFB0
		public void .ctor(Func<string, bool> hasSeen, Action<string> remember, Action<IGameTelemetryEvent> emit) { throw new System.NotImplementedException(); }

		// RVA: 0x49DCFF0 Offset: 0x49DCFF0 VA: 0x49DCFF0
		public bool RecordReceipt(string account, DailyRewardGrantModel receipt, bool allowDebug = False) { throw new System.NotImplementedException(); }

		// RVA: 0x49DB884 Offset: 0x49DB884 VA: 0x49DB884
		public static IEnumerable<DailyRewardGrantModel> GetReplayReceipts(SeasonsDailyRewardModel model) { throw new System.NotImplementedException(); }


		// RVA: 0x49DD104 Offset: 0x49DD104 VA: 0x49DD104
		public bool RecordReset(string account, DailyStreakResetModel reset, bool allowDebug = False) { throw new System.NotImplementedException(); }

		// RVA: 0x49DDAD4 Offset: 0x49DDAD4 VA: 0x49DDAD4
		private bool RecordOnce(string key, IGameTelemetryEvent payload) { throw new System.NotImplementedException(); }


		// RVA: 0x49DD9AC Offset: 0x49DD9AC VA: 0x49DD9AC
		public static string OperationKey(string account, string kind, string id) { throw new System.NotImplementedException(); }


		// RVA: 0x49DD5A0 Offset: 0x49DD5A0 VA: 0x49DD5A0
		public static bool TryCreateTransaction(string account, DailyRewardGrantModel receipt, bool allowDebug, out BitLife_EconomyTransaction transaction) { throw new System.NotImplementedException(); }

	}

}
