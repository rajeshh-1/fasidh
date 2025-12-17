using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000AA8 RID: 2728
	public class CraftingLevelUpView : BaseUIView
	{
		// Token: 0x06006733 RID: 26419 RVA: 0x000D3928 File Offset: 0x000D1B28
		public static bool shouldShowCraftingLevel()
		{
			int num = Locator<DataSystem>.Instance.Get<CraftingExpLevelInfos>(null).Max((CraftingExpLevelInfo x) => x.craftingLevel);
			return CraftingService.GetLevel() < num;
		}

		// Token: 0x06006734 RID: 26420 RVA: 0x000D396D File Offset: 0x000D1B6D
		protected override void OnBeforeShow(object initData)
		{
			this.viewData = (CraftingLevelUpView.ViewData)initData;
		}

		// Token: 0x06006735 RID: 26421 RVA: 0x000D397C File Offset: 0x000D1B7C
		protected override void OnShown()
		{
			if (this.viewData.oldLevel == this.viewData.newLevel)
			{
				return;
			}
			if (Locator<DataSystem>.Instance.Get<CraftingExpLevelInfos>(null).Get(this.viewData.newLevel) == null)
			{
				this.Hide();
				return;
			}
			ValueTuple<List<UserItem>, int, List<RecipeMaterialInfo>, List<CraftingItemRecipeInfo>> rewards = CraftingLevelUpView.GetRewards(this.viewData.oldLevel, this.viewData.newLevel);
			List<UserItem> item = rewards.Item1;
			int item2 = rewards.Item2;
			List<RecipeMaterialInfo> item3 = rewards.Item3;
			List<CraftingItemRecipeInfo> item4 = rewards.Item4;
			if (this.viewData.rewards != null)
			{
				List<UserItem> rewards2 = this.viewData.rewards;
				if (rewards2 == null || rewards2.Count != 0)
				{
					this.currentRewards.Setup(this.viewData.rewards, false);
					goto IL_C2;
				}
			}
			this.currentRewards.Setup(item, false);
			IL_C2:
			if (this.viewData.preshow)
			{
				this.tmpTitle.SafeText(I2L.crafting_levelup_title_one.Replace("{level}", this.viewData.newLevel.ToString()));
			}
			else
			{
				string text = I2L.crafting_levelup_title.Replace("{old}", this.viewData.oldLevel.ToString());
				text = text.Replace("{new}", this.viewData.newLevel.ToString());
				this.tmpTitle.SafeText(text);
			}
			this.tmpLevelFrom.transform.parent.SafeActive(!this.viewData.preshow);
			this.tmpLevelFrom.SafeText(this.viewData.oldLevel);
			this.tmpLevelTo.SafeText(this.viewData.newLevel);
			this.moreSlot.SafeActive(item2 > 0);
			this.moreSlot.SafeText(I2L.more_utility_slots.Replace("{number}", item2.ToString()));
			Utils.ShowCachedViews<RecipeMaterialInfo, RuneCharmRecipeView>(this.runeCharmRecipePrefab, item3, this.runeCharmRecipeViews, delegate(RuneCharmRecipeView view, RecipeMaterialInfo info)
			{
				view.Setup(info);
			});
			Utils.ShowCachedViews<CraftingItemRecipeInfo, ItemRecipeView>(this.itemRecipePrefab, item4, this.itemRecipeViews, delegate(ItemRecipeView view, CraftingItemRecipeInfo info)
			{
				view.Setup(info);
			});
			this.recipesRect.SafeActive(item3.Count + item4.Count > 0);
			item = CraftingLevelUpView.GetRewards(this.viewData.newLevel, this.viewData.newLevel + 1).Item1;
			this.nextRewardRect.SafeActive(item != null && item.Count > 0);
			if (item != null && item.Count > 0)
			{
				this.nextRewards.Setup(item, false);
			}
			foreach (RectTransform rectTransform in from r in this.layoutGroups
			where r != null
			select r)
			{
				this.RebuildLayout_ForChildren(rectTransform, null);
			}
		}

		// Token: 0x06006736 RID: 26422 RVA: 0x000D3C98 File Offset: 0x000D1E98
		[return: TupleElementNames(new string[]
		{
			"rewards",
			"addingSlotCount",
			"newRCRecipes",
			"newItemRecipes"
		})]
		private static ValueTuple<List<UserItem>, int, List<RecipeMaterialInfo>, List<CraftingItemRecipeInfo>> GetRewards(int oldLevel, int newLevel)
		{
			DataSystem instance = Locator<DataSystem>.Instance;
			CraftingExpLevelInfos craftingExpLevelInfos = instance.Get<CraftingExpLevelInfos>(null);
			if (craftingExpLevelInfos.All((CraftingExpLevelInfo x) => x.craftingLevel < newLevel))
			{
				return new ValueTuple<List<UserItem>, int, List<RecipeMaterialInfo>, List<CraftingItemRecipeInfo>>(null, 0, null, null);
			}
			CraftingUtilitySlotInfos source = instance.Get<CraftingUtilitySlotInfos>(null);
			int num = source.Count((CraftingUtilitySlotInfo slot) => oldLevel >= slot.minLevel);
			int item = source.Count((CraftingUtilitySlotInfo slot) => newLevel >= slot.minLevel) - num;
			ItemPackInfos itemPackInfos = Locator<DataSystem>.Instance.Get<ItemPackInfos>(null);
			IEnumerable<RecipeMaterialInfo> source2 = from info in instance.Get<RecipeMaterialInfos>(null)
			where info.IsEnable()
			select info;
			List<CraftingItemRecipeInfo> source3 = new List<CraftingItemRecipeInfo>();
			List<ItemPackEntry> list = new List<ItemPackEntry>();
			for (int i = oldLevel + 1; i <= newLevel; i++)
			{
				CraftingExpLevelInfo craftingExpLevelInfo = craftingExpLevelInfos.Get(i);
				if (craftingExpLevelInfo != null)
				{
					ItemPackInfo itemPackInfo = itemPackInfos.Get(craftingExpLevelInfo.reward);
					if (itemPackInfo != null)
					{
						list.AddRange(itemPackInfo.GetGuaranteedEntries());
					}
				}
			}
			List<RecipeMaterialInfo> list2 = (from x in source2
			where x.craftingLevel <= oldLevel
			select x).ToList<RecipeMaterialInfo>();
			List<CraftingItemRecipeInfo> list3 = (from x in source3
			where x.craftingLevel <= oldLevel
			select x).ToList<CraftingItemRecipeInfo>();
			List<RecipeMaterialInfo> list4 = (from x in source2
			where x.craftingLevel <= newLevel
			select x).ToList<RecipeMaterialInfo>();
			List<CraftingItemRecipeInfo> list5 = (from x in source3
			where x.craftingLevel <= newLevel
			select x).ToList<CraftingItemRecipeInfo>();
			using (List<RecipeMaterialInfo>.Enumerator enumerator = list2.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					RecipeMaterialInfo rcRecipe = enumerator.Current;
					list4.RemoveAll((RecipeMaterialInfo x) => x.id == rcRecipe.id);
				}
			}
			using (List<CraftingItemRecipeInfo>.Enumerator enumerator2 = list3.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					CraftingItemRecipeInfo itemRecipe = enumerator2.Current;
					list5.RemoveAll((CraftingItemRecipeInfo x) => x.itemId == itemRecipe.itemId);
				}
			}
			Dictionary<string, UserItem> dictionary = new Dictionary<string, UserItem>();
			foreach (ItemPackEntry itemPackEntry in list)
			{
				UserItem userItem;
				if (!dictionary.TryGetValue(itemPackEntry.itemId, out userItem))
				{
					Dictionary<string, UserItem> dictionary2 = dictionary;
					string itemId = itemPackEntry.itemId;
					UserItem userItem2 = new UserItem();
					userItem2.itemID = itemPackEntry.itemId;
					userItem2.quantity = 0;
					userItem = userItem2;
					dictionary2[itemId] = userItem2;
				}
				userItem.quantity += itemPackEntry.minQuantity;
			}
			return new ValueTuple<List<UserItem>, int, List<RecipeMaterialInfo>, List<CraftingItemRecipeInfo>>(dictionary.Values.ToList<UserItem>(), item, list4, list5);
		}

		// Token: 0x04002856 RID: 10326
		public TextMeshProUGUI tmpTitle;

		// Token: 0x04002857 RID: 10327
		public TextMeshProUGUI tmpLevelFrom;

		// Token: 0x04002858 RID: 10328
		public TextMeshProUGUI tmpLevelTo;

		// Token: 0x04002859 RID: 10329
		public ListUserItemView currentRewards;

		// Token: 0x0400285A RID: 10330
		public ListUserItemView nextRewards;

		// Token: 0x0400285B RID: 10331
		public GameObject nextRewardRect;

		// Token: 0x0400285C RID: 10332
		public RectTransform[] layoutGroups = new RectTransform[0];

		// Token: 0x0400285D RID: 10333
		public RectTransform recipesRect;

		// Token: 0x0400285E RID: 10334
		public ItemRecipeView itemRecipePrefab;

		// Token: 0x0400285F RID: 10335
		private readonly List<ItemRecipeView> itemRecipeViews = new List<ItemRecipeView>();

		// Token: 0x04002860 RID: 10336
		public RuneCharmRecipeView runeCharmRecipePrefab;

		// Token: 0x04002861 RID: 10337
		private readonly List<RuneCharmRecipeView> runeCharmRecipeViews = new List<RuneCharmRecipeView>();

		// Token: 0x04002862 RID: 10338
		public TextMeshProUGUI moreSlot;

		// Token: 0x04002863 RID: 10339
		private CraftingLevelUpView.ViewData viewData;

		// Token: 0x02000AA9 RID: 2729
		public class ViewData
		{
			// Token: 0x04002864 RID: 10340
			public bool preshow;

			// Token: 0x04002865 RID: 10341
			public int oldLevel;

			// Token: 0x04002866 RID: 10342
			public int newLevel;

			// Token: 0x04002867 RID: 10343
			public List<UserItem> rewards;
		}
	}
}
