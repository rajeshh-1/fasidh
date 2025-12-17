using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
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
	// Token: 0x02000C44 RID: 3140
	public class RuneCollectionView : BaseUIView
	{
		// Token: 0x06006FA4 RID: 28580 RVA: 0x000F06F8 File Offset: 0x000EE8F8
		private void Awake()
		{
			this.BtnClose.AddClickListener(new UnityAction(this.Hide));
			this.BtnGuide.AddClickListener(delegate
			{
				UnitySingleton<UIManager>.instance.Show("Guide/GuideDialog_Rune", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
			});
			this.BtnFilter.AddClickListener(new UnityAction(this.OnFilterClicked));
			this.InputSearch.onValueChanged.AddListener(new UnityAction<string>(this.OnInputSearchChanged));
			SeasonDropdown dropdownSeason = this.DropdownSeason;
			dropdownSeason.onToggleSeasonChange = (Action)Delegate.Combine(dropdownSeason.onToggleSeasonChange, new Action(this.OnSeasonChanged));
			this.ToggleUnequip.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleUnequipChanged));
			this.ToggleMassSelection.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleMassSelection));
			this.MassUpgradeControl.SelectSuitableEvent.AddListener(new UnityAction(this.OnMassUpgrade_SelectSuitable));
			this.MassUpgradeControl.DeselectAllEvent.AddListener(new UnityAction(this.OnMassUpgrade_DeselectAll));
			this.MassUpgradeControl.UpgradeAllEvent.AddListener(new UnityAction(this.OnMassUpgrade_UpgradeAll));
			GameServerAPI.RegisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnItemChanged));
			this._toggleGroup = new ClassToggleControls(this.PoolClass, new Action<ClassToggleControl>(this.OnActiveClassChanged));
			this.ScrollView.FuncItemType = delegate(int _)
			{
				if (this._viewData.viewMode != RuneCollectionView.ViewMode.Upgrade)
				{
					return "cell";
				}
				return "upgrade_cell";
			};
			this.ScrollView.ActionItemCreate = new Action<ScrollViewItem>(this.OnItemCreated);
			this.ScrollView.ActionItemDisplay = new Action<ScrollViewItem>(this.OnItemDisplayed);
			this.ScrollView.ActionItemSelection = new Action<ScrollViewItem>(this.OnItemSelected);
		}

		// Token: 0x06006FA5 RID: 28581 RVA: 0x000F08B7 File Offset: 0x000EEAB7
		private void OnEnable()
		{
			UserItemService instance = UnitySingleton<UserItemService>.instance;
			instance.OnItemChange = (Action)Delegate.Combine(instance.OnItemChange, new Action(this.OnItemChanged));
		}

		// Token: 0x06006FA6 RID: 28582 RVA: 0x000F08DF File Offset: 0x000EEADF
		private void OnDisable()
		{
			UserItemService instance = UnitySingleton<UserItemService>.instance;
			instance.OnItemChange = (Action)Delegate.Remove(instance.OnItemChange, new Action(this.OnItemChanged));
		}

		// Token: 0x06006FA7 RID: 28583 RVA: 0x000F0907 File Offset: 0x000EEB07
		private void OnDestroy()
		{
			GameServerAPI.UnregisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnItemChanged));
		}

		// Token: 0x06006FA8 RID: 28584 RVA: 0x000F091A File Offset: 0x000EEB1A
		protected override void OnBeforeHide()
		{
			if (this._viewData.viewMode == RuneCollectionView.ViewMode.Collection)
			{
				UnitySingleton<UserItemService>.instance.RemoveNewItem(ItemType.Rune);
			}
		}

		// Token: 0x06006FA9 RID: 28585 RVA: 0x000F0934 File Offset: 0x000EEB34
		private void OnItemChanged(UserItemsData _, UserItemsData __)
		{
			this.OnBeforeShow(this._viewData);
		}

		// Token: 0x06006FAA RID: 28586 RVA: 0x000F0934 File Offset: 0x000EEB34
		private void OnItemChanged()
		{
			this.OnBeforeShow(this._viewData);
		}

		// Token: 0x170012E4 RID: 4836
		// (get) Token: 0x06006FAB RID: 28587 RVA: 0x000F0942 File Offset: 0x000EEB42
		public bool IsCollectionMode
		{
			get
			{
				return this._viewData.viewMode == RuneCollectionView.ViewMode.Collection;
			}
		}

		// Token: 0x170012E5 RID: 4837
		// (get) Token: 0x06006FAC RID: 28588 RVA: 0x000F0952 File Offset: 0x000EEB52
		public bool IsEquipMode
		{
			get
			{
				return this._viewData.viewMode == RuneCollectionView.ViewMode.Equip;
			}
		}

		// Token: 0x170012E6 RID: 4838
		// (get) Token: 0x06006FAD RID: 28589 RVA: 0x000F0962 File Offset: 0x000EEB62
		public bool IsUpgradeMode
		{
			get
			{
				return this._viewData.viewMode == RuneCollectionView.ViewMode.Upgrade;
			}
		}

		// Token: 0x06006FAE RID: 28590 RVA: 0x000F0974 File Offset: 0x000EEB74
		protected override void OnBeforeShow(object initData)
		{
			HomeCentreView.collectionView = "NewUI/RuneCollection";
			this._viewData = (((RuneCollectionView.ViewData)initData) ?? new RuneCollectionView.ViewData());
			this._excludeEquipRule.excludeRegexes = HttpConstants.Current.common.excludeEquipRuneRegexes;
			this.InitView();
			this.UpdateDataFilter();
			this.ReloadUI();
			this.TriggerTransition(this._viewData.transitionInName);
			this.ToggleMassSelection.SafeActive(this.IsUpgradeMode);
			this.ToggleMassSelection.SetIsOnWithoutNotify(false);
			this.MassUpgradeControl.SafeActive(false);
			this.OnMassUpgrade_DeselectAll();
		}

		// Token: 0x06006FAF RID: 28591 RVA: 0x000F0A0C File Offset: 0x000EEC0C
		private void InitView()
		{
			bool flag = this._viewData.viewMode == RuneCollectionView.ViewMode.Collection;
			this.ToggleUnequip.SetIsOnWithoutNotify(true);
			this.TfToggleUnequip.SafeActive(this._viewData.showToggleUnequip);
			this.TfEquipTitle.SafeActive(this._viewData.viewMode == RuneCollectionView.ViewMode.Equip);
			this.TfCollectionTitle.SafeActive(flag);
			this.TabCollection.SafeActive(flag);
			this.InputSearch.SetTextWithoutNotify(string.Empty);
			List<RuneInfo> newRuneInfos = UnitySingleton<UserItemService>.instance.GetNewRuneInfos();
			this._toggleGroup.GetControl(-1).SetNotiCount(flag ? newRuneInfos.Count : 0);
			int i;
			int j;
			for (i = 0; i <= 9; i = j + 1)
			{
				ClassToggleControl control = this._toggleGroup.GetControl(i);
				bool active = this._viewData.filterClasses.Count == 0 || this._viewData.filterClasses.Contains(control.Class);
				control.TfRoot.SafeActive(active);
				control.SetNotiCount(flag ? newRuneInfos.Count((RuneInfo info) => info.@class == (AxieClass)i) : 0);
				j = i;
			}
			if (!this._viewData.keepSelectedClass || !this._toggleGroup.GetActiveControl().TfRoot.gameObject.activeSelf)
			{
				this._toggleGroup.SetActiveControl(-1, false);
			}
		}

		// Token: 0x06006FB0 RID: 28592 RVA: 0x000F0B84 File Offset: 0x000EED84
		private void UpdateDataFilter()
		{
			DataFilter<RuneInfo> dataFilter = this._viewData.dataFilter;
			if (dataFilter.BasedItems == null)
			{
				dataFilter.SetItems(Locators.DataSystem.Get<RuneInfos>(null).Items, false);
			}
			bool isEsport = ClientData.CommonData.IsEsportMode;
			ReadOnlyCollection<RuneInfo> baseItems = (from info in dataFilter.BasedItems
			orderby !isEsport && GameServerAPI.UserItems.HasItem(info.itemId) descending, info.Item().displayOrder
			select info).ToList<RuneInfo>().AsReadOnly();
			dataFilter.SetItems(baseItems, true);
			dataFilter.GetRuleAndModify<RuneFilterBySeason>().seasonId = this.DropdownSeason.currentSeason;
			if (this._viewData.viewMode == RuneCollectionView.ViewMode.Collection)
			{
				dataFilter.GetRuleAndModify<RunefilterByCollectionDisplay>();
			}
			if (this._viewData.viewMode == RuneCollectionView.ViewMode.Equip && !isEsport)
			{
				this.UpdateEquipModeDataRule();
			}
			ClassToggleControl activeControl = this._toggleGroup.GetActiveControl();
			this.UpdateActiveClassRule(activeControl);
			DataFilter<RuneInfo> dataFilter2 = dataFilter;
			dataFilter2.OnChange = (Action)Delegate.Remove(dataFilter2.OnChange, new Action(this.ReloadUI));
			dataFilter.Apply();
			DataFilter<RuneInfo> dataFilter3 = dataFilter;
			dataFilter3.OnChange = (Action)Delegate.Combine(dataFilter3.OnChange, new Action(this.ReloadUI));
		}

		// Token: 0x06006FB1 RID: 28593 RVA: 0x000F0CC4 File Offset: 0x000EEEC4
		private void ReloadUI()
		{
			this.ScrollView.DataSource = this._viewData.dataFilter.FilteredItems;
			this.ScrollView.Rebuild(RebuildType.All);
			bool active = this._viewData.dataFilter.GetRules().Any(delegate(DataFilterRule<RuneInfo> rule)
			{
				IRuneFilterToggle runeFilterToggle = rule as IRuneFilterToggle;
				return runeFilterToggle != null && runeFilterToggle.IsDirty;
			});
			this.ImgFilterNoti.SafeActive(active);
			this.TxtNoRune.SafeActive(this._viewData.dataFilter.Count == 0);
			int id = UnitySingleton<SeasonService>.instance.GetRecentSeason().id;
			int currentSeason = this.DropdownSeason.currentSeason;
			this.TfEndSeasonWarning.SafeActive(currentSeason == -2 || currentSeason == id);
			this.TfExpiredRuneCharm.SafeActive(currentSeason >= 0 && currentSeason < id);
		}

		// Token: 0x06006FB2 RID: 28594 RVA: 0x000F0DA0 File Offset: 0x000EEFA0
		private void OnItemCreated(ScrollViewItem viewItem)
		{
			RuneCollectionView.RuneViewControl runeViewControl = new RuneCollectionView.RuneViewControl(viewItem.GetComponent<ICollectionRuneView>().Linker);
			runeViewControl.BtnEquip.AddClickListener(delegate
			{
				this.OnEquipRuneClicked(viewItem);
			});
			runeViewControl.BtnUnequip.AddClickListener(delegate
			{
				this.OnUnequipRuneClicked(viewItem);
			});
			runeViewControl.BtnUpgrade.AddClickListener(delegate
			{
				this.OnUpgradeRuneClicked(viewItem);
			});
		}

		// Token: 0x06006FB3 RID: 28595 RVA: 0x000F0E1C File Offset: 0x000EF01C
		private void OnItemDisplayed(ScrollViewItem viewItem)
		{
			RuneInfo runeInfo = this._viewData.dataFilter.FilteredItems[viewItem.Index];
			ICollectionRuneView component = viewItem.GetComponent<ICollectionRuneView>();
			if (this.IsUpgradeMode)
			{
				UpgradeRuneItemView upgradeRuneItemView = component.ToUpgradeRuneItemView();
				bool isSelected = this.MassUpgradeControl.SelectedRunes.Contains(runeInfo);
				upgradeRuneItemView.Setup(runeInfo);
				upgradeRuneItemView.IsSelected = isSelected;
				upgradeRuneItemView.SelecteEvent.RemoveListener(new UnityAction<bool, ICollectionRuneView>(this.OnRuneView_Select));
				upgradeRuneItemView.SelecteEvent.AddListener(new UnityAction<bool, ICollectionRuneView>(this.OnRuneView_Select));
			}
			else
			{
				component.ToSimpleRuneView().Setup(runeInfo);
			}
			ValueTuple<int, int, int> quantities = runeInfo.GetQuantities();
			int item = quantities.Item1;
			int item2 = quantities.Item2;
			int item3 = quantities.Item3;
			RuneCollectionView.RuneViewControl runeViewControl = new RuneCollectionView.RuneViewControl(component.Linker);
			runeViewControl.TxtQuantity.SafeActive(this._viewData.showQuantity);
			runeViewControl.GrayscaleControl.SetGrayscaleForce(false);
			if (this.IsCollectionMode || this.IsUpgradeMode)
			{
				if (ClientData.CommonData.IsEsportMode)
				{
					runeViewControl.TfNewBadge.SafeActive(false);
					runeViewControl.TxtQuantity.SafeText(string.Empty);
					runeViewControl.BtnUpgrade.SafeActive(false);
					if (this.IsCollectionMode)
					{
						runeViewControl.BtnEquip.SafeActive(true);
						runeViewControl.BtnEquip.interactable = true;
						runeViewControl.BtnUnequip.SafeActive(true);
						runeViewControl.BtnUnequip.interactable = (item3 > 0);
						return;
					}
				}
				else
				{
					runeViewControl.TfNewBadge.SafeActive(UnitySingleton<UserItemService>.instance.IsNew(runeInfo));
					runeViewControl.TxtQuantity.SafeText(I2L.avail_number_short.Replace("{number}", string.Format("{0}/{1}", item2, item)));
					runeViewControl.TxtQuantity.SafeActive(item > 0);
					runeViewControl.GrayscaleControl.SetGrayscaleForce(item == 0);
					if (this.IsCollectionMode)
					{
						runeViewControl.BtnEquip.SafeActive(item > 0 && this._excludeEquipRule.IsMatch(runeInfo));
						runeViewControl.BtnEquip.interactable = (item2 > 0);
						runeViewControl.BtnUnequip.SafeActive(item > 0);
						runeViewControl.BtnUnequip.interactable = (item3 > 0);
					}
					this.SetUpgradeControlState(runeViewControl, runeInfo);
					if (this.IsUpgradeMode)
					{
						component.ToUpgradeRuneItemView().SetMassSelection(this.ToggleMassSelection.isOn);
						return;
					}
				}
			}
			else if (this.IsEquipMode)
			{
				runeViewControl.BtnEquip.SafeActive(false);
				runeViewControl.BtnUnequip.SafeActive(false);
				runeViewControl.BtnUpgrade.SafeActive(false);
				int num = this.ToggleUnequip.isOn ? item2 : item3;
				runeViewControl.TxtQuantity.SafeText(I2L.avail_number_short.Replace("{number}", string.Format("{0}", num)));
			}
		}

		// Token: 0x06006FB4 RID: 28596 RVA: 0x000F10EC File Offset: 0x000EF2EC
		private void OnItemSelected(ScrollViewItem viewItem)
		{
			if (this._viewData.onSelect == null)
			{
				return;
			}
			RuneInfo arg = this._viewData.dataFilter.FilteredItems[viewItem.Index];
			this._viewData.onSelect(this, arg);
		}

		// Token: 0x06006FB5 RID: 28597 RVA: 0x000F1138 File Offset: 0x000EF338
		private void SetUpgradeControlState(RuneCollectionView.RuneViewControl control, RuneInfo runeInfo)
		{
			bool enableUpgradeButtonInRuneView = HttpConstants.Current.common.enableUpgradeButtonInRuneView;
			RuneInfos runeInfos = Locators.DataSystem.Get<RuneInfos>(null);
			UpgradeRuneInfo upgradeInfo = runeInfo.GetUpgradeInfo();
			bool flag = runeInfo.IsBlockingScholar();
			List<RuneInfo> source;
			if (upgradeInfo == null || !enableUpgradeButtonInRuneView || flag || !runeInfos.TryGetRunesWithUpgradeRef(runeInfo.upgradeRefId, out source))
			{
				control.BtnUpgrade.SafeActive(false);
				return;
			}
			source.Sum((RuneInfo info) => info.GetAvailableQuantity());
			int copyRequired = upgradeInfo.copyRequired;
			bool flag2 = DateTime.UtcNow >= upgradeInfo.unlockAt;
			control.BtnUpgrade.SafeActive(true);
			control.TooltipUpgrade.staticText = I2L.SafeGet("upgrade_rune_unlock_at", null, null).Replace("{time}", upgradeInfo.unlockAt.ToString());
			control.TooltipUpgrade.enabled = !flag2;
		}

		// Token: 0x06006FB6 RID: 28598 RVA: 0x000F1222 File Offset: 0x000EF422
		private void OnActiveClassChanged(ClassToggleControl classToggle)
		{
			this.UpdateActiveClassRule(classToggle);
			this._viewData.dataFilter.Apply();
			this.TriggerTransition("transition_content_only");
		}

		// Token: 0x06006FB7 RID: 28599 RVA: 0x000F1248 File Offset: 0x000EF448
		private void UpdateActiveClassRule(ClassToggleControl classToggle)
		{
			RuneFilterByClass ruleAndModify = this._viewData.dataFilter.GetRuleAndModify<RuneFilterByClass>();
			if (classToggle.Id == -1)
			{
				ruleAndModify.isAll = classToggle.Toggle.isOn;
				return;
			}
			ruleAndModify.isAll = false;
			ruleAndModify.@class = classToggle.Class;
		}

		// Token: 0x06006FB8 RID: 28600 RVA: 0x000F1294 File Offset: 0x000EF494
		private void OnToggleUnequipChanged(bool isOn)
		{
			this.UpdateEquipModeDataRule();
			this._viewData.dataFilter.Apply();
			this.TriggerTransition("transition_content_only");
		}

		// Token: 0x06006FB9 RID: 28601 RVA: 0x000F12B8 File Offset: 0x000EF4B8
		private void OnToggleMassSelection(bool isOn)
		{
			this._isMassSelection = isOn;
			this.MassUpgradeControl.SafeActive(isOn);
			this.ScrollView.Rebuild(RebuildType.All);
		}

		// Token: 0x06006FBA RID: 28602 RVA: 0x000F12D9 File Offset: 0x000EF4D9
		private void OnSeasonChanged()
		{
			this._viewData.dataFilter.GetRuleAndModify<RuneFilterBySeason>().seasonId = this.DropdownSeason.currentSeason;
			this._viewData.dataFilter.Apply();
			this.TriggerTransition("transition_content_only");
		}

		// Token: 0x06006FBB RID: 28603 RVA: 0x000F1317 File Offset: 0x000EF517
		private void OnInputSearchChanged(string keyword)
		{
			this._viewData.dataFilter.GetRuleAndModify<RuneFilterByKeyword>().keyword = keyword;
			this._viewData.dataFilter.Apply();
		}

		// Token: 0x06006FBC RID: 28604 RVA: 0x000F1340 File Offset: 0x000EF540
		private void OnFilterClicked()
		{
			UnitySingleton<UIManager>.instance.Show("NewUI/RuneFilterPopup", LayerType.Popup, ViewTransitionType.Active, null, new RuneFilterPopup.ViewData
			{
				filter = this._viewData.dataFilter,
				showOwningGroup = (this._viewData.viewMode == RuneCollectionView.ViewMode.Collection)
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06006FBD RID: 28605 RVA: 0x000F1398 File Offset: 0x000EF598
		private void OnEquipRuneClicked(ScrollViewItem viewItem)
		{
			RuneInfo runeInfo = this._viewData.dataFilter.FilteredItems[viewItem.Index];
			DataFilter<AxieData> dataFilter = new DataFilter<AxieData>();
			dataFilter.GetRuleAndModify<AxieFilterByEquipRune>().runeInfo = runeInfo;
			dataFilter.SetItems(GameServerAPI.AxiesData.Items, true);
			dataFilter.Apply();
			if (dataFilter.Count == 0)
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.no_axie_to_equip_item_iventory, true, null, true);
				return;
			}
			UIManager instance = UnitySingleton<UIManager>.instance;
			string viewName = "NewUI/MyAxies";
			MyAxiesView.ViewData viewData = new MyAxiesView.ViewData();
			viewData.filter = dataFilter;
			viewData.showSyncButton = false;
			viewData.onSelectAxie = delegate(MyAxiesView axiesView, AxieData axieData)
			{
				bool flag = false;
				RuneInfo runeInfo = axiesView.GetViewData.filter.GetRuleAndModify<AxieFilterByEquipRune>().runeInfo;
				UserItem userItem = GameServerAPI.UserItems.Find(runeInfo.itemId);
				if (userItem != null && GameServerAPI.AxieConfigs.Items.Count((AxieConfig x) => x.runes.Contains(runeInfo.itemId)) < userItem.quantity)
				{
					flag = true;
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
					runeToEquip = runeInfo,
					onLastRuneToEquip = delegate()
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

		// Token: 0x06006FBE RID: 28606 RVA: 0x000F1460 File Offset: 0x000EF660
		private void OnUnequipRuneClicked(ScrollViewItem viewItem)
		{
			RuneInfo runeInfo = this._viewData.dataFilter.FilteredItems[viewItem.Index];
			UnitySingleton<UIManager>.instance.Show("NewUI/AxieUnequipRunePopup", LayerType.Popup, ViewTransitionType.Active, null, new AxieUnequipRunePopup.ViewData
			{
				runeInfo = runeInfo
			}, LayerQueueType.Normal, "", 0.8f, false, delegate(IBaseUIView _)
			{
				this.ReloadUI();
			});
		}

		// Token: 0x06006FBF RID: 28607 RVA: 0x000F14C0 File Offset: 0x000EF6C0
		private void OnUpgradeRuneClicked(ScrollViewItem viewItem)
		{
			RuneInfo runeInfo = this._viewData.dataFilter.FilteredItems[viewItem.Index];
			UnitySingleton<UIManager>.instance.ShowPanel("NewUI/RuneUpgrade", new RuneUpgradeView.ViewData
			{
				runeInfo = runeInfo
			}, null, null);
		}

		// Token: 0x06006FC0 RID: 28608 RVA: 0x000F1508 File Offset: 0x000EF708
		private void OnRuneView_Select(bool isSelected, ICollectionRuneView runeView)
		{
			if (isSelected && !this.MassUpgradeControl.SelectedRunes.Contains(runeView.RuneInfo))
			{
				this.MassUpgradeControl.Select(runeView.RuneInfo);
				return;
			}
			if (!isSelected && this.MassUpgradeControl.SelectedRunes.Contains(runeView.RuneInfo))
			{
				this.MassUpgradeControl.Deselect(runeView.RuneInfo);
			}
		}

		// Token: 0x06006FC1 RID: 28609 RVA: 0x000F1570 File Offset: 0x000EF770
		private void OnMassUpgrade_SelectSuitable()
		{
			foreach (RuneInfo runeInfo in this._viewData.dataFilter.FilteredItems)
			{
				if (runeInfo.IsReadyToQuickUpgrade())
				{
					this.MassUpgradeControl.Select(runeInfo);
				}
			}
			this.ScrollView.Rebuild(RebuildType.All);
		}

		// Token: 0x06006FC2 RID: 28610 RVA: 0x000F15E0 File Offset: 0x000EF7E0
		private void OnMassUpgrade_DeselectAll()
		{
			foreach (RuneInfo runeInfo in new List<RuneInfo>(this.MassUpgradeControl.SelectedRunes))
			{
				this.MassUpgradeControl.Deselect(runeInfo);
			}
			this.ScrollView.Rebuild(RebuildType.All);
		}

		// Token: 0x06006FC3 RID: 28611 RVA: 0x000F1650 File Offset: 0x000EF850
		private void OnMassUpgrade_UpgradeAll()
		{
			RuneCollectionView.<OnMassUpgrade_UpgradeAll>d__39 <OnMassUpgrade_UpgradeAll>d__;
			<OnMassUpgrade_UpgradeAll>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnMassUpgrade_UpgradeAll>d__.<>4__this = this;
			<OnMassUpgrade_UpgradeAll>d__.<>1__state = -1;
			<OnMassUpgrade_UpgradeAll>d__.<>t__builder.Start<RuneCollectionView.<OnMassUpgrade_UpgradeAll>d__39>(ref <OnMassUpgrade_UpgradeAll>d__);
		}

		// Token: 0x06006FC4 RID: 28612 RVA: 0x000F1688 File Offset: 0x000EF888
		private void UpdateEquipModeDataRule()
		{
			if (this.ToggleUnequip.isOn)
			{
				this._viewData.dataFilter.GetRuleAndModify<RuneFilterByAvailable>();
				this._viewData.dataFilter.RemoveRule<RuneFilterByEquipping>();
				return;
			}
			this._viewData.dataFilter.RemoveRule<RuneFilterByAvailable>();
			this._viewData.dataFilter.GetRuleAndModify<RuneFilterByEquipping>();
		}

		// Token: 0x06006FC5 RID: 28613 RVA: 0x000F16E8 File Offset: 0x000EF8E8
		private void TriggerTransition(string name)
		{
			UITransitionController uitransitionController;
			if (base.TryGetComponent<UITransitionController>(out uitransitionController))
			{
				uitransitionController.TriggerTransition(name);
			}
		}

		// Token: 0x170012E7 RID: 4839
		// (get) Token: 0x06006FC6 RID: 28614 RVA: 0x000F1706 File Offset: 0x000EF906
		public Button BtnClose
		{
			get
			{
				return this._linker.UnsafeGet<Button>(0);
			}
		}

		// Token: 0x170012E8 RID: 4840
		// (get) Token: 0x06006FC7 RID: 28615 RVA: 0x000F1714 File Offset: 0x000EF914
		public Button BtnFilter
		{
			get
			{
				return this._linker.UnsafeGet<Button>(1);
			}
		}

		// Token: 0x170012E9 RID: 4841
		// (get) Token: 0x06006FC8 RID: 28616 RVA: 0x000F1722 File Offset: 0x000EF922
		public Button BtnGuide
		{
			get
			{
				return this._linker.UnsafeGet<Button>(2);
			}
		}

		// Token: 0x170012EA RID: 4842
		// (get) Token: 0x06006FC9 RID: 28617 RVA: 0x000F1730 File Offset: 0x000EF930
		public ScrollView ScrollView
		{
			get
			{
				return this._linker.UnsafeGet<ScrollView>(3);
			}
		}

		// Token: 0x170012EB RID: 4843
		// (get) Token: 0x06006FCA RID: 28618 RVA: 0x000F173E File Offset: 0x000EF93E
		public TextMeshProUGUI TxtNoRune
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(4);
			}
		}

		// Token: 0x170012EC RID: 4844
		// (get) Token: 0x06006FCB RID: 28619 RVA: 0x000F174C File Offset: 0x000EF94C
		public SeasonDropdown DropdownSeason
		{
			get
			{
				return this._linker.UnsafeGet<SeasonDropdown>(5);
			}
		}

		// Token: 0x170012ED RID: 4845
		// (get) Token: 0x06006FCC RID: 28620 RVA: 0x000F175A File Offset: 0x000EF95A
		public TMP_InputField InputSearch
		{
			get
			{
				return this._linker.UnsafeGet<TMP_InputField>(6);
			}
		}

		// Token: 0x170012EE RID: 4846
		// (get) Token: 0x06006FCD RID: 28621 RVA: 0x000F1768 File Offset: 0x000EF968
		public RectTransform ImgFilterNoti
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(7);
			}
		}

		// Token: 0x170012EF RID: 4847
		// (get) Token: 0x06006FCE RID: 28622 RVA: 0x000F1776 File Offset: 0x000EF976
		public RectTransform TabCollection
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(8);
			}
		}

		// Token: 0x170012F0 RID: 4848
		// (get) Token: 0x06006FCF RID: 28623 RVA: 0x000F1784 File Offset: 0x000EF984
		public RectTransform TfEndSeasonWarning
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(9);
			}
		}

		// Token: 0x170012F1 RID: 4849
		// (get) Token: 0x06006FD0 RID: 28624 RVA: 0x000F1793 File Offset: 0x000EF993
		public RectTransform TfExpiredRuneCharm
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(10);
			}
		}

		// Token: 0x170012F2 RID: 4850
		// (get) Token: 0x06006FD1 RID: 28625 RVA: 0x000F17A2 File Offset: 0x000EF9A2
		public RectTransform TfEquipTitle
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(11);
			}
		}

		// Token: 0x170012F3 RID: 4851
		// (get) Token: 0x06006FD2 RID: 28626 RVA: 0x000F17B1 File Offset: 0x000EF9B1
		public RectTransform TfCollectionTitle
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(12);
			}
		}

		// Token: 0x170012F4 RID: 4852
		// (get) Token: 0x06006FD3 RID: 28627 RVA: 0x000F17C0 File Offset: 0x000EF9C0
		public RectTransform TfToggleUnequip
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(13);
			}
		}

		// Token: 0x170012F5 RID: 4853
		// (get) Token: 0x06006FD4 RID: 28628 RVA: 0x000F17CF File Offset: 0x000EF9CF
		public Toggle ToggleUnequip
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(14);
			}
		}

		// Token: 0x170012F6 RID: 4854
		// (get) Token: 0x06006FD5 RID: 28629 RVA: 0x000F17DE File Offset: 0x000EF9DE
		public MonoBehaviourPool PoolClass
		{
			get
			{
				return this._linker.UnsafeGet<MonoBehaviourPool>(15);
			}
		}

		// Token: 0x170012F7 RID: 4855
		// (get) Token: 0x06006FD6 RID: 28630 RVA: 0x000F17ED File Offset: 0x000EF9ED
		public Toggle ToggleMassSelection
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(16);
			}
		}

		// Token: 0x170012F8 RID: 4856
		// (get) Token: 0x06006FD7 RID: 28631 RVA: 0x000F17FC File Offset: 0x000EF9FC
		public MassUpgradeControl MassUpgradeControl
		{
			get
			{
				return this._linker.UnsafeGet<MassUpgradeControl>(17);
			}
		}

		// Token: 0x04002E27 RID: 11815
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04002E28 RID: 11816
		private RuneCollectionView.ViewData _viewData;

		// Token: 0x04002E29 RID: 11817
		private ClassToggleControls _toggleGroup;

		// Token: 0x04002E2A RID: 11818
		private RuneFilterByExcludeRegexes _excludeEquipRule = new RuneFilterByExcludeRegexes();

		// Token: 0x04002E2B RID: 11819
		private bool _isMassSelection;

		// Token: 0x02000C45 RID: 3141
		public enum ViewMode
		{
			// Token: 0x04002E2D RID: 11821
			Collection,
			// Token: 0x04002E2E RID: 11822
			Equip,
			// Token: 0x04002E2F RID: 11823
			Upgrade
		}

		// Token: 0x02000C46 RID: 3142
		public class ViewData
		{
			// Token: 0x04002E30 RID: 11824
			public RuneCollectionView.ViewMode viewMode;

			// Token: 0x04002E31 RID: 11825
			public DataFilter<RuneInfo> dataFilter = new DataFilter<RuneInfo>();

			// Token: 0x04002E32 RID: 11826
			public List<AxieClass> filterClasses = new List<AxieClass>();

			// Token: 0x04002E33 RID: 11827
			public Action<RuneCollectionView, RuneInfo> onSelect;

			// Token: 0x04002E34 RID: 11828
			public string transitionInName = "transition_in";

			// Token: 0x04002E35 RID: 11829
			public bool showQuantity = true;

			// Token: 0x04002E36 RID: 11830
			public bool showToggleUnequip;

			// Token: 0x04002E37 RID: 11831
			public bool keepSelectedClass = true;
		}

		// Token: 0x02000C47 RID: 3143
		private class RuneViewControl
		{
			// Token: 0x170012F9 RID: 4857
			// (get) Token: 0x06006FDE RID: 28638 RVA: 0x000F1880 File Offset: 0x000EFA80
			public UIGrayScale GrayscaleControl
			{
				get
				{
					return this._linker.Get<UIGrayScale>("GrayscaleControl");
				}
			}

			// Token: 0x170012FA RID: 4858
			// (get) Token: 0x06006FDF RID: 28639 RVA: 0x000F1892 File Offset: 0x000EFA92
			public Button BtnEquip
			{
				get
				{
					return this._linker.Get<Button>("BtnEquip");
				}
			}

			// Token: 0x170012FB RID: 4859
			// (get) Token: 0x06006FE0 RID: 28640 RVA: 0x000F18A4 File Offset: 0x000EFAA4
			public Button BtnUnequip
			{
				get
				{
					return this._linker.Get<Button>("BtnUnequip");
				}
			}

			// Token: 0x170012FC RID: 4860
			// (get) Token: 0x06006FE1 RID: 28641 RVA: 0x000F18B6 File Offset: 0x000EFAB6
			public Button BtnUpgrade
			{
				get
				{
					return this._linker.Get<Button>("BtnUpgrade");
				}
			}

			// Token: 0x170012FD RID: 4861
			// (get) Token: 0x06006FE2 RID: 28642 RVA: 0x000F18C8 File Offset: 0x000EFAC8
			public TextMeshProUGUI TxtUpgrade
			{
				get
				{
					return this._linker.Get<TextMeshProUGUI>("TxtUpgrade");
				}
			}

			// Token: 0x170012FE RID: 4862
			// (get) Token: 0x06006FE3 RID: 28643 RVA: 0x000F18DA File Offset: 0x000EFADA
			public TextMeshProUGUI TxtQuantity
			{
				get
				{
					return this._linker.Get<TextMeshProUGUI>("TxtQuantity");
				}
			}

			// Token: 0x170012FF RID: 4863
			// (get) Token: 0x06006FE4 RID: 28644 RVA: 0x000F18EC File Offset: 0x000EFAEC
			public RectTransform TfNewBadge
			{
				get
				{
					return this._linker.Get<RectTransform>("TfNewBadge");
				}
			}

			// Token: 0x17001300 RID: 4864
			// (get) Token: 0x06006FE5 RID: 28645 RVA: 0x000F18FE File Offset: 0x000EFAFE
			public TooltipSource TooltipUpgrade
			{
				get
				{
					return this._linker.Get<TooltipSource>("TooltipUpgrade");
				}
			}

			// Token: 0x06006FE6 RID: 28646 RVA: 0x000F1910 File Offset: 0x000EFB10
			public RuneViewControl(ComponentLinker linker)
			{
				this._linker = linker;
				this.BtnEquip.SafeActive(false);
				this.BtnUnequip.SafeActive(false);
				this.BtnUpgrade.SafeActive(false);
				this.TfNewBadge.SafeActive(false);
			}

			// Token: 0x04002E38 RID: 11832
			private ComponentLinker _linker;
		}
	}
}
