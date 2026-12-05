namespace Game.Seasons.Models
{
	public class SeasonsStreakModel // TypeDefIndex: 8560
	{
		// Fields
		[CompilerGenerated]
		private string <ServerDateTime>k__BackingField; // 0x10
		[CompilerGenerated]
		private string <StreakEndDateTime>k__BackingField; // 0x18
		[CompilerGenerated]
		private int <CurrentStreakDay>k__BackingField; // 0x20
		[CompilerGenerated]
		private string <JeopardyTimeStart>k__BackingField; // 0x28
		[CompilerGenerated]
		private int <JeopardyMinutes>k__BackingField; // 0x30
		[CompilerGenerated]
		private STREAK_STATUS <StreakStatus>k__BackingField; // 0x34
		[CompilerGenerated]
		private int <StreakCount>k__BackingField; // 0x38
		[CompilerGenerated]
		private int <LastStreakCount>k__BackingField; // 0x3C
		[CompilerGenerated]
		private int <LastStreakDay>k__BackingField; // 0x40
		[CompilerGenerated]
		private TimeSpan <TimeRemaining>k__BackingField; // 0x48
		[CompilerGenerated]
		private float <Progress>k__BackingField; // 0x50
		[CompilerGenerated]
		private int <CurrentStreakDayOrdinal>k__BackingField; // 0x54
		private Nullable<DateTime> JeopardyTarget; // 0x58
		private STREAK_STATUS LastStatus; // 0x68
		private static Nullable<DateTime> OverrideDailyTarget; // 0x0
		private const int DailyDays = 1;
		private const int FallbackJeopardyMinutes = 15;
		private static int _lastDayTrackingReportedJeopardy; // 0x10

		// Properties
		public string ServerDateTime { get; set; }
		public string StreakEndDateTime { get; set; }
		public int CurrentStreakDay { get; set; }
		public string JeopardyTimeStart { get; set; }
		public int JeopardyMinutes { get; set; }
		public STREAK_STATUS StreakStatus { get; set; }
		public int StreakCount { get; set; }
		[JsonIgnore]
		public int LastStreakCount { get; set; }
		public int LastStreakDay { get; set; }
		[JsonIgnore]
		public TimeSpan TimeRemaining { get; set; }
		[JsonIgnore]
		public float Progress { get; set; }
		[JsonIgnore]
		public int CurrentStreakDayOrdinal { get; set; }
		private static TimeSpan Duration { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x49E3508 Offset: 0x49E3508 VA: 0x49E3508
		public string get_ServerDateTime() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E3510 Offset: 0x49E3510 VA: 0x49E3510
		public void set_ServerDateTime(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E3518 Offset: 0x49E3518 VA: 0x49E3518
		public string get_StreakEndDateTime() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E3520 Offset: 0x49E3520 VA: 0x49E3520
		public void set_StreakEndDateTime(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E3528 Offset: 0x49E3528 VA: 0x49E3528
		public int get_CurrentStreakDay() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E3530 Offset: 0x49E3530 VA: 0x49E3530
		public void set_CurrentStreakDay(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E3538 Offset: 0x49E3538 VA: 0x49E3538
		public string get_JeopardyTimeStart() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E3540 Offset: 0x49E3540 VA: 0x49E3540
		public void set_JeopardyTimeStart(string value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E3548 Offset: 0x49E3548 VA: 0x49E3548
		public int get_JeopardyMinutes() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E3550 Offset: 0x49E3550 VA: 0x49E3550
		public void set_JeopardyMinutes(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E3558 Offset: 0x49E3558 VA: 0x49E3558
		public STREAK_STATUS get_StreakStatus() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E3560 Offset: 0x49E3560 VA: 0x49E3560
		public void set_StreakStatus(STREAK_STATUS value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E3568 Offset: 0x49E3568 VA: 0x49E3568
		public int get_StreakCount() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E3570 Offset: 0x49E3570 VA: 0x49E3570
		public void set_StreakCount(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E3578 Offset: 0x49E3578 VA: 0x49E3578
		public int get_LastStreakCount() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E3580 Offset: 0x49E3580 VA: 0x49E3580
		public void set_LastStreakCount(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E3588 Offset: 0x49E3588 VA: 0x49E3588
		public int get_LastStreakDay() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E3590 Offset: 0x49E3590 VA: 0x49E3590
		public void set_LastStreakDay(int value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E3598 Offset: 0x49E3598 VA: 0x49E3598
		public TimeSpan get_TimeRemaining() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E35A0 Offset: 0x49E35A0 VA: 0x49E35A0
		private void set_TimeRemaining(TimeSpan value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E35A8 Offset: 0x49E35A8 VA: 0x49E35A8
		public float get_Progress() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E35B0 Offset: 0x49E35B0 VA: 0x49E35B0
		private void set_Progress(float value) { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E35B8 Offset: 0x49E35B8 VA: 0x49E35B8
		public int get_CurrentStreakDayOrdinal() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x49E35C0 Offset: 0x49E35C0 VA: 0x49E35C0
		private void set_CurrentStreakDayOrdinal(int value) { throw new System.NotImplementedException(); }


		// RVA: 0x49E35C8 Offset: 0x49E35C8 VA: 0x49E35C8
		public bool IsFullStreak() { throw new System.NotImplementedException(); }


		// RVA: 0x49E35DC Offset: 0x49E35DC VA: 0x49E35DC
		private static TimeSpan get_Duration() { throw new System.NotImplementedException(); }


		// RVA: 0x49E3654 Offset: 0x49E3654 VA: 0x49E3654
		public static void ToggleOverrideDaily(double minutesFromNow = 1) { throw new System.NotImplementedException(); }

		// RVA: 0x49E37A4 Offset: 0x49E37A4 VA: 0x49E37A4
		public SeasonsStreakModel Update() { throw new System.NotImplementedException(); }


		// RVA: 0x49E3FE0 Offset: 0x49E3FE0 VA: 0x49E3FE0
		private void SetJeopardyTarget(int minutes) { throw new System.NotImplementedException(); }


		// RVA: 0x49E4128 Offset: 0x49E4128 VA: 0x49E4128
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x49E4130 Offset: 0x49E4130 VA: 0x49E4130
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
