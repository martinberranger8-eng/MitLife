namespace Game.Ribbon
{
	public sealed class RibbonTranslationService : Service<RibbonTranslationService> // TypeDefIndex: 8815
	{
		// Fields
		public const string DomainName = "ribbon";
		private static readonly Regex StyledChainRegex; // 0x0

		// Methods

		// RVA: 0x4A51298 Offset: 0x4A51298 VA: 0x4A51298 Slot: 4
		public override IEnumerator Start(Action<bool> onComplete) { throw new System.NotImplementedException(); }

		// RVA: 0x4A51334 Offset: 0x4A51334 VA: 0x4A51334
		private void CheckDomainTranslations(List<TranslationEntry> entries) { throw new System.NotImplementedException(); }

		// RVA: 0x4A51338 Offset: 0x4A51338 VA: 0x4A51338 Slot: 5
		public override IEnumerator Stop() { throw new System.NotImplementedException(); }

		// RVA: 0x4A3BDF4 Offset: 0x4A3BDF4 VA: 0x4A3BDF4
		public static void LoadDomain() { throw new System.NotImplementedException(); }

		// RVA: 0x4A513C0 Offset: 0x4A513C0 VA: 0x4A513C0
		public static void TranslateConfigTexts(List<TranslationEntry> entries) { throw new System.NotImplementedException(); }

		// RVA: 0x4A51B58 Offset: 0x4A51B58 VA: 0x4A51B58
		public static List<TranslationEntry> CollectConfigTexts() { throw new System.NotImplementedException(); }

		// RVA: 0x4A51890 Offset: 0x4A51890 VA: 0x4A51890
		public static string ReplaceStyledTags(string text, out Dictionary<string, string> tags) { throw new System.NotImplementedException(); }

		// RVA: 0x4A5214C Offset: 0x4A5214C VA: 0x4A5214C
		public static string RestoreStyledTags(string text, Dictionary<string, string> tags) { throw new System.NotImplementedException(); }

		// RVA: 0x4A519F8 Offset: 0x4A519F8 VA: 0x4A519F8
		private static bool TryRestoreStyledTags(string taggedTranslation, Dictionary<string, string> tags, out string restored) { throw new System.NotImplementedException(); }

		// RVA: 0x4A52300 Offset: 0x4A52300 VA: 0x4A52300
		private static void OnLanguageChanged(string language) { throw new System.NotImplementedException(); }

		// RVA: 0x4A3C94C Offset: 0x4A3C94C VA: 0x4A3C94C
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4A523E4 Offset: 0x4A523E4 VA: 0x4A523E4
		private static void .cctor() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4A51FE8 Offset: 0x4A51FE8 VA: 0x4A51FE8
		internal static void <CollectConfigTexts>g__Add|6_0(string text, ref RibbonTranslationService.<>c__DisplayClass6_0 ) { throw new System.NotImplementedException(); }
	}

}
