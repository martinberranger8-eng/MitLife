namespace Genesis.Entities.Bridge
{
	public static class GenesisBridgeMaterializeOperations // TypeDefIndex: 6706
	{
		// Fields
		private const int GiftCarMinCoolScore = 4;

		// Methods

		// RVA: 0x46454BC Offset: 0x46454BC VA: 0x46454BC
		public static MaterializeReport MaterializeVehicleForHero(SimHero hero) { throw new System.NotImplementedException(); }


		// RVA: 0x4645970 Offset: 0x4645970 VA: 0x4645970
		public static MaterializeReport MaterializeSpell23VehicleForHero(SimHero hero, int subtype) { throw new System.NotImplementedException(); }


		// RVA: 0x4645ED0 Offset: 0x4645ED0 VA: 0x4645ED0
		public static MaterializeReport MaterializeSpell23VehicleForNpc(GenesisPersonBridge bridge, int subtype) { throw new System.NotImplementedException(); }


		// RVA: 0x4645BA4 Offset: 0x4645BA4 VA: 0x4645BA4
		private static bool TryBuildSpell23Vehicle(int subtype, out object asset, out MaterializeReport report) { throw new System.NotImplementedException(); }


		// RVA: 0x4646450 Offset: 0x4646450 VA: 0x4646450
		public static MaterializeReport MaterializeHouseForHero(SimHero hero) { throw new System.NotImplementedException(); }


		// RVA: 0x46469D8 Offset: 0x46469D8 VA: 0x46469D8
		public static MaterializeReport MaterializeSpell23HouseForHero(SimHero hero) { throw new System.NotImplementedException(); }


		// RVA: 0x4646D70 Offset: 0x4646D70 VA: 0x4646D70
		public static MaterializeReport MaterializeSpell23HouseForNpc(GenesisPersonBridge bridge) { throw new System.NotImplementedException(); }


		// RVA: 0x4646BD8 Offset: 0x4646BD8 VA: 0x4646BD8
		private static bool TryBuildSpell23House(SimPlace place, out SimHouse house, out MaterializeReport report) { throw new System.NotImplementedException(); }


		// RVA: 0x4646FC4 Offset: 0x4646FC4 VA: 0x4646FC4
		public static MaterializeReport MaterializeVehicleForNpc(GenesisPersonBridge bridge) { throw new System.NotImplementedException(); }


		// RVA: 0x464712C Offset: 0x464712C VA: 0x464712C
		public static MaterializeReport MaterializeHouseForNpc(GenesisPersonBridge bridge) { throw new System.NotImplementedException(); }


		// RVA: 0x4645624 Offset: 0x4645624 VA: 0x4645624
		private static SimCar BuildGiftCar() { throw new System.NotImplementedException(); }


		// RVA: 0x464663C Offset: 0x464663C VA: 0x464663C
		private static SimHouse BuildGiftHouse(SimPlace place) { throw new System.NotImplementedException(); }


		// RVA: 0x46456F4 Offset: 0x46456F4 VA: 0x46456F4
		private static bool TryComputeVehicleFields(SimCar car, out MaterializeReport report) { throw new System.NotImplementedException(); }


		// RVA: 0x4646120 Offset: 0x4646120 VA: 0x4646120
		private static bool TryComputeVehicleFields(SimWatercraft boat, out MaterializeReport report) { throw new System.NotImplementedException(); }


		// RVA: 0x46462C4 Offset: 0x46462C4 VA: 0x46462C4
		private static bool TryComputeVehicleFields(SimAircraft aircraft, out MaterializeReport report) { throw new System.NotImplementedException(); }


		// RVA: 0x4647354 Offset: 0x4647354 VA: 0x4647354
		private static bool ValidateVehicleFields(ref MaterializeReport report) { throw new System.NotImplementedException(); }


		// RVA: 0x46466FC Offset: 0x46466FC VA: 0x46466FC
		private static bool TryComputeHouseFields(SimHouse house, out MaterializeReport report) { throw new System.NotImplementedException(); }


		// RVA: 0x464734C Offset: 0x464734C VA: 0x464734C
		private static bool IsEmpty(string value) { throw new System.NotImplementedException(); }

	}

}
