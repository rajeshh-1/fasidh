using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Axie.UITransition;
using AxieCore.Singleton;
using Core;
using Core.UIScrollView;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000B7F RID: 2943
	public class CharmCollectionView : BaseUIView
	{
		// Token: 0x06006BE6 RID: 27622 RVA: 0x000E3440 File Offset: 0x000E1640
		private void Awake()
		{
			this.BtnClose.AddClickListener(new UnityAction(this.Hide));
			this.BtnGuide.AddClickListener(delegate
			{
				UnitySingleton<UIManager>.instance.Show("Guide/GuideDialog_Charm", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
			});
			this.BtnFilter.AddClickListener(new UnityAction(this.OnFilterClicked));
			this.InputSearch.onValueChanged.AddListener(new UnityAction<string>(this.OnInputSearchChanged));
			SeasonDropdown dropdownSeason = this.DropdownSeason;
			dropdownSeason.onToggleSeasonChange = (Action)Delegate.Combine(dropdownSeason.onToggleSeasonChange, new Action(this.OnSeasonChanged));
			this.ToggleUnequip.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleUnequipChanged));
			GameServerAPI.RegisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnItemChanged));
			this._toggleGroup = new ClassToggleControls(this.PoolClass, new Action<ClassToggleControl>(this.OnActiveClassChanged));
			this.ScrollView.FuncItemType = ((int _) => "cell");
			this.ScrollView.ActionItemCreate = new Action<ScrollViewItem>(this.OnItemCreated);
			this.ScrollView.ActionItemDisplay = new Action<ScrollViewItem>(this.OnItemDisplayed);
			this.ScrollView.ActionItemSelection = new Action<ScrollViewItem>(this.OnItemSelected);
		}

		// Token: 0x06006BE7 RID: 27623 RVA: 0x000E35A2 File Offset: 0x000E17A2
		private void OnEnable()
		{
			UserItemService instance = UnitySingleton<UserItemService>.instance;
			instance.OnItemChange = (Action)Delegate.Combine(instance.OnItemChange, new Action(this.OnItemChanged));
		}

		// Token: 0x06006BE8 RID: 27624 RVA: 0x000E35CA File Offset: 0x000E17CA
		private void OnDisable()
		{
			UserItemService instance = UnitySingleton<UserItemService>.instance;
			instance.OnItemChange = (Action)Delegate.Remove(instance.OnItemChange, new Action(this.OnItemChanged));
		}

		// Token: 0x06006BE9 RID: 27625 RVA: 0x000E35F2 File Offset: 0x000E17F2
		private void OnDestroy()
		{
			GameServerAPI.UnregisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnItemChanged));
		}

		// Token: 0x06006BEA RID: 27626 RVA: 0x000E3605 File Offset: 0x000E1805
		protected override void OnBeforeHide()
		{
			if (this._viewData.viewMode == CharmCollectionView.ViewMode.Collection)
			{
				UnitySingleton<UserItemService>.instance.RemoveNewItem(ItemType.Charm);
			}
		}

		// Token: 0x06006BEB RID: 27627 RVA: 0x000E361F File Offset: 0x000E181F
		private void OnItemChanged(UserItemsData _, UserItemsData __)
		{
			this.OnBeforeShow(this._viewData);
		}

		// Token: 0x06006BEC RID: 27628 RVA: 0x000E361F File Offset: 0x000E181F
		private void OnItemChanged()
		{
			this.OnBeforeShow(this._viewData);
		}

		// Token: 0x06006BED RID: 27629 RVA: 0x000E3630 File Offset: 0x000E1830
		protected override void OnBeforeShow(object initData)
		{
			HomeCentreView.collectionView = "NewUI/CharmCollection";
			this._viewData = (((CharmCollectionView.ViewData)initData) ?? new CharmCollectionView.ViewData());
			this._excludeEquipRule.excludeRegexes = HttpConstants.Current.common.excludeEquipCharmRegexes;
			this.InitView();
			this.UpdateDataFilter();
			this.ReloadUI();
			this.TriggerTransition(this._viewData.transitionInName);
		}

		// Token: 0x06006BEE RID: 27630 RVA: 0x000E369C File Offset: 0x000E189C
		private void InitView()
		{
			bool flag = this._viewData.viewMode == CharmCollectionView.ViewMode.Collection;
			this.ToggleUnequip.SetIsOnWithoutNotify(true);
			this.TfToggleUnequip.SafeActive(this._viewData.showToggleUnequip);
			this.TfEquipTitle.SafeActive(this._viewData.viewMode == CharmCollectionView.ViewMode.Equip);
			this.TfCollectionTitle.SafeActive(flag);
			this.TabCollection.SafeActive(flag);
			this.InputSearch.SetTextWithoutNotify(string.Empty);
			List<CharmInfo> newCharmInfos = UnitySingleton<UserItemService>.instance.GetNewCharmInfos();
			this._toggleGroup.GetControl(-1).SetNotiCount(flag ? newCharmInfos.Count : 0);
			int i;
			int j;
			for (i = 0; i <= 9; i = j + 1)
			{
				ClassToggleControl control = this._toggleGroup.GetControl(i);
				bool active = this._viewData.filterClasses.Count == 0 || this._viewData.filterClasses.Contains(control.Class);
				control.TfRoot.SafeActive(active);
				control.SetNotiCount(flag ? newCharmInfos.Count((CharmInfo info) => info.@class == (AxieClass)i) : 0);
				j = i;
			}
			if (!this._viewData.keepSelectedClass || !this._toggleGroup.GetActiveControl().TfRoot.gameObject.activeSelf)
			{
				this._toggleGroup.SetActiveControl(-1, false);
			}
		}

		// Token: 0x06006BEF RID: 27631 RVA: 0x000E3814 File Offset: 0x000E1A14
		private void UpdateDataFilter()
		{
			DataFilter<CharmInfo> dataFilter = this._viewData.dataFilter;
			if (dataFilter.BasedItems == null)
			{
				dataFilter.SetItems(Locators.DataSystem.Get<CharmInfos>(null).Items, false);
			}
			bool isEsport = ClientData.CommonData.IsEsportMode;
			ReadOnlyCollection<CharmInfo> baseItems = (from info in dataFilter.BasedItems
			orderby !isEsport && GameServerAPI.UserItems.HasItem(info.itemId) descending, info.Item().displayOrder
			select info).ToList<CharmInfo>().AsReadOnly();
			dataFilter.SetItems(baseItems, true);
			dataFilter.GetRuleAndModify<CharmFilterBySeason>().seasonId = this.DropdownSeason.currentSeason;
			if (this._viewData.viewMode == CharmCollectionView.ViewMode.Collection)
			{
				dataFilter.GetRuleAndModify<CharmfilterByCollectionDisplay>();
			}
			if (this._viewData.viewMode == CharmCollectionView.ViewMode.Equip && !isEsport)
			{
				this.UpdateEquipModeDataRule();
			}
			ClassToggleControl activeControl = this._toggleGroup.GetActiveControl();
			this.UpdateActiveClassRule(activeControl);
			DataFilter<CharmInfo> dataFilter2 = dataFilter;
			dataFilter2.OnChange = (Action)Delegate.Remove(dataFilter2.OnChange, new Action(this.ReloadUI));
			dataFilter.Apply();
			DataFilter<CharmInfo> dataFilter3 = dataFilter;
			dataFilter3.OnChange = (Action)Delegate.Combine(dataFilter3.OnChange, new Action(this.ReloadUI));
		}

		// Token: 0x06006BF0 RID: 27632 RVA: 0x000E3954 File Offset: 0x000E1B54
		private void ReloadUI()
		{
			this.ScrollView.DataSource = this._viewData.dataFilter.FilteredItems;
			this.ScrollView.Rebuild(RebuildType.All);
			bool active = this._viewData.dataFilter.GetRules().Any(delegate(DataFilterRule<CharmInfo> rule)
			{
				ICharmFilterToggle charmFilterToggle = rule as ICharmFilterToggle;
				return charmFilterToggle != null && charmFilterToggle.IsDirty;
			});
			this.ImgFilterNoti.SafeActive(active);
			this.TxtNoCharm.SafeActive(this._viewData.dataFilter.Count == 0);
			int id = UnitySingleton<SeasonService>.instance.GetRecentSeason().id;
			int currentSeason = this.DropdownSeason.currentSeason;
			this.TfEndSeasonWarning.SafeActive(currentSeason == -2 || currentSeason == id);
			this.TfExpiredRuneCharm.SafeActive(currentSeason >= 0 && currentSeason < id);
		}

		// Token: 0x06006BF1 RID: 27633 RVA: 0x000E3A30 File Offset: 0x000E1C30
		private void OnItemCreated(ScrollViewItem viewItem)
		{
			CharmCollectionView.CharmViewControl charmViewControl = new CharmCollectionView.CharmViewControl(viewItem.GetComponent<SimpleCharmView>().Linker);
			charmViewControl.BtnEquip.AddClickListener(delegate
			{
				this.OnEquipCharmClicked(viewItem);
			});
			charmViewControl.BtnUnequip.AddClickListener(delegate
			{
				this.OnUnequipCharmClicked(viewItem);
			});
			charmViewControl.BtnUpgrade.AddClickListener(delegate
			{
				this.OnUpgradeCharmClicked(viewItem);
			});
		}

		// Token: 0x06006BF2 RID: 27634 RVA: 0x000E3AAC File Offset: 0x000E1CAC
		private void OnItemDisplayed(ScrollViewItem viewItem)
		{
			CharmInfo charmInfo = this._viewData.dataFilter.FilteredItems[viewItem.Index];
			SimpleCharmView component = viewItem.GetComponent<SimpleCharmView>();
			component.Setup(charmInfo);
			ValueTuple<int, int, int> quantities = charmInfo.GetQuantities();
			int item = quantities.Item1;
			int item2 = quantities.Item2;
			int item3 = quantities.Item3;
			CharmCollectionView.CharmViewControl charmViewControl = new CharmCollectionView.CharmViewControl(component.Linker);
			charmViewControl.TxtQuantity.SafeActive(this._viewData.showQuantity);
			charmViewControl.GrayscaleControl.SetGrayscaleForce(false);
			if (this._viewData.viewMode != CharmCollectionView.ViewMode.Collection)
			{
				if (this._viewData.viewMode == CharmCollectionView.ViewMode.Equip)
				{
					charmViewControl.BtnEquip.SafeActive(false);
					charmViewControl.BtnUnequip.SafeActive(false);
					charmViewControl.BtnUpgrade.SafeActive(false);
					int num = this.ToggleUnequip.isOn ? item2 : item3;
					charmViewControl.TxtQuantity.SafeText(I2L.avail_number_short.Replace("{number}", string.Format("{0}", num)));
				}
				return;
			}
			if (ClientData.CommonData.IsEsportMode)
			{
				charmViewControl.TfNewBadge.SafeActive(false);
				charmViewControl.TxtQuantity.SafeText(string.Empty);
				charmViewControl.BtnEquip.SafeActive(true);
				charmViewControl.BtnEquip.interactable = true;
				charmViewControl.BtnUnequip.SafeActive(true);
				charmViewControl.BtnUnequip.interactable = (item3 > 0);
				charmViewControl.BtnUpgrade.SafeActive(false);
				return;
			}
			charmViewControl.TfNewBadge.SafeActive(UnitySingleton<UserItemService>.instance.IsNew(charmInfo));
			charmViewControl.TxtQuantity.SafeText(I2L.avail_number_short.Replace("{number}", string.Format("{0}/{1}", item2, item)));
			charmViewControl.TxtQuantity.SafeActive(item > 0);
			charmViewControl.GrayscaleControl.SetGrayscaleForce(item == 0);
			charmViewControl.BtnEquip.SafeActive(item > 0 && this._excludeEquipRule.IsMatch(charmInfo));
			charmViewControl.BtnEquip.interactable = (item2 > 0);
			charmViewControl.BtnUnequip.SafeActive(item > 0);
			charmViewControl.BtnUnequip.interactable = (item3 > 0);
		}

		// Token: 0x06006BF3 RID: 27635 RVA: 0x000E3CD8 File Offset: 0x000E1ED8
		private void OnItemSelected(ScrollViewItem viewItem)
		{
			if (this._viewData.onSelect == null)
			{
				return;
			}
			CharmInfo arg = this._viewData.dataFilter.FilteredItems[viewItem.Index];
			this._viewData.onSelect(this, arg);
		}

		// Token: 0x06006BF4 RID: 27636 RVA: 0x000E3D21 File Offset: 0x000E1F21
		private void OnSeasonChanged()
		{
			this._viewData.dataFilter.GetRuleAndModify<CharmFilterBySeason>().seasonId = this.DropdownSeason.currentSeason;
			this._viewData.dataFilter.Apply();
			this.TriggerTransition("transition_content_only");
		}

		// Token: 0x06006BF5 RID: 27637 RVA: 0x000E3D5F File Offset: 0x000E1F5F
		private void OnInputSearchChanged(string keyword)
		{
			this._viewData.dataFilter.GetRuleAndModify<CharmFilterByKeyword>().keyword = keyword;
			this._viewData.dataFilter.Apply();
		}

		// Token: 0x06006BF6 RID: 27638 RVA: 0x000E3D88 File Offset: 0x000E1F88
		private void OnToggleUnequipChanged(bool isOn)
		{
			this.UpdateEquipModeDataRule();
			this._viewData.dataFilter.Apply();
			this.TriggerTransition("transition_content_only");
		}

		// Token: 0x06006BF7 RID: 27639 RVA: 0x000E3DAC File Offset: 0x000E1FAC
		private void OnActiveClassChanged(ClassToggleControl classToggle)
		{
			this.UpdateActiveClassRule(classToggle);
			this._viewData.dataFilter.Apply();
			this.TriggerTransition("transition_content_only");
		}

		// Token: 0x06006BF8 RID: 27640 RVA: 0x000E3DD4 File Offset: 0x000E1FD4
		private void UpdateActiveClassRule(ClassToggleControl classToggle)
		{
			CharmFilterByClass ruleAndModify = this._viewData.dataFilter.GetRuleAndModify<CharmFilterByClass>();
			if (classToggle.Id == -1)
			{
				ruleAndModify.isAll = classToggle.Toggle.isOn;
				return;
			}
			ruleAndModify.isAll = false;
			ruleAndModify.@class = classToggle.Class;
		}

		// Token: 0x06006BF9 RID: 27641 RVA: 0x000E3E20 File Offset: 0x000E2020
		private void OnFilterClicked()
		{
			UnitySingleton<UIManager>.instance.Show("NewUI/CharmFilterPopup", LayerType.Popup, ViewTransitionType.Active, null, new CharmFilterPopup.ViewData
			{
				filter = this._viewData.dataFilter,
				showOwningGroup = (this._viewData.viewMode == CharmCollectionView.ViewMode.Collection)
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06006BFA RID: 27642 RVA: 0x000E3E78 File Offset: 0x000E2078
		private void OnEquipCharmClicked(ScrollViewItem viewItem)
		{
			CharmInfo charmInfo = this._viewData.dataFilter.FilteredItems[viewItem.Index];
			DataFilter<AxieData> dataFilter = new DataFilter<AxieData>();
			dataFilter.GetRuleAndModify<AxieFilterByEquipCharm>().charmInfo = charmInfo;
			UIManager instance = UnitySingleton<UIManager>.instance;
			string viewName = "NewUI/MyAxies";
			MyAxiesView.ViewData viewData = new MyAxiesView.ViewData();
			viewData.filter = dataFilter;
			viewData.showSyncButton = false;
			viewData.onSelectAxie = delegate(MyAxiesView axiesView, AxieData axieData)
			{
				bool flag = false;
				DataFilter<AxieData> filter = axiesView.GetViewData.filter;
				CharmInfo charmInfo = filter.GetRuleAndModify<AxieFilterByEquipCharm>().charmInfo;
				UserItem userItem = GameServerAPI.UserItems.Find(charmInfo.itemId);
				if (userItem != null)
				{
					if (GameServerAPI.AxieConfigs.Items.SelectMany((AxieConfig x) => x.charmPoints.ToList<KeyValuePair<PartType, CharmPoint>>()).Count((KeyValuePair<PartType, CharmPoint> x) => x.Value.charm == charmInfo.itemId) < userItem.quantity)
					{
						flag = true;
					}
				}
				if (ClientData.CommonData.IsEsportMode)
				{
					flag = true;
				}
				if (!flag)
				{
					axiesView.Hide();
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.no_unequipped_copies_available, true, null, true);
					return;
				}
				AxieProfileView.ViewData initData = new AxieProfileView.ViewData
				{
					axieData = axieData,
					charmToEquip = charmInfo,
					onLastCharmToEquip = delegate()
					{
						axiesView.Hide();
					}
				};
				UnitySingleton<UIManager>.instance.ShowPanel("NewUI/AxieProfile", initData, null, null);
			};
			instance.ShowPanel(viewName, viewData, delegate(IBaseUIView _)
			{
				this.ReloadUI();
			}, null);
		}

		// Token: 0x06006BFB RID: 27643 RVA: 0x000E3F08 File Offset: 0x000E2108
		private void OnUnequipCharmClicked(ScrollViewItem viewItem)
		{
			CharmInfo charmInfo = this._viewData.dataFilter.FilteredItems[viewItem.Index];
			UnitySingleton<UIManager>.instance.Show("NewUI/AxieUnequipCharmPopup", LayerType.Popup, ViewTransitionType.Active, null, new AxieUnequipCharmPopup.ViewData
			{
				charmInfo = charmInfo
			}, LayerQueueType.Normal, "", 0.8f, false, delegate(IBaseUIView _)
			{
				this.ReloadUI();
			});
		}

		// Token: 0x06006BFC RID: 27644 RVA: 0x000072EE File Offset: 0x000054EE
		private void OnUpgradeCharmClicked(ScrollViewItem viewItem)
		{
		}

		// Token: 0x06006BFD RID: 27645 RVA: 0x000E3F68 File Offset: 0x000E2168
		private void UpdateEquipModeDataRule()
		{
			if (this.ToggleUnequip.isOn)
			{
				this._viewData.dataFilter.GetRuleAndModify<CharmFilterByAvailable>();
				this._viewData.dataFilter.RemoveRule<CharmFilterByEquipping>();
				return;
			}
			this._viewData.dataFilter.RemoveRule<CharmFilterByAvailable>();
			this._viewData.dataFilter.GetRuleAndModify<CharmFilterByEquipping>();
		}

		// Token: 0x06006BFE RID: 27646 RVA: 0x000E3FC8 File Offset: 0x000E21C8
		private void TriggerTransition(string name)
		{
			UITransitionController uitransitionController;
			if (base.TryGetComponent<UITransitionController>(out uitransitionController))
			{
				uitransitionController.TriggerTransition(name);
			}
		}

		// Token: 0x17001279 RID: 4729
		// (get) Token: 0x06006BFF RID: 27647 RVA: 0x000E3FE6 File Offset: 0x000E21E6
		public Button BtnClose
		{
			get
			{
				return this._linker.UnsafeGet<Button>(0);
			}
		}

		// Token: 0x1700127A RID: 4730
		// (get) Token: 0x06006C00 RID: 27648 RVA: 0x000E3FF4 File Offset: 0x000E21F4
		public Button BtnFilter
		{
			get
			{
				return this._linker.UnsafeGet<Button>(1);
			}
		}

		// Token: 0x1700127B RID: 4731
		// (get) Token: 0x06006C01 RID: 27649 RVA: 0x000E4002 File Offset: 0x000E2202
		public Button BtnGuide
		{
			get
			{
				return this._linker.UnsafeGet<Button>(2);
			}
		}

		// Token: 0x1700127C RID: 4732
		// (get) Token: 0x06006C02 RID: 27650 RVA: 0x000E4010 File Offset: 0x000E2210
		public ScrollView ScrollView
		{
			get
			{
				return this._linker.UnsafeGet<ScrollView>(3);
			}
		}

		// Token: 0x1700127D RID: 4733
		// (get) Token: 0x06006C03 RID: 27651 RVA: 0x000E401E File Offset: 0x000E221E
		public TextMeshProUGUI TxtNoCharm
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(4);
			}
		}

		// Token: 0x1700127E RID: 4734
		// (get) Token: 0x06006C04 RID: 27652 RVA: 0x000E402C File Offset: 0x000E222C
		public SeasonDropdown DropdownSeason
		{
			get
			{
				return this._linker.UnsafeGet<SeasonDropdown>(5);
			}
		}

		// Token: 0x1700127F RID: 4735
		// (get) Token: 0x06006C05 RID: 27653 RVA: 0x000E403A File Offset: 0x000E223A
		public TMP_InputField InputSearch
		{
			get
			{
				return this._linker.UnsafeGet<TMP_InputField>(6);
			}
		}

		// Token: 0x17001280 RID: 4736
		// (get) Token: 0x06006C06 RID: 27654 RVA: 0x000E4048 File Offset: 0x000E2248
		public Image ImgFilterNoti
		{
			get
			{
				return this._linker.UnsafeGet<Image>(7);
			}
		}

		// Token: 0x17001281 RID: 4737
		// (get) Token: 0x06006C07 RID: 27655 RVA: 0x000E4056 File Offset: 0x000E2256
		public ChangeCollectionTab TabCollection
		{
			get
			{
				return this._linker.UnsafeGet<ChangeCollectionTab>(8);
			}
		}

		// Token: 0x17001282 RID: 4738
		// (get) Token: 0x06006C08 RID: 27656 RVA: 0x000E4064 File Offset: 0x000E2264
		public RectTransform TfEndSeasonWarning
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(9);
			}
		}

		// Token: 0x17001283 RID: 4739
		// (get) Token: 0x06006C09 RID: 27657 RVA: 0x000E4073 File Offset: 0x000E2273
		public RectTransform TfExpiredRuneCharm
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(10);
			}
		}

		// Token: 0x17001284 RID: 4740
		// (get) Token: 0x06006C0A RID: 27658 RVA: 0x000E4082 File Offset: 0x000E2282
		public RectTransform TfEquipTitle
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(11);
			}
		}

		// Token: 0x17001285 RID: 4741
		// (get) Token: 0x06006C0B RID: 27659 RVA: 0x000E4091 File Offset: 0x000E2291
		public RectTransform TfCollectionTitle
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(12);
			}
		}

		// Token: 0x17001286 RID: 4742
		// (get) Token: 0x06006C0C RID: 27660 RVA: 0x000E40A0 File Offset: 0x000E22A0
		public RectTransform TfToggleUnequip
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(13);
			}
		}

		// Token: 0x17001287 RID: 4743
		// (get) Token: 0x06006C0D RID: 27661 RVA: 0x000E40AF File Offset: 0x000E22AF
		public Toggle ToggleUnequip
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(14);
			}
		}

		// Token: 0x17001288 RID: 4744
		// (get) Token: 0x06006C0E RID: 27662 RVA: 0x000E40BE File Offset: 0x000E22BE
		public MonoBehaviourPool PoolClass
		{
			get
			{
				return this._linker.UnsafeGet<MonoBehaviourPool>(15);
			}
		}

		// Token: 0x04002B83 RID: 11139
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04002B84 RID: 11140
		private CharmCollectionView.ViewData _viewData;

		// Token: 0x04002B85 RID: 11141
		private ClassToggleControls _toggleGroup;

		// Token: 0x04002B86 RID: 11142
		private CharmFilterByExcludeRegexes _excludeEquipRule = new CharmFilterByExcludeRegexes();

		// Token: 0x02000B80 RID: 2944
		public enum ViewMode
		{
			// Token: 0x04002B88 RID: 11144
			Collection,
			// Token: 0x04002B89 RID: 11145
			Equip
		}

		// Token: 0x02000B81 RID: 2945
		public class ViewData
		{
			// Token: 0x04002B8A RID: 11146
			public CharmCollectionView.ViewMode viewMode;

			// Token: 0x04002B8B RID: 11147
			public DataFilter<CharmInfo> dataFilter = new DataFilter<CharmInfo>();

			// Token: 0x04002B8C RID: 11148
			public List<AxieClass> filterClasses = new List<AxieClass>();

			// Token: 0x04002B8D RID: 11149
			public Action<CharmCollectionView, CharmInfo> onSelect;

			// Token: 0x04002B8E RID: 11150
			public string transitionInName = "transition_in";

			// Token: 0x04002B8F RID: 11151
			public bool showQuantity = true;

			// Token: 0x04002B90 RID: 11152
			public bool showToggleUnequip;

			// Token: 0x04002B91 RID: 11153
			public bool keepSelectedClass = true;
		}

		// Token: 0x02000B82 RID: 2946
		private class CharmViewControl
		{
			// Token: 0x17001289 RID: 4745
			// (get) Token: 0x06006C13 RID: 27667 RVA: 0x000E411F File Offset: 0x000E231F
			public UIGrayScale GrayscaleControl
			{
				get
				{
					return this._linker.Get<UIGrayScale>("GrayscaleControl");
				}
			}

			// Token: 0x1700128A RID: 4746
			// (get) Token: 0x06006C14 RID: 27668 RVA: 0x000E4131 File Offset: 0x000E2331
			public Button BtnEquip
			{
				get
				{
					return this._linker.Get<Button>("BtnEquip");
				}
			}

			// Token: 0x1700128B RID: 4747
			// (get) Token: 0x06006C15 RID: 27669 RVA: 0x000E4143 File Offset: 0x000E2343
			public Button BtnUnequip
			{
				get
				{
					return this._linker.Get<Button>("BtnUnequip");
				}
			}

			// Token: 0x1700128C RID: 4748
			// (get) Token: 0x06006C16 RID: 27670 RVA: 0x000E4155 File Offset: 0x000E2355
			public Button BtnUpgrade
			{
				get
				{
					return this._linker.Get<Button>("BtnUpgrade");
				}
			}

			// Token: 0x1700128D RID: 4749
			// (get) Token: 0x06006C17 RID: 27671 RVA: 0x000E4167 File Offset: 0x000E2367
			public TextMeshProUGUI TxtUpgrade
			{
				get
				{
					return this._linker.Get<TextMeshProUGUI>("TxtUpgrade");
				}
			}

			// Token: 0x1700128E RID: 4750
			// (get) Token: 0x06006C18 RID: 27672 RVA: 0x000E4179 File Offset: 0x000E2379
			public TextMeshProUGUI TxtQuantity
			{
				get
				{
					return this._linker.Get<TextMeshProUGUI>("TxtQuantity");
				}
			}

			// Token: 0x1700128F RID: 4751
			// (get) Token: 0x06006C19 RID: 27673 RVA: 0x000E418B File Offset: 0x000E238B
			public RectTransform TfNewBadge
			{
				get
				{
					return this._linker.Get<RectTransform>("TfNewBadge");
				}
			}

			// Token: 0x17001290 RID: 4752
			// (get) Token: 0x06006C1A RID: 27674 RVA: 0x000E419D File Offset: 0x000E239D
			public TooltipSource TooltipUpgrade
			{
				get
				{
					return this._linker.Get<TooltipSource>("TooltipUpgrade");
				}
			}

			// Token: 0x06006C1B RID: 27675 RVA: 0x000E41AF File Offset: 0x000E23AF
			public CharmViewControl(ComponentLinker linker)
			{
				this._linker = linker;
				this.BtnEquip.SafeActive(false);
				this.BtnUnequip.SafeActive(false);
				this.BtnUpgrade.SafeActive(false);
				this.TfNewBadge.SafeActive(false);
			}

			// Token: 0x04002B92 RID: 11154
			private ComponentLinker _linker;
		}
	}
}
