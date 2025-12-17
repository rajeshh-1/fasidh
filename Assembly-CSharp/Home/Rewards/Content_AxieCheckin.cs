using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Axie;
using Axie.Shopping;
using AxieCore.Singleton;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Home.Rewards
{
	// Token: 0x02000146 RID: 326
	public class Content_AxieCheckin : MonoBehaviour
	{
		// Token: 0x060008B9 RID: 2233 RVA: 0x00017E83 File Offset: 0x00016083
		private void OnEnable()
		{
			this.View.Currencies.ShowCurrencies(this._currencyIds);
			this.RebuildLayout_ForChildren(base.transform.ToRectTransform(), null);
			this.CheckUnlockMessage();
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x00017EB4 File Offset: 0x000160B4
		private void Awake()
		{
			this.View.BtnReclaimAll.Button.onClick.AddListener(new UnityAction(this.OnClick_ReclaimAll));
			this.View.BtnGotoShop.SetClickListener(new UnityAction(this.OnClick_GotoShop));
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x00017F04 File Offset: 0x00016104
		public void Init()
		{
			Content_AxieCheckin.<Init>d__10 <Init>d__;
			<Init>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<Init>d__.<>4__this = this;
			<Init>d__.<>1__state = -1;
			<Init>d__.<>t__builder.Start<Content_AxieCheckin.<Init>d__10>(ref <Init>d__);
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x00017F3C File Offset: 0x0001613C
		public void Close()
		{
			Content_AxieCheckin.<Close>d__11 <Close>d__;
			<Close>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<Close>d__.<>1__state = -1;
			<Close>d__.<>t__builder.Start<Content_AxieCheckin.<Close>d__11>(ref <Close>d__);
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x00017F6B File Offset: 0x0001616B
		public void OnShown()
		{
			this.ShowFirstMessage();
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x00017F74 File Offset: 0x00016174
		private void SelectEvent(int eventId)
		{
			this._eventId = eventId;
			this.PickAnAxie(this._eventId, out this._axieData, out this._collection);
			if (this._axieData != null)
			{
				this.FillAxie(this._axieData);
			}
			else
			{
				this.FillEmptyAxie();
			}
			this.ShowRewardItems(this._eventId, this._collection);
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x00017FD0 File Offset: 0x000161D0
		private void FillAxie(AxieData axieData)
		{
			this.View.AxieInfo.SafeActive(true);
			this.View.EmptyAxieInfo.SafeActive(false);
			this.View.SpriteRenderer.RenderAsync(axieData);
			this.View.CollectableTags.SetAxie(axieData);
			this.View.TxtAxieId.SafeText(string.Format("#{0}", axieData.id));
			this.View.TxtAxieName.SafeText(axieData.Name());
			this.View.AxieClass.SetClass(axieData.morphOrOriginClass).HideAllFrames().ShowFrameMorph(axieData.IsMorphed());
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x00018083 File Offset: 0x00016283
		private void FillEmptyAxie()
		{
			this.View.AxieInfo.SafeActive(false);
			this.View.EmptyAxieInfo.SafeActive(true);
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x000180A8 File Offset: 0x000162A8
		private Task<int> InitTitles(List<int> eventIds)
		{
			Content_AxieCheckin.<InitTitles>d__16 <InitTitles>d__;
			<InitTitles>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<InitTitles>d__.<>4__this = this;
			<InitTitles>d__.eventIds = eventIds;
			<InitTitles>d__.<>1__state = -1;
			<InitTitles>d__.<>t__builder.Start<Content_AxieCheckin.<InitTitles>d__16>(ref <InitTitles>d__);
			return <InitTitles>d__.<>t__builder.Task;
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x000180F4 File Offset: 0x000162F4
		private void ShowRewardItems(int eventId, string collection)
		{
			Content_AxieCheckin.<ShowRewardItems>d__17 <ShowRewardItems>d__;
			<ShowRewardItems>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<ShowRewardItems>d__.<>4__this = this;
			<ShowRewardItems>d__.eventId = eventId;
			<ShowRewardItems>d__.collection = collection;
			<ShowRewardItems>d__.<>1__state = -1;
			<ShowRewardItems>d__.<>t__builder.Start<Content_AxieCheckin.<ShowRewardItems>d__17>(ref <ShowRewardItems>d__);
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x0001813B File Offset: 0x0001633B
		private IEnumerator ScrollToToday()
		{
			yield return new WaitForSeconds(0.1f);
			List<AxieCheckinRewardItem> list = (from e in this._itemViews
			where e.gameObject.activeSelf
			select e).ToList<AxieCheckinRewardItem>();
			AxieCheckinRewardItem axieCheckinRewardItem = list.FirstOrDefault((AxieCheckinRewardItem e) => e.CurrentState == DailyRewardState.Claimable);
			if (axieCheckinRewardItem != null)
			{
				int num = list.IndexOf(axieCheckinRewardItem);
				this.View.ScrollRect.SmoothScrollHorizontal((float)num / (float)list.Count, 0.3f);
			}
			yield break;
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x0001814C File Offset: 0x0001634C
		private bool InPeriod(GameAPIService.AxieCheckinData checkinData, AxieCheckinInfo checkinInfo)
		{
			DateTime t = checkinData.Date + TimeSpan.FromSeconds((double)checkinInfo.resetTime);
			return t >= checkinInfo.StartTime && t <= checkinInfo.EndTime;
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x00018190 File Offset: 0x00016390
		private void CheckUnlockMessage()
		{
			int currentEra = UnitySingleton<SeasonService>.instance.GetCurrentEra();
			bool flag = currentEra >= 1 && currentEra <= 4;
			this.View.UnlockShop.SafeActive(!flag);
			string tabId = HttpConstants.Current.common.shopCheckinTabId;
			ShopsData shopsData = UnitySingleton<ShopService>.instance.shopsData;
			bool interactable = false;
			if (tabId.IsOk())
			{
				Func<ShopTab, bool> <>9__0;
				foreach (Shop shop in shopsData.Items)
				{
					IEnumerable<ShopTab> tabs = shop.tabs;
					Func<ShopTab, bool> predicate;
					if ((predicate = <>9__0) == null)
					{
						predicate = (<>9__0 = ((ShopTab e) => e.id == tabId));
					}
					ShopTab shopTab = tabs.FirstOrDefault(predicate);
					if (shopTab != null)
					{
						interactable = shopTab.IsVisible();
						break;
					}
				}
			}
			this.View.BtnGotoShop.interactable = interactable;
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x0001828C File Offset: 0x0001648C
		private void CheckWarning()
		{
			List<string> list = new List<string>();
			list.Add("check_in_point_basic");
			list.Add("check_in_point_elite");
			bool flag = false;
			bool flag2 = false;
			using (List<string>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					string itemId = enumerator.Current;
					UserItem userItem = GameServerAPI.UserItems.Find(itemId);
					int num = (userItem != null) ? userItem.quantity : 0;
					ItemInfo itemInfo = Locators.DataSystem.Get<ItemInfos>(null).FirstOrDefault((ItemInfo e) => e.Id == itemId);
					int num2 = (itemInfo != null) ? itemInfo.maxCopies : 0;
					float checkinPointWarningPercent = HttpConstants.Current.common.checkinPointWarningPercent;
					if (num2 > 0)
					{
						if (num >= num2)
						{
							flag = true;
							this.View.TxtWarning.SafeText(I2L.SafeGet("checkin_point_reached_maximum", null, null));
							break;
						}
						if ((float)num >= (float)num2 * checkinPointWarningPercent)
						{
							flag2 = true;
							this.View.TxtWarning.SafeText(I2L.SafeGet("checkin_point_reached_warning", null, null));
							break;
						}
					}
				}
			}
			this.View.TxtWarning.SafeActive(flag || flag2);
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x000183C4 File Offset: 0x000165C4
		public void ShowFirstMessage()
		{
			AxieCheckinSystem instance = Locator<AxieCheckinSystem>.Instance;
			if (instance.IsLimitCheckpointShowed)
			{
				return;
			}
			List<string> list = new List<string>();
			list.Add("check_in_point_basic");
			list.Add("check_in_point_elite");
			List<StockItem> list2 = new List<StockItem>();
			bool flag = false;
			using (List<string>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					string itemId = enumerator.Current;
					UserItem userItem = GameServerAPI.UserItems.Find(itemId);
					int num = (userItem != null) ? userItem.quantity : 0;
					ItemInfo itemInfo = Locators.DataSystem.Get<ItemInfos>(null).FirstOrDefault((ItemInfo e) => e.Id == itemId);
					int num2 = (itemInfo != null) ? itemInfo.maxCopies : 0;
					float checkinPointWarningPercent = HttpConstants.Current.common.checkinPointWarningPercent;
					if (num2 > 0 && (float)num >= (float)num2 * checkinPointWarningPercent)
					{
						flag = (num >= num2);
						list2.Add(new StockItem
						{
							itemId = itemId,
							quantity = num,
							capacity = num2,
							QuantityToStringFunc2 = new Func<StockItem, string>(Content_AxieCheckin.<ShowFirstMessage>g__QuantityToString|22_0)
						});
					}
				}
			}
			if (list2.Count == 0)
			{
				return;
			}
			instance.IsLimitCheckpointShowed = true;
			int titleBackground = flag ? 2 : 1;
			string key = flag ? "checkin_point_reached_maximum_title" : "checkin_point_reached_warning_title";
			string key2 = flag ? "checkin_point_reached_maximum_content_1" : "checkin_point_reached_warning_content_1";
			string key3 = flag ? "checkin_point_reached_maximum_content_2" : "checkin_point_reached_warning_content_2";
			ResourceWarningPopup.CreateBuilder().SetTitleBackground(titleBackground).SetTitle(I2L.SafeGet(key, null, null)).AddContent(I2L.SafeGet(key2, null, null)).AddContent(list2).AddContent(I2L.SafeGet(key3, null, null)).AddButtonAction(I2L.SafeGet("close", null, null), "", new UnityAction<ResourceWarningPopup>(Content_AxieCheckin.<ShowFirstMessage>g__OnClose|22_1), true).AddButtonAction(I2L.SafeGet("metamorph_go_to_shop", null, null), "", new UnityAction<ResourceWarningPopup>(this.<ShowFirstMessage>g__OnGotoShop|22_2), true).SetButtonCloseVisible(false).Show();
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x000185D8 File Offset: 0x000167D8
		private void OnSelectTitle(object data)
		{
			this._eventId = (int)data;
			this.SelectEvent(this._eventId);
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x000185F4 File Offset: 0x000167F4
		private void UpdateReclaimItem()
		{
			this._reclaimableItemViews = (from e in this._itemViews
			where e.gameObject.activeInHierarchy && e.CurrentState == DailyRewardState.Missed
			select e).ToList<AxieCheckinRewardItem>();
			List<UserItem> list = new List<UserItem>();
			bool flag = true;
			foreach (AxieCheckinRewardItem axieCheckinRewardItem in this._reclaimableItemViews)
			{
				axieCheckinRewardItem.Reclaimable = true;
				axieCheckinRewardItem.Refresh();
				if (axieCheckinRewardItem.RedemptionItem != null)
				{
					list.Add(axieCheckinRewardItem.RedemptionItem);
				}
			}
			list = (from e in list
			group e by e.ItemId).Select(delegate(IGrouping<string, UserItem> e)
			{
				UserItem userItem3 = new UserItem();
				userItem3.itemID = e.Key;
				userItem3.quantity = e.Sum((UserItem e1) => e1.quantity);
				return userItem3;
			}).ToList<UserItem>();
			this._currencyIds.Clear();
			this._currencyIds.Add("check_in_point_basic");
			this._currencyIds.Add("check_in_point_elite");
			if (list.Count > 0)
			{
				List<string> collection = (from e in list
				select e.ItemId).ToList<string>();
				this._currencyIds.AddRange(collection);
				foreach (UserItem userItem in list)
				{
					UserItem userItem2 = GameServerAPI.UserItems.Find(userItem.ItemId);
					bool flag2 = userItem2 != null && userItem2.quantity >= userItem.quantity;
					flag = (flag && flag2);
				}
			}
			this.View.Currencies.ShowCurrencies(this._currencyIds);
			this.View.BtnReclaimAll.SetInteractable(flag);
			this.View.BtnReclaimAll.SafeActive(this._reclaimableItemViews.Count > 0);
			this.View.PriceItemViews.SetPrices(list, true);
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x00018820 File Offset: 0x00016A20
		private void PickAnAxie(int eventId, out AxieData axieData, out string collectionTag)
		{
			Content_AxieCheckin.<>c__DisplayClass25_0 CS$<>8__locals1 = new Content_AxieCheckin.<>c__DisplayClass25_0();
			CS$<>8__locals1.<>4__this = this;
			AxieCheckinInfo axieCheckinInfo = Locators.DataSystem.Get<AxieCheckinInfos>(null).Get(eventId);
			CS$<>8__locals1.timespan = TimeSpan.FromSeconds((double)axieCheckinInfo.resetTime);
			CS$<>8__locals1.today = DateTime.UtcNow - CS$<>8__locals1.timespan;
			List<IGrouping<int, AxieCheckinCollectionInfo>> list = (from e in Locators.DataSystem.Get<AxieCheckinCollectionInfos>(null).Items
			group e by e.tier).ToList<IGrouping<int, AxieCheckinCollectionInfo>>().SortAscBy((IGrouping<int, AxieCheckinCollectionInfo> e) => e.Key);
			IEnumerable<IGrouping<int, ValueTuple<int, AxieData>>> source = from axie in GameServerAPI.AxiesData.Items
			select new ValueTuple<int, AxieData>(CS$<>8__locals1.<>4__this.GetCollectableTier(axie), axie) into e
			group e by e.Item1;
			axieData = null;
			collectionTag = "";
			using (List<IGrouping<int, AxieCheckinCollectionInfo>>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Content_AxieCheckin.<>c__DisplayClass25_1 CS$<>8__locals2 = new Content_AxieCheckin.<>c__DisplayClass25_1();
					CS$<>8__locals2.CS$<>8__locals1 = CS$<>8__locals1;
					CS$<>8__locals2.collection = enumerator.Current;
					IGrouping<int, ValueTuple<int, AxieData>> grouping = source.FirstOrDefault(([TupleElementNames(new string[]
					{
						null,
						"axie"
					})] IGrouping<int, ValueTuple<int, AxieData>> e) => e.Key == CS$<>8__locals2.collection.Key);
					if (grouping != null)
					{
						Content_AxieCheckin.<>c__DisplayClass25_2 CS$<>8__locals3 = new Content_AxieCheckin.<>c__DisplayClass25_2();
						CS$<>8__locals3.CS$<>8__locals2 = CS$<>8__locals2;
						List<AxieData> list2 = (from e in grouping.ToList<ValueTuple<int, AxieData>>()
						select e.Item2).ToList<AxieData>();
						Content_AxieCheckin.<>c__DisplayClass25_2 CS$<>8__locals4 = CS$<>8__locals3;
						IEnumerable<AxieData> source2 = list2;
						Func<AxieData, string> selector;
						if ((selector = CS$<>8__locals3.CS$<>8__locals2.CS$<>8__locals1.<>9__7) == null)
						{
							selector = (CS$<>8__locals3.CS$<>8__locals2.CS$<>8__locals1.<>9__7 = ((AxieData e) => CS$<>8__locals3.CS$<>8__locals2.CS$<>8__locals1.<>4__this.GetCollectableTag(e)));
						}
						CS$<>8__locals4.listTags = source2.Select(selector).Distinct<string>().ToList<string>();
						if (list2.Count > 0)
						{
							foreach (ValueTuple<AxieData, int> valueTuple in (from e in list2
							select new ValueTuple<AxieData, int>(e, CS$<>8__locals3.CS$<>8__locals2.CS$<>8__locals1.<>4__this.CountCollectableTags(e, CS$<>8__locals3.listTags))).ToList<ValueTuple<AxieData, int>>().SortDescBy(([TupleElementNames(new string[]
							{
								"e",
								null
							})] ValueTuple<AxieData, int> e) => e.Item2))
							{
								if (CS$<>8__locals3.CS$<>8__locals2.CS$<>8__locals1.<PickAnAxie>g__IsValidAxie|4(valueTuple.Item1))
								{
									axieData = valueTuple.Item1;
									collectionTag = this.GetCollectableTag(axieData);
									return;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x00018AF0 File Offset: 0x00016CF0
		private ValueTuple<List<UserItem>, List<UserItem>, UserItem, bool> GetItems(string collectiion)
		{
			AxieCheckinCollectionInfos source = Locators.DataSystem.Get<AxieCheckinCollectionInfos>(null);
			AxieCheckinCollectionInfo groupCollection = source.FirstOrDefault((AxieCheckinCollectionInfo e) => e.axieCollection == collectiion);
			AxieCheckinRewardInfos source2 = Locators.DataSystem.Get<AxieCheckinRewardInfos>(null);
			ItemPackInfos source3 = Locators.DataSystem.Get<ItemPackInfos>(null);
			AxieCheckinRewardInfo reward = source2.FirstOrDefault((AxieCheckinRewardInfo e) => groupCollection != null && e.collectionId == groupCollection.collectionId);
			List<UserItem> item = new List<UserItem>();
			List<UserItem> item2 = new List<UserItem>();
			UserItem item3 = null;
			bool item4 = false;
			if (reward != null)
			{
				ItemPackInfo itemPackInfo = source3.FirstOrDefault((ItemPackInfo e) => e.Id == reward.baseRewardPack);
				ItemPackInfo itemPackInfo2 = source3.FirstOrDefault((ItemPackInfo e) => e.Id == reward.reclaimRewardPack);
				ItemPackInfo itemPackInfo3 = source3.FirstOrDefault((ItemPackInfo e) => e.Id == reward.reclaimFee);
				item = ((itemPackInfo != null) ? itemPackInfo.GetGuaranteedEntries().ToUserItems() : null);
				item2 = ((itemPackInfo2 != null) ? itemPackInfo2.GetGuaranteedEntries().ToUserItems() : null);
				item3 = ((itemPackInfo3 != null) ? itemPackInfo3.GetGuaranteedEntries().FirstOrDefault<ItemPackEntry>().ToUserItem() : null);
				item4 = (reward.allowVstarBonusPercent + reward.allowVstarBonusStat + reward.allowCollectiblePartBonusPercent + reward.allowCollectiblePartBonusStat > 0);
			}
			return new ValueTuple<List<UserItem>, List<UserItem>, UserItem, bool>(item, item2, item3, item4);
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x00018C3C File Offset: 0x00016E3C
		private int GetCollectableTier(AxieData axieData)
		{
			IEnumerable<AxieCheckinCollectionInfo> source = Locators.DataSystem.Get<AxieCheckinCollectionInfos>(null).Items.ToList<AxieCheckinCollectionInfo>();
			string cTag = this.GetCollectableTag(axieData);
			AxieCheckinCollectionInfo axieCheckinCollectionInfo = source.FirstOrDefault((AxieCheckinCollectionInfo e) => e.axieCollection == cTag);
			if (axieCheckinCollectionInfo == null)
			{
				return 99;
			}
			return axieCheckinCollectionInfo.tier;
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x00018C90 File Offset: 0x00016E90
		private string GetCollectableTag(AxieData axieData)
		{
			if (axieData == null)
			{
				return "";
			}
			List<AxieCheckinCollectionInfo> list = Locators.DataSystem.Get<AxieCheckinCollectionInfos>(null).Items.ToList<AxieCheckinCollectionInfo>().SortAscBy((AxieCheckinCollectionInfo e) => e.tier);
			List<string> list2 = axieData.GetCollectibleTags().ToList<string>();
			if (axieData.IsRonin())
			{
				list2.Add("Normal");
			}
			else
			{
				list2.Add("Stater");
			}
			string result = "Starter";
			foreach (AxieCheckinCollectionInfo axieCheckinCollectionInfo in list)
			{
				if (list2.Contains(axieCheckinCollectionInfo.axieCollection))
				{
					result = axieCheckinCollectionInfo.axieCollection;
					break;
				}
			}
			return result;
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x00018D64 File Offset: 0x00016F64
		private int CountCollectableTag(AxieData axieData, string tag)
		{
			return axieData.GetCollectableTagsOfParts().Count((string e) => e == tag);
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x00018D98 File Offset: 0x00016F98
		private int CountCollectableTags(AxieData axieData, IEnumerable<string> tags)
		{
			return axieData.GetCollectableTagsOfParts().Count((string e) => tags.Contains(e));
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x00018DCC File Offset: 0x00016FCC
		private void OnClaim(AxieCheckinRewardItem item)
		{
			Content_AxieCheckin.<OnClaim>d__31 <OnClaim>d__;
			<OnClaim>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnClaim>d__.<>4__this = this;
			<OnClaim>d__.item = item;
			<OnClaim>d__.<>1__state = -1;
			<OnClaim>d__.<>t__builder.Start<Content_AxieCheckin.<OnClaim>d__31>(ref <OnClaim>d__);
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x00018E0C File Offset: 0x0001700C
		private Task<bool> ShowConfirm(List<UserItem> userItems)
		{
			Content_AxieCheckin.<ShowConfirm>d__32 <ShowConfirm>d__;
			<ShowConfirm>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<ShowConfirm>d__.userItems = userItems;
			<ShowConfirm>d__.<>1__state = -1;
			<ShowConfirm>d__.<>t__builder.Start<Content_AxieCheckin.<ShowConfirm>d__32>(ref <ShowConfirm>d__);
			return <ShowConfirm>d__.<>t__builder.Task;
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x00018E50 File Offset: 0x00017050
		private void OnReclaim(AxieCheckinRewardItem item)
		{
			Content_AxieCheckin.<OnReclaim>d__33 <OnReclaim>d__;
			<OnReclaim>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnReclaim>d__.<>4__this = this;
			<OnReclaim>d__.item = item;
			<OnReclaim>d__.<>1__state = -1;
			<OnReclaim>d__.<>t__builder.Start<Content_AxieCheckin.<OnReclaim>d__33>(ref <OnReclaim>d__);
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x00018E90 File Offset: 0x00017090
		private void OnClick_ReclaimAll()
		{
			Content_AxieCheckin.<OnClick_ReclaimAll>d__34 <OnClick_ReclaimAll>d__;
			<OnClick_ReclaimAll>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnClick_ReclaimAll>d__.<>4__this = this;
			<OnClick_ReclaimAll>d__.<>1__state = -1;
			<OnClick_ReclaimAll>d__.<>t__builder.Start<Content_AxieCheckin.<OnClick_ReclaimAll>d__34>(ref <OnClick_ReclaimAll>d__);
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x00018EC8 File Offset: 0x000170C8
		private void OnClick_GotoShop()
		{
			string originsShop = HttpConstants.Current.common.originsShop;
			string shopCheckinTabId = HttpConstants.Current.common.shopCheckinTabId;
			Main.GoToFeaturePath(originsShop + ":" + shopCheckinTabId);
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x00018F04 File Offset: 0x00017104
		private void UpdateItem(AxieCheckinRewardItem item, bool isClaimed)
		{
			if (isClaimed)
			{
				item.CurrentState = DailyRewardState.Claimed;
				item.Reclaimable = false;
			}
			item.Refresh();
			this.UpdateReclaimItem();
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x060008D6 RID: 2262 RVA: 0x00018F23 File Offset: 0x00017123
		public Content_AxieCheckin.LinkerView View
		{
			get
			{
				if (this._view == null)
				{
					this._view = new Content_AxieCheckin.LinkerView(this._linker);
				}
				return this._view;
			}
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x00018F83 File Offset: 0x00017183
		[CompilerGenerated]
		internal static string <ShowFirstMessage>g__QuantityToString|22_0(StockItem item)
		{
			return string.Format("{0}/{1}", item.quantity, item.capacity);
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x000072EE File Offset: 0x000054EE
		[CompilerGenerated]
		internal static void <ShowFirstMessage>g__OnClose|22_1(ResourceWarningPopup view)
		{
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x00018FA5 File Offset: 0x000171A5
		[CompilerGenerated]
		private void <ShowFirstMessage>g__OnGotoShop|22_2(ResourceWarningPopup view)
		{
			this.OnClick_GotoShop();
		}

		// Token: 0x0400050E RID: 1294
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x0400050F RID: 1295
		private List<RewardTitleItem> _titleViews = new List<RewardTitleItem>();

		// Token: 0x04000510 RID: 1296
		private List<AxieCheckinRewardItem> _itemViews = new List<AxieCheckinRewardItem>();

		// Token: 0x04000511 RID: 1297
		private List<AxieCheckinRewardItem> _reclaimableItemViews = new List<AxieCheckinRewardItem>();

		// Token: 0x04000512 RID: 1298
		private List<string> _currencyIds = new List<string>();

		// Token: 0x04000513 RID: 1299
		private AxieData _axieData;

		// Token: 0x04000514 RID: 1300
		private string _collection = "";

		// Token: 0x04000515 RID: 1301
		private int _eventId;

		// Token: 0x04000516 RID: 1302
		private Content_AxieCheckin.LinkerView _view;

		// Token: 0x02000147 RID: 327
		[Serializable]
		public class LinkerView
		{
			// Token: 0x060008DC RID: 2268 RVA: 0x00018FF4 File Offset: 0x000171F4
			public LinkerView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x170003BF RID: 959
			// (get) Token: 0x060008DD RID: 2269 RVA: 0x00019003 File Offset: 0x00017203
			public AxieCheckinRewardItem itemTemplate
			{
				get
				{
					return this._linker.UnsafeGet<AxieCheckinRewardItem>(0);
				}
			}

			// Token: 0x170003C0 RID: 960
			// (get) Token: 0x060008DE RID: 2270 RVA: 0x00019011 File Offset: 0x00017211
			public SpineRenderer SpriteRenderer
			{
				get
				{
					return this._linker.UnsafeGet<SpineRenderer>(1);
				}
			}

			// Token: 0x170003C1 RID: 961
			// (get) Token: 0x060008DF RID: 2271 RVA: 0x0001901F File Offset: 0x0001721F
			public TextMeshProUGUI TxtAxieId
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(2);
				}
			}

			// Token: 0x170003C2 RID: 962
			// (get) Token: 0x060008E0 RID: 2272 RVA: 0x0001902D File Offset: 0x0001722D
			public TextMeshProUGUI TxtAxieName
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(3);
				}
			}

			// Token: 0x170003C3 RID: 963
			// (get) Token: 0x060008E1 RID: 2273 RVA: 0x0001903B File Offset: 0x0001723B
			public TextMeshProUGUI TxtTeamRank
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(4);
				}
			}

			// Token: 0x170003C4 RID: 964
			// (get) Token: 0x060008E2 RID: 2274 RVA: 0x00019049 File Offset: 0x00017249
			public CollectableTags CollectableTags
			{
				get
				{
					return this._linker.UnsafeGet<CollectableTags>(5);
				}
			}

			// Token: 0x170003C5 RID: 965
			// (get) Token: 0x060008E3 RID: 2275 RVA: 0x00019057 File Offset: 0x00017257
			public MorphClassView AxieClass
			{
				get
				{
					return this._linker.UnsafeGet<MorphClassView>(6);
				}
			}

			// Token: 0x170003C6 RID: 966
			// (get) Token: 0x060008E4 RID: 2276 RVA: 0x00019065 File Offset: 0x00017265
			public CurrencyViews Currencies
			{
				get
				{
					return this._linker.UnsafeGet<CurrencyViews>(7);
				}
			}

			// Token: 0x170003C7 RID: 967
			// (get) Token: 0x060008E5 RID: 2277 RVA: 0x00019073 File Offset: 0x00017273
			public RectTransform AxieInfo
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(8);
				}
			}

			// Token: 0x170003C8 RID: 968
			// (get) Token: 0x060008E6 RID: 2278 RVA: 0x00019081 File Offset: 0x00017281
			public RectTransform EmptyAxieInfo
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(9);
				}
			}

			// Token: 0x170003C9 RID: 969
			// (get) Token: 0x060008E7 RID: 2279 RVA: 0x00019090 File Offset: 0x00017290
			public RewardTitleItem TitleTemplate
			{
				get
				{
					return this._linker.UnsafeGet<RewardTitleItem>(10);
				}
			}

			// Token: 0x170003CA RID: 970
			// (get) Token: 0x060008E8 RID: 2280 RVA: 0x0001909F File Offset: 0x0001729F
			public TextMeshProUGUI TxtCaption
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(11);
				}
			}

			// Token: 0x170003CB RID: 971
			// (get) Token: 0x060008E9 RID: 2281 RVA: 0x000190AE File Offset: 0x000172AE
			public TextMeshProUGUI TxtEventTime
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(12);
				}
			}

			// Token: 0x170003CC RID: 972
			// (get) Token: 0x060008EA RID: 2282 RVA: 0x000190BD File Offset: 0x000172BD
			public TextMeshProUGUI TxtDescription
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(13);
				}
			}

			// Token: 0x170003CD RID: 973
			// (get) Token: 0x060008EB RID: 2283 RVA: 0x000190CC File Offset: 0x000172CC
			public StatefulButton BtnReclaimAll
			{
				get
				{
					return this._linker.UnsafeGet<StatefulButton>(14);
				}
			}

			// Token: 0x170003CE RID: 974
			// (get) Token: 0x060008EC RID: 2284 RVA: 0x000190DB File Offset: 0x000172DB
			public PriceItemViews PriceItemViews
			{
				get
				{
					return this._linker.UnsafeGet<PriceItemViews>(15);
				}
			}

			// Token: 0x170003CF RID: 975
			// (get) Token: 0x060008ED RID: 2285 RVA: 0x000190EA File Offset: 0x000172EA
			public RectTransform UnlockShop
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(16);
				}
			}

			// Token: 0x170003D0 RID: 976
			// (get) Token: 0x060008EE RID: 2286 RVA: 0x000190F9 File Offset: 0x000172F9
			public TextMeshProUGUI TxtWarning
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(17);
				}
			}

			// Token: 0x170003D1 RID: 977
			// (get) Token: 0x060008EF RID: 2287 RVA: 0x00019108 File Offset: 0x00017308
			public Button BtnGotoShop
			{
				get
				{
					return this._linker.UnsafeGet<Button>(18);
				}
			}

			// Token: 0x170003D2 RID: 978
			// (get) Token: 0x060008F0 RID: 2288 RVA: 0x00019117 File Offset: 0x00017317
			public SmoothScrollRect ScrollRect
			{
				get
				{
					return this._linker.UnsafeGet<SmoothScrollRect>(19);
				}
			}

			// Token: 0x04000517 RID: 1303
			private ComponentLinker _linker;
		}
	}
}
