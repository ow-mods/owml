using OWML.Common;
using OWML.ModHelper.Menus.CustomInputs;
using OWML.Utils;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

namespace OWML.ModHelper.Menus.NewMenuSystem
{
	internal class OptionsMenuManager : IOptionsMenuManager
	{
		private readonly IModConsole _console;
		private readonly IModUnityEvents _unityEvents;
		private readonly IPopupMenuManager _popupMenuManager;
		private readonly IMenuManager _menuManager;

		//cache everything if object get ban then null so it redo
		private TabbedSubMenu _gameplayMenu;
		private TabbedSubMenu _inputMenu;
		private Menu _graphicsMenu;
		private Button _continueButton;
		private SettingsMenuView _settingsView;

		private TabbedSubMenu GameplayMenu => FindCached(ref _gameplayMenu, "GameplayMenu"); // when i want to crack a joke in the variable name but then i realise that my pr is gonna get rejected by 9 people at the same time
		private TabbedSubMenu InputMenu => FindCached(ref _inputMenu, "InputMenu");
		private Menu GraphicsMenu => FindCached(ref _graphicsMenu, "GraphicsMenu");
		private Button ContinueButton => FindCached(ref _continueButton, "UIElement-ButtonContinue");

		private SettingsMenuView SettingsView
		{
			get
			{
				if (_settingsView == null)
				{
					_settingsView = Resources.FindObjectsOfTypeAll<SettingsMenuView>().Single();
				}

				return _settingsView;
			}
		}

		private static T FindCached<T>(ref T cache, string name) where T : Object
		{
			if (cache == null)
			{
				cache = Resources.FindObjectsOfTypeAll<T>().First(x => x.name == name);
			}

			return cache;
		}

		public OptionsMenuManager(IModConsole console, IModUnityEvents unityEvents, IPopupMenuManager popupMenuManager, IMenuManager menuManager)
		{
			_console = console;
			_unityEvents = unityEvents;
			_popupMenuManager = popupMenuManager;
			_menuManager = menuManager;
		}

		public (Menu menu, TabButton button) CreateStandardTab(string name)
		{
			var existingMenu = GraphicsMenu.gameObject;

			var newMenu = Object.Instantiate(existingMenu, existingMenu.transform.parent);
			newMenu.transform.localScale = Vector3.one;
			newMenu.transform.localPosition = Vector3.zero;
			newMenu.transform.localRotation = Quaternion.identity;
			newMenu.name = $"Menu-{name}";
			var rt = newMenu.GetComponent<RectTransform>();
			var ert = existingMenu.GetComponent<RectTransform>();
			rt.anchorMin = ert.anchorMin;
			rt.anchorMax = ert.anchorMax;
			rt.anchoredPosition3D = ert.anchoredPosition3D;
			rt.offsetMin = ert.offsetMin;
			rt.offsetMax = ert.offsetMax;
			rt.sizeDelta = ert.sizeDelta;

			var menu = newMenu.GetComponent<Menu>();

			var tabButton = CreateTabButton(name, menu);

			var optionsMenu = LoadManager.GetCurrentScene() == OWScene.TitleScreen
				? GameObject.Find("TitleMenu").transform.Find("OptionsCanvas").Find("OptionsMenu-Panel").GetComponent<TabbedMenu>()
				: GameObject.Find("PauseMenu").transform.Find("OptionsCanvas").Find("OptionsMenu-Panel").GetComponent<TabbedMenu>();

			optionsMenu._subMenus = optionsMenu._subMenus.Add(menu);
			optionsMenu._menuTabs = optionsMenu._menuTabs.Add(tabButton);
			optionsMenu._tabSelectablePairs = optionsMenu._tabSelectablePairs.Add(
				new TabbedMenu.TabSelectablePair()
				{
					tabButton = tabButton,
					selectable = null
				});

			if (optionsMenu._tabSelectablesInitialized)
			{
				tabButton.OnTabSelect += optionsMenu.OnTabButtonSelected;
			}

			foreach (var item in menu._menuOptions)
			{
				Object.Destroy(item.gameObject);
			}

			Object.Destroy(menu.transform.Find("Scroll View").Find("Viewport").Find("Content").Find("GammaButtonPanel").gameObject);

			menu._menuOptions = new MenuOption[] { };
			menu._selectOnActivate = null;

			return (menu, tabButton);
		}

