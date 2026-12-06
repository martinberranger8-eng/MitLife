namespace Game.Genesis.BluePrints.Effects
{
	public sealed class EffectResultRecord // TypeDefIndex: 8347
	{
		// Fields
		public string Disease; // 0x10
		public string Addiction; // 0x18
		public string Sexuality; // 0x20
		public string AssetKind; // 0x28
		public string VehicleType; // 0x30
		public string VehicleImage; // 0x38
		public string VehicleString; // 0x40
		public string VehicleValue; // 0x48
		public string VehicleExpense; // 0x50
		public string HouseAddress; // 0x58
		public string HouseSize; // 0x60
		public string HouseString; // 0x68
		public string HouseValue; // 0x70
		public string HouseExpense; // 0x78
		public string ExFullName; // 0x80
		public string ExFirstName; // 0x88
		public string TransformAnimal; // 0x90
		public string TransformBreed; // 0x98
		public string TransformEmoji; // 0xA0
		public string TransformColor; // 0xA8
		public int MemberCount; // 0xB0
		public const string DiseaseKey = "effect_result_disease";
		public const string AddictionKey = "effect_result_addiction";
		public const string SexualityKey = "effect_result_sexuality";
		public const string AssetKindKey = "effect_result_asset_kind";
		public const string VehicleTypeKey = "effect_result_vehicle_type";
		public const string VehicleImageKey = "effect_result_vehicle_image";
		public const string VehicleStringKey = "effect_result_vehicle_string";
		public const string VehicleValueKey = "effect_result_vehicle_value";
		public const string VehicleExpenseKey = "effect_result_vehicle_expense";
		public const string HouseAddressKey = "effect_result_house_address";
		public const string HouseSizeKey = "effect_result_house_size";
		public const string HouseStringKey = "effect_result_house_string";
		public const string HouseValueKey = "effect_result_house_value";
		public const string HouseExpenseKey = "effect_result_house_expense";
		public const string MemberCountKey = "effect_result_member_count";
		public const string ExFullNameKey = "effect_result_ex_full_name";
		public const string ExFirstNameKey = "effect_result_ex_first_name";
		public const string TransformAnimalKey = "effect_result_transform_animal";
		public const string TransformBreedKey = "effect_result_transform_breed";
		public const string TransformEmojiKey = "effect_result_transform_emoji";
		public const string TransformColorKey = "effect_result_transform_color";

		// Properties
		public bool HasAny { get; }

		// Methods

		// RVA: 0x4973470 Offset: 0x4973470 VA: 0x4973470
		public bool get_HasAny() { throw new System.NotImplementedException(); }


		// RVA: 0x49735C4 Offset: 0x49735C4 VA: 0x49735C4
		public void WriteToMemory(GenesisMemory memory) { throw new System.NotImplementedException(); }


		// RVA: 0x49739C0 Offset: 0x49739C0 VA: 0x49739C0
		private static void WriteIfSet(GenesisMemory memory, string key, string value) { throw new System.NotImplementedException(); }


		// RVA: 0x49739E0 Offset: 0x49739E0 VA: 0x49739E0
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
