namespace BitLife.UI.Containers
{
	public class UIStats : MonoBehaviour // TypeDefIndex: 7301
	{
		// Fields
		private const float DefaultPreferredHeight = 420;
		private const float StatsBarGraphsOffsetDefault = -10;
		private const float StatsBarGraphsOffsetExtra = -20;
		[SerializeField]
		private UIManager gameManager; // 0x20
		[SerializeField]
		private UIScenarioManager scenarioManager; // 0x28
		[SerializeField]
		private Transform statsBarGraphsParent; // 0x30
		[SerializeField]
		private GameObject dataBlockPrefab; // 0x38
		[SerializeField]
		private ConstraintScaleBgUI scaleBgUI; // 0x40
		[SerializeField]
		private GameObject lifeEventOverlayParent; // 0x48
		[SerializeField]
		private CandyImage prison; // 0x50
		[SerializeField]
		private CandyImage politics; // 0x58
		[SerializeField]
		private CandyImage sports; // 0x60
		[SerializeField]
		private CandyImage streetHustler; // 0x68
		[SerializeField]
		private CandyImage royalty; // 0x70
		[SerializeField]
		private CandyImage fame; // 0x78
		[SerializeField]
		private CandyImage music; // 0x80
		[SerializeField]
		private CandyImage mafia; // 0x88
		[SerializeField]
		private CandyImage actor; // 0x90
		[SerializeField]
		private CandyImage business; // 0x98
		[SerializeField]
		private CandyImage astronaut; // 0xA0
		[SerializeField]
		private CandyImage dealer; // 0xA8
		[SerializeField]
		private CandyImage vampire; // 0xB0
		[SerializeField]
		private GameObject themeOverlayParent; // 0xB8
		[SerializeField]
		private CandyImage bgOverlay; // 0xC0
		private UIStatsBarGraphs statsBarGraphs; // 0xC8
		private StatType statType; // 0xD0
		private int numBars; // 0xD4
		private string presentationSignature; // 0xD8

		// Methods

		// RVA: 0x48850E0 Offset: 0x48850E0 VA: 0x48850E0
		private void Awake() { throw new System.NotImplementedException(); }


		// RVA: 0x48851D4 Offset: 0x48851D4 VA: 0x48851D4
		public void Init() { throw new System.NotImplementedException(); }


		// RVA: 0x4885204 Offset: 0x4885204 VA: 0x4885204
		private void LoadLifeEventThemes() { throw new System.NotImplementedException(); }


		// RVA: 0x4885490 Offset: 0x4885490 VA: 0x4885490
		public void SetLifeEventTheme(LIFE_EVENT_THEME_NAME lifeEventTheme) { throw new System.NotImplementedException(); }


		// RVA: 0x4885950 Offset: 0x4885950 VA: 0x4885950
		public bool IsOnTablet() { throw new System.NotImplementedException(); }


		// RVA: 0x488596C Offset: 0x488596C VA: 0x488596C
		public void SetToGrayScale() { throw new System.NotImplementedException(); }


		// RVA: 0x4885A24 Offset: 0x4885A24 VA: 0x4885A24
		public void ShowBoost(int attribute, ScenarioBoost boostScenario) { throw new System.NotImplementedException(); }


		// RVA: 0x4885AF8 Offset: 0x4885AF8 VA: 0x4885AF8
		public void HideBoosts() { throw new System.NotImplementedException(); }


		// RVA: 0x4885BB0 Offset: 0x4885BB0 VA: 0x4885BB0
		public void RemoveBoosts() { throw new System.NotImplementedException(); }


		// RVA: 0x4885C68 Offset: 0x4885C68 VA: 0x4885C68
		public void UpdateStatsForThemeAnd5thBar() { throw new System.NotImplementedException(); }


		// RVA: 0x4885CA0 Offset: 0x4885CA0 VA: 0x4885CA0
		public void UpdateStats() { throw new System.NotImplementedException(); }


		// RVA: 0x4885EE8 Offset: 0x4885EE8 VA: 0x4885EE8
		private void CreateBarGraphs(UIStatsBarGraphsOptions options) { throw new System.NotImplementedException(); }


		// RVA: 0x4885848 Offset: 0x4885848 VA: 0x4885848
		private void LoadSkinThemes() { throw new System.NotImplementedException(); }


		// RVA: 0x488660C Offset: 0x488660C VA: 0x488660C
		public void TranslateBars() { throw new System.NotImplementedException(); }


		// RVA: 0x4886628 Offset: 0x4886628 VA: 0x4886628
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