		public (TabbedSubMenu menu, TabButton button) CreateTabWithSubTabs(string name)
		{
			var existingTabbedSubMenu = GameplayMenu.gameObject;

			var newSubMenu = Object.Instantiate(existingTabbedSubMenu, existingTabbedSubMenu.transform.parent);
			newSubMenu.transform.localScale = Vector3.one;
			newSubMenu.transform.localPosition = Vector3.zero;
			newSubMenu.transform.localRotation = Quaternion.identity;
			newSubMenu.name = $"Menu-{name}";
			var rectTransform = newSubMenu.GetComponent<RectTransform>();
			rectTransform.anchorMin = existingTabbedSubMenu.GetComponent<RectTransform>().anchorMin;
			rectTransform.anchorMax = existingTabbedSubMenu.GetComponent<RectTransform>().anchorMax;
			rectTransform.anchoredPosition3D = existingTabbedSubMenu.GetComponent<RectTransform>().anchoredPosition3D;
			rectTransform.offsetMin = existingTabbedSubMenu.GetComponent<RectTransform>().offsetMin;
			rectTransform.offsetMax = existingTabbedSubMenu.GetComponent<RectTransform>().offsetMax;
			rectTransform.sizeDelta = existingTabbedSubMenu.GetComponent<RectTransform>().sizeDelta;

			var tabbedSubMenu = newSubMenu.GetComponent<TabbedSubMenu>();

			var tabButton = CreateTabButton(name, tabbedSubMenu);

			var optionsMenu = LoadManager.GetCurrentScene() == OWScene.TitleScreen
				? GameObject.Find("TitleMenu").transform.Find("OptionsCanvas").Find("OptionsMenu-Panel").GetComponent<TabbedMenu>()
				: GameObject.Find("PauseMenu").transform.Find("OptionsCanvas").Find("OptionsMenu-Panel").GetComponent<TabbedMenu>();

			optionsMenu._subMenus = optionsMenu._subMenus.Add(tabbedSubMenu);
			optionsMenu._menuTabs = optionsMenu._menuTabs.Add(tabButton);
			optionsMenu._tabSelectablePairs = optionsMenu._tabSelectablePairs.Add(
				new TabbedMenu.TabSelectablePair()
				{
					tabButton = tabButton,
					selectable = null
				});

			if (optionsMenu._tabSelectablesInitialized)
			{
				tabButton.OnTabSelect += optionsMenu.OnTabButtonSelected;
			}

			Object.Destroy(tabbedSubMenu._subMenus[0].gameObject);
			Object.Destroy(tabbedSubMenu._subMenus[1].gameObject);
			Object.Destroy(tabbedSubMenu._subMenus[2].gameObject);
			tabbedSubMenu._subMenus = null;
			Object.Destroy(tabbedSubMenu._tabSelectablePairs[0].tabButton.gameObject);
			Object.Destroy(tabbedSubMenu._tabSelectablePairs[1].tabButton.gameObject);
			Object.Destroy(tabbedSubMenu._tabSelectablePairs[2].tabButton.gameObject);
			tabbedSubMenu._tabSelectablePairs = null;
			tabbedSubMenu._selectOnActivate = null;

			return (tabbedSubMenu, tabButton);
		}

		public void RemoveTab(Menu tab)
		{
			var optionsMenu = LoadManager.GetCurrentScene() == OWScene.TitleScreen
				? GameObject.Find("TitleMenu").transform.Find("OptionsCanvas").Find("OptionsMenu-Panel").GetComponent<TabbedMenu>()
				: GameObject.Find("PauseMenu").transform.Find("OptionsCanvas").Find("OptionsMenu-Panel").GetComponent<TabbedMenu>();

			var tabButton = optionsMenu._menuTabs.SingleOrDefault(x => x._tabbedMenu == tab);

			if (tabButton == null)
			{
				return;
			}

			optionsMenu._subMenus = optionsMenu._subMenus.Remove(tab);
			optionsMenu._menuTabs = optionsMenu._menuTabs.Remove(tabButton);
			var tempList = optionsMenu._tabSelectablePairs.ToList();
			tempList.RemoveAll(x => x.tabButton == tabButton);
			optionsMenu._tabSelectablePairs = tempList.ToArray();

			var settingsMenuView = SettingsView;

			foreach (var item in tab._menuOptions)
			{
				if (item == null)
				{
					continue;
				}

				if (item is KeyRebindingElement rebindingElement)
				{
					settingsMenuView._listRebindableOptions = settingsMenuView._listRebindableOptions.Remove(rebindingElement);
				}
				if (item is OWMLTextEntryElement textEntry)
				{
					Object.Destroy(((OWMLPopupInputMenu)textEntry._popup).gameObject); // whoever wrote RemoveTab you forgor your popups
				}
				Object.Destroy(item.gameObject);
			}

			RecalculateNavigation(tabButton.transform.parent.GetComponentsInChildren<Button>(true).Where(x => x != tabButton.GetComponent<Button>()).ToList());

			Object.Destroy(tab.gameObject);
			Object.Destroy(tabButton.gameObject);
		}

