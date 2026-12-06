namespace CandyBusiness.Confidence.Variants
{
	public abstract class JsonConfigVariant : ConfidenceVariant // TypeDefIndex: 9376
	{
		// Fields
		[CompilerGenerated]
		private readonly ConfidenceFlag <Flag>k__BackingField; // 0x20
		protected readonly JsonConfigVariant.PropertySet _properties; // 0x28
		private readonly Dictionary<string, string> _confidenceKeys; // 0x30

		// Properties
		public override ConfidenceFlag Flag { get; }
		public IEnumerable<string> PropertyNames { get; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4B1F720 Offset: 0x4B1F720 VA: 0x4B1F720 Slot: 5
		public override ConfidenceFlag get_Flag() { throw new System.NotImplementedException(); }

		// RVA: 0x4B1F728 Offset: 0x4B1F728 VA: 0x4B1F728
		public IEnumerable<string> get_PropertyNames() { throw new System.NotImplementedException(); }

		// RVA: 0x4B1F784 Offset: 0x4B1F784 VA: 0x4B1F784
		protected void .ctor(ConfidenceFlag flag, string[] propertyNames) { throw new System.NotImplementedException(); }

		// RVA: 0x4B1F790 Offset: 0x4B1F790 VA: 0x4B1F790
		protected void .ctor(ConfidenceFlag flag, string section, IEnumerable<string> propertyNames) { throw new System.NotImplementedException(); }

		// RVA: 0x4B1FCE8 Offset: 0x4B1FCE8 VA: 0x4B1FCE8
		public bool HasProperty(string propertyName) { throw new System.NotImplementedException(); }

		// RVA: 0x4B1FD54 Offset: 0x4B1FD54 VA: 0x4B1FD54
		public string GetConfidenceKey(string propertyName) { throw new System.NotImplementedException(); }

		// RVA: 0x4B1FDD8 Offset: 0x4B1FDD8 VA: 0x4B1FDD8
		public string GetJson(string propertyName) { throw new System.NotImplementedException(); }
	}

}
