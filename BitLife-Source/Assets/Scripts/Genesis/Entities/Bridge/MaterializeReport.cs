namespace Genesis.Entities.Bridge
{
	public sealed class MaterializeReport // TypeDefIndex: 6705
	{
		// Fields
		public GenesisBridgeWriteSurface.WriteResult Result; // 0x10
		public string AssetKind; // 0x20
		public string VehicleType; // 0x28
		public string VehicleImage; // 0x30
		public string VehicleString; // 0x38
		public string VehicleValue; // 0x40
		public string VehicleExpense; // 0x48
		public string HouseAddress; // 0x50
		public string HouseSize; // 0x58
		public string HouseString; // 0x60
		public string HouseValue; // 0x68
		public string HouseExpense; // 0x70

		// Properties
		public bool Succeeded { get; }

		// Methods

		// RVA: 0x4645410 Offset: 0x4645410 VA: 0x4645410
		public bool get_Succeeded() { throw new System.NotImplementedException(); }


		// RVA: 0x464541C Offset: 0x464541C VA: 0x464541C
		public static MaterializeReport Fail(GenesisBridgeWriteSurface.WriteStatus status, string reason) { throw new System.NotImplementedException(); }


		// RVA: 0x46454B4 Offset: 0x46454B4 VA: 0x46454B4
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