		public (Menu subTabMenu, TabButton subTabButton) AddSubTab(TabbedSubMenu menu, string name)
		{
			var existingTabbedSubMenu = GameplayMenu.gameObject;

			var existingSubMenu = existingTabbedSubMenu.GetComponent<TabbedSubMenu>()._subMenus[0].gameObject;
			var existingSubMenuTabButton = existingTabbedSubMenu.GetComponent<TabbedSubMenu>()._tabSelectablePairs[0].tabButton.gameObject;

			var newSubMenuTabButton = Object.Instantiate(existingSubMenuTabButton, menu.transform.Find("SubMenuTabs"));
			newSubMenuTabButton.transform.localScale = Vector3.one;
			newSubMenuTabButton.transform.localPosition = Vector3.zero;
			newSubMenuTabButton.transform.localRotation = Quaternion.identity;
			newSubMenuTabButton.transform.SetSiblingIndex(newSubMenuTabButton.transform.parent.childCount - 3);
			newSubMenuTabButton.name = $"Button-{name}Tab";
			Object.Destroy(newSubMenuTabButton.GetComponentInChildren<LocalizedText>());

			var text = newSubMenuTabButton.GetComponentInChildren<Text>();
			text.text = name;
			MenuUtilities.AddToLangController(text);

			var newSubMenu = Object.Instantiate(existingSubMenu, menu.transform);
			newSubMenu.transform.localScale = Vector3.one;
			newSubMenu.transform.localPosition = Vector3.zero;
			newSubMenu.name = $"Menu{name}";
			newSubMenu.transform.localRotation = Quaternion.identity;

			var rt = newSubMenu.GetComponent<RectTransform>();
			var ert = existingSubMenu.GetComponent<RectTransform>();
			rt.anchorMin = ert.anchorMin;
			rt.anchorMax = ert.anchorMax;
			rt.anchoredPosition3D = ert.anchoredPosition3D;
			rt.offsetMin = ert.offsetMin;
			rt.offsetMax = ert.offsetMax;
			rt.sizeDelta = ert.sizeDelta;

			var viewportRect = newSubMenu.GetComponentInChildren<ScrollRectFixedSizeHandle>().GetComponent<RectTransform>();
			viewportRect.anchoredPosition3D = Vector3.zero;

			if (menu._selectOnActivate == null)
			{
				menu._selectOnActivate = newSubMenuTabButton.GetComponent<Button>();
			}

			menu._subMenus = menu._subMenus == null
				? (new[] { newSubMenu.GetComponent<Menu>() })
				: menu._subMenus.Add(newSubMenu.GetComponent<Menu>());

			menu._tabSelectablePairs = menu._tabSelectablePairs == null
				? (new TabbedMenu.TabSelectablePair[] { new TabbedMenu.TabSelectablePair() { tabButton = newSubMenuTabButton.GetComponent<TabButton>() } })
				: menu._tabSelectablePairs.Add(new TabbedMenu.TabSelectablePair() { tabButton = newSubMenuTabButton.GetComponent<TabButton>() });

			newSubMenuTabButton.GetComponent<TabButton>()._tabbedMenu = newSubMenu.GetComponent<Menu>();

			RecalculateNavigation(menu._tabSelectablePairs.Select(x => x.tabButton.GetComponent<Button>()).ToList());

			foreach (var item in newSubMenu.GetComponent<Menu>()._menuOptions)
			{
				Object.Destroy(item.gameObject);
			}

			newSubMenu.GetComponent<Menu>()._menuOptions = new MenuOption[] { };

			return (newSubMenu.GetComponent<Menu>(), newSubMenuTabButton.GetComponent<TabButton>());
		}

		public void OpenOptionsAtTab(TabButton button)
		{
			var optionsMenu = LoadManager.GetCurrentScene() == OWScene.TitleScreen
				? GameObject.Find("TitleMenu").transform.Find("OptionsCanvas").Find("OptionsMenu-Panel").GetComponent<TabbedMenu>()
				: GameObject.Find("PauseMenu").transform.Find("OptionsCanvas").Find("OptionsMenu-Panel").GetComponent<TabbedMenu>();

			optionsMenu.EnableMenu(true);
			optionsMenu.SelectTabButton(button);
		}

		public IOWMLToggleElement AddCheckboxInput(Menu menu, string label, string tooltip, bool initialValue)
		{
			var existingCheckbox = GameplayMenu.transform
				.Find("MenuGameplayBasic/Scroll View/Viewport/Content/UIElement-InvertPlayerLook").gameObject;

			var newCheckbox = Object.Instantiate(existingCheckbox, GetParentForAddedElements(menu));
			newCheckbox.transform.localPosition = Vector3.zero;
			newCheckbox.transform.localScale = Vector3.one;
			newCheckbox.transform.name = $"UIElement-{label}";
			newCheckbox.transform.localRotation = Quaternion.identity;

			Object.Destroy(newCheckbox.GetComponentInChildren<LocalizedText>());
			
			var oldCheckbox = newCheckbox.GetComponent<ToggleElement>();
			var customCheckboxScript = newCheckbox.AddComponent<OWMLToggleElement>();
			customCheckboxScript._tooltipTextType = UITextType.None;
			customCheckboxScript._label = oldCheckbox._label;
			customCheckboxScript._label.text = label;
			customCheckboxScript._overrideTooltipText = tooltip;
			customCheckboxScript._displayText = oldCheckbox._displayText;
			customCheckboxScript._displayText.text = label;
			customCheckboxScript._toggleGraphic = oldCheckbox._toggleGraphic;
			customCheckboxScript._toggleElementButton = oldCheckbox._toggleElementButton;

			customCheckboxScript.Initialize(initialValue);

			Object.Destroy(oldCheckbox);

			menu._menuOptions = menu._menuOptions.Add(customCheckboxScript);

			if (menu._selectOnActivate == null)
			{
				menu._selectOnActivate = newCheckbox.GetComponent<Selectable>();
			}

			var labelBlock = newCheckbox.transform.Find("HorizontalLayoutGroup").Find("LabelBlock").GetComponent<LayoutElement>();
			labelBlock.minWidth = 860;
			labelBlock.preferredWidth = -1;

			MenuUtilities.AddToLangController(customCheckboxScript._label);
			MenuUtilities.AddToLangController(customCheckboxScript._displayText);

			return customCheckboxScript;
		}

