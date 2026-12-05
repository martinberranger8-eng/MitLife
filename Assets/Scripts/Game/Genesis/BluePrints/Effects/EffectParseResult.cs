namespace Game.Genesis.BluePrints.Effects
{
	public sealed class EffectParseResult // TypeDefIndex: 8346
	{
		// Fields
		[CompilerGenerated]
		private bool <Succeeded>k__BackingField; // 0x10
		[CompilerGenerated]
		private string <FailureReason>k__BackingField; // 0x18
		[CompilerGenerated]
		private string <OffendingToken>k__BackingField; // 0x20
		[CompilerGenerated]
		private IReadOnlyList<EffectToken> <Tokens>k__BackingField; // 0x28

		// Properties
		public bool Succeeded { get; set; }
		public string FailureReason { get; set; }
		public string OffendingToken { get; set; }
		public IReadOnlyList<EffectToken> Tokens { get; set; }
		public bool AllExecutableHere { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4972CC0 Offset: 0x4972CC0 VA: 0x4972CC0
		public bool get_Succeeded() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4972CC8 Offset: 0x4972CC8 VA: 0x4972CC8
		private void set_Succeeded(bool value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4972CD0 Offset: 0x4972CD0 VA: 0x4972CD0
		public string get_FailureReason() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4972CD8 Offset: 0x4972CD8 VA: 0x4972CD8
		private void set_FailureReason(string value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4972CE0 Offset: 0x4972CE0 VA: 0x4972CE0
		public string get_OffendingToken() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4972CE8 Offset: 0x4972CE8 VA: 0x4972CE8
		private void set_OffendingToken(string value) { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4972CF0 Offset: 0x4972CF0 VA: 0x4972CF0
		public IReadOnlyList<EffectToken> get_Tokens() { throw new System.NotImplementedException(); }

		[CompilerGenerated]
		// RVA: 0x4972CF8 Offset: 0x4972CF8 VA: 0x4972CF8
		private void set_Tokens(IReadOnlyList<EffectToken> value) { throw new System.NotImplementedException(); }

		// RVA: 0x4972D00 Offset: 0x4972D00 VA: 0x4972D00
		private void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4972D08 Offset: 0x4972D08 VA: 0x4972D08
		public static EffectParseResult Ok(IReadOnlyList<EffectToken> tokens) { throw new System.NotImplementedException(); }

		// RVA: 0x4972DD8 Offset: 0x4972DD8 VA: 0x4972DD8
		public static EffectParseResult Fail(string offendingToken, string reason) { throw new System.NotImplementedException(); }

		// RVA: 0x4972E90 Offset: 0x4972E90 VA: 0x4972E90
		public bool get_AllExecutableHere() { throw new System.NotImplementedException(); }

		// RVA: 0x4973180 Offset: 0x4973180 VA: 0x4973180
		public EffectToken FirstNonExecutable() { throw new System.NotImplementedException(); }
	}

}
