using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Axie.Crafting;
using Axie.Utility;
using AxieCore.Singleton;
using Core;
using Core.UIScrollView;
using Home.HomePvE;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000A9B RID: 2715
	public class DisenchantingView : BaseUIView
	{
		// Token: 0x060066DB RID: 26331 RVA: 0x000D2010 File Offset: 0x000D0210
		private void Awake()
		{
			this.charmScrollView.FuncItemType = ((int _) => "template");
			this.charmScrollView.ActionItemDisplay = new Action<ScrollViewItem>(this.OnCharmDisplay);
			this.runeScrollView.FuncItemType = ((int _) => "template");
			this.runeScrollView.ActionItemDisplay = new Action<ScrollViewItem>(this.OnRuneDisplay);
		}

		// Token: 0x060066DC RID: 26332 RVA: 0x000D20A0 File Offset: 0x000D02A0
		private void Start()
		{
			this.charmScrollView.DataSource = this.filterCharms;
			this.runeScrollView.DataSource = this.filterRunes;
			this.classToggleGroup.ToggleChangedEvent.AddListener(new UnityAction<ClassToggle, List<ClassToggle>>(this.OnToggleChanged));
			this.refGainedItemView.SafeActive(false);
			this.refGainedItemView2.SafeActive(false);
			this.seasonDropdown.ShowCurrentSeason();
		}

		// Token: 0x060066DD RID: 26333 RVA: 0x000D210E File Offset: 0x000D030E
		private void OnEnable()
		{
			GameServerAPI.RegisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemsChanged));
		}

		// Token: 0x060066DE RID: 26334 RVA: 0x000D2121 File Offset: 0x000D0321
		private void OnDisable()
		{
			GameServerAPI.UnregisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemsChanged));
		}

		// Token: 0x060066DF RID: 26335 RVA: 0x000D2134 File Offset: 0x000D0334
		private void OnUserItemsChanged(UserItemsData o, UserItemsData n)
		{
			this.Reload();
		}

		// Token: 0x060066E0 RID: 26336 RVA: 0x000D213C File Offset: 0x000D033C
		private void ReloadScrollView()
		{
			if (this.isCharm)
			{
				this.charmScrollView.DataSource = this.filterCharms;
				this.charmScrollView.Rebuild(RebuildType.All);
			}
			else
			{
				this.runeScrollView.DataSource = this.filterRunes;
				this.runeScrollView.Rebuild(RebuildType.All);
			}
			this.UpdateDisenchantValue();
		}

		// Token: 0x060066E1 RID: 26337 RVA: 0x000D2194 File Offset: 0x000D0394
		private void UpdateDisenchantValue()
		{
			DataSystem dataSystem = Locators.DataSystem;
			ItemPackInfos itemPackInfos = dataSystem.Get<ItemPackInfos>(null);
			RuneInfos runeInfos = dataSystem.Get<RuneInfos>(null);
			RuneDisenchantInfos runeDisenchantInfos = dataSystem.Get<RuneDisenchantInfos>(null);
			CharmDisenchantInfos source = dataSystem.Get<CharmDisenchantInfos>(null);
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			this._gainedItems.Clear();
			foreach (KeyValuePair<ItemInfo, DisenchantingView.Quantor> keyValuePair in this.dictItemQuantity)
			{
				ItemInfo item = keyValuePair.Key;
				DisenchantingView.Quantor value = keyValuePair.Value;
				int quantity = value.quantity;
				if (quantity != 0)
				{
					Disenchant disenchant;
					if (value.isCharm)
					{
						disenchant = source.FirstOrDefault((CharmDisenchantInfo x) => x.rarity == item.rarity.ToString());
					}
					else
					{
						RuneInfo runeInfo = runeInfos.Get(item.Id);
						if (runeInfo == null)
						{
							continue;
						}
						disenchant = runeDisenchantInfos.Get(runeInfo);
					}
					if (disenchant != null)
					{
						ItemPackInfo itemPackInfo = itemPackInfos.Get(disenchant.result);
						if (itemPackInfo != null)
						{
							foreach (ItemPackEntry itemPackEntry in itemPackInfo.GetGuaranteedEntries())
							{
								if (!dictionary.ContainsKey(itemPackEntry.itemId))
								{
									dictionary[itemPackEntry.itemId] = 0;
								}
								if (item.isNft || !(itemPackEntry.itemId == "slp"))
								{
									float num = this.ReductionRate(item);
									Dictionary<string, int> dictionary2 = dictionary;
									string itemId = itemPackEntry.itemId;
									dictionary2[itemId] += Mathf.FloorToInt(num * (float)itemPackEntry.minQuantity) * quantity;
								}
							}
						}
					}
				}
			}
			foreach (KeyValuePair<string, int> keyValuePair2 in dictionary)
			{
				if (keyValuePair2.Value > 0)
				{
					this._gainedItems.Add(new UserItem
					{
						itemID = keyValuePair2.Key,
						quantity = keyValuePair2.Value
					});
				}
			}
			ItemInfos allItems = Locator<DataSystem>.Instance.Get<ItemInfos>(null);
			GainedItemView gainedItemView = (this._gainedItems.Count < 5) ? this.refGainedItemView : this.refGainedItemView2;
			if (gainedItemView != this.refPreviousGainedItemView)
			{
				this._gainedItemViews.DestroyChildren<GainedItemView>();
			}
			this.refPreviousGainedItemView = gainedItemView;
			Utils.ShowCachedViews<UserItem, GainedItemView>(gainedItemView, this._gainedItems, this._gainedItemViews, delegate(GainedItemView view, UserItem userItem)
			{
				ItemInfo item4;
				allItems.TryGet(userItem.itemID, out item4);
				UserItem userItem2 = GameServerAPI.UserItems.Find(userItem.itemID);
				int quantity3;
				int quantity2 = (quantity3 = ((userItem2 != null) ? userItem2.quantity : 0)) + userItem.quantity;
				view.Setup(item4, quantity3, quantity2);
			});
			this.resources.SafeActive(this._gainedItems.Count > 0);
			this.RebuildLayout_ForChildren((RectTransform)this.resources.parent, null);
			this.buttonDisenchant.SafeInteractable(this.dictItemQuantity.Values.Any((DisenchantingView.Quantor v) => v.quantity > 0));
			this.btnDeselectAll.SafeInteractable(this.buttonDisenchant.interactable);
			Dictionary<string, int> dictionary3;
			Dictionary<string, int> dictionary4;
			ValueTuple<int, int> selectedRuneCharm = this.GetSelectedRuneCharm(out dictionary3, out dictionary4);
			int item3 = selectedRuneCharm.Item1;
			int item2 = selectedRuneCharm.Item2;
			string text = I2L.SafeGet("charm_selected", "{number} Charms selected", null).Replace("{number}", item2.ToString() ?? "");
			string text2 = I2L.SafeGet("rune_selected", "{number} Runes selected", null).Replace("{number}", item3.ToString() ?? "");
			string text3;
			if (item2 > 0 && item3 > 0)
			{
				text3 = text2 + ", " + text;
			}
			else if (item2 > 0)
			{
				text3 = text;
			}
			else if (item3 > 0)
			{
				text3 = text2;
			}
			else if (this.isCharm)
			{
				text3 = text;
			}
			else
			{
				text3 = text2;
			}
			this.selectedTxt.text = text3;
		}

		// Token: 0x060066E2 RID: 26338 RVA: 0x000D25C8 File Offset: 0x000D07C8
		private ValueTuple<int, int> GetSelectedRuneCharm(out Dictionary<string, int> runes, out Dictionary<string, int> charms)
		{
			charms = (from x in this.dictItemQuantity
			where x.Value.isCharm
			where x.Value.quantity > 0
			select x).ToDictionary((KeyValuePair<ItemInfo, DisenchantingView.Quantor> x) => x.Key.id, (KeyValuePair<ItemInfo, DisenchantingView.Quantor> x) => x.Value.quantity);
			runes = (from x in this.dictItemQuantity
			where !x.Value.isCharm
			where x.Value.quantity > 0
			select x).ToDictionary((KeyValuePair<ItemInfo, DisenchantingView.Quantor> x) => x.Key.id, (KeyValuePair<ItemInfo, DisenchantingView.Quantor> x) => x.Value.quantity);
			if (charms.Count == 0 && runes.Count == 0)
			{
				return new ValueTuple<int, int>(0, 0);
			}
			int item = runes.Sum((KeyValuePair<string, int> x) => x.Value);
			int item2 = charms.Sum((KeyValuePair<string, int> x) => x.Value);
			return new ValueTuple<int, int>(item, item2);
		}

		// Token: 0x060066E3 RID: 26339 RVA: 0x000D2768 File Offset: 0x000D0968
		private float ReductionRate(ItemInfo item)
		{
			RuneInfo runeInfo = this.runeInfos.Find((RuneInfo x) => x.itemId == item.id);
			ISeasonRef seasonalItem;
			if (runeInfo != null)
			{
				seasonalItem = runeInfo;
			}
			else
			{
				CharmInfo seasonalItem2 = this.charmInfos.Find((CharmInfo x) => x.itemId == item.id);
				seasonalItem = seasonalItem2;
			}
			if (seasonalItem == null)
			{
				return 1f;
			}
			SeasonInfo currentSeason = UnitySingleton<SeasonService>.instance.GetCurrentSeason() ?? UnitySingleton<SeasonService>.instance.GetPreviousSeason();
			if (currentSeason != null && seasonalItem.SeasonId >= 0)
			{
				SeasonInfos seasonInfos = Locator<DataSystem>.Instance.Get<SeasonInfos>(null);
				int num = seasonInfos.FindIndex((SeasonInfo x) => x.id == currentSeason.id);
				int num2 = seasonInfos.FindIndex((SeasonInfo x) => x.id == seasonalItem.SeasonId);
				int num3 = num - num2;
				float[] disenchantReductionValues = HttpConstants.Current.common.disenchantReductionValues;
				if (num3 > 0)
				{
					if (disenchantReductionValues.Length <= num3)
					{
						return disenchantReductionValues.Last<float>();
					}
					return disenchantReductionValues[num3];
				}
			}
			return 1f;
		}

		// Token: 0x060066E4 RID: 26340 RVA: 0x000D2878 File Offset: 0x000D0A78
		protected override void OnShown()
		{
			DataSystem instance = Locator<DataSystem>.Instance;
			if (this.charmInfos == null)
			{
				this.charmInfos = instance.Get<CharmInfos>(null).ToList<CharmInfo>();
			}
			if (this.runeInfos == null)
			{
				this.runeInfos = instance.Get<RuneInfos>(null).ToList<RuneInfo>();
			}
			this.charmInfos.RemoveAll((CharmInfo charm) => !charm.disenchantable);
			this.runeInfos.RemoveAll((RuneInfo rune) => !rune.disenchantable);
			this.isCharm = this.toggleCharm.isOn;
			this.emptyListTxt.text = (this.isCharm ? I2L.no_card_equip_tip : I2L.no_rune_tip);
			this.charmScrollView.SafeActive(this.isCharm);
			this.runeScrollView.SafeActive(!this.isCharm);
			this.FillTitle();
			this.Reload();
		}

		// Token: 0x060066E5 RID: 26341 RVA: 0x000D2976 File Offset: 0x000D0B76
		private void FillTitle()
		{
			if (this.isCharm)
			{
				this.txtTitle.text = I2L.charms;
				return;
			}
			this.txtTitle.text = I2L.runes;
		}

		// Token: 0x060066E6 RID: 26342 RVA: 0x000D29A1 File Offset: 0x000D0BA1
		private Color GetColor(SeasonInfo season)
		{
			if (season != null && season.id >= 0 && season.id < this.seasonColors.Count)
			{
				return this.seasonColors[season.id];
			}
			return Color.black;
		}

		// Token: 0x060066E7 RID: 26343 RVA: 0x000D29DC File Offset: 0x000D0BDC
		private void Reload()
		{
			this.userItems = GameServerAPI.UserItems;
			this.totalCharms = (from info in this.charmInfos
			where this.userItems.GetQuantity(info.itemId) > 0
			select info).ToList<CharmInfo>();
			this.totalRunes = (from info in this.runeInfos
			where this.userItems.GetQuantity(info.itemId) > 0
			select info).ToList<RuneInfo>();
			this.dictItemQuantity = this.totalCharms.ToDictionary((CharmInfo x) => x.Item(), (CharmInfo x) => new DisenchantingView.Quantor
			{
				isCharm = true,
				quantity = 0
			});
			foreach (RuneInfo item in this.totalRunes)
			{
				this.dictItemQuantity.Add(item.Item(), new DisenchantingView.Quantor
				{
					isCharm = false,
					quantity = 0
				});
			}
			if (!this.classToggleGroup.Classes.Any((ClassToggle e) => e.Toggle.isOn))
			{
				this.classToggleGroup.ResetToggles();
			}
			this.inputSearch.SetTextWithoutNotify("");
			this.Filter();
		}

		// Token: 0x060066E8 RID: 26344 RVA: 0x000D2B3C File Offset: 0x000D0D3C
		public void Filter()
		{
			int seasonId = this.seasonDropdown.currentSeason;
			if (this.isCharm)
			{
				string text = this.inputSearch.text.Trim().ToLower();
				if (text.Length < 2)
				{
					if (!this.classToggleGroup.IsOnAll)
					{
						List<AxieClass> classes = (from e in this.classToggleGroup.Classes
						where e.Toggle.isOn
						select e.Class).ToList<AxieClass>();
						this.filterCharms = (from x in this.totalCharms
						where classes.Contains(x.@class)
						select x).ToList<CharmInfo>();
					}
					else
					{
						this.filterCharms = this.totalCharms.GetRange(0, this.totalCharms.Count);
					}
				}
				else
				{
					this._charmFilterByKeyword.keyword = text;
					this.filterCharms = (from x in this.totalCharms
					where this._charmFilterByKeyword.IsMatch(x)
					select x).ToList<CharmInfo>();
				}
				if (seasonId != -2)
				{
					this.filterCharms.RemoveAll((CharmInfo info) => info.seasonId != this.seasonDropdown.currentSeason);
				}
				this.emptyListTxt.SafeActive(this.filterCharms.Count == 0);
			}
			else
			{
				string text2 = this.inputSearch.text.Trim().ToLower();
				if (text2.Length < 2)
				{
					if (!this.classToggleGroup.IsOnAll)
					{
						List<AxieClass> classes = (from e in this.classToggleGroup.Classes
						where e.Toggle.isOn
						select e.Class).ToList<AxieClass>();
						this.filterRunes = (from x in this.totalRunes
						where classes.Contains(x.@class)
						select x).ToList<RuneInfo>();
					}
					else
					{
						this.filterRunes = this.totalRunes.GetRange(0, this.totalRunes.Count);
					}
				}
				else
				{
					this._runeFilterByKeyword.keyword = text2;
					this.filterRunes = (from x in this.totalRunes
					where this._runeFilterByKeyword.IsMatch(x)
					select x).ToList<RuneInfo>();
				}
				if (seasonId != -2)
				{
					this.filterRunes.RemoveAll((RuneInfo info) => info.seasonId != this.seasonDropdown.currentSeason);
				}
				this.emptyListTxt.SafeActive(this.filterRunes.Count == 0);
			}
			SeasonInfo season = UnitySingleton<SeasonService>.instance.GetCurrentSeason() ?? UnitySingleton<SeasonService>.instance.GetPreviousSeason();
			bool flag = season != null && seasonId >= 0;
			this.tmpDisenchantRule.SafeActive(flag);
			if (flag)
			{
				SeasonInfos seasonInfos = Locator<DataSystem>.Instance.Get<SeasonInfos>(null);
				int num = seasonInfos.FindIndex((SeasonInfo x) => x.id == season.id);
				int num2 = seasonInfos.FindIndex((SeasonInfo x) => x.id == seasonId);
				int num3 = num - num2;
				string[] disenchantReductionTexts = HttpConstants.Current.common.disenchantReductionTexts;
				string disenchant_reduction_rule = I2L.disenchant_reduction_rule;
				this.tmpDisenchantRule.SafeActive(num3 > 0 && disenchantReductionTexts.Length != 0);
				if (num3 > 0 && disenchantReductionTexts.Length != 0)
				{
					this.tmpDisenchantRule.SafeText((disenchantReductionTexts.Length > num3) ? disenchant_reduction_rule.Replace("{percent}", disenchantReductionTexts[num3]) : disenchant_reduction_rule.Replace("{percent}", disenchantReductionTexts.Last<string>()));
				}
			}
			this.ReloadScrollView();
		}

		// Token: 0x060066E9 RID: 26345 RVA: 0x000D2EFC File Offset: 0x000D10FC
		private void FillQuantityView(DisenchantItemView view, ChangeQuantityView quantityView, ItemInfo item, int usedCount)
		{
			string id = item.id;
			UserItem userItem = this.userItems.Find(id);
			int num = (userItem != null) ? userItem.quantity : 0;
			int num2 = num - usedCount;
			num = Math.Max(num, 0);
			num2 = Math.Max(num2, 0);
			quantityView.ItemView = view;
			quantityView.ChangedEvent.AddListener(new UnityAction<ChangeQuantityView, int>(this.OnQuantityChanged));
			quantityView.Setup(this.dictItemQuantity[item].quantity, num2, num);
			quantityView.SetInteractable(!item.isNft || !GameServerAPI.LoginState.payload.isScholar);
		}

		// Token: 0x060066EA RID: 26346 RVA: 0x000D2F98 File Offset: 0x000D1198
		private void OnRuneDisplay(ScrollViewItem item)
		{
			int index = item.Index;
			DisenchantRuneItemView componentInChildren = item.GetComponentInChildren<DisenchantRuneItemView>();
			ChangeQuantityView componentInChildren2 = item.GetComponentInChildren<ChangeQuantityView>();
			RuneInfo info = this.filterRunes[index];
			Color color = this.GetColor(info.Season());
			int usedCount = GameServerAPI.AxieConfigs.Items.SelectMany((AxieConfig x) => x.runes).Count((string x) => x == info.itemId);
			componentInChildren.Setup(info.Item());
			componentInChildren.SetSeasonColor(color);
			this.FillQuantityView(componentInChildren, componentInChildren2, info.Item(), usedCount);
		}

		// Token: 0x060066EB RID: 26347 RVA: 0x000D3054 File Offset: 0x000D1254
		private void OnCharmDisplay(ScrollViewItem item)
		{
			int index = item.Index;
			DisenchantCharmItemView componentInChildren = item.GetComponentInChildren<DisenchantCharmItemView>();
			ChangeQuantityView componentInChildren2 = item.GetComponentInChildren<ChangeQuantityView>();
			CharmInfo info = this.filterCharms[index];
			Color color = this.GetColor(info.Season());
			int usedCount = GameServerAPI.AxieConfigs.Items.SelectMany((AxieConfig x) => x.charmPoints.Values).Count((CharmPoint data) => data.charm == info.itemId);
			componentInChildren.Setup(info.Item());
			componentInChildren.SetSeasonColor(color);
			this.FillQuantityView(componentInChildren, componentInChildren2, info.Item(), usedCount);
		}

		// Token: 0x060066EC RID: 26348 RVA: 0x000D3110 File Offset: 0x000D1310
		private void OnQuantityChanged(ChangeQuantityView quantityView, int previousValue)
		{
			DisenchantItemView disenchantItemView = quantityView.ItemView as DisenchantItemView;
			bool isEquipped = quantityView.LimitQuantity != quantityView.MaxQuantity && quantityView.Quantity == quantityView.LimitQuantity;
			disenchantItemView.ShowEquipped(isEquipped);
			if (this.dictItemQuantity[disenchantItemView.Item].quantity != quantityView.Quantity)
			{
				this.dictItemQuantity[disenchantItemView.Item].quantity = quantityView.Quantity;
				this.UpdateDisenchantValue();
			}
		}

		// Token: 0x060066ED RID: 26349 RVA: 0x000D3190 File Offset: 0x000D1390
		public void OnToggleCharmChange(bool isOn)
		{
			this.isCharm = isOn;
			this.emptyListTxt.text = (this.isCharm ? I2L.no_card_equip_tip : I2L.no_rune_tip);
			this.inputSearch.SetTextWithoutNotify("");
			this.FillTitle();
			this.charmScrollView.SafeActive(this.isCharm);
			this.runeScrollView.SafeActive(!this.isCharm);
			this.Filter();
		}

		// Token: 0x060066EE RID: 26350 RVA: 0x000D3204 File Offset: 0x000D1404
		public void OnToggleChanged(ClassToggle toggleAll, List<ClassToggle> toggleClasses)
		{
			this.inputSearch.SetTextWithoutNotify("");
			this.Filter();
		}

		// Token: 0x060066EF RID: 26351 RVA: 0x000D321C File Offset: 0x000D141C
		public void OnSeasonChanged(int seasonId)
		{
			this.Filter();
		}

		// Token: 0x060066F0 RID: 26352 RVA: 0x000D3224 File Offset: 0x000D1424
		public void OnClickDisenchant()
		{
			DisenchantingView.<>c__DisplayClass52_0 CS$<>8__locals1 = new DisenchantingView.<>c__DisplayClass52_0();
			ValueTuple<int, int> selectedRuneCharm = this.GetSelectedRuneCharm(out CS$<>8__locals1.runes, out CS$<>8__locals1.charms);
			int item = selectedRuneCharm.Item1;
			int item2 = selectedRuneCharm.Item2;
			UnitySingleton<UIManager>.instance.Show("DisenchantConfirmPopup", LayerType.Popup, ViewTransitionType.Active, null, new DisenchantConfirmPopup.ViewData
			{
				runes = item,
				chamrs = item2,
				items = this._gainedItems,
				callback = new Action<bool>(CS$<>8__locals1.<OnClickDisenchant>g__onConfirm|0)
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x060066F1 RID: 26353 RVA: 0x000D32A8 File Offset: 0x000D14A8
		public void OnClickMassDisenchant()
		{
			MassDisenchantingView.ViewData initData = new MassDisenchantingView.ViewData
			{
				seasonId = this.seasonDropdown.currentSeason,
				callback = delegate([TupleElementNames(new string[]
				{
					"runes",
					"charms"
				})] ValueTuple<Dictionary<string, int>, Dictionary<string, int>> tuple)
				{
					Dictionary<string, int> item = tuple.Item1;
					Dictionary<string, int> item2 = tuple.Item2;
					foreach (KeyValuePair<ItemInfo, DisenchantingView.Quantor> keyValuePair in this.dictItemQuantity)
					{
						string id = keyValuePair.Key.id;
						if (item.ContainsKey(id))
						{
							keyValuePair.Value.quantity = item[id];
						}
						else if (item2.ContainsKey(id))
						{
							keyValuePair.Value.quantity = item2[id];
						}
						else
						{
							keyValuePair.Value.quantity = 0;
						}
					}
					this.ReloadScrollView();
				}
			};
			UnitySingleton<UIManager>.instance.Show("NewUI/MassDisenchanting", LayerType.Popup, ViewTransitionType.Active, null, initData, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x060066F2 RID: 26354 RVA: 0x000D3300 File Offset: 0x000D1500
		public void OnClickGuide()
		{
			UnitySingleton<UIManager>.instance.Show("Guide/GuideDialog_Craft", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x060066F3 RID: 26355 RVA: 0x000D3330 File Offset: 0x000D1530
		public void OnClick_DeselectAll()
		{
			foreach (KeyValuePair<ItemInfo, DisenchantingView.Quantor> keyValuePair in this.dictItemQuantity)
			{
				keyValuePair.Value.quantity = 0;
			}
			this.ReloadScrollView();
		}

		// Token: 0x04002805 RID: 10245
		[Header("Rune")]
		public ScrollView runeScrollView;

		// Token: 0x04002806 RID: 10246
		private List<RuneInfo> runeInfos;

		// Token: 0x04002807 RID: 10247
		private List<RuneInfo> filterRunes = new List<RuneInfo>();

		// Token: 0x04002808 RID: 10248
		private List<RuneInfo> totalRunes = new List<RuneInfo>();

		// Token: 0x04002809 RID: 10249
		[Header("Charm")]
		public ScrollView charmScrollView;

		// Token: 0x0400280A RID: 10250
		public Toggle toggleCharm;

		// Token: 0x0400280B RID: 10251
		private List<CharmInfo> charmInfos;

		// Token: 0x0400280C RID: 10252
		private List<CharmInfo> filterCharms = new List<CharmInfo>();

		// Token: 0x0400280D RID: 10253
		private List<CharmInfo> totalCharms = new List<CharmInfo>();

		// Token: 0x0400280E RID: 10254
		public TMP_InputField inputSearch;

		// Token: 0x0400280F RID: 10255
		public TextMeshProUGUI emptyListTxt;

		// Token: 0x04002810 RID: 10256
		public SeasonDropdown seasonDropdown;

		// Token: 0x04002811 RID: 10257
		public Button buttonDisenchant;

		// Token: 0x04002812 RID: 10258
		public TextMeshProUGUI selectedTxt;

		// Token: 0x04002813 RID: 10259
		public Button btnDeselectAll;

		// Token: 0x04002814 RID: 10260
		public TMP_Text txtTitle;

		// Token: 0x04002815 RID: 10261
		public TextMeshProUGUI tmpDisenchantRule;

		// Token: 0x04002816 RID: 10262
		public GainedItemView refGainedItemView;

		// Token: 0x04002817 RID: 10263
		public GainedItemView refGainedItemView2;

		// Token: 0x04002818 RID: 10264
		public RectTransform resources;

		// Token: 0x04002819 RID: 10265
		public ClassToggleGroup classToggleGroup;

		// Token: 0x0400281A RID: 10266
		public List<Color> seasonColors = new List<Color>();

		// Token: 0x0400281B RID: 10267
		private UserItemsData userItems;

		// Token: 0x0400281C RID: 10268
		private Dictionary<ItemInfo, DisenchantingView.Quantor> dictItemQuantity = new Dictionary<ItemInfo, DisenchantingView.Quantor>();

		// Token: 0x0400281D RID: 10269
		private bool isCharm;

		// Token: 0x0400281E RID: 10270
		private List<UserItem> _gainedItems = new List<UserItem>();

		// Token: 0x0400281F RID: 10271
		private List<GainedItemView> _gainedItemViews = new List<GainedItemView>();

		// Token: 0x04002820 RID: 10272
		private GainedItemView refPreviousGainedItemView;

		// Token: 0x04002821 RID: 10273
		private RuneFilterByKeyword _runeFilterByKeyword = new RuneFilterByKeyword();

		// Token: 0x04002822 RID: 10274
		private CharmFilterByKeyword _charmFilterByKeyword = new CharmFilterByKeyword();

		// Token: 0x02000A9C RID: 2716
		private class Quantor
		{
			// Token: 0x04002823 RID: 10275
			public bool isCharm;

			// Token: 0x04002824 RID: 10276
			public int quantity;
		}
	}
}
