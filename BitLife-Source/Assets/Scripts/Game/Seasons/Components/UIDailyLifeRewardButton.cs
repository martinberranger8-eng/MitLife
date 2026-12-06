namespace Game.Seasons.Components
{
	[DisallowMultipleComponent]
	public sealed class UIDailyLifeRewardButton : MonoBehaviour // TypeDefIndex: 8661
	{
		// Fields
		private UIDarklyButton _button; // 0x20
		private UIDailyLifeRewardButton.ButtonState _normal; // 0x28
		private UIDailyLifeRewardButton.ButtonState _pressed; // 0x30
		private Sprite _currency; // 0x38
		private bool _rendered; // 0x40
		private bool _artApplied; // 0x41
		private Vector2 _nativeButtonSize; // 0x44
		private const float ClaimFontSize = 70;
		private const float LimitFontSize = 49;
		private const float ClaimIconSize = 89;
		private const float LimitIconSize = 55;
		private const int ClaimGap = 16;
		private const int LimitGap = 8;
		private const string LimitIconSpace = "<space=8><space=55><space=8>";

		// Properties
		public bool HasCustomLayout { get; }

		// Methods

		// RVA: 0x4A0FE74 Offset: 0x4A0FE74 VA: 0x4A0FE74
		public bool get_HasCustomLayout() { throw new System.NotImplementedException(); }


		// RVA: 0x4A0FE7C Offset: 0x4A0FE7C VA: 0x4A0FE7C
		public void Render(CandyButton button, DailyLifeCompletionStateModel state, bool showDailyProgress, bool canClaim, bool loading) { throw new System.NotImplementedException(); }


		// RVA: 0x4A10720 Offset: 0x4A10720 VA: 0x4A10720
		private void RenderState(UIDailyLifeRewardButton.ButtonState view, DailyLifeCompletionStateModel state, bool claim, bool progress, bool loading) { throw new System.NotImplementedException(); }


		// RVA: 0x4A10A7C Offset: 0x4A10A7C VA: 0x4A10A7C
		public void RecalculateLayout() { throw new System.NotImplementedException(); }


		// RVA: 0x4A10E0C Offset: 0x4A10E0C VA: 0x4A10E0C
		private void RecalculateLayout(UIDailyLifeRewardButton.ButtonState view) { throw new System.NotImplementedException(); }


		// RVA: 0x4A10AB8 Offset: 0x4A10AB8 VA: 0x4A10AB8
		private static void SetLabel(TextMeshProUGUI label, float fontSize, float y, Color color) { throw new System.NotImplementedException(); }


		// RVA: 0x4A10CC4 Offset: 0x4A10CC4 VA: 0x4A10CC4
		private void SetCurrencyLine(TextMeshProUGUI label, CandyImage icon, string prefix, string amount, float iconSize, float y) { throw new System.NotImplementedException(); }


		// RVA: 0x4A10BF8 Offset: 0x4A10BF8 VA: 0x4A10BF8
		private void SetTrailingCurrencyLine(TextMeshProUGUI label, CandyImage icon, string text, float iconSize, float y) { throw new System.NotImplementedException(); }


		// RVA: 0x4A11158 Offset: 0x4A11158 VA: 0x4A11158
		private void SetCurrencyIcon(CandyImage icon, float iconSize, float x, float y) { throw new System.NotImplementedException(); }


		// RVA: 0x4A11270 Offset: 0x4A11270 VA: 0x4A11270
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