		public IOWMLTwoButtonToggleElement AddToggleInput(Menu menu, string label, string leftButtonString, string rightButtonString, string tooltip, bool initialValue)
		{
			var existingToggle = InputMenu.transform
				.Find("MenuGeneral/UIElement-ConfirmToggle").gameObject;

			var script = existingToggle.GetComponent<TwoButtonToggleElement>();
			var text = script._buttonTrue.GetComponent<UIStyleApplier>()._textItems[0];
			var prefab = text.transform.root.gameObject;

			var newToggle = Object.Instantiate(prefab, GetParentForAddedElements(menu));
			newToggle.transform.localPosition = Vector3.zero;
			newToggle.transform.localScale = Vector3.one;
			newToggle.transform.name = $"UIElement-{label}";
			newToggle.transform.localRotation = Quaternion.identity;

			// no idea why, but the prefab doesnt have this
			newToggle.GetComponent<LayoutElement>().preferredHeight = 70;

			Object.Destroy(newToggle.GetComponentInChildren<LocalizedText>());

			var oldToggle = newToggle.GetComponent<TwoButtonToggleElement>();
			var newScript = newToggle.AddComponent<OWMLTwoButtonToggleElement>();
			newScript._tooltipTextType = UITextType.None;
			newScript._label = oldToggle._label;
			newScript._label.text = label;
			newScript._overrideTooltipText = tooltip;
			newScript.ButtonTrue = oldToggle._buttonTrue;
			newScript.ButtonFalse = oldToggle._buttonFalse;

			newScript.ButtonTrue.GetComponent<UIStyleApplier>()._textItems[0].text = leftButtonString;
			newScript.ButtonFalse.GetComponent<UIStyleApplier>()._textItems[0].text = rightButtonString;


			_unityEvents.FireOnNextUpdate(() => newScript.Initialize(initialValue ? 1 : 0));

			Object.Destroy(oldToggle);

			menu._menuOptions = menu._menuOptions.Add(newScript);

			if (menu._selectOnActivate == null)
			{
				menu._selectOnActivate = newToggle.GetComponent<Selectable>();
			}

			var labelBlock = newScript.transform.Find("HorizontalLayoutGroup").Find("LabelBlock").GetComponent<LayoutElement>();
			labelBlock.minWidth = 860;
			labelBlock.preferredWidth = -1;

			MenuUtilities.AddToLangController(newScript._label);
			MenuUtilities.AddToLangController(newScript.ButtonTrue.GetComponent<UIStyleApplier>()._textItems[0]);
			MenuUtilities.AddToLangController(newScript.ButtonFalse.GetComponent<UIStyleApplier>()._textItems[0]);

			return newScript;
		}

		public IOWMLOptionsSelectorElement AddSelectorInput(Menu menu, string label, string[] options, string tooltip, bool loopsAround, int initialValue)
		{
			var existingSelector = GameplayMenu.transform
				.Find("MenuGameplayBasic/Scroll View/Viewport/Content/UIElement-ControllerProfile").gameObject;

			var newSelector = Object.Instantiate(existingSelector, GetParentForAddedElements(menu));
			newSelector.transform.localPosition = Vector3.zero;
			newSelector.transform.localScale = Vector3.one;
			newSelector.transform.name = $"UIElement-{label}";
			newSelector.transform.localRotation = Quaternion.identity;

			Object.Destroy(newSelector.GetComponentInChildren<LocalizedText>());

			var oldSelector = newSelector.GetComponent<OptionsSelectorElement>();
			var newScript = newSelector.AddComponent<OWMLOptionsSelectorElement>();
			newScript._tooltipTextType = UITextType.None;
			newScript._label = oldSelector._label;
			newScript._label.text = label;
			newScript._overrideTooltipText = tooltip;
			newScript._loopAround = loopsAround;
			newScript._optionsList = options;
			newScript._displayText = oldSelector._displayText;
			newScript._optionsBoxStyleApplier = oldSelector._optionsBoxStyleApplier;
			newScript._selectOnLeft = oldSelector._selectOnLeft;
			newScript._selectOnRight = oldSelector._selectOnRight;

			_unityEvents.FireOnNextUpdate(() => newScript.Initialize(initialValue));

			Object.Destroy(oldSelector);

			menu._menuOptions = menu._menuOptions.Add(newScript);

			if (menu._selectOnActivate == null)
			{
				menu._selectOnActivate = newSelector.GetComponent<Selectable>();
			}

			newSelector.SetActive(true);

			var labelBlock = newScript.transform.Find("HorizontalLayoutGroup").Find("LabelBlock").GetComponent<LayoutElement>();
			labelBlock.minWidth = 860;
			labelBlock.preferredWidth = -1;

			MenuUtilities.AddToLangController(newScript._label);
			MenuUtilities.AddToLangController(newScript._displayText);

			return newScript;
		}

		public IOWMLSliderElement AddSliderInput(Menu menu, string label, float lower, float upper, string tooltip, float initialValue) =>
			AddSliderInput(menu, label, lower, upper, tooltip, initialValue, true);

