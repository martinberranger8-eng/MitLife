namespace Game.Util.Debugging
{
	public struct Logger // TypeDefIndex: 8418
	{
		// Fields
		private const string DefineCwDebug = "CW_DEBUG";
		private const string DefineDevBuild = "DEVELOPMENT_BUILD";
		private const string DefineEditor = "UNITY_EDITOR";
		private readonly string _name; // 0x0
		private readonly bool _enabled; // 0x8
		private readonly Nullable<Color> _color; // 0xC
		private readonly string _fileName; // 0x20

		// Properties
		public string Name { get; }
		public bool Enabled { get; }

		// Methods

		// RVA: 0x4995960 Offset: 0x4995960 VA: 0x4995960
		private void .ctor(string name, bool enabled, Nullable<Color> color, string fileName) { throw new System.NotImplementedException(); }

		// RVA: 0x4995980 Offset: 0x4995980 VA: 0x4995980
		public string get_Name() { throw new System.NotImplementedException(); }

		// RVA: 0x49959DC Offset: 0x49959DC VA: 0x49959DC
		public bool get_Enabled() { throw new System.NotImplementedException(); }

		// RVA: 0x49959E4 Offset: 0x49959E4 VA: 0x49959E4
		public static Logger Get(string name) { throw new System.NotImplementedException(); }

		// RVA: 0x4995A68 Offset: 0x4995A68 VA: 0x4995A68
		public Logger InitializeWith(LoggerConfig config) { throw new System.NotImplementedException(); }

		// RVA: 0x4995B84 Offset: 0x4995B84 VA: 0x4995B84
		public Logger SetEnabled(bool enabled) { throw new System.NotImplementedException(); }

		// RVA: 0x4995BAC Offset: 0x4995BAC VA: 0x4995BAC
		public Logger ToFile(string fileName) { throw new System.NotImplementedException(); }

		// RVA: 0x4995C40 Offset: 0x4995C40 VA: 0x4995C40
		public Logger ChangeColor(Color col) { throw new System.NotImplementedException(); }

		// RVA: 0x4995D0C Offset: 0x4995D0C VA: 0x4995D0C
		public Logger ClearColor() { throw new System.NotImplementedException(); }

		[Conditional("CW_DEBUG")]
		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		// RVA: 0x4995D34 Offset: 0x4995D34 VA: 0x4995D34
		public void Log(object message) { throw new System.NotImplementedException(); }

		[Conditional("CW_DEBUG")]
		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		// RVA: 0x4996418 Offset: 0x4996418 VA: 0x4996418
		public void LogWarning(object message) { throw new System.NotImplementedException(); }

		[Conditional("CW_DEBUG")]
		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		// RVA: 0x4996424 Offset: 0x4996424 VA: 0x4996424
		public void LogError(object message) { throw new System.NotImplementedException(); }

		[Conditional("CW_DEBUG")]
		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		// RVA: 0x4996430 Offset: 0x4996430 VA: 0x4996430
		public void LogException(Exception exception) { throw new System.NotImplementedException(); }

		// RVA: 0x4995D40 Offset: 0x4995D40 VA: 0x4995D40
		private void Write(LogType level, object message) { throw new System.NotImplementedException(); }

		// RVA: 0x4996500 Offset: 0x4996500 VA: 0x4996500
		private Color ResolveColor(LogType level) { throw new System.NotImplementedException(); }

		// RVA: 0x4996610 Offset: 0x4996610 VA: 0x4996610
		private static string LevelLabel(LogType level) { throw new System.NotImplementedException(); }
	}

}
