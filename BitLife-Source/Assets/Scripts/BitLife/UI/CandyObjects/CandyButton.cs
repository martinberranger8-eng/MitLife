namespace BitLife.UI.CandyObjects
{
	[RequireComponent(typeof(RectTransform))]
	[RequireComponent(typeof(Image))]
	public class CandyButton : MonoBehaviour, IguiObject, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IDragHandler, IBeginDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler // TypeDefIndex: 7074
	{
		// Fields
		[SerializeField]
		private Material shadeMat; // 0x20
		[SerializeField]
		private RectTransform rect; // 0x28
		[SerializeField]
		private Image image; // 0x30
		[SerializeField]
		private GameObject displayObjectPressed; // 0x38
		private GameObject displayObjectNormal; // 0x40
		public AccessibleCandyButton uapButton; // 0x48
		[SerializeField]
		private CandyImage singleCandyImageDisplayObject; // 0x50
		[SerializeField]
		private CandyImage singleCandyImageDisplayObjectPressed; // 0x58
		[SerializeField]
		private CandyImage singleCandyImageFrameDisplayObject; // 0x60
		[SerializeField]
		private CandyImage singleCandyImageFrameDisplayObjectPressed; // 0x68
		[SerializeField]
		private CandyText singleCandyTextDisplayObject; // 0x70
		[SerializeField]
		private CandyText singleCandyTextDisplayObjectPressed; // 0x78
		[SerializeField]
		private UIRibbonPill ribbonPill; // 0x80
		private int choiceIndex; // 0x88
		public SOUND sound; // 0x8C
		public SOUND disabledSound; // 0x90
		[SerializeField]
		private bool ignoreNoDelegateWarning; // 0x94
		private bool disabled; // 0x95
		[SerializeField]
		private ScrollRect parentScrollRect; // 0x98
		private Action onPointerDownMethod; // 0xA0
		private Action onClickMethod; // 0xA8
		private UnityAction<int> onClickMethodIndexed; // 0xB0
		private CandyButton.ScenarioDelegate onClickMethodScenario; // 0xB8
		private CandyButton.ListDelegate onClickMethodList; // 0xC0
		private Scenario onClickScenario; // 0xC8
		private List onClickList; // 0xD0
		private bool amIPressed; // 0xD8
		private float _lastClickTime; // 0xDC
		private const float CLICK_COOLDOWN = 0.3;
		private const float PILL_GAP = 24;
		private TextMeshProUGUI pillTitle; // 0xE0
		private Vector4 pillTitleLayout; // 0xE8

		// Properties
		public Image Image { get; set; }
		public GameObject DisplayObjectPressed { get; }
		public GameObject DisplayObjectNormal { get; }
		public bool Disabled { get; set; }

		// Methods

		// RVA: 0x47D8BA4 Offset: 0x47D8BA4 VA: 0x47D8BA4
		public Image get_Image() { throw new System.NotImplementedException(); }


		// RVA: 0x47D8BAC Offset: 0x47D8BAC VA: 0x47D8BAC
		public void set_Image(Image value) { throw new System.NotImplementedException(); }


		// RVA: 0x47D8BB4 Offset: 0x47D8BB4 VA: 0x47D8BB4
		public GameObject get_DisplayObjectPressed() { throw new System.NotImplementedException(); }


		// RVA: 0x47D8BBC Offset: 0x47D8BBC VA: 0x47D8BBC
		public GameObject get_DisplayObjectNormal() { throw new System.NotImplementedException(); }


		// RVA: 0x47D8BC4 Offset: 0x47D8BC4 VA: 0x47D8BC4
		public bool get_Disabled() { throw new System.NotImplementedException(); }


		// RVA: 0x47D8BCC Offset: 0x47D8BCC VA: 0x47D8BCC
		public void set_Disabled(bool value) { throw new System.NotImplementedException(); }


		// RVA: 0x47D8C6C Offset: 0x47D8C6C VA: 0x47D8C6C
		private void ToggleUAPHelpText() { throw new System.NotImplementedException(); }


		// RVA: 0x47D8DE4 Offset: 0x47D8DE4 VA: 0x47D8DE4 Slot: 5
		public void Constructor(IguiOptions boxedOptions) { throw new System.NotImplementedException(); }


		// RVA: 0x47D95D8 Offset: 0x47D95D8 VA: 0x47D95D8
		public void SetSound(SOUND sound) { throw new System.NotImplementedException(); }


		// RVA: 0x47D95E0 Offset: 0x47D95E0 VA: 0x47D95E0
		public void SetOnPointerDownDelegateMethod(Action delegateMethod) { throw new System.NotImplementedException(); }


		// RVA: 0x47D95E8 Offset: 0x47D95E8 VA: 0x47D95E8
		public void SetDisabledSound(SOUND sound) { throw new System.NotImplementedException(); }


		// RVA: 0x47D95F0 Offset: 0x47D95F0 VA: 0x47D95F0 Slot: 8
		public void OnPointerDown(PointerEventData eventData) { throw new System.NotImplementedException(); }


		// RVA: 0x47D9F18 Offset: 0x47D9F18 VA: 0x47D9F18 Slot: 9
		public void OnPointerUp(PointerEventData eventData) { throw new System.NotImplementedException(); }


		// RVA: 0x47DA194 Offset: 0x47DA194 VA: 0x47DA194 Slot: 13
		public void OnPointerEnter(PointerEventData eventData) { throw new System.NotImplementedException(); }


		// RVA: 0x47DA198 Offset: 0x47DA198 VA: 0x47DA198 Slot: 14
		public void OnPointerExit(PointerEventData eventData) { throw new System.NotImplementedException(); }


		// RVA: 0x47DA0A8 Offset: 0x47DA0A8 VA: 0x47DA0A8
		private IEnumerator ClickLogic() { throw new System.NotImplementedException(); }


		// RVA: 0x47D984C Offset: 0x47D984C VA: 0x47D984C
		private void TrackFirebaseClick(Exception e) { throw new System.NotImplementedException(); }


		// RVA: 0x47DA11C Offset: 0x47DA11C VA: 0x47DA11C
		private IEnumerator PassOnClickEvent(PointerEventData eventData) { throw new System.NotImplementedException(); }


		// RVA: 0x47DA21C Offset: 0x47DA21C VA: 0x47DA21C
		private IEnumerator PassOnBeginDragEvent(PointerEventData eventData) { throw new System.NotImplementedException(); }


		// RVA: 0x47DA294 Offset: 0x47DA294 VA: 0x47DA294 Slot: 10
		public void OnDrag(PointerEventData eventData) { throw new System.NotImplementedException(); }


		// RVA: 0x47DA39C Offset: 0x47DA39C VA: 0x47DA39C Slot: 12
		public void OnEndDrag(PointerEventData eventData) { throw new System.NotImplementedException(); }


		// RVA: 0x47DA4A4 Offset: 0x47DA4A4 VA: 0x47DA4A4 Slot: 11
		public void OnBeginDrag(PointerEventData eventData) { throw new System.NotImplementedException(); }


		// RVA: 0x47DA5E4 Offset: 0x47DA5E4 VA: 0x47DA5E4
		public void OnClick() { throw new System.NotImplementedException(); }


		// RVA: 0x47DA790 Offset: 0x47DA790 VA: 0x47DA790
		public string GetSingleCandyTextString() { throw new System.NotImplementedException(); }


		// RVA: 0x47DA868 Offset: 0x47DA868 VA: 0x47DA868
		public float GetPosOfSingleCandyTextRightEdge() { throw new System.NotImplementedException(); }


		// RVA: 0x47DA884 Offset: 0x47DA884 VA: 0x47DA884
		public GameObject GetSingleCandyTextGameObject() { throw new System.NotImplementedException(); }


		// RVA: 0x47DA940 Offset: 0x47DA940 VA: 0x47DA940
		public GameObject GetSingleCandyImage() { throw new System.NotImplementedException(); }


		// RVA: 0x47DA95C Offset: 0x47DA95C VA: 0x47DA95C
		public void SetScrollParent(ScrollRect scroller) { throw new System.NotImplementedException(); }


		// RVA: 0x47DA964 Offset: 0x47DA964 VA: 0x47DA964
		public void SetOnClickScenario(Scenario scenario) { throw new System.NotImplementedException(); }


		// RVA: 0x47DA96C Offset: 0x47DA96C VA: 0x47DA96C
		public void SetOnClickList(List list) { throw new System.NotImplementedException(); }


		// RVA: 0x47DA974 Offset: 0x47DA974 VA: 0x47DA974
		public void SetSingleCandyImageAlphaThreshold(float value) { throw new System.NotImplementedException(); }


		// RVA: 0x47DA9C0 Offset: 0x47DA9C0 VA: 0x47DA9C0
		public void SetSingleCandyImage(Texture2D texture, Vector4 border, float pixelsPerUnitMultiplier = 1) { throw new System.NotImplementedException(); }

		// RVA: 0x47DAD30 Offset: 0x47DAD30 VA: 0x47DAD30
		public void SetSingleCandyImagePixelsPerUnitMultiplier(float multiplier) { throw new System.NotImplementedException(); }


		// RVA: 0x47DABF0 Offset: 0x47DABF0 VA: 0x47DABF0
		public void SetSingleCandyImage(Texture2D texture) { throw new System.NotImplementedException(); }


		// RVA: 0x47DAE90 Offset: 0x47DAE90 VA: 0x47DAE90
		public void SetSingleCandyImageColor(Color color) { throw new System.NotImplementedException(); }


		// RVA: 0x47DAFEC Offset: 0x47DAFEC VA: 0x47DAFEC
		public void SetSingleCandyImageFrameColor(Color color) { throw new System.NotImplementedException(); }


		// RVA: 0x47DB148 Offset: 0x47DB148 VA: 0x47DB148
		public void SetSingleCandyTextText(string text, int fontType = -1) { throw new System.NotImplementedException(); }

		// RVA: 0x47DB2A0 Offset: 0x47DB2A0 VA: 0x47DB2A0
		public void SetSingleCandyTextTextFont(int fontType) { throw new System.NotImplementedException(); }


		// RVA: 0x47DB3C0 Offset: 0x47DB3C0 VA: 0x47DB3C0
		public void SetSingleCandyTextSize(float size) { throw new System.NotImplementedException(); }


		// RVA: 0x47DB4EC Offset: 0x47DB4EC VA: 0x47DB4EC
		public void SetSingleCandyTextColor(Color color, Color pressedColor) { throw new System.NotImplementedException(); }


		// RVA: 0x47DB670 Offset: 0x47DB670 VA: 0x47DB670
		public void SetIsUnderlined(bool isUnderlined) { throw new System.NotImplementedException(); }


		// RVA: 0x47DB790 Offset: 0x47DB790 VA: 0x47DB790
		public void SetupText(bool isSelected) { throw new System.NotImplementedException(); }


		// RVA: 0x47D6F94 Offset: 0x47D6F94 VA: 0x47D6F94
		public void SetOverlayState(bool isActive) { throw new System.NotImplementedException(); }


		// RVA: 0x47DB954 Offset: 0x47DB954 VA: 0x47DB954
		public void ResetThisButton() { throw new System.NotImplementedException(); }


		// RVA: 0x47DB97C Offset: 0x47DB97C VA: 0x47DB97C Slot: 4
		public Vector2 GetActualSize() { throw new System.NotImplementedException(); }


		// RVA: 0x47D90F8 Offset: 0x47D90F8 VA: 0x47D90F8 Slot: 7
		public void SetSize(Vector2 size) { throw new System.NotImplementedException(); }


		// RVA: 0x47D9114 Offset: 0x47D9114 VA: 0x47D9114
		public void SetColor(Color color) { throw new System.NotImplementedException(); }


		// RVA: 0x47DB998 Offset: 0x47DB998 VA: 0x47DB998
		public void CreateCandyImageDisplayObject(Texture2D texture, Vector2 size) { throw new System.NotImplementedException(); }


		// RVA: 0x47D9138 Offset: 0x47D9138 VA: 0x47D9138
		public void SetDisplayObject(GameObject displayObject, bool createShadow = True) { throw new System.NotImplementedException(); }

		// RVA: 0x47DBAAC Offset: 0x47DBAAC VA: 0x47DBAAC
		public void SetDisplayObjectPressed(GameObject displayObject) { throw new System.NotImplementedException(); }


		// RVA: 0x47DBAB4 Offset: 0x47DBAB4 VA: 0x47DBAB4
		public void SetOnClickDelegateMethod(Action method) { throw new System.NotImplementedException(); }


		// RVA: 0x47DBABC Offset: 0x47DBABC VA: 0x47DBABC
		public void SetOnClickDelegateMethod(UnityAction<int> method) { throw new System.NotImplementedException(); }


		// RVA: 0x47DBAC4 Offset: 0x47DBAC4 VA: 0x47DBAC4
		public void SetOnClickDelegateMethod(UnityAction<int> method, int index = -1) { throw new System.NotImplementedException(); }

		// RVA: 0x47DBAD4 Offset: 0x47DBAD4 VA: 0x47DBAD4
		public void SetOnClickDelegateMethodChoiceIndex(int index) { throw new System.NotImplementedException(); }


		// RVA: 0x47DBADC Offset: 0x47DBADC VA: 0x47DBADC
		public void SetOnClickDelegateMethodScenario(CandyButton.ScenarioDelegate method) { throw new System.NotImplementedException(); }


		// RVA: 0x47DBAE4 Offset: 0x47DBAE4 VA: 0x47DBAE4
		public void SetOnClickDelegateMethodList(CandyButton.ListDelegate method) { throw new System.NotImplementedException(); }


		// RVA: 0x47DBAEC Offset: 0x47DBAEC VA: 0x47DBAEC Slot: 6
		public void SetHeightConstraint() { throw new System.NotImplementedException(); }


		// RVA: 0x47DBDE0 Offset: 0x47DBDE0 VA: 0x47DBDE0
		private void LateUpdate() { throw new System.NotImplementedException(); }


		// RVA: 0x47D9518 Offset: 0x47D9518 VA: 0x47D9518
		private void HidePill() { throw new System.NotImplementedException(); }


		// RVA: 0x47D9430 Offset: 0x47D9430 VA: 0x47D9430
		private void InitializePill(string ribbonId) { throw new System.NotImplementedException(); }


		// RVA: 0x47DC10C Offset: 0x47DC10C VA: 0x47DC10C
		private void PositionPillAfterTitle() { throw new System.NotImplementedException(); }


		// RVA: 0x47DBF5C Offset: 0x47DBF5C VA: 0x47DBF5C
		private static Vector4 CurrentTitleLayout(TextMeshProUGUI title, RectTransform pillContainer) { throw new System.NotImplementedException(); }


		// RVA: 0x47DC7D8 Offset: 0x47DC7D8 VA: 0x47DC7D8
		private static TextMeshProUGUI FindTitle(GameObject displayObject) { throw new System.NotImplementedException(); }


		// RVA: 0x47DC8A4 Offset: 0x47DC8A4 VA: 0x47DC8A4
		private static void ReserveRightMargin(TextMeshProUGUI text, float reserved) { throw new System.NotImplementedException(); }


		// RVA: 0x47DC984 Offset: 0x47DC984 VA: 0x47DC984
		public void .ctor() { throw new System.NotImplementedException(); }
	}

}