		public IOWMLSliderElement AddSliderInput(Menu menu, string label, float lower, float upper, string tooltip, float initialValue, bool showValue)
		{
			var existingSlider = showValue
				? GraphicsMenu.transform.Find("Scroll View/Viewport/Content/UIElement-FOV").gameObject
				: GameplayMenu.transform.Find("MenuGameplayBasic/Scroll View/Viewport/Content/UIElement-LookSensitivity").gameObject;

			var newSlider = Object.Instantiate(existingSlider, GetParentForAddedElements(menu));
			newSlider.transform.localPosition = Vector3.zero;
			newSlider.transform.localScale = Vector3.one;
			newSlider.transform.name = $"UIElement-{label}";
			newSlider.transform.localRotation = Quaternion.identity;

			Object.Destroy(newSlider.GetComponentInChildren<LocalizedText>());

			var oldScript = newSlider.GetComponent<SliderElement>();
			var newScript = newSlider.AddComponent<OWMLSliderElement>();
			newScript._label = oldScript._label;
			newScript._label.text = label;
			newScript._overrideTooltipText = tooltip;
			newScript._secondaryTextField = showValue ? oldScript.GetSecondaryTextField() : null;

			_unityEvents.FireOnNextUpdate(() => newScript.Initialize(initialValue, lower, upper));

			Object.Destroy(oldScript);

			menu._menuOptions = menu._menuOptions.Add(newScript);

			if (menu._selectOnActivate == null)
			{
				menu._selectOnActivate = newSlider.GetComponent<Selectable>();
			}

			var labelBlock = newScript.transform.Find("HorizontalLayoutGroup").Find("Panel-Label").GetComponent<LayoutElement>();
			labelBlock.minWidth = 860;
			labelBlock.preferredWidth = -1;

			MenuUtilities.AddToLangController(newScript._label);
			if (newScript._secondaryTextField != null)
			{
				MenuUtilities.AddToLangController(newScript._secondaryTextField);
			}

			return newScript;
		}

		public GameObject AddSeparator(Menu menu, bool dots)
		{
			var separatorObj = new GameObject("separator");
			var layoutElement = separatorObj.AddComponent<LayoutElement>();
			layoutElement.flexibleWidth = 1;
			layoutElement.preferredHeight = 70;

			separatorObj.transform.SetParent(GetParentForAddedElements(menu), false);
			separatorObj.transform.localScale = Vector3.one;

			if (!dots)
			{
				return separatorObj;
			}

			var dotsSprite = GameplayMenu.transform
				.Find("MenuGameplayBasic/Scroll View/Viewport/Content")
				.Find("UIElement-ControllerProfile")
				.Find("HorizontalLayoutGroup")
				.Find("LabelBlock")
				.Find("LineBreak_Dots")
				.GetComponent<Image>()
				.sprite;

			var imageObj = new GameObject("dots");
			imageObj.transform.SetParent(separatorObj.transform, false);
			imageObj.transform.localPosition = Vector3.zero;
			imageObj.transform.localScale = Vector3.one;

			var rt = imageObj.GetAddComponent<RectTransform>();
			rt.anchorMin = new Vector2(0, 0.5f);
			rt.anchorMax = new Vector2(1, 0.5f);
			rt.pivot = new Vector2(0.5f, 0.5f);
			rt.sizeDelta = new Vector2(0, 5);
			rt.offsetMin = new Vector2(0, rt.offsetMin.y);
			rt.offsetMax = new Vector2(0, rt.offsetMax.y);
			rt.anchoredPosition = new Vector2(0, 0);
			rt.localScale = Vector3.one;

			var image = imageObj.AddComponent<Image>();
			image.sprite = dotsSprite;
			image.color = new Color(0.2196079f, 0.2196079f, 0.2196079f);
			image.type = Image.Type.Tiled;
			image.preserveAspect = true;

			return separatorObj;
		}

