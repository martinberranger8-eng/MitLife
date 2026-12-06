namespace Game.Util.Debugging
{
	[Serializable]
	public class LoggerConfig // TypeDefIndex: 8420
	{
		// Fields
		[Tooltip("When false, the logger drops every message (console and file).")]
		public bool enabled; // 0x10
		[Tooltip("Override the per-level default colors (yellow warnings, red errors) with 'Color'.")]
		public bool overrideColor; // 0x11
		[Tooltip("Tag color used for this logger's console output (applied only when 'Override Color' is on).")]
		public Color color; // 0x14
		[Tooltip("Also mirror this logger's lines into a dedicated file in persistentDataPath.")]
		public bool logToFile; // 0x24
		[Tooltip("Dedicated file name (used only when 'Log To File' is enabled). Empty routes to the shared log.")]
		public string fileName; // 0x28

		// Methods

		// RVA: 0x4997EB0 Offset: 0x4997EB0 VA: 0x4997EB0
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
