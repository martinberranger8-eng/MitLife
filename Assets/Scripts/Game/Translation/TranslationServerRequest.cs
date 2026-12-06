namespace Game.Translation
{
	public class TranslationServerRequest // TypeDefIndex: 8428
	{
		// Fields
		[JsonProperty("sourceLang")]
		public string SourceLang; // 0x10
		[JsonProperty("targetLang")]
		public string TargetLang; // 0x18
		[JsonProperty("entries")]
		public TranslationServerEntry[] Entries; // 0x20
		[JsonProperty("heroGender")]
		public string HeroGender; // 0x28
		[JsonProperty("npcGender")]
		public string NpcGender; // 0x30

		// Methods

		// RVA: 0x4998A14 Offset: 0x4998A14 VA: 0x4998A14
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
