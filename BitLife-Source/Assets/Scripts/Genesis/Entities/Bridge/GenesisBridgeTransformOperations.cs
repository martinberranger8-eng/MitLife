namespace Genesis.Entities.Bridge
{
	public static class GenesisBridgeTransformOperations // TypeDefIndex: 6728
	{
		// Fields
		public const string TransformedKey = "transformed";
		public const string TransformedAnimalKey = "transformed_animal";
		public const string TransformedBreedKey = "transformed_breed";
		public const string TransformedEmojiKey = "transformed_emoji";
		public const string TransformedColorKey = "transformed_color";
		public const string TransformedDangerKey = "transformed_danger";
		private const string TransformedValue = "1";
		private const string RevertedValue = "0";

		// Methods

		// RVA: 0x4650DDC Offset: 0x4650DDC VA: 0x4650DDC
		public static bool IsTransformed(GenesisPersonBridge bridge) { throw new System.NotImplementedException(); }


		// RVA: 0x4650E84 Offset: 0x4650E84 VA: 0x4650E84
		public static TransformReport TransformToAnimal(GenesisPersonBridge bridge, string animalName) { throw new System.NotImplementedException(); }


		// RVA: 0x4651928 Offset: 0x4651928 VA: 0x4651928
		public static GenesisBridgeWriteSurface.WriteResult Revert(GenesisPersonBridge bridge) { throw new System.NotImplementedException(); }


		// RVA: 0x4651384 Offset: 0x4651384 VA: 0x4651384
		private static DataPetType DrawPetTypeForAnimal(string animalName) { throw new System.NotImplementedException(); }


		// RVA: 0x46517DC Offset: 0x46517DC VA: 0x46517DC
		private static string ColoredEmojiFileName(DataPetType type, int colorIndex) { throw new System.NotImplementedException(); }


		// RVA: 0x4651AA0 Offset: 0x4651AA0 VA: 0x4651AA0
		public static string GetTransformedPortrait(GenesisPersonBridge bridge) { throw new System.NotImplementedException(); }

	}

}
