using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Core;
using EasyButtons;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000A8A RID: 2698
	public class CraftingView : BaseUIView
	{
		// Token: 0x0600666C RID: 26220 RVA: 0x000CF625 File Offset: 0x000CD825
		private void OnEnable()
		{
			if (this.itemRecipeViews.Count == 0)
			{
				this.Reload();
			}
			this.buttonLevelReward.SafeActive(CraftingLevelUpView.shouldShowCraftingLevel());
		}

		// Token: 0x0600666D RID: 26221 RVA: 0x000CF64A File Offset: 0x000CD84A
		private void Start()
		{
			GameServerAPI.RegisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemsChanged));
			GameServerAPI.RegisterStateChangeEvent<LoginData>(new Action<LoginData, LoginData>(this.LoginStateChange));
		}

		// Token: 0x0600666E RID: 26222 RVA: 0x000CF66E File Offset: 0x000CD86E
		private void OnDestroy()
		{
			GameServerAPI.UnregisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemsChanged));
			GameServerAPI.UnregisterStateChangeEvent<LoginData>(new Action<LoginData, LoginData>(this.LoginStateChange));
		}

		// Token: 0x0600666F RID: 26223 RVA: 0x000CF692 File Offset: 0x000CD892
		private void LoginStateChange(LoginData arg1, LoginData arg2)
		{
			if (arg2 == null)
			{
				return;
			}
			if (!base.Active)
			{
				return;
			}
			this.Reload();
		}

		// Token: 0x06006670 RID: 26224 RVA: 0x000CF6A7 File Offset: 0x000CD8A7
		private void OnUserItemsChanged(UserItemsData arg1, UserItemsData arg2)
		{
			if (Main.quitting)
			{
				return;
			}
			if (arg2 != null && arg2.Items.Count > 0)
			{
				this.Reload();
			}
		}

		// Token: 0x06006671 RID: 26225 RVA: 0x000CF6C8 File Offset: 0x000CD8C8
		private void Reload()
		{
			int craftingLevel = CraftingService.GetLevel();
			this.tmpCraftingLevel.SafeText(I2L.crafting_level.Replace("{x}", craftingLevel.ToString()));
			ValueTuple<int, int> remainExp = CraftingService.GetRemainExp();
			int item = remainExp.Item1;
			int item2 = remainExp.Item2;
			this.tmpRemainCraftingExp.SafeText(string.Format("{0}/{1}", item, item2));
			this.sliderCraftingExp.value = (float)item / (float)item2;
			List<RecipeMaterialInfo> runeCharmRecipes = CraftingService.GetRecipeMaterialInfos();
			if (this.currentItemRecipeView != null)
			{
				this.currentRecipeId = this.currentItemRecipeView.recipeInfo.itemId;
			}
			else if (this.currentRuneCharmRecipeView != null)
			{
				this.currentRecipeId = this.currentRuneCharmRecipeView.recipeInfo.id;
			}
			else
			{
				this.currentRecipeId = null;
			}
			this.runeCharmRecipeViewPrefab.SafeActive(false);
			this.runeCharmRecipeViews.Clear();
			var datas = (from x in runeCharmRecipes
			where x.IsUnlocked() && x.craftingLevel <= craftingLevel
			group x by x.@group into x
			select new
			{
				@group = x.Key,
				recipes = x.ToList<RecipeMaterialInfo>()
			} into x
			orderby x.@group
			where x.recipes.Count > 0
			select x).ToList();
			Utils.ShowCachedViews(this.recipeGroupPrefab, datas, this.recipeGroups, delegate(RectTransform parent, group)
			{
				if (this.currentRecipeId == null)
				{
					this.currentRecipeId = group.recipes.First<RecipeMaterialInfo>().id;
				}
				List<RuneCharmRecipeView> list2 = parent.GetComponentsInChildren<RuneCharmRecipeView>().ToList<RuneCharmRecipeView>();
				Utils.ShowCachedViews<RecipeMaterialInfo, RuneCharmRecipeView>(this.runeCharmRecipeViewPrefab, group.recipes, list2, delegate(RuneCharmRecipeView view, RecipeMaterialInfo info)
				{
					view.transform.SetParent(parent);
					view.Setup(info);
					view.onSelect.RemoveListener(new UnityAction<RuneCharmRecipeView>(this.OnSelectRuneCharmRecipe));
					view.onSelect.AddListener(new UnityAction<RuneCharmRecipeView>(this.OnSelectRuneCharmRecipe));
				});
				this.runeCharmRecipeViews.AddRange(list2);
			});
			this.itemRecipeViewPrefab.SafeActive(false);
			this.itemRecipeViews.Clear();
			CraftingItemRecipeInfos source = Locator<DataSystem>.Instance.Get<CraftingItemRecipeInfos>(null);
			List<CraftingItemRecipeInfo> itemRecipes = (from x in source
			where x.IsUnlocked() && x.craftingLevel <= craftingLevel
			select x).ToList<CraftingItemRecipeInfo>();
			if (itemRecipes.Count > 0)
			{
				RectTransform parent = this.recipeGroups.FirstOrDefault((RectTransform x) => !x.gameObject.activeSelf);
				if (parent == null)
				{
					parent = UnityEngine.Object.Instantiate<RectTransform>(this.recipeGroupPrefab, this.recipeGroupPrefab.parent);
					this.recipeGroups.Add(parent);
				}
				parent.SafeActive(true);
				parent.SetAsLastSibling();
				ItemRecipeView[] componentsInChildren = parent.GetComponentsInChildren<ItemRecipeView>();
				Utils.ShowCachedViews<CraftingItemRecipeInfo, ItemRecipeView>(this.itemRecipeViewPrefab, itemRecipes, componentsInChildren, delegate(ItemRecipeView view, CraftingItemRecipeInfo info)
				{
					if (this.currentRecipeId == null)
					{
						this.currentRecipeId = itemRecipes.First<CraftingItemRecipeInfo>().itemId;
					}
					view.transform.SetParent(parent);
					view.Setup(info);
					view.onSelect.RemoveListener(new UnityAction<ItemRecipeView>(this.OnSelectItemRecipe));
					view.onSelect.AddListener(new UnityAction<ItemRecipeView>(this.OnSelectItemRecipe));
				});
				this.itemRecipeViews.AddRange(componentsInChildren);
			}
			runeCharmRecipes = (from x in CraftingService.GetRecipeMaterialInfos()
			where !x.IsUnlocked() || x.craftingLevel > craftingLevel
			select x).ToList<RecipeMaterialInfo>();
			itemRecipes = (from x in source
			where !x.IsUnlocked() || x.craftingLevel > craftingLevel
			select x).ToList<CraftingItemRecipeInfo>();
			if (runeCharmRecipes.Count + itemRecipes.Count > 0)
			{
				RectTransform parent = this.recipeGroups.FirstOrDefault((RectTransform x) => !x.gameObject.activeSelf);
				if (parent == null)
				{
					parent = UnityEngine.Object.Instantiate<RectTransform>(this.recipeGroupPrefab, this.recipeGroupPrefab.parent);
					this.recipeGroups.Add(parent);
				}
				parent.SafeActive(true);
				parent.SetAsLastSibling();
				List<RuneCharmRecipeView> list = parent.GetComponentsInChildren<RuneCharmRecipeView>().ToList<RuneCharmRecipeView>();
				Utils.ShowCachedViews<RecipeMaterialInfo, RuneCharmRecipeView>(this.runeCharmRecipeViewPrefab, runeCharmRecipes, list, delegate(RuneCharmRecipeView view, RecipeMaterialInfo info)
				{
					if (this.currentRecipeId == null)
					{
						this.currentRecipeId = runeCharmRecipes.First<RecipeMaterialInfo>().id;
					}
					view.transform.SetParent(parent);
					view.transform.SetAsLastSibling();
					view.Setup(info);
					view.onSelect.RemoveListener(new UnityAction<RuneCharmRecipeView>(this.OnSelectRuneCharmRecipe));
					view.onSelect.AddListener(new UnityAction<RuneCharmRecipeView>(this.OnSelectRuneCharmRecipe));
				});
				this.runeCharmRecipeViews.AddRange(list);
				ItemRecipeView[] componentsInChildren2 = parent.GetComponentsInChildren<ItemRecipeView>();
				Utils.ShowCachedViews<CraftingItemRecipeInfo, ItemRecipeView>(this.itemRecipeViewPrefab, itemRecipes, componentsInChildren2, delegate(ItemRecipeView view, CraftingItemRecipeInfo info)
				{
					if (this.currentRecipeId == null)
					{
						this.currentRecipeId = itemRecipes.First<CraftingItemRecipeInfo>().itemId;
					}
					view.transform.SetParent(parent);
					view.transform.SetAsLastSibling();
					view.Setup(info);
					view.onSelect.RemoveListener(new UnityAction<ItemRecipeView>(this.OnSelectItemRecipe));
					view.onSelect.AddListener(new UnityAction<ItemRecipeView>(this.OnSelectItemRecipe));
				});
				this.itemRecipeViews.AddRange(componentsInChildren2);
			}
			if (this.currentRecipeId.IsOk())
			{
				RuneCharmRecipeView runeCharmRecipeView = this.runeCharmRecipeViews.FirstOrDefault((RuneCharmRecipeView x) => x != null && x.recipeInfo.id == this.currentRecipeId);
				if (runeCharmRecipeView != null)
				{
					this.OnSelectRuneCharmRecipe(runeCharmRecipeView);
				}
				ItemRecipeView itemRecipeView = this.itemRecipeViews.FirstOrDefault((ItemRecipeView x) => x != null && x.recipeInfo.itemId == this.currentRecipeId);
				if (itemRecipeView != null)
				{
					this.OnSelectItemRecipe(itemRecipeView);
				}
			}
		}

		// Token: 0x06006672 RID: 26226 RVA: 0x000CFBA0 File Offset: 0x000CDDA0
		[Button]
		private void RebuildLayouts()
		{
			if (!base.gameObject.activeInHierarchy)
			{
				return;
			}
			foreach (RectTransform rectTransform in from r in this.layoutGroups
			where r != null
			select r)
			{
				this.RebuildLayout_ForChildren(rectTransform, null);
			}
		}

		// Token: 0x06006673 RID: 26227 RVA: 0x000CFC20 File Offset: 0x000CDE20
		private void OnSelectItemRecipe(ItemRecipeView view)
		{
			this.currentRuneCharmRecipeView = null;
			this.currentItemRecipeView = view;
			foreach (ItemRecipeView itemRecipeView in this.itemRecipeViews)
			{
				itemRecipeView.SetSelected(itemRecipeView == view);
			}
			foreach (RuneCharmRecipeView runeCharmRecipeView in this.runeCharmRecipeViews)
			{
				runeCharmRecipeView.SetSelected(false);
			}
			this.craftRuneCharmDetailView.SafeActive(false);
			this.craftItemDetailView.SafeActive(true);
			this.craftItemDetailView.Setup(view.recipeInfo);
			this.RebuildLayouts();
		}

		// Token: 0x06006674 RID: 26228 RVA: 0x000CFCF4 File Offset: 0x000CDEF4
		private void OnSelectRuneCharmRecipe(RuneCharmRecipeView view)
		{
			this.currentItemRecipeView = null;
			this.currentRuneCharmRecipeView = view;
			foreach (RuneCharmRecipeView runeCharmRecipeView in this.runeCharmRecipeViews)
			{
				runeCharmRecipeView.SetSelected(runeCharmRecipeView == view);
			}
			foreach (ItemRecipeView itemRecipeView in this.itemRecipeViews)
			{
				itemRecipeView.SetSelected(false);
			}
			this.craftItemDetailView.SafeActive(false);
			this.craftRuneCharmDetailView.SafeActive(true);
			this.craftRuneCharmDetailView.Setup(view.recipeInfo);
			this.RebuildLayouts();
		}

		// Token: 0x06006675 RID: 26229 RVA: 0x000CFDC8 File Offset: 0x000CDFC8
		public void OnClickCraft()
		{
			if (this.craftRuneCharmDetailView.gameObject.activeSelf)
			{
				this.craftRuneCharmDetailView.OnClickCraft();
				return;
			}
			if (this.craftItemDetailView.gameObject.activeSelf)
			{
				this.craftItemDetailView.OnClickCraft();
			}
		}

		// Token: 0x06006676 RID: 26230 RVA: 0x000072EE File Offset: 0x000054EE
		public void OnClickAddExp()
		{
		}

		// Token: 0x06006677 RID: 26231 RVA: 0x000CFE08 File Offset: 0x000CE008
		public void OnClickDisenchant()
		{
			UnitySingleton<UIManager>.instance.Show("NewUI/Disenchanting", LayerType.Panel, ViewTransitionType.Active, null, null, LayerQueueType.FreezeAllOthers, "", 0f, false, null);
		}

		// Token: 0x06006678 RID: 26232 RVA: 0x000CFE35 File Offset: 0x000CE035
		public void OnClickUpgrade()
		{
			UnitySingleton<UIManager>.instance.ShowPanel("NewUI/RuneCollection", new RuneCollectionView.ViewData
			{
				viewMode = RuneCollectionView.ViewMode.Upgrade
			}, null, null);
		}

		// Token: 0x06006679 RID: 26233 RVA: 0x000CFE54 File Offset: 0x000CE054
		public void OnClickGuide()
		{
			UnitySingleton<UIManager>.instance.Show("Guide/GuideDialog_Craft", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x0600667A RID: 26234 RVA: 0x000CFE81 File Offset: 0x000CE081
		public void OnClickMax()
		{
			SignalHub.Emit<CraftMaxClickSignal>(new CraftMaxClickSignal());
		}

		// Token: 0x0600667B RID: 26235 RVA: 0x000CFE90 File Offset: 0x000CE090
		public void OnClickLevelRewards()
		{
			if (!CraftingLevelUpView.shouldShowCraftingLevel())
			{
				return;
			}
			UnitySingleton<UIManager>.instance.Show("Home/CraftingLevelUp", LayerType.Popup, ViewTransitionType.Active, null, new CraftingLevelUpView.ViewData
			{
				preshow = true,
				oldLevel = CraftingService.GetLevel(),
				newLevel = CraftingService.GetLevel() + 1
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x0400279B RID: 10139
		[Header("General ----")]
		public RectTransform recipeGroupPrefab;

		// Token: 0x0400279C RID: 10140
		public RuneCharmRecipeView runeCharmRecipeViewPrefab;

		// Token: 0x0400279D RID: 10141
		public ItemRecipeView itemRecipeViewPrefab;

		// Token: 0x0400279E RID: 10142
		public Slider sliderCraftingExp;

		// Token: 0x0400279F RID: 10143
		public TextMeshProUGUI tmpCraftingLevel;

		// Token: 0x040027A0 RID: 10144
		public TextMeshProUGUI tmpRemainCraftingExp;

		// Token: 0x040027A1 RID: 10145
		public Button buttonLevelReward;

		// Token: 0x040027A2 RID: 10146
		public RectTransform[] layoutGroups = new RectTransform[0];

		// Token: 0x040027A3 RID: 10147
		private readonly List<RectTransform> recipeGroups = new List<RectTransform>();

		// Token: 0x040027A4 RID: 10148
		private string currentRecipeId;

		// Token: 0x040027A5 RID: 10149
		[Header("Craft Item ---")]
		public GameObject itemRecipePanel;

		// Token: 0x040027A6 RID: 10150
		public CraftItemDetailView craftItemDetailView;

		// Token: 0x040027A7 RID: 10151
		private ItemRecipeView currentItemRecipeView;

		// Token: 0x040027A8 RID: 10152
		private List<ItemRecipeView> itemRecipeViews = new List<ItemRecipeView>();

		// Token: 0x040027A9 RID: 10153
		[Header("Craft Rune/Charm ---")]
		public GameObject runeCharmRecipePanel;

		// Token: 0x040027AA RID: 10154
		public CraftRuneCharmDetailView craftRuneCharmDetailView;

		// Token: 0x040027AB RID: 10155
		private RuneCharmRecipeView currentRuneCharmRecipeView;

		// Token: 0x040027AC RID: 10156
		private readonly List<RuneCharmRecipeView> runeCharmRecipeViews = new List<RuneCharmRecipeView>();
	}
}