		public SubmitAction CreateButton(Menu menu, string buttonLabel, string tooltip, MenuSide side)
		{
			var rootObj = new GameObject($"UIElement-{buttonLabel}");
			rootObj.transform.SetParent(GetParentForAddedElements(menu), false);
			rootObj.transform.localScale = Vector3.one;
			rootObj.transform.localRotation = Quaternion.identity;
			rootObj.transform.localPosition = Vector3.zero;

			var layoutElement = rootObj.AddComponent<LayoutElement>();
			layoutElement.minHeight = 70;
			layoutElement.flexibleWidth = 1;

			var existingHorizLayout = GraphicsMenu.transform
				.Find("Scroll View")
				.Find("Viewport")
				.Find("Content")
				.Find("UIElement-ResolutionSelect")
				.Find("HorizontalLayoutGroup").gameObject;

			var newHorizLayout = Object.Instantiate(existingHorizLayout, rootObj.transform);
			newHorizLayout.name = "HorizontalLayoutGroup";
			newHorizLayout.transform.localPosition = Vector3.zero;
			newHorizLayout.transform.localScale = Vector3.one;
			newHorizLayout.transform.localRotation = Quaternion.identity;

			var hrt = newHorizLayout.GetComponent<RectTransform>();
			var ohrt = existingHorizLayout.GetComponent<RectTransform>();
			//hrt.anchorMin = ohrt.anchorMin;
			//hrt.anchorMax = ohrt.anchorMax;
			hrt.offsetMin = ohrt.offsetMin;
			hrt.offsetMax = ohrt.offsetMax;
			hrt.anchoredPosition3D = ohrt.anchoredPosition3D;
			hrt.sizeDelta = ohrt.sizeDelta;

			hrt.anchorMax = new Vector2(0.5f, 1f);
			switch (side)
			{
				case MenuSide.LEFT:
					hrt.anchorMin = new Vector2(0f, 1f);
					break;
				case MenuSide.CENTER:
					hrt.anchorMin = new Vector2(0.25f, 1f);
					break;
				case MenuSide.RIGHT:
					hrt.anchorMin = new Vector2(0.5f, 1f);
					break;
			}

			Object.Destroy(newHorizLayout.GetComponentInChildren<LocalizedText>());
			
			var oldLabelComponent = newHorizLayout.transform
				.Find("LabelBlock")
				.Find("HorizontalLayoutGroup")
				.Find("Label")
				.GetComponent<Text>();
			var labelFont = Resources.FindObjectsOfTypeAll<Font>().First(x => x.name == "Adobe - SerifGothicStd-ExtraBold");
			var labelFontSize = 28;
			
			Object.Destroy(newHorizLayout.transform.Find("LabelBlock").gameObject);

			var controlBlock = newHorizLayout.transform.Find("ControlBlock");
			Object.Destroy(controlBlock.Find("OptionSelectorBG").gameObject);
			Object.Destroy(controlBlock.Find("HorizontalLayoutGroup").gameObject);

			var existingButton = ContinueButton;

			var newButtonObj = Object.Instantiate(existingButton, controlBlock);
			newButtonObj.transform.localPosition = Vector3.zero;
			newButtonObj.transform.localScale = Vector3.one;
			newButtonObj.name = $"UIElement-Button-{buttonLabel}";
			newButtonObj.transform.localRotation = Quaternion.identity;

			Object.Destroy(newButtonObj.transform.Find("ForegroundLayoutGroup/RightSpacer").gameObject);
			Object.Destroy(newButtonObj.transform.Find("ForegroundLayoutGroup/LeftSpacer").gameObject);

			Object.Destroy(newButtonObj.GetComponent<SubmitAction>());
			var submitAction = newButtonObj.gameObject.AddComponent<SubmitAction>();

			Object.Destroy(newButtonObj.gameObject.GetComponentInChildren<LocalizedText>());

			var menuOption = newButtonObj.gameObject.GetAddComponent<MenuOption>();
			menuOption._tooltipTextType = UITextType.None;
			menuOption._overrideTooltipText = tooltip;
			menuOption._label = newButtonObj.GetComponentInChildren<Text>();
			menuOption._label.text = buttonLabel;
			menuOption._label.font = labelFont;
			menuOption._label.fontSize = labelFontSize;

			menu._menuOptions = menu._menuOptions.Add(menuOption);

			if (menu._selectOnActivate == null)
			{
				menu._selectOnActivate = newButtonObj.GetComponent<Selectable>();
			}

			MenuUtilities.AddToLangController(menuOption._label);

			return submitAction;
		}

		public SubmitAction CreateButtonWithLabel(Menu menu, string label, string buttonLabel, string tooltip)
		{
			var newButtonObj = new GameObject($"UIElement-{label}");
			newButtonObj.transform.SetParent(GetParentForAddedElements(menu), false);
			newButtonObj.transform.localScale = Vector3.one;
			newButtonObj.transform.localRotation = Quaternion.identity;
			newButtonObj.transform.localPosition = Vector3.zero;

			var layoutElement = newButtonObj.AddComponent<LayoutElement>();
			layoutElement.minHeight = 70;
			layoutElement.flexibleWidth = 1;

			var existingHorizLayout = GraphicsMenu.transform
				.Find("Scroll View")
				.Find("Viewport")
				.Find("Content")
				.Find("UIElement-ResolutionSelect")
				.Find("HorizontalLayoutGroup").gameObject;

			var newHorizLayout = Object.Instantiate(existingHorizLayout, newButtonObj.transform);
			newHorizLayout.name = "HorizontalLayoutGroup";
			newHorizLayout.transform.localPosition = Vector3.zero;
			newHorizLayout.transform.localScale = Vector3.one;
			newHorizLayout.transform.localRotation = Quaternion.identity;

			var hrt = newHorizLayout.GetComponent<RectTransform>();
			var ohrt = existingHorizLayout.GetComponent<RectTransform>();
			hrt.anchorMin = ohrt.anchorMin;
			hrt.anchorMax = ohrt.anchorMax;
			hrt.offsetMin = ohrt.offsetMin;
			hrt.offsetMax = ohrt.offsetMax;
			hrt.anchoredPosition3D = ohrt.anchoredPosition3D;
			hrt.sizeDelta = ohrt.sizeDelta;

			Object.Destroy(newHorizLayout.GetComponentInChildren<LocalizedText>());

			var labelComponent = newHorizLayout.transform
				.Find("LabelBlock")
				.Find("HorizontalLayoutGroup")
				.Find("Label")
				.GetComponent<Text>();
			labelComponent.text = label;

			var controlBlock = newHorizLayout.transform.Find("ControlBlock");
			Object.Destroy(controlBlock.Find("OptionSelectorBG").gameObject);
			Object.Destroy(controlBlock.Find("HorizontalLayoutGroup").gameObject);

			var existingButton = ContinueButton.gameObject;

			var newButton = Object.Instantiate(existingButton, controlBlock);
			newButton.transform.localScale = Vector3.one;
			newButton.transform.localPosition = Vector3.zero;
			newButton.name = $"UIElement-{label}";
			newButton.transform.localRotation = Quaternion.identity;

			var rt = newButton.GetComponent<RectTransform>();
			var ort = existingHorizLayout.transform.Find("ControlBlock").Find("HorizontalLayoutGroup").GetComponent<RectTransform>();
			rt.anchorMin = ort.anchorMin;
			rt.anchorMax = ort.anchorMax;
			rt.offsetMin = ort.offsetMin;
			rt.offsetMax = ort.offsetMax;
			rt.anchoredPosition3D = ort.anchoredPosition3D;
			rt.sizeDelta = ort.sizeDelta;

			var submitAction = newButton.GetComponent<SubmitAction>();

			Object.Destroy(newButton.GetComponentInChildren<LocalizedText>());

			var leftArrow = newHorizLayout.transform
				.Find("LabelBlock")
				.Find("HorizontalLayoutGroup")
				.Find("LeftArrow").GetComponent<Image>();

			var rightArrow = newHorizLayout.transform
				.Find("LabelBlock")
				.Find("HorizontalLayoutGroup")
				.Find("RightArrow").GetComponent<Image>();

			var uiStyleApplier = newButtonObj.AddComponent<UIStyleApplier>();
			uiStyleApplier._textItems = new Text[] { labelComponent };
			uiStyleApplier._foregroundGraphics = new Graphic[] { labelComponent };
			uiStyleApplier._backgroundGraphics = new Graphic[] { };
			uiStyleApplier._onOffGraphicList = new UIStyleApplier.OnOffGraphic[]
			{
				new UIStyleApplier.OnOffGraphic()
				{
					graphic = leftArrow,
					visibleNormal = false,
					visibleIntermediate = false,
					visibleHighlighted = true,
					visiblePressed = true,
					visibleDisabled = false,
					visibleMouseRollover = true
				},
				new UIStyleApplier.OnOffGraphic()
				{
					graphic = rightArrow,
					visibleNormal = false,
					visibleIntermediate = false,
					visibleHighlighted = true,
					visiblePressed = true,
					visibleDisabled = false,
					visibleMouseRollover = true
				}
			};

			newButton.GetAddComponent<SelectableAudioPlayer>();

			var menuOption = newButton.GetAddComponent<MenuOption>();
			menuOption._tooltipTextType = UITextType.None;
			menuOption._overrideTooltipText = tooltip;
			menuOption._label = newButton.GetComponentInChildren<Text>();
			menuOption._label.text = buttonLabel;

			menu._menuOptions = menu._menuOptions.Add(menuOption);

			if (menu._selectOnActivate == null)
			{
				menu._selectOnActivate = newButton.GetComponent<Button>();
			}

			MenuUtilities.AddToLangController(menuOption._label);
			MenuUtilities.AddToLangController(labelComponent);

			return submitAction;
		}

