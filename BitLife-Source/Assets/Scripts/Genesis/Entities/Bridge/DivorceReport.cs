namespace Genesis.Entities.Bridge
{
	public sealed class DivorceReport // TypeDefIndex: 6698
	{
		// Fields
		public GenesisBridgeWriteSurface.WriteResult Result; // 0x10
		public string ExFullName; // 0x20
		public string ExFirstName; // 0x28

		// Properties
		public bool Succeeded { get; }

		// Methods

		// RVA: 0x4643D28 Offset: 0x4643D28 VA: 0x4643D28
		public bool get_Succeeded() { throw new System.NotImplementedException(); }


		// RVA: 0x4643D34 Offset: 0x4643D34 VA: 0x4643D34
		public static DivorceReport Fail(GenesisBridgeWriteSurface.WriteStatus status, string reason) { throw new System.NotImplementedException(); }


		// RVA: 0x4643DCC Offset: 0x4643DCC VA: 0x4643DCC
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
