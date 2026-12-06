namespace Game.Util.Debugging
{
	public static class LogFileSink // TypeDefIndex: 8419
	{
		// Fields
		private const string FileName = "game_log.txt";
		private const string PrevFileName = "game_log.prev.txt";
		private const int FlushIntervalMs = 1000;
		private static readonly object Gate; // 0x0
		private static readonly Regex RichTextTag; // 0x8
		private static readonly Dictionary<string, LogBufferWriter> Writers; // 0x10
		private static readonly HashSet<string> FailedFiles; // 0x18
		private static Thread _flushThread; // 0x20
		private static bool _pumpRunning; // 0x28
		private static bool _lifecycleHooked; // 0x29
		private static string _persistentDataPath; // 0x30
		private static string _sessionHeaderSuffix; // 0x38
		[ThreadStatic]
		public static bool SuppressCapture; // 0x80000000

		// Properties
		public static string FilePath { get; }
		private static string PersistentDir { get; }

		// Methods

		// RVA: 0x4996970 Offset: 0x4996970 VA: 0x4996970
		public static string get_FilePath() { throw new System.NotImplementedException(); }


		// RVA: 0x4996A50 Offset: 0x4996A50 VA: 0x4996A50
		private static string get_PersistentDir() { throw new System.NotImplementedException(); }


		[RuntimeInitializeOnLoadMethod(1)]
		// RVA: 0x4996B50 Offset: 0x4996B50 VA: 0x4996B50
		private static void Initialize() { throw new System.NotImplementedException(); }


		// RVA: 0x4996DC8 Offset: 0x4996DC8 VA: 0x4996DC8
		public static string FilePathFor(string fileName) { throw new System.NotImplementedException(); }


		// RVA: 0x49966AC Offset: 0x49966AC VA: 0x49966AC
		public static void WriteLine(string line) { throw new System.NotImplementedException(); }


		// RVA: 0x4996750 Offset: 0x4996750 VA: 0x4996750
		public static void WriteLine(string fileName, string line) { throw new System.NotImplementedException(); }


		// RVA: 0x4997300 Offset: 0x4997300 VA: 0x4997300
		public static void FlushAll() { throw new System.NotImplementedException(); }


		// RVA: 0x49975A8 Offset: 0x49975A8 VA: 0x49975A8
		public static void Shutdown() { throw new System.NotImplementedException(); }


		// RVA: 0x4996F34 Offset: 0x4996F34 VA: 0x4996F34
		private static LogBufferWriter EnsureWriter(string fileName) { throw new System.NotImplementedException(); }


		// RVA: 0x49979E0 Offset: 0x49979E0 VA: 0x49979E0
		private static void StartPump() { throw new System.NotImplementedException(); }


		// RVA: 0x4997C1C Offset: 0x4997C1C VA: 0x4997C1C
		private static void PumpLoop() { throw new System.NotImplementedException(); }


		// RVA: 0x49978F4 Offset: 0x49978F4 VA: 0x49978F4
		private static string PrevNameFor(string fileName) { throw new System.NotImplementedException(); }


		// RVA: 0x4996E90 Offset: 0x4996E90 VA: 0x4996E90
		private static string StripRichText(string line) { throw new System.NotImplementedException(); }


		// RVA: 0x4997D3C Offset: 0x4997D3C VA: 0x4997D3C
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