		public IOWMLTextEntryElement AddTextEntryInput(Menu menu, string label, string initialValue, string tooltip, bool isNumeric)
		{
			var submitAction = CreateButtonWithLabel(menu, label, initialValue, tooltip);
			var textInputPopup = _popupMenuManager.CreateInputFieldPopup($"Enter the new value for \"{label}\".", initialValue, "Confirm", "Cancel");
			submitAction.OnSubmitAction += () =>
			{
				_menuManager.ForceModOptionsOpen(true);
				textInputPopup.EnableMenu(true);
			};

			var textEntry = submitAction.gameObject.AddComponent<OWMLTextEntryElement>();
			textEntry._overrideTooltipText = tooltip;
			textEntry.RegisterPopup(textInputPopup);
			textEntry.IsNumeric = isNumeric;

			menu._menuOptions = menu._menuOptions.Add(textEntry);

			textEntry.OnConfirmEntry += () =>
			{
				_menuManager.ForceModOptionsOpen(false);
			};

			if (isNumeric)
			{
				textInputPopup.OnValidateChar += (string input, int charIndex, char addedChar) =>
				{
					var text = input.Insert(charIndex, addedChar.ToString());
					return Regex.IsMatch(text, @"^-?\d*[,.]?\d*$");
				};
			}

			return textEntry;
		}

		public void CreateLabel(Menu menu, string label)
		{
			CreateLabel(menu, label, MenuSide.CENTER);
		}

		public void CreateLabel(Menu menu, string label, MenuSide side)
		{
			var newObj = new GameObject("Label");
			
			var layoutElement = newObj.AddComponent<LayoutElement>();
			layoutElement.flexibleWidth = 1;

			var padding = side.GetLabelPadding();
			var anchor = side.GetTextAnchor();

			var verticalLayout = newObj.AddComponent<VerticalLayoutGroup>();
			verticalLayout.padding = padding;
			verticalLayout.spacing = 0;
			verticalLayout.childAlignment = anchor;
			verticalLayout.childForceExpandHeight = false;
			verticalLayout.childForceExpandWidth = false;
			verticalLayout.childControlHeight = true;
			verticalLayout.childControlWidth = true;
			verticalLayout.childScaleHeight = false;
			verticalLayout.childScaleWidth = false;

			var textObj = new GameObject("Text");
			
			var text = textObj.AddComponent<Text>();
			text.text = label;
			text.font = Resources.Load<Font>("fonts/english - latin/Adobe - SerifGothicStd");
			text.fontSize = 36;
			text.alignment = anchor;
			text.horizontalOverflow = HorizontalWrapMode.Wrap;
			text.verticalOverflow = VerticalWrapMode.Truncate;

			var textLayoutElement = textObj.AddComponent<LayoutElement>();
			textLayoutElement.minHeight = 70;

			textObj.transform.SetParent(newObj.transform, false);
			textObj.transform.localScale = Vector3.one;
			textObj.transform.localPosition = Vector3.zero;
			textObj.transform.localRotation = Quaternion.identity;

			newObj.transform.SetParent(GetParentForAddedElements(menu), false);
			newObj.transform.localScale = Vector3.one;
			newObj.transform.localPosition = Vector3.zero;
			newObj.transform.localRotation = Quaternion.identity;

			MenuUtilities.AddToLangController(text);
		}

