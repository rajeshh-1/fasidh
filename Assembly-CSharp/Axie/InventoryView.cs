using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Axie.UITransition;
using AxieCore.Singleton;
using Core;
using Home.HomePvE;
using JetBrains.Annotations;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000CA6 RID: 3238
	public class InventoryView : BaseUIView
	{
		// Token: 0x060071B8 RID: 29112 RVA: 0x000F87AA File Offset: 0x000F69AA
		private void OnEnable()
		{
			base.StartCoroutine("ScheduleTimers");
		}

		// Token: 0x060071B9 RID: 29113 RVA: 0x000F87B8 File Offset: 0x000F69B8
		private IEnumerator ScheduleTimers()
		{
			WaitForSeconds wait = new WaitForSeconds(0.25f);
			for (;;)
			{
				this.UpdateTimerBlessing();
				yield return wait;
			}
			yield break;
		}

		// Token: 0x060071BA RID: 29114 RVA: 0x000F87C8 File Offset: 0x000F69C8
		private void UpdateTimerBlessing()
		{
			if (this.userBlessing == null)
			{
				return;
			}
			if (this.currentItemView == null)
			{
				return;
			}
			ItemInfo item = this.currentItemView.item;
			if (item == null || item.itemType != ItemType.Booster)
			{
				return;
			}
			string text = this.currentItemView.item.LDesc();
			long num = this.userBlessing.expiredAt - DateTime.UtcNow.ToUnixTimeS();
			string str = I2L.booster_time_left_in_use.Replace("{duration}", num.GetSimpleTimeFormat(false));
			if (num > 0L)
			{
				text = text + "\n\n<b>" + str + "</b>";
			}
			this.tmpDescription.SafeText(text);
		}

		// Token: 0x060071BB RID: 29115 RVA: 0x000F8869 File Offset: 0x000F6A69
		private void Start()
		{
			GameServerAPI.RegisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemsChange));
		}

		// Token: 0x060071BC RID: 29116 RVA: 0x000F887C File Offset: 0x000F6A7C
		private void OnDestroy()
		{
			if (Main.quitting)
			{
				return;
			}
			GameServerAPI.UnregisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemsChange));
		}

		// Token: 0x060071BD RID: 29117 RVA: 0x000F8897 File Offset: 0x000F6A97
		private void OnUserItemsChange(UserItemsData o, UserItemsData n)
		{
			this.Reload();
		}

		// Token: 0x060071BE RID: 29118 RVA: 0x000F88A0 File Offset: 0x000F6AA0
		protected override void OnBeforeShow(object initData)
		{
			this.initialized = false;
			this.viewData = (initData as InventoryView.ViewData);
			DataSystem instance = Locator<DataSystem>.Instance;
			if (this.itemConverts == null)
			{
				this.itemConverts = instance.Get<ItemConvertInfos>(null);
			}
			if (this.itemPacks == null)
			{
				this.itemPacks = instance.Get<ItemPackInfos>(null);
			}
			this.CloseAllExtraViews();
			this.Reload();
		}

		// Token: 0x060071BF RID: 29119 RVA: 0x000F88FC File Offset: 0x000F6AFC
		protected override void OnHided()
		{
			this.initialized = false;
		}

		// Token: 0x060071C0 RID: 29120 RVA: 0x000F8905 File Offset: 0x000F6B05
		private void CloseAllExtraViews()
		{
			this.openRandomItemView.SafeActive(false);
			this.openSelectItemView.SafeActive(false);
		}

		// Token: 0x060071C1 RID: 29121 RVA: 0x000F8920 File Offset: 0x000F6B20
		private void Reload()
		{
			DataSystem instance = Locator<DataSystem>.Instance;
			ItemInfos items = instance.Get<ItemInfos>(null);
			AvatarInfos avatars = instance.Get<AvatarInfos>(null);
			BorderInfos borders = instance.Get<BorderInfos>(null);
			List<UserItem> list = GameServerAPI.UserItems.Items.Where(delegate(UserItem userItem)
			{
				if (userItem.quantity <= 0)
				{
					return false;
				}
				ItemInfo itemInfo = items.Get(userItem.itemID);
				return itemInfo != null && itemInfo.inventoryDisplay;
			}).ToList<UserItem>();
			InventoryView.ViewData viewData = this.viewData;
			if (((viewData != null) ? viewData.items : null) != null)
			{
				this.userItems = this.viewData.items();
				this.userItems.RemoveAll((UserItem r) => r.quantity <= 0);
			}
			else
			{
				this.userItems = list;
			}
			TMP_Text tmp = this.titleText;
			InventoryView.ViewData viewData2 = this.viewData;
			object text;
			if (!((viewData2 != null) ? viewData2.title : null).IsOk())
			{
				text = I2L.inventory;
			}
			else
			{
				InventoryView.ViewData viewData3 = this.viewData;
				text = ((viewData3 != null) ? viewData3.title : null);
			}
			tmp.SafeText(text);
			this.userItems.RemoveAll((UserItem userItem) => avatars.Any((AvatarInfo avatar) => avatar.unlocked && avatar.itemId == userItem.itemID) || borders.Any((BorderInfo border) => border.unlocked && border.itemId == userItem.itemID));
			List<string> sortedIds = (from i in items
			where this.userItems.Any((UserItem u) => u.itemID == i.id)
			select i into x
			orderby x.displayOrder, x.id
			select x.id).ToList<string>();
			this.userItems.Sort((UserItem a, UserItem b) => sortedIds.IndexOf(a.itemID).CompareTo(sortedIds.IndexOf(b.itemID)));
			this.listUserItemView.Setup(this.userItems, true);
			this.listUserItemView.SetTooltip(true);
			this.initialized = true;
			this.currentRuneInfo = null;
			this.currentCharmInfo = null;
			this.currentItemView = null;
			this.currentView = null;
			this.tmpSearchField.text = string.Empty;
			this.listCategory.Init();
			this.HideCategoryTabWithNoItem();
			this.SelectFirstValidCategory();
			this.Filter();
			this.SelectFirstValidItem();
			this.txtEmptyInventory.SafeActive(this.userItems.Count == 0);
			this.txtEmptyInventory.text = I2L.empty_inventory_label;
		}

		// Token: 0x060071C2 RID: 29122 RVA: 0x000F8B7D File Offset: 0x000F6D7D
		private void SelectFirstValidCategory()
		{
			if (this.listCategory.IsShowingValidCategory())
			{
				this.listCategory.SelectCurrentCategory();
				return;
			}
			this.listCategory.SelectFirstShowingCategory();
		}

		// Token: 0x060071C3 RID: 29123 RVA: 0x000F8BA4 File Offset: 0x000F6DA4
		private void SelectFirstValidItem()
		{
			InventoryView.<>c__DisplayClass32_0 CS$<>8__locals1 = new InventoryView.<>c__DisplayClass32_0();
			InventoryView.<>c__DisplayClass32_0 CS$<>8__locals2 = CS$<>8__locals1;
			ItemInfo item = this.itemDetail.item;
			CS$<>8__locals2.currentItemId = ((item != null) ? item.id : null);
			bool flag = false;
			if (!CS$<>8__locals1.currentItemId.IsNullOrEmpty())
			{
				UserItem userItem = this.userItems.FirstOrDefault((UserItem x) => x.itemID == CS$<>8__locals1.currentItemId);
				if (userItem != null && this.listUserItemView.IsShowing(userItem) && userItem.quantity > 0)
				{
					ItemView itemView = this.listUserItemView.itemViews.FirstOrDefault((ItemView x) => x.item.id == CS$<>8__locals1.currentItemId);
					if (itemView != null)
					{
						this.SelectItemWithoutTransition(itemView);
						flag = true;
					}
				}
			}
			if (!flag)
			{
				ItemView itemView2 = this.listUserItemView.itemViews.FirstOrDefault((ItemView x) => x.gameObject.activeSelf);
				this.SelectItemWithoutTransition(itemView2);
			}
		}

		// Token: 0x060071C4 RID: 29124 RVA: 0x000F8C80 File Offset: 0x000F6E80
		private void SelectItemWithoutTransition(ItemView itemView)
		{
			this.UpdateCurrentView(itemView);
			if (itemView == null)
			{
				return;
			}
			this.listUserItemView.OnItemChangeWithoutNoti(itemView);
			this.OnItemViewChanged(itemView);
			this.OnTransitionComplete();
		}

		// Token: 0x060071C5 RID: 29125 RVA: 0x000F8CAC File Offset: 0x000F6EAC
		private void HideCategoryTabWithNoItem()
		{
			List<string> list = new List<string>(from x in this.listCategory.listCategorySprites
			select x.category);
			IEnumerable<string> enumerable = from userItem in this.userItems
			select userItem.itemID;
			DataSystem instance = Locator<DataSystem>.Instance;
			foreach (string id in enumerable)
			{
				ItemInfo itemInfo = instance.Get<ItemInfos>(null).Get(id);
				if (itemInfo != null && list.Contains(itemInfo.category.ToString()))
				{
					list.Remove(itemInfo.category.ToString());
					if (list.Count == 0)
					{
						break;
					}
				}
			}
			this.listCategory.HideCategories(list);
		}

		// Token: 0x060071C6 RID: 29126 RVA: 0x000F8DB0 File Offset: 0x000F6FB0
		public void OnCategoryChange(string category)
		{
			this.tmpSearchField.text = string.Empty;
			this.Filter();
			this.SelectFirstValidItem();
			UITransitionController component = base.GetComponent<UITransitionController>();
			if (component == null)
			{
				return;
			}
			component.TriggerTransition("transition_switch");
		}

		// Token: 0x060071C7 RID: 29127 RVA: 0x000F8DE3 File Offset: 0x000F6FE3
		public void OnItemViewChanged(ItemView itemView)
		{
			if (itemView == null)
			{
				return;
			}
			this.currentItemView = itemView;
		}

		// Token: 0x060071C8 RID: 29128 RVA: 0x000F8DF8 File Offset: 0x000F6FF8
		[UsedImplicitly]
		public void OnTransitionComplete()
		{
			if (this.currentItemView == null)
			{
				return;
			}
			ItemInfo item = this.currentItemView.item;
			UserItem userItem = this.currentItemView.userItem;
			this.itemDetail.Setup(userItem);
			this.tmpDescription.SafeText(item.LDesc());
			this.SetupWarnings(item);
			ItemPackInfo itemPackInfo = null;
			int num = 1;
			if (item.packId.IsOk())
			{
				itemPackInfo = this.itemPacks.Get(item.packId);
			}
			else if (item.category == ItemCategory.Pack || item.category == ItemCategory.Special)
			{
				ItemConvertInfo itemConvertInfo = this.itemConverts.FirstOrDefault((ItemConvertInfo x) => x.fromId == item.id && x.toPackId.IsOk());
				if (itemConvertInfo != null)
				{
					itemPackInfo = this.itemPacks.Get(itemConvertInfo.toPackId);
					num = itemConvertInfo.fromQuantity;
				}
			}
			this.currentOpenItemView.SafeActive(false);
			this.buttonUseItem.SafeActive(false);
			this.buttonUseItem.SafeInteractable(true);
			this.currentOpenItemView = null;
			this.userBlessing = null;
			string text = string.Empty;
			if (itemPackInfo != null)
			{
				text = I2L.open;
				if (itemPackInfo.packType == PackType.Selection)
				{
					int maxQuantity = Math.Min(userItem.quantity / num, HttpConstants.Current.common.maxOpenSelectionQuantity);
					this.openSelectItemView.Setup(itemPackInfo, maxQuantity);
					this.currentOpenItemView = this.openSelectItemView.transform;
					this.buttonUseItem.SafeActive(true);
				}
				else
				{
					int maxQuantity2 = Math.Min(userItem.quantity / num, HttpConstants.Current.common.maxOpenRandomQuantity);
					this.openRandomItemView.Setup(itemPackInfo, maxQuantity2);
					this.currentOpenItemView = this.openRandomItemView.transform;
					this.buttonUseItem.SafeActive(true);
				}
			}
			else if (item.itemType == ItemType.Booster)
			{
				text = I2L.use_axp_potion;
				this.buttonUseItem.SafeActive(true);
				DataSystem instance = Locator<DataSystem>.Instance;
				PotionInfo potionInfo = instance.Get<PotionInfos>(null).Get(item.id);
				if (potionInfo != null)
				{
					UserBlessingData userBlessingData = instance.Get<UserBlessingData>(null);
					this.userBlessing = userBlessingData.Get(potionInfo.gain);
					this.UpdateTimerBlessing();
				}
			}
			this.currentRuneInfo = null;
			this.currentCharmInfo = null;
			this.txtTitleEquipped.SafeActive(false);
			this.txtEquipped.SafeActive(false);
			this.txtTitleUnequipped.SafeActive(false);
			this.txtUnequipped.SafeActive(false);
			this.btnEquip.SafeActive(false);
			this.txtPotentialPoint.SafeActive(false);
			if (userItem != null)
			{
				DataSystem instance2 = Locator<DataSystem>.Instance;
				CharmInfos charmInfos = instance2.Get<CharmInfos>(null);
				RuneInfos runeInfos = instance2.Get<RuneInfos>(null);
				CharmInfo charmInfo = charmInfos.Get(userItem.itemID);
				if (charmInfo != null)
				{
					this.UpdateCharmEquipView(charmInfo, userItem.quantity);
				}
				else
				{
					RuneInfo runeInfo = runeInfos.Get(userItem.itemID);
					if (runeInfo != null)
					{
						this.UpdateRuneEquipView(runeInfo, userItem.quantity);
					}
				}
			}
			InventoryView.ViewData viewData = this.viewData;
			if (((viewData != null) ? viewData.onSelect : null) != null)
			{
				this.buttonUseItem.SafeActive(true);
				this.buttonUseItem.SafeInteractable(item.IsUsable());
			}
			TMP_Text componentInChildren = this.buttonUseItem.GetComponentInChildren<TextMeshProUGUI>();
			InventoryView.ViewData viewData2 = this.viewData;
			componentInChildren.SafeText(((viewData2 != null) ? viewData2.buttonText : null) ?? text);
			this.RebuildLayout_ForChildren(this.panelDetailContent, null);
		}

		// Token: 0x060071C9 RID: 29129 RVA: 0x000F915C File Offset: 0x000F735C
		private void SetupWarnings(ItemInfo item)
		{
			this.txtWarningUsable.SafeText(item.UsableString());
			this.txtWarningUsable.SafeActive(!item.IsUsable());
			this.flagGrayscale.SetGrayscaleForce((float)(item.IsUsable() ? 0 : 1));
			this.txtWarningExpire.SafeText(item.ExpiredString());
			this.txtWarningExpire.SafeActive(item.CanExpire());
			this.txtWarningSeasonal.SafeText(I2L.resets_when_next_season_starts);
			this.txtWarningSeasonal.SafeActive(item.seasonal);
		}

		// Token: 0x060071CA RID: 29130 RVA: 0x000F91EC File Offset: 0x000F73EC
		private void SetupWarningSeasonal(bool isShow, int idSeason)
		{
			SeasonInfo seasonInfo = UnitySingleton<SeasonService>.instance.GetCurrentSeason() ?? UnitySingleton<SeasonService>.instance.GetPreviousSeason();
			Component mono = this.txtWarningSeasonal;
			bool active;
			if (isShow)
			{
				int? num = (seasonInfo != null) ? new int?(seasonInfo.id) : null;
				active = (idSeason == num.GetValueOrDefault() & num != null);
			}
			else
			{
				active = false;
			}
			mono.SafeActive(active);
			this.txtWarningSeasonal.SafeText(I2L.resets_when_next_season_starts);
		}

		// Token: 0x060071CB RID: 29131 RVA: 0x000F9260 File Offset: 0x000F7460
		public void OnClickUseSelectionPack(Dictionary<string, int> dict)
		{
			if (dict.Count == 0)
			{
				return;
			}
			List<ValueTuple<string, int>> list = (from x in dict
			where x.Value > 0
			select new ValueTuple<string, int>(x.Key, x.Value)).ToList<ValueTuple<string, int>>();
			if (list.Count == 0)
			{
				return;
			}
			if (this.itemDetail.item.packId.IsNullOrEmpty())
			{
				string id = this.itemDetail.item.id;
				ItemConvertInfo itemConvertInfo = this.itemConverts.First((ItemConvertInfo x) => x.fromId == this.itemDetail.item.id && x.toPackId.IsOk());
				int fromQuantity = list.Count * itemConvertInfo.fromQuantity;
				string toPackId = itemConvertInfo.toPackId;
				UnitySingleton<UIManager>.instance.ShowLoading(base.viewProperty.Name, -1f, null);
				GameServerAPI.Dispatch(FluxActions.ConvertItem(id, fromQuantity, null, toPackId, list), delegate(FluxAction action)
				{
					UnitySingleton<UIManager>.instance.HideLoading(base.viewProperty.Name);
					if (action.error != null)
					{
						UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.something_wrong, true, null, true);
					}
				});
				return;
			}
			UnitySingleton<UIManager>.instance.ShowLoading(base.viewProperty.Name, -1f, null);
			GameServerAPI.Dispatch(FluxActions.ClaimSelectionPack(this.itemDetail.item.id, list), delegate(FluxAction action)
			{
				UnitySingleton<UIManager>.instance.HideLoading(base.viewProperty.Name);
				this.listCategory.UpdateNotification();
				if (action.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
				}
			});
		}

		// Token: 0x060071CC RID: 29132 RVA: 0x000F939C File Offset: 0x000F759C
		public void OnClickUseRandomPack(int quantity)
		{
			if (quantity <= 0)
			{
				return;
			}
			if (this.itemDetail.item.packId.IsNullOrEmpty())
			{
				string id = this.itemDetail.item.id;
				ItemConvertInfo itemConvertInfo = this.itemConverts.First((ItemConvertInfo x) => x.fromId == this.itemDetail.item.id && x.toPackId.IsOk());
				int fromQuantity = quantity * itemConvertInfo.fromQuantity;
				string toPackId = itemConvertInfo.toPackId;
				List<ValueTuple<string, int>> selectedItems = new List<ValueTuple<string, int>>();
				UnitySingleton<UIManager>.instance.ShowLoading(base.viewProperty.Name, -1f, null);
				GameServerAPI.Dispatch(FluxActions.ConvertItem(id, fromQuantity, null, toPackId, selectedItems), delegate(FluxAction action)
				{
					UnitySingleton<UIManager>.instance.HideLoading(base.viewProperty.Name);
					if (action.error != null)
					{
						UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
					}
				});
				return;
			}
			UnitySingleton<UIManager>.instance.ShowLoading(base.viewProperty.Name, -1f, null);
			GameServerAPI.Dispatch(FluxActions.ClaimRandomPack(this.itemDetail.item.id, quantity), delegate(FluxAction action)
			{
				UnitySingleton<UIManager>.instance.HideLoading(base.viewProperty.Name);
				this.listCategory.UpdateNotification();
				if (action.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
				}
			});
		}

		// Token: 0x060071CD RID: 29133 RVA: 0x000F947D File Offset: 0x000F767D
		public void OnSearchChanged()
		{
			this.Filter();
			this.SelectFirstValidItem();
		}

		// Token: 0x060071CE RID: 29134 RVA: 0x000F948C File Offset: 0x000F768C
		private void Filter()
		{
			if (!this.initialized)
			{
				return;
			}
			this.listUserItemView.ClearFilter();
			if (this.viewData == null)
			{
				ItemCategory value = this.listCategory.value;
				this.listUserItemView.SetCategory(value);
			}
			if (this.tmpSearchField.text.Trim().Length > 0)
			{
				this.listUserItemView.SetSearchText(this.tmpSearchField.text);
				SignalHub.Emit<InventorySearchSignal>(new InventorySearchSignal());
			}
			this.listUserItemView.RefreshIfChanged();
		}

		// Token: 0x060071CF RID: 29135 RVA: 0x000F9510 File Offset: 0x000F7710
		private void UpdateCurrentView(ItemView itemView)
		{
			this.currentView = itemView;
			this.panelDetailContent.SafeActive(itemView != null);
		}

		// Token: 0x060071D0 RID: 29136 RVA: 0x000F952C File Offset: 0x000F772C
		public void OnDoubleClickUserItem()
		{
			InventoryView.ViewData viewData = this.viewData;
			if (((viewData != null) ? viewData.onSelect : null) != null)
			{
				ItemInfo item = this.itemDetail.item;
				if (item == null || item.IsUsable())
				{
					Action<UserItem> onSelect = this.viewData.onSelect;
					if (onSelect != null)
					{
						onSelect(this.itemDetail.userItem);
					}
					this.Hide();
					return;
				}
			}
		}

		// Token: 0x060071D1 RID: 29137 RVA: 0x000F9594 File Offset: 0x000F7794
		public void OnClickUseItem()
		{
			InventoryView.ViewData viewData = this.viewData;
			if (((viewData != null) ? viewData.onSelect : null) != null)
			{
				Action<UserItem> onSelect = this.viewData.onSelect;
				if (onSelect != null)
				{
					onSelect(this.itemDetail.userItem);
				}
				this.Hide();
				return;
			}
			if (this.currentOpenItemView != null)
			{
				this.currentOpenItemView.SafeActive(true);
				return;
			}
			if (this.itemDetail.item.itemType == ItemType.Booster)
			{
				this.OnClickUseBooster();
			}
		}

		// Token: 0x060071D2 RID: 29138 RVA: 0x000F9614 File Offset: 0x000F7814
		private void OnClickUseBooster()
		{
			ItemInfo item = this.itemDetail.item;
			UnitySingleton<UIManager>.instance.ShowLoading("use_booster", -1f, null);
			GameServerAPI.Dispatch(FluxActions.ConsumePotion(item.id, 1, null, null), delegate(FluxAction action)
			{
				if (action.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
				}
				else
				{
					UnitySingleton<UIManager>.instance.Show("Home/BoosterSuccess", LayerType.Popup, ViewTransitionType.Active, null, new BoosterSuccessView.ViewData
					{
						item = item
					}, LayerQueueType.Normal, "", 0.8f, false, null);
				}
				UnitySingleton<UIManager>.instance.HideLoading("use_booster");
			});
		}

		// Token: 0x060071D3 RID: 29139 RVA: 0x000F967C File Offset: 0x000F787C
		private void UpdateRuneEquipView(RuneInfo runeInfo, int totalQuantity)
		{
			int num = GameServerAPI.AxieConfigs.Items.Count((AxieConfig x) => x.runes.Contains(runeInfo.itemId));
			int num2 = Mathf.Max(0, totalQuantity - num);
			this.currentRuneInfo = runeInfo;
			this.txtEquipped.text = num.ToString();
			this.txtUnequipped.text = num2.ToString();
			this.txtEquipped.SafeActive(true);
			this.txtTitleEquipped.SafeActive(true);
			this.txtUnequipped.SafeActive(true);
			this.txtTitleUnequipped.SafeActive(true);
			this.btnEquip.SafeActive(num2 > 0);
			this.SetupWarningSeasonal(!runeInfo.IsNonSeason(), this.currentRuneInfo.seasonId);
			this.RebuildLayout_ForChildren(this.panelDetailContent, null);
		}

		// Token: 0x060071D4 RID: 29140 RVA: 0x000F9758 File Offset: 0x000F7958
		private void UpdateCharmEquipView(CharmInfo charmInfo, int totalQuantity)
		{
			int num = GameServerAPI.AxieConfigs.Items.SelectMany((AxieConfig x) => x.charmPoints.ToList<KeyValuePair<PartType, CharmPoint>>()).Count((KeyValuePair<PartType, CharmPoint> x) => x.Value.charm == charmInfo.itemId);
			int num2 = Mathf.Max(0, totalQuantity - num);
			this.currentCharmInfo = charmInfo;
			this.txtEquipped.text = num.ToString();
			this.txtUnequipped.text = num2.ToString();
			this.txtPotentialPoint.text = charmInfo.potentialPoint.ToString();
			this.txtEquipped.SafeActive(true);
			this.txtTitleEquipped.SafeActive(true);
			this.txtUnequipped.SafeActive(true);
			this.txtTitleUnequipped.SafeActive(true);
			this.txtPotentialPoint.SafeActive(true);
			this.btnEquip.SafeActive(num2 > 0);
			this.SetupWarningSeasonal(!charmInfo.IsNonSeason(), this.currentCharmInfo.seasonId);
			this.RebuildLayout_ForChildren(this.panelDetailContent, null);
		}

		// Token: 0x060071D5 RID: 29141 RVA: 0x000F9880 File Offset: 0x000F7A80
		public static int GetRemainPartPotentialPoint(BaseAxieData axieData, Part part, AxieConfig axieConfig = null)
		{
			if (axieConfig == null)
			{
				axieConfig = GameServerAPI.AxieConfigs.Find(axieData.PackedId);
			}
			if (axieConfig == null)
			{
				axieConfig = new AxieConfig(axieData);
			}
			int result;
			if (!axieConfig.GetFreePPs().TryGetValue(part.@class, out result))
			{
				return 0;
			}
			return result;
		}

		// Token: 0x060071D6 RID: 29142 RVA: 0x000F98C5 File Offset: 0x000F7AC5
		public static int GetTotalRemainPotentialPoint(BaseAxieData axieData, AxieConfig axieConfig = null)
		{
			if (axieConfig == null)
			{
				axieConfig = GameServerAPI.AxieConfigs.Find(axieData.PackedId);
			}
			if (axieConfig == null)
			{
				axieConfig = new AxieConfig(axieData);
			}
			return axieConfig.GetFreePPs().Values.Sum();
		}

		// Token: 0x04002F5B RID: 12123
		private UserBlessing userBlessing;

		// Token: 0x04002F5C RID: 12124
		[SerializeField]
		private ListCategoryView listCategory;

		// Token: 0x04002F5D RID: 12125
		[SerializeField]
		private ListUserItemView listUserItemView;

		// Token: 0x04002F5E RID: 12126
		[SerializeField]
		private TMP_InputField tmpSearchField;

		// Token: 0x04002F5F RID: 12127
		[SerializeField]
		private RectTransform panelDetailContent;

		// Token: 0x04002F60 RID: 12128
		[SerializeField]
		private UIGrayScale flagGrayscale;

		// Token: 0x04002F61 RID: 12129
		[SerializeField]
		private ItemView itemDetail;

		// Token: 0x04002F62 RID: 12130
		[SerializeField]
		private TextMeshProUGUI tmpDescription;

		// Token: 0x04002F63 RID: 12131
		[SerializeField]
		private OpenRandomItemView openRandomItemView;

		// Token: 0x04002F64 RID: 12132
		[SerializeField]
		private OpenSelectItemView openSelectItemView;

		// Token: 0x04002F65 RID: 12133
		[SerializeField]
		private Button buttonUseItem;

		// Token: 0x04002F66 RID: 12134
		[SerializeField]
		private TextMeshProUGUI titleText;

		// Token: 0x04002F67 RID: 12135
		[SerializeField]
		private TextMeshProUGUI txtEmptyInventory;

		// Token: 0x04002F68 RID: 12136
		private ItemView currentView;

		// Token: 0x04002F69 RID: 12137
		private ItemConvertInfos itemConverts;

		// Token: 0x04002F6A RID: 12138
		private ItemPackInfos itemPacks;

		// Token: 0x04002F6B RID: 12139
		private List<UserItem> userItems;

		// Token: 0x04002F6C RID: 12140
		private Transform currentOpenItemView;

		// Token: 0x04002F6D RID: 12141
		private InventoryView.ViewData viewData;

		// Token: 0x04002F6E RID: 12142
		private bool initialized;

		// Token: 0x04002F6F RID: 12143
		public TextMeshProUGUI txtTitleUnequipped;

		// Token: 0x04002F70 RID: 12144
		public TextMeshProUGUI txtUnequipped;

		// Token: 0x04002F71 RID: 12145
		public TextMeshProUGUI txtTitleEquipped;

		// Token: 0x04002F72 RID: 12146
		public TextMeshProUGUI txtEquipped;

		// Token: 0x04002F73 RID: 12147
		public Button btnEquip;

		// Token: 0x04002F74 RID: 12148
		public TextMeshProUGUI txtPotentialPoint;

		// Token: 0x04002F75 RID: 12149
		public TextMeshProUGUI txtWarningSeasonal;

		// Token: 0x04002F76 RID: 12150
		public TextMeshProUGUI txtWarningExpire;

		// Token: 0x04002F77 RID: 12151
		public TextMeshProUGUI txtWarningUsable;

		// Token: 0x04002F78 RID: 12152
		private RuneInfo currentRuneInfo;

		// Token: 0x04002F79 RID: 12153
		private CharmInfo currentCharmInfo;

		// Token: 0x04002F7A RID: 12154
		private ItemView currentItemView;

		// Token: 0x02000CA7 RID: 3239
		public class ViewData
		{
			// Token: 0x04002F7B RID: 12155
			public Func<List<UserItem>> items;

			// Token: 0x04002F7C RID: 12156
			public Action<UserItem> onSelect;

			// Token: 0x04002F7D RID: 12157
			public string buttonText;

			// Token: 0x04002F7E RID: 12158
			public string title;
		}
	}
}
