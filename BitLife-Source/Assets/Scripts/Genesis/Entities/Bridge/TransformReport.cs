namespace Genesis.Entities.Bridge
{
	public sealed class TransformReport // TypeDefIndex: 6723
	{
		// Fields
		public GenesisBridgeWriteSurface.WriteResult Result; // 0x10
		public string Animal; // 0x20
		public string Breed; // 0x28
		public string Emoji; // 0x30
		public string Color; // 0x38

		// Properties
		public bool Succeeded { get; }

		// Methods

		// RVA: 0x4650D4C Offset: 0x4650D4C VA: 0x4650D4C
		public bool get_Succeeded() { throw new System.NotImplementedException(); }


		// RVA: 0x4650D5C Offset: 0x4650D5C VA: 0x4650D5C
		public static TransformReport Fail(GenesisBridgeWriteSurface.WriteStatus status, string reason) { throw new System.NotImplementedException(); }


		// RVA: 0x4650DD4 Offset: 0x4650DD4 VA: 0x4650DD4
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