		public KeyRebindingElement CreateRebinding(Menu menu, string label, string tooltip, RebindableID id)
		{
			_console.WriteLine($"Creating rebinding label:{label} tooltip:{tooltip} id:{id}", MessageType.Debug);

			var existingRebinding = InputMenu.transform
				.Find("MenuGeneral")
				.Find("UIElement-Pause").gameObject;

			var newRebinding = UnityEngine.Object.Instantiate(existingRebinding);
			newRebinding.transform.SetParent(GetParentForAddedElements(menu), false);
			newRebinding.transform.localScale = Vector3.one;
			newRebinding.name = $"UIElement-{id}";

			UnityEngine.Object.Destroy(newRebinding.GetComponentInChildren<LocalizedText>());
			var text = newRebinding.GetComponentInChildren<Text>();
			text.text = label;

			var rebindingElement = newRebinding.GetComponent<KeyRebindingElement>();
			rebindingElement._rebindID = id;
			rebindingElement._tooltipTextType = UITextType.None;
			rebindingElement._overrideTooltipText = tooltip;

			var settingsMenuView = SettingsView;
			settingsMenuView._listRebindableOptions = settingsMenuView._listRebindableOptions.Add(rebindingElement);
			settingsMenuView._model.InitializeInputRebindables(new[] { rebindingElement }); // much better and faster
			menu._menuOptions = menu._menuOptions.Add(rebindingElement);

			if (menu._selectOnActivate == null)
			{
				menu._selectOnActivate = newRebinding.GetComponent<Selectable>();
			}

			var labelBlock = newRebinding.transform.Find("HorizontalLayoutGroup").Find("LabelBlock").GetComponent<LayoutElement>();
			labelBlock.minWidth = 860;
			labelBlock.preferredWidth = -1;

			var controlBlock = newRebinding.transform.Find("HorizontalLayoutGroup").Find("ControlBlock").GetComponent<LayoutElement>();
			controlBlock.flexibleWidth = 1;
			controlBlock.preferredWidth = -1;

			MenuUtilities.AddToLangController(text);

			return rebindingElement;
		}

		private TabButton CreateTabButton(string name, Menu menu)
		{
			var existingButton = Resources.FindObjectsOfTypeAll<TabButton>().Single(x => x.name == "Button-Graphics");

			var newButton = Object.Instantiate(existingButton, existingButton.transform.parent);
			newButton.transform.localScale = Vector3.one;
			newButton.transform.localPosition = Vector3.zero;
			newButton.transform.SetSiblingIndex(newButton.transform.parent.childCount - 2);
			newButton.name = $"Button-{name}";
			newButton.transform.localRotation = Quaternion.identity;

			RecalculateNavigation(newButton.transform.parent.GetComponentsInChildren<Button>(true).ToList());

			var text = newButton.GetComponentInChildren<Text>();
			Object.Destroy(text.GetComponent<LocalizedText>());
			text.text = name;
			text.horizontalOverflow = HorizontalWrapMode.Wrap;

			var tabButton = newButton.GetComponent<TabButton>();
			tabButton._tabbedMenu = menu ?? throw new System.Exception("Menu cannot be null.");

			MenuUtilities.AddToLangController(text);

			return tabButton;
		}

		private void RecalculateNavigation(List<Button> tabButtons)
		{
			if (tabButtons.Count == 1)
			{
				SetSelectOnLeft(tabButtons[0], tabButtons[0]);
				SetSelectOnRight(tabButtons[0], tabButtons[0]);
				return;
			}

			// deal with edge rollover
			SetSelectOnLeft(tabButtons[0], tabButtons.Last());
			SetSelectOnRight(tabButtons.Last(), tabButtons[0]);

			for (var i = 0; i < tabButtons.Count; i++)
			{
				if (i == 0)
				{
					SetSelectOnRight(tabButtons[i], tabButtons[i + 1]);
				}
				else if (i == tabButtons.Count - 1)
				{
					SetSelectOnLeft(tabButtons[i], tabButtons[i - 1]);
				}
				else
				{
					SetSelectOnLeft(tabButtons[i], tabButtons[i - 1]);
					SetSelectOnRight(tabButtons[i], tabButtons[i + 1]);
				}
			}
		}

		private void SetSelectOnLeft(Button button, Selectable selectable)
		{
			var navigation = button.navigation;
			navigation.selectOnLeft = selectable;
			button.navigation = navigation;
		}

		private void SetSelectOnRight(Button button, Selectable selectable)
		{
			var navigation = button.navigation;
			navigation.selectOnRight = selectable;
			button.navigation = navigation;
		}

		private Transform GetParentForAddedElements(Menu menu)
		{
			if (menu.transform.Find("Scroll View") != null)
			{
				return menu.transform.Find("Scroll View").Find("Viewport").Find("Content");
			}

			if (menu.transform.Find("Content") != null)
			{
				return menu.transform.Find("Content");
			}

			return menu.transform;
		}
	}
}
