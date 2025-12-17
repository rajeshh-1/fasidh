using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using AxieCore.Singleton;
using Core;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000C7B RID: 3195
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, false, "", false, new string[]
	{
		"Splash"
	})]
	public class UserItemService : UnitySingleton<UserItemService>
	{
		// Token: 0x17001341 RID: 4929
		// (get) Token: 0x060070C6 RID: 28870 RVA: 0x000F41E2 File Offset: 0x000F23E2
		public UnityEvent OnNewItemStatusChanged { get; } = new UnityEvent();

		// Token: 0x060070C7 RID: 28871 RVA: 0x000F41EA File Offset: 0x000F23EA
		protected override void Awake()
		{
			base.Awake();
			GameServerAPI.RegisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemChanges));
		}

		// Token: 0x060070C8 RID: 28872 RVA: 0x000F4203 File Offset: 0x000F2403
		private void OnDestroy()
		{
			if (Main.quitting)
			{
				return;
			}
			GameServerAPI.UnregisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemChanges));
		}

		// Token: 0x060070C9 RID: 28873 RVA: 0x000F421E File Offset: 0x000F241E
		private void OnUserItemChanges(UserItemsData oldData, UserItemsData newData)
		{
			if (!this.checkChange)
			{
				return;
			}
			this.CheckNewUserItem(oldData, newData);
		}

		// Token: 0x060070CA RID: 28874 RVA: 0x000F4234 File Offset: 0x000F2434
		private void CheckNewUserItem(UserItemsData oldData, UserItemsData newData)
		{
			if (oldData == null || newData == null)
			{
				return;
			}
			bool flag = false;
			ItemInfos itemInfos = Locator<DataSystem>.Instance.Get<ItemInfos>(null);
			foreach (UserItem userItem in newData.Items)
			{
				UserItem userItem2 = oldData.Find(userItem.itemID);
				if ((userItem2 == null || (userItem2.quantity != userItem.quantity && userItem2.quantity <= 0)) && userItem.quantity != 0)
				{
					ItemInfo itemInfo;
					itemInfos.TryGet(userItem.itemID, out itemInfo);
					if (itemInfo == null)
					{
						return;
					}
					if (this.CheckNewCosmetic(itemInfo))
					{
						flag = true;
					}
					else if (this.CheckNewItemPack(itemInfo))
					{
						flag = true;
					}
					else if (this.CheckNewRune(itemInfo))
					{
						flag = true;
					}
					else if (this.CheckNewCharm(itemInfo))
					{
						flag = true;
					}
				}
			}
			if (flag)
			{
				Action onItemChange = this.OnItemChange;
				if (onItemChange == null)
				{
					return;
				}
				onItemChange();
			}
		}

		// Token: 0x060070CB RID: 28875 RVA: 0x000F4328 File Offset: 0x000F2528
		private bool CheckNewItemPack(ItemInfo item)
		{
			if (item.category == ItemCategory.Pack)
			{
				this.AddToNewItem(ItemType.Pack, item.id);
				return true;
			}
			return false;
		}

		// Token: 0x060070CC RID: 28876 RVA: 0x000F4344 File Offset: 0x000F2544
		private bool CheckNewRune(ItemInfo item)
		{
			List<int> displaySeasonIds = UnitySingleton<SeasonService>.instance.GetDisplaySeasonIds();
			RuneInfo runeInfo;
			if (!Locator<DataSystem>.Instance.Get<RuneInfos>(null).TryGet(item.id, out runeInfo))
			{
				return false;
			}
			if (!runeInfo.IsNonSeason() && displaySeasonIds.IndexOf(runeInfo.seasonId) < 0)
			{
				return false;
			}
			this.AddToNewItem(ItemType.Rune, item.id);
			return true;
		}

		// Token: 0x060070CD RID: 28877 RVA: 0x000F43A0 File Offset: 0x000F25A0
		private bool CheckNewCharm(ItemInfo item)
		{
			List<int> displaySeasonIds = UnitySingleton<SeasonService>.instance.GetDisplaySeasonIds();
			CharmInfo charmInfo;
			if (!Locator<DataSystem>.Instance.Get<CharmInfos>(null).TryGet(item.id, out charmInfo))
			{
				return false;
			}
			if (!charmInfo.IsNonSeason() && displaySeasonIds.IndexOf(charmInfo.seasonId) < 0)
			{
				return false;
			}
			this.AddToNewItem(ItemType.Charm, item.id);
			return true;
		}

		// Token: 0x060070CE RID: 28878 RVA: 0x000F43FC File Offset: 0x000F25FC
		private bool CheckNewCosmetic(ItemInfo item)
		{
			if (item.category != ItemCategory.Cosmetic)
			{
				return false;
			}
			AvatarInfo avatarInfo;
			Locator<DataSystem>.Instance.Get<AvatarInfos>(null).TryGet(item.id, out avatarInfo);
			if (avatarInfo != null)
			{
				this.AddToNewItem(ItemType.Avatar, item.id);
				return true;
			}
			BorderInfo borderInfo;
			Locator<DataSystem>.Instance.Get<BorderInfos>(null).TryGet(item.id, out borderInfo);
			if (borderInfo != null)
			{
				this.AddToNewItem(ItemType.Border, item.id);
				return true;
			}
			StickerInfo stickerInfo;
			Locator<DataSystem>.Instance.Get<StickerInfos>(null).TryGet(item.id, out stickerInfo);
			if (stickerInfo != null)
			{
				this.AddToNewItem(ItemType.Sticker, item.id);
				return true;
			}
			return false;
		}

		// Token: 0x060070CF RID: 28879 RVA: 0x000F4497 File Offset: 0x000F2697
		private void AddToNewItem(ItemType type, string itemId)
		{
			UserNewItemData userNewItemData = Locator<DataSystem>.Instance.Get<UserNewItemData>(type.ToString());
			userNewItemData.itemIds.Add(itemId);
			userNewItemData.MarkDirty();
			UnityEvent onNewItemStatusChanged = this.OnNewItemStatusChanged;
			if (onNewItemStatusChanged == null)
			{
				return;
			}
			onNewItemStatusChanged.Invoke();
		}

		// Token: 0x060070D0 RID: 28880 RVA: 0x000F44D4 File Offset: 0x000F26D4
		public void RemoveNewItem(ItemType type)
		{
			UserNewItemData userNewItemData = Locator<DataSystem>.Instance.Get<UserNewItemData>(type.ToString());
			if (userNewItemData.itemIds.Count > 0)
			{
				userNewItemData.itemIds.Clear();
				userNewItemData.MarkDirty();
				UnityEvent onNewItemStatusChanged = this.OnNewItemStatusChanged;
				if (onNewItemStatusChanged != null)
				{
					onNewItemStatusChanged.Invoke();
				}
				Action onItemChange = this.OnItemChange;
				if (onItemChange == null)
				{
					return;
				}
				onItemChange();
			}
		}

		// Token: 0x060070D1 RID: 28881 RVA: 0x000F4539 File Offset: 0x000F2739
		public int HaveNewItem(ItemType type)
		{
			return this.HaveNewItem(type.ToString());
		}

		// Token: 0x060070D2 RID: 28882 RVA: 0x000F454E File Offset: 0x000F274E
		public int HaveNewItem(string type)
		{
			return Locator<DataSystem>.Instance.Get<UserNewItemData>(type).itemIds.Count;
		}

		// Token: 0x060070D3 RID: 28883 RVA: 0x000F4568 File Offset: 0x000F2768
		public List<RuneInfo> GetNewRuneInfos()
		{
			List<RuneInfo> list = new List<RuneInfo>();
			RuneInfos runeInfos = Locator<DataSystem>.Instance.Get<RuneInfos>(null);
			foreach (string id in Locator<DataSystem>.Instance.Get<UserNewItemData>(ItemType.Rune.ToString()).itemIds)
			{
				RuneInfo item;
				if (runeInfos.TryGet(id, out item))
				{
					list.Add(item);
				}
			}
			return list;
		}

		// Token: 0x060070D4 RID: 28884 RVA: 0x000F45F4 File Offset: 0x000F27F4
		public List<CharmInfo> GetNewCharmInfos()
		{
			List<CharmInfo> list = new List<CharmInfo>();
			CharmInfos charmInfos = Locator<DataSystem>.Instance.Get<CharmInfos>(null);
			foreach (string id in Locator<DataSystem>.Instance.Get<UserNewItemData>(ItemType.Charm.ToString()).itemIds)
			{
				CharmInfo item;
				if (charmInfos.TryGet(id, out item))
				{
					list.Add(item);
				}
			}
			return list;
		}

		// Token: 0x060070D5 RID: 28885 RVA: 0x000F4680 File Offset: 0x000F2880
		public bool IsNew(RuneInfo runeInfo)
		{
			return this.IsNew(ItemType.Rune, runeInfo.itemId);
		}

		// Token: 0x060070D6 RID: 28886 RVA: 0x000F468F File Offset: 0x000F288F
		public bool IsNew(CharmInfo charmInfo)
		{
			return this.IsNew(ItemType.Charm, charmInfo.itemId);
		}

		// Token: 0x060070D7 RID: 28887 RVA: 0x000F469E File Offset: 0x000F289E
		public bool IsNew(ItemType type, string itemId)
		{
			return Locator<DataSystem>.Instance.Get<UserNewItemData>(type.ToString()).itemIds.Contains(itemId);
		}

		// Token: 0x060070D8 RID: 28888 RVA: 0x000F46C4 File Offset: 0x000F28C4
		public bool IsOwned(string itemId)
		{
			UserItem userItem = GameServerAPI.UserItems.Find(itemId);
			return userItem != null && userItem.quantity > 0;
		}

		// Token: 0x060070D9 RID: 28889 RVA: 0x000F46EB File Offset: 0x000F28EB
		public UserItem GetOwnedItemIfHave(string itemId)
		{
			return GameServerAPI.UserItems.Find(itemId);
		}

		// Token: 0x060070DA RID: 28890 RVA: 0x000F46F8 File Offset: 0x000F28F8
		public bool HasAnyRuneCharmFrom(SeasonInfo season)
		{
			ReadOnlyCollection<UserItem> items = GameServerAPI.UserItems.Items;
			RuneInfos runeInfos = Locator<DataSystem>.Instance.Get<RuneInfos>(null);
			CharmInfos charmInfos = Locator<DataSystem>.Instance.Get<CharmInfos>(null);
			foreach (UserItem userItem in items)
			{
				CharmInfo seasonRef;
				if (charmInfos.TryGet(userItem.itemID, out seasonRef) && seasonRef.Season() == season)
				{
					return true;
				}
				RuneInfo seasonRef2;
				if (runeInfos.TryGet(userItem.itemID, out seasonRef2) && seasonRef2.Season() == season)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060070DB RID: 28891 RVA: 0x000F479C File Offset: 0x000F299C
		public bool IsItemExpired(string itemId)
		{
			return this.IsRuneExpired(itemId) || this.IsCharmExpired(itemId);
		}

		// Token: 0x060070DC RID: 28892 RVA: 0x000F47B8 File Offset: 0x000F29B8
		public bool IsRuneExpired(string itemId)
		{
			if (itemId.IsNullOrEmpty())
			{
				return false;
			}
			SeasonInfo recentSeason = UnitySingleton<SeasonService>.instance.GetRecentSeason();
			if (recentSeason == null)
			{
				return false;
			}
			RuneInfo runeInfo;
			if (Locator<DataSystem>.Instance.Get<RuneInfos>(null).TryGet(itemId, out runeInfo))
			{
				if (runeInfo.Season() == null || runeInfo.seasonId == -1)
				{
					return false;
				}
				if (runeInfo.Season().endDate < recentSeason.startDate)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060070DD RID: 28893 RVA: 0x000F4824 File Offset: 0x000F2A24
		public bool IsCharmExpired(string itemId)
		{
			if (itemId.IsNullOrEmpty())
			{
				return false;
			}
			SeasonInfo recentSeason = UnitySingleton<SeasonService>.instance.GetRecentSeason();
			if (recentSeason == null)
			{
				return false;
			}
			CharmInfo charmInfo;
			if (Locator<DataSystem>.Instance.Get<CharmInfos>(null).TryGet(itemId, out charmInfo))
			{
				if (charmInfo.Season() == null || charmInfo.seasonId == -1)
				{
					return false;
				}
				if (charmInfo.Season().endDate < recentSeason.startDate)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04002EA9 RID: 11945
		public Action OnItemChange;

		// Token: 0x04002EAB RID: 11947
		public bool checkChange;
	}
}
