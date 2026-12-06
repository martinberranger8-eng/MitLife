namespace CandyBusiness.Confidence
{
	public sealed class ConfidenceClient : ScriptableObject // TypeDefIndex: 9318
	{
		// Fields
		[Tooltip("Environment name used to build the local snapshot cache filename (e.g. "bitlife-dev").")]
		public string clientName; // 0x18
		[SerializeField]
		private int[] secretObfuscated; // 0x20
		[Tooltip("Encrypt the local snapshot cache on disk.")]
		public bool localEncryption; // 0x28
		[Tooltip("Logging settings for Confidence: enabled, tag color, and optional dedicated file capture.")]
		public LoggerConfig loggerConfig; // 0x30
		private static ConfidenceClient s_active; // 0x0

		// Properties
		public static ConfidenceClient Active { get; }

		// Methods

		// RVA: 0x4AE63A4 Offset: 0x4AE63A4 VA: 0x4AE63A4
		public static ConfidenceClient get_Active() { throw new System.NotImplementedException(); }


		// RVA: 0x4AE63F0 Offset: 0x4AE63F0 VA: 0x4AE63F0
		public bool IsValid() { throw new System.NotImplementedException(); }


		// RVA: 0x4AE6410 Offset: 0x4AE6410 VA: 0x4AE6410
		public string GetSecret() { throw new System.NotImplementedException(); }


		// RVA: 0x4AE6560 Offset: 0x4AE6560 VA: 0x4AE6560
		public string GetPath() { throw new System.NotImplementedException(); }


		// RVA: 0x4AE6570 Offset: 0x4AE6570 VA: 0x4AE6570
		public static string MakePath(string name, bool encrypted) { throw new System.NotImplementedException(); }


		// RVA: 0x4AE66B0 Offset: 0x4AE66B0 VA: 0x4AE66B0
		private void OnEnable() { throw new System.NotImplementedException(); }


		// RVA: 0x4AE67FC Offset: 0x4AE67FC VA: 0x4AE67FC
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
