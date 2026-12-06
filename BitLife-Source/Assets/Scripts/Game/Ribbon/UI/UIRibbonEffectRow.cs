namespace Game.Ribbon.UI
{
	public class UIRibbonEffectRow : MonoBehaviour // TypeDefIndex: 8844
	{
		// Fields
		private static readonly Color REACHED_TOP; // 0x0
		private static readonly Color REACHED_BOTTOM; // 0x10
		private static readonly Color NEW_TOP; // 0x20
		private static readonly Color NEW_BOTTOM; // 0x30
		private static readonly Color LOCKED_TOP; // 0x40
		private static readonly Color LOCKED_BOTTOM; // 0x50
		private static readonly Color LINE_REACHED_COLOR; // 0x60
		private static readonly Color LINE_LOCKED_COLOR; // 0x70
		private static readonly Color TAG_COLOR; // 0x80
		private static readonly Color RARE_TAG_COLOR; // 0x90
		private static readonly Color RARE_OUTLINE_COLOR; // 0xA0
		private static readonly Color CARD_COLOR; // 0xB0
		private static readonly Color TAG_TEXT_COLOR; // 0xC0
		private static readonly Color RARE_TAG_TEXT_COLOR; // 0xD0
		[SerializeField]
		private Image node; // 0x20
		[SerializeField]
		private UIVerticalGradient nodeGradient; // 0x28
		[SerializeField]
		private GameObject check; // 0x30
		[SerializeField]
		private CandyText newLabelText; // 0x38
		[SerializeField]
		private GameObject lockedDot; // 0x40
		[SerializeField]
		private Image lineTop; // 0x48
		[SerializeField]
		private Image lineBottom; // 0x50
		[SerializeField]
		private CandyText levelText; // 0x58
		[SerializeField]
		private CandyText effectText; // 0x60
		[SerializeField]
		private Image tagOutline; // 0x68
		[SerializeField]
		private Image tagFill; // 0x70
		[SerializeField]
		private Image cardOutline; // 0x78
		[SerializeField]
		private Image cardFill; // 0x80
		[CompilerGenerated]
		private int <Level>k__BackingField; // 0x88

		// Properties
		public int Level { get; set; }

		// Methods

		[CompilerGenerated]
		// RVA: 0x4A5E23C Offset: 0x4A5E23C VA: 0x4A5E23C
		public int get_Level() { throw new System.NotImplementedException(); }


		[CompilerGenerated]
		// RVA: 0x4A5E244 Offset: 0x4A5E244 VA: 0x4A5E244
		private void set_Level(int value) { throw new System.NotImplementedException(); }


		// RVA: 0x4A5E24C Offset: 0x4A5E24C VA: 0x4A5E24C
		public void Setup(RibbonEffect effect, RibbonEffectRowState state, bool isFirst, bool isLast, bool nextReached) { throw new System.NotImplementedException(); }


		// RVA: 0x4A5E8F8 Offset: 0x4A5E8F8 VA: 0x4A5E8F8
		private void SetRarity(bool rare) { throw new System.NotImplementedException(); }


		// RVA: 0x4A5E7A0 Offset: 0x4A5E7A0 VA: 0x4A5E7A0
		private static void SetLine(Image line, bool visible, bool reached) { throw new System.NotImplementedException(); }


		// RVA: 0x4A5ECDC Offset: 0x4A5ECDC VA: 0x4A5ECDC
		public static RibbonEffectRowState GetState(int level, int currentLevel, int seenLevel) { throw new System.NotImplementedException(); }


		// RVA: 0x4A5ECF4 Offset: 0x4A5ECF4 VA: 0x4A5ECF4
		public void .ctor() { throw new System.NotImplementedException(); }

		// RVA: 0x4A5ECFC Offset: 0x4A5ECFC VA: 0x4A5ECFC
		private static void .cctor() { throw new System.NotImplementedException(); }
	}

}
