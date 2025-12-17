using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using AxieCore.Singleton;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000AAE RID: 2734
	public class MassDisenchantingView : BaseUIView
	{
		// Token: 0x0600674C RID: 26444 RVA: 0x000D4074 File Offset: 0x000D2274
		protected override void OnBeforeShow(object initData)
		{
			this.viewData = (initData as MassDisenchantingView.ViewData);
			this.allUserItems = (from x in GameServerAPI.UserItems.Items
			where x.quantity > 0
			select x).ToList<UserItem>();
			this.allRuneInfos = Locator<DataSystem>.Instance.Get<RuneInfos>(null).ToList<RuneInfo>();
			this.allCharmInfos = Locator<DataSystem>.Instance.Get<CharmInfos>(null).ToList<CharmInfo>();
			this.allRuneInfos.RemoveAll((RuneInfo e) => !e.disenchantable);
			this.allCharmInfos.RemoveAll((CharmInfo e) => !e.disenchantable);
			foreach (CommonCheckbox commonCheckbox in this.seasonCheckboxes)
			{
				int num = (int)commonCheckbox.Data;
				bool isOnWithoutNotify = this.viewData.seasonId == -2 || num == this.viewData.seasonId;
				commonCheckbox.SetIsOnWithoutNotify(isOnWithoutNotify);
			}
		}

		// Token: 0x0600674D RID: 26445 RVA: 0x000D41BC File Offset: 0x000D23BC
		protected override void OnShown()
		{
			bool isScholar = GameServerAPI.LoginState.payload.isScholar;
			if (isScholar)
			{
				this.runeNft.isOn = false;
				this.charmNft.isOn = false;
			}
			this.runeNft.interactable = !isScholar;
			this.charmNft.interactable = !isScholar;
			GameObject[] array = this.lockScholarIcons;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SafeActive(isScholar);
			}
			this.Refresh();
			this.ScrollToSelectedSeason();
		}

		// Token: 0x0600674E RID: 26446 RVA: 0x000D423C File Offset: 0x000D243C
		private void Awake()
		{
			this.runeNft.onValueChanged.AddListener(delegate(bool isOn)
			{
				this.Refresh();
			});
			this.runeNonNft.onValueChanged.AddListener(delegate(bool isOn)
			{
				this.Refresh();
			});
			this.charmNft.onValueChanged.AddListener(delegate(bool isOn)
			{
				this.Refresh();
			});
			this.charmNonNft.onValueChanged.AddListener(delegate(bool isOn)
			{
				this.Refresh();
			});
			List<int> displaySeasonIds = UnitySingleton<SeasonService>.instance.GetDisplaySeasonIds();
			List<SeasonInfo> seasons = new List<SeasonInfo>(UnitySingleton<SeasonService>.instance.GetDisplaySeasons());
			displaySeasonIds.Sort((int a, int b) => b.CompareTo(a));
			displaySeasonIds.Insert(0, -1);
			UnityAction<bool> <>9__13;
			Utils.ShowCachedViews<int, CommonCheckbox>(this.seasonCheckbox, displaySeasonIds, this.seasonCheckboxes, delegate(CommonCheckbox checkbox, int seasonId)
			{
				SeasonInfo seasonInfo = seasons.Find((SeasonInfo season) => season.id == seasonId);
				string txtDisplay = (seasonInfo != null) ? seasonInfo.LName() : string.Empty;
				if (seasonId == -1)
				{
					txtDisplay = I2L.non_seasonal;
				}
				checkbox.SetInfo(seasonId, txtDisplay, false);
				UnityEvent<bool> onChanged = checkbox.OnChanged;
				UnityAction<bool> call;
				if ((call = <>9__13) == null)
				{
					call = (<>9__13 = delegate(bool isOn)
					{
						this.Refresh();
					});
				}
				onChanged.AddListener(call);
			});
			foreach (CommonCheckbox commonCheckbox in this.seasonCheckboxes)
			{
				int num = (int)commonCheckbox.Data;
				bool isOnWithoutNotify = this.viewData.seasonId == -2 || num == this.viewData.seasonId;
				commonCheckbox.SetIsOnWithoutNotify(isOnWithoutNotify);
			}
			IEnumerable<ItemInfo> unsafeItems = Locator<DataSystem>.Instance.Get<ItemInfos>(null).UnsafeItems;
			List<string> collection = (from x in Locator<DataSystem>.Instance.Get<RuneInfos>(null)
			select x.itemId).ToList<string>();
			List<string> collection2 = (from x in Locator<DataSystem>.Instance.Get<CharmInfos>(null)
			select x.itemId).ToList<string>();
			List<string> itemIds = new List<string>(collection);
			itemIds.AddRange(collection2);
			List<IGrouping<Rarity, ItemInfo>> list = (from x in (from x in unsafeItems
			where itemIds.Contains(x.id)
			select x).ToList<ItemInfo>()
			group x by x.rarity).ToList<IGrouping<Rarity, ItemInfo>>();
			UserItemsData ownerUserItems = GameServerAPI.UserItems;
			list.Sort((IGrouping<Rarity, ItemInfo> a, IGrouping<Rarity, ItemInfo> b) => a.Key.CompareTo(b.Key));
			UnityAction<string, int, int> <>9__14;
			UnityAction <>9__15;
			Utils.ShowCachedViews<IGrouping<Rarity, ItemInfo>, RarityFilterView>(this.rarityFilterView, list, this.rarityFilterViews, delegate(RarityFilterView view, IGrouping<Rarity, ItemInfo> data)
			{
				List<ItemInfo> list2 = data.ToList<ItemInfo>();
				int num2 = 0;
				foreach (ItemInfo itemInfo in list2)
				{
					UserItem userItem = ownerUserItems.Find(itemInfo.id);
					num2 = Mathf.Max((userItem != null) ? userItem.quantity : 0, num2);
				}
				view.Setup(data.Key.ToString(), 0, num2, RarityFilterView.State.None);
				UnityEvent<string, int, int> onQuantityChange = view.OnQuantityChange;
				UnityAction<string, int, int> call;
				if ((call = <>9__14) == null)
				{
					call = (<>9__14 = delegate(string st, int val0, int val1)
					{
						this.Refresh();
					});
				}
				onQuantityChange.AddListener(call);
				UnityEvent onStateChanged = view.OnStateChanged;
				UnityAction call2;
				if ((call2 = <>9__15) == null)
				{
					call2 = (<>9__15 = delegate()
					{
						this.Refresh();
					});
				}
				onStateChanged.AddListener(call2);
			});
		}

		// Token: 0x0600674F RID: 26447 RVA: 0x000072EE File Offset: 0x000054EE
		private void Start()
		{
		}

		// Token: 0x06006750 RID: 26448 RVA: 0x000D44CC File Offset: 0x000D26CC
		public void OnClickConfirm()
		{
			this.Hide();
			MassDisenchantingView.ViewData viewData = this.viewData;
			if (viewData == null)
			{
				return;
			}
			viewData.callback(new ValueTuple<Dictionary<string, int>, Dictionary<string, int>>(this.filteredRunes, this.filteredCharms));
		}

		// Token: 0x06006751 RID: 26449 RVA: 0x000D44FC File Offset: 0x000D26FC
		private void Refresh()
		{
			List<RarityFilterView> source = (from x in this.rarityFilterViews
			where x.gameObject.activeSelf
			select x).ToList<RarityFilterView>();
			Dictionary<string, int> rarityKeepQuantities = source.ToDictionary((RarityFilterView x) => x.rarity, (RarityFilterView x) => x.getQuantity());
			var list = (from userItem in this.allUserItems
			join info in this.allRuneInfos on userItem.itemID equals info.itemId
			select new
			{
				info = info,
				item = info.Item(),
				userItem = userItem,
				id = info.itemId,
				rarity = info.Item().rarity,
				quantity = userItem.quantity - rarityKeepQuantities[info.Item().rarity.ToString()],
				seasonId = info.seasonId
			} into x
			where x.quantity > 0
			select x).ToList();
			var list2 = (from userItem in this.allUserItems
			join info in this.allCharmInfos on userItem.itemID equals info.itemId
			select new
			{
				info = info,
				item = info.Item(),
				userItem = userItem,
				id = info.itemId,
				rarity = info.Item().rarity,
				quantity = userItem.quantity - rarityKeepQuantities[info.Item().rarity.ToString()],
				seasonId = info.seasonId
			} into x
			where x.quantity > 0
			select x).ToList();
			List<int> seasonIds = (from x in this.seasonCheckboxes
			where x.isOn
			select (int)x.Data).ToList<int>();
			list = (from x in list
			where seasonIds.Contains(x.seasonId)
			select x).ToList();
			list2 = (from x in list2
			where seasonIds.Contains(x.seasonId)
			select x).ToList();
			if (!this.runeNft.isOn)
			{
				list.RemoveAll(x => x.item.isNft);
			}
			if (!this.runeNonNft.isOn)
			{
				list.RemoveAll(x => !x.item.isNft);
			}
			if (!this.charmNft.isOn)
			{
				list2.RemoveAll(x => x.item.isNft);
			}
			if (!this.charmNonNft.isOn)
			{
				list2.RemoveAll(x => !x.item.isNft);
			}
			Dictionary<string, int> source2 = list.ToDictionary(x => x.id, x => x.quantity);
			Dictionary<string, int> source3 = list2.ToDictionary(x => x.id, x => x.quantity);
			ReadOnlyCollection<AxieConfig> axieConfigs = GameServerAPI.AxieConfigs.Items;
			source2 = source2.ToDictionary((KeyValuePair<string, int> x) => x.Key, (KeyValuePair<string, int> x) => Math.Min(base.<Refresh>g__maxRune|23(x.Key), x.Value));
			source3 = source3.ToDictionary((KeyValuePair<string, int> x) => x.Key, (KeyValuePair<string, int> x) => Math.Min(base.<Refresh>g__maxCharm|24(x.Key), x.Value));
			this.filteredRunes = source2;
			this.filteredCharms = source3;
			int num = source2.Sum((KeyValuePair<string, int> x) => x.Value);
			int num2 = source3.Sum((KeyValuePair<string, int> x) => x.Value);
			this.txtRunes.text = string.Format("{0}", num);
			this.txtCharms.text = string.Format("{0}", num2);
		}

		// Token: 0x06006752 RID: 26450 RVA: 0x000D498C File Offset: 0x000D2B8C
		private void ScrollToSelectedSeason()
		{
			int num = this.seasonCheckboxes.FindIndex(0, (CommonCheckbox e) => e.isOn);
			if (num >= 0)
			{
				float verticalNormalizedPosition = 1f - (float)num / ((float)this.seasonCheckboxes.Count - 0.9999f);
				this.scrollRectSeason.verticalNormalizedPosition = verticalNormalizedPosition;
			}
		}

		// Token: 0x04002872 RID: 10354
		public GameObject[] lockScholarIcons;

		// Token: 0x04002873 RID: 10355
		public Toggle runeNft;

		// Token: 0x04002874 RID: 10356
		public Toggle runeNonNft;

		// Token: 0x04002875 RID: 10357
		public Toggle charmNft;

		// Token: 0x04002876 RID: 10358
		public Toggle charmNonNft;

		// Token: 0x04002877 RID: 10359
		public RarityFilterView rarityFilterView;

		// Token: 0x04002878 RID: 10360
		public CommonCheckbox seasonCheckbox;

		// Token: 0x04002879 RID: 10361
		public TextMeshProUGUI txtRunes;

		// Token: 0x0400287A RID: 10362
		public TextMeshProUGUI txtCharms;

		// Token: 0x0400287B RID: 10363
		public ScrollRect scrollRectSeason;

		// Token: 0x0400287C RID: 10364
		private List<RarityFilterView> rarityFilterViews = new List<RarityFilterView>();

		// Token: 0x0400287D RID: 10365
		private List<CommonCheckbox> seasonCheckboxes = new List<CommonCheckbox>();

		// Token: 0x0400287E RID: 10366
		private MassDisenchantingView.ViewData viewData;

		// Token: 0x0400287F RID: 10367
		private List<UserItem> allUserItems;

		// Token: 0x04002880 RID: 10368
		private List<RuneInfo> allRuneInfos;

		// Token: 0x04002881 RID: 10369
		private List<CharmInfo> allCharmInfos;

		// Token: 0x04002882 RID: 10370
		private Dictionary<string, int> filteredCharms = new Dictionary<string, int>();

		// Token: 0x04002883 RID: 10371
		private Dictionary<string, int> filteredRunes = new Dictionary<string, int>();

		// Token: 0x02000AAF RID: 2735
		public class ViewData
		{
			// Token: 0x04002884 RID: 10372
			public int seasonId;

			// Token: 0x04002885 RID: 10373
			[TupleElementNames(new string[]
			{
				"runes",
				"charms"
			})]
			public Action<ValueTuple<Dictionary<string, int>, Dictionary<string, int>>> callback;
		}
	}
}
