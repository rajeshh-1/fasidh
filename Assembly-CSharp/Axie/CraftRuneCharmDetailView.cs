using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Axie.Toast.Core;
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
	// Token: 0x02000A92 RID: 2706
	public class CraftRuneCharmDetailView : MonoBehaviour
	{
		// Token: 0x060066A1 RID: 26273 RVA: 0x000D07BC File Offset: 0x000CE9BC
		private void Awake()
		{
			SignalHub.Bind<LocalizationUpdateSignal>(new Action<LocalizationUpdateSignal>(this.OnLanguageChanged));
			GameServerAPI.RegisterStateChangeEvent<CraftingStats>(new Action<CraftingStats, CraftingStats>(this.OnCraftingStatsChanged));
		}

		// Token: 0x060066A2 RID: 26274 RVA: 0x000D07E0 File Offset: 0x000CE9E0
		private void OnDestroy()
		{
			if (Main.quitting)
			{
				return;
			}
			Runner.StopCoroutine(this.coroutineUnock, null);
			SignalHub.UnBind<LocalizationUpdateSignal>(new Action<LocalizationUpdateSignal>(this.OnLanguageChanged));
			GameServerAPI.UnregisterStateChangeEvent<CraftingStats>(new Action<CraftingStats, CraftingStats>(this.OnCraftingStatsChanged));
		}

		// Token: 0x060066A3 RID: 26275 RVA: 0x000D0818 File Offset: 0x000CEA18
		private void OnCraftingStatsChanged(CraftingStats arg1, CraftingStats arg2)
		{
			if (Main.quitting || arg2 == null)
			{
				return;
			}
			this.Setup(this.recipeInfo);
		}

		// Token: 0x060066A4 RID: 26276 RVA: 0x000D0834 File Offset: 0x000CEA34
		public void Setup(RecipeMaterialInfo recipe)
		{
			this.recipeInfo = recipe;
			UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(this.recipeInfo.image, delegate(string s, Sprite sprite)
			{
				this.recipeIcon.SafeSprite(sprite);
			}, null);
			this.OnLanguageChanged(null);
			this.ShowQuantitySelector();
			this.OnChangeQuantity(this.quantitySelector.quantity);
			this.scholarLockIcon.SafeActive(recipe.IsNft() && GameServerAPI.LoginState.payload.isScholar);
			if (this.coroutineUnock != null)
			{
				base.StopCoroutine(this.coroutineUnock);
			}
			long secondsToUnlockRecipe = CraftingService.GetSecondsToUnlockRecipe(this.recipeInfo);
			this.unlockInTxt.SafeActive(secondsToUnlockRecipe > 0L);
			if (secondsToUnlockRecipe > 0L && base.gameObject.activeInHierarchy)
			{
				this.coroutineUnock = base.StartCoroutine(this.UpdateUnlockStatus(this.recipeInfo));
			}
		}

		// Token: 0x060066A5 RID: 26277 RVA: 0x000D0908 File Offset: 0x000CEB08
		private void ShowQuantitySelector()
		{
			int craftRuneMaxQuantity = HttpConstants.Current.common.craftRuneMaxQuantity;
			UserItemsData userItems = GameServerAPI.UserItems;
			int num = int.MaxValue;
			foreach (ItemPackEntry itemPackEntry in this.recipeInfo.GetRequiredMaterials())
			{
				int quantity = userItems.SafeFind(itemPackEntry.itemId).quantity;
				int minQuantity = itemPackEntry.minQuantity;
				int num2 = (minQuantity > 0) ? (quantity / minQuantity) : int.MaxValue;
				if (num2 < num)
				{
					num = num2;
				}
			}
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			foreach (string text in this.utilitySlots)
			{
				if (dictionary.ContainsKey(text))
				{
					Dictionary<string, int> dictionary2 = dictionary;
					string key = text;
					int num3 = dictionary2[key];
					dictionary2[key] = num3 + 1;
				}
				else
				{
					dictionary.Add(text, 1);
				}
			}
			foreach (KeyValuePair<string, int> keyValuePair in dictionary)
			{
				int quantity2 = userItems.SafeFind(keyValuePair.Key).quantity;
				int value = keyValuePair.Value;
				int num4 = (value > 0) ? (quantity2 / value) : int.MaxValue;
				if (num4 < num)
				{
					num = num4;
				}
			}
			this.quantitySelector.onChange.RemoveListener(new UnityAction<int>(this.OnChangeQuantity));
			this.quantitySelector.onChange.AddListener(new UnityAction<int>(this.OnChangeQuantity));
			this.quantitySelector.Setup(this.quantitySelector.quantity, 1, craftRuneMaxQuantity, num, false);
		}

		// Token: 0x060066A6 RID: 26278 RVA: 0x000D0AE4 File Offset: 0x000CECE4
		private IEnumerator UpdateUnlockStatus(RecipeMaterialInfo recipe)
		{
			for (;;)
			{
				long secondsToUnlockRecipe = CraftingService.GetSecondsToUnlockRecipe(recipe);
				if (secondsToUnlockRecipe > 0L)
				{
					this.unlockInTxt.SafeText(I2L.recipe_unlocks_in.Replace("{span}", secondsToUnlockRecipe.GetDayHourFormat(false)));
				}
				else
				{
					this.unlockInTxt.SafeActive(false);
				}
				yield return new WaitForSeconds(1f);
			}
			yield break;
		}

		// Token: 0x060066A7 RID: 26279 RVA: 0x000D0AFA File Offset: 0x000CECFA
		private void OnLanguageChanged(LocalizationUpdateSignal _ = null)
		{
			if (this.recipeInfo == null)
			{
				return;
			}
			this.tmpRecipeName.SafeText(this.recipeInfo.LName());
			this.tmpRecipeDesc.SafeText(this.recipeInfo.LDesc());
			this.ShowRates();
		}

		// Token: 0x060066A8 RID: 26280 RVA: 0x000D0B37 File Offset: 0x000CED37
		private void OnChangeQuantity(int quantity)
		{
			this.ShowMaterials();
			this.ShowRates();
			this.ShowPity();
		}

		// Token: 0x060066A9 RID: 26281 RVA: 0x000D0B4C File Offset: 0x000CED4C
		private void ShowPity()
		{
			DataSystem instance = Locator<DataSystem>.Instance;
			RecipeRarityInfo rarityInfo = instance.Get<RecipeRarityInfos>(null).Get(this.recipeInfo.id);
			List<CraftingPityInfo> list = instance.Get<CraftingPityInfos>(null).ToList<CraftingPityInfo>();
			list = (from x in list
			where x.pityId == rarityInfo.pityId
			select x).ToList<CraftingPityInfo>();
			CraftingPityInfo craftingPityInfo = list.FirstOrDefault<CraftingPityInfo>();
			Rarity? rarity = (craftingPityInfo != null) ? new Rarity?(craftingPityInfo.expectedRarity) : null;
			Image image;
			if (rarity != null)
			{
				switch (rarity.GetValueOrDefault())
				{
				case Rarity.Common:
					image = null;
					goto IL_C0;
				case Rarity.Rare:
					image = this.rareSlider;
					goto IL_C0;
				case Rarity.Epic:
					image = this.epicSlider;
					goto IL_C0;
				case Rarity.Mystic:
					image = this.mysticSlider;
					goto IL_C0;
				}
			}
			image = null;
			IL_C0:
			Image image2 = image;
			bool pitySlider = HttpConstants.Current.common.pitySlider;
			this.epicSlider.transform.parent.SafeActive(image2 == this.epicSlider && pitySlider);
			this.mysticSlider.transform.parent.SafeActive(image2 == this.mysticSlider && pitySlider);
			this.rareSlider.transform.parent.SafeActive(image2 == this.rareSlider && pitySlider);
			this.pityText.transform.parent.SafeActive(image2 != null && pitySlider);
			if (image2 && list.Count > 0)
			{
				int num = list.Min((CraftingPityInfo x) => x.pityPointFrom);
				int num2 = list.Max((CraftingPityInfo x) => x.pityPointTo);
				UserPity userPity = GameServerAPI.CraftingStats.pities.FirstOrDefault((UserPity x) => x.id == rarityInfo.pityId);
				if (userPity == null)
				{
					userPity = new UserPity
					{
						id = rarityInfo.pityId,
						points = 0
					};
				}
				image2.fillAmount = (float)(userPity.points - num) / (float)(num2 - num);
				this.pityText.SafeText(string.Format("{0}/{1}", userPity.points, num2));
			}
			this.pityTooltip.staticText = rarity.ToString();
		}

		// Token: 0x060066AA RID: 26282 RVA: 0x000D0DBC File Offset: 0x000CEFBC
		private void ShowMaterials()
		{
			int quantity = this.quantitySelector.quantity;
			UserItemsData userItems = GameServerAPI.UserItems;
			List<MaterialView.MaterialItem> list = (from material in this.recipeInfo.GetRequiredMaterials()
			select new MaterialView.MaterialItem
			{
				itemID = material.itemId,
				quantity = material.minQuantity * quantity
			}).ToList<MaterialView.MaterialItem>();
			bool enoughMaterial = true;
			Utils.ShowCachedViews<MaterialView.MaterialItem, MaterialView>(this.materialPrefab, list, this.materialViews, delegate(MaterialView view, MaterialView.MaterialItem material)
			{
				view.Setup(material);
				view.OnClicked.RemoveAllListeners();
				view.OnClicked.AddListener(new UnityAction<MaterialView>(this.OnClickMaterial));
				if (material.itemID.IsOk())
				{
					UserItem userItem = userItems.Find(material.itemID);
					if (userItem == null)
					{
						userItem = new UserItem
						{
							itemID = material.itemID,
							quantity = 0
						};
					}
					int a = this.utilitySlots.Count((string r) => r == material.itemID);
					int num = material.quantity * Mathf.Max(a, 1);
					view.SetQuantityColor((userItem.quantity >= num) ? this.colorRateNormal : this.colorRateDown);
					if (userItem.quantity < material.quantity)
					{
						enoughMaterial = false;
					}
				}
			});
			List<MaterialView.MaterialItem> list2 = new List<MaterialView.MaterialItem>();
			foreach (string itemID in this.utilitySlots)
			{
				list2.Add(new MaterialView.MaterialItem
				{
					itemID = itemID,
					quantity = quantity
				});
			}
			DataSystem instance = Locator<DataSystem>.Instance;
			int level = CraftingService.GetLevel();
			CraftingUtilitySlotInfos craftingUtilitySlotInfos = instance.Get<CraftingUtilitySlotInfos>(null);
			int maxSlot = CraftingService.GetMaxSlot();
			for (int i = this.utilitySlots.Count + 1; i <= maxSlot; i++)
			{
				CraftingUtilitySlotInfo craftingUtilitySlotInfo = craftingUtilitySlotInfos.Get(i);
				if (level >= craftingUtilitySlotInfo.minLevel)
				{
					if ((craftingUtilitySlotInfo.unlockAt - DateTime.UtcNow).TotalSeconds > 0.0)
					{
						list2.Add(new MaterialView.MaterialItem
						{
							levelLocked = true,
							unlockTime = craftingUtilitySlotInfo.unlockAt
						});
					}
					else
					{
						list2.Add(new MaterialView.MaterialItem
						{
							levelLocked = false
						});
					}
				}
				else
				{
					list2.Add(new MaterialView.MaterialItem
					{
						levelLocked = true,
						unlock = string.Format("Lv.{0}", craftingUtilitySlotInfos.Get(i).minLevel)
					});
				}
			}
			bool enoughUtility = true;
			Utils.ShowCachedViews<MaterialView.MaterialItem, MaterialView>(this.utilityPrefab, list2, this.utilityViews, delegate(MaterialView view, MaterialView.MaterialItem item)
			{
				view.Setup(item);
				view.OnClicked.RemoveAllListeners();
				view.OnClicked.AddListener(new UnityAction<MaterialView>(this.OnClickMaterial));
				if (item.itemID.IsOk())
				{
					UserItem userItem = userItems.Find(item.itemID);
					if (userItem == null)
					{
						userItem = new UserItem
						{
							itemID = item.itemID,
							quantity = 0
						};
					}
					int a = this.utilitySlots.Count((string r) => r == item.itemID);
					int num = item.quantity * Mathf.Max(a, 1);
					view.SetQuantityColor((userItem.quantity >= num) ? this.colorRateNormal : this.colorRateDown);
					if (userItem.quantity < num)
					{
						enoughUtility = false;
					}
				}
			});
			bool flag = this.recipeInfo.craftingLevel <= level;
			bool isScholar = GameServerAPI.LoginState.payload.isScholar;
			bool flag2 = this.recipeInfo.IsNft() && isScholar;
			bool flag3 = this.recipeInfo.IsUnlocked();
			this.buttonCraft.SafeInteractable(((flag3 && flag && quantity > 0) & enoughMaterial & enoughUtility) && !flag2);
			List<MaterialView.MaterialItem> list3 = new List<MaterialView.MaterialItem>();
			list3.AddRange(list);
			List<MaterialView.MaterialItem> collection = (from x in list2
			where x.itemID.IsOk()
			group x by x.itemID).Select(delegate(IGrouping<string, MaterialView.MaterialItem> x)
			{
				MaterialView.MaterialItem materialItem = new MaterialView.MaterialItem();
				materialItem.itemID = x.Key;
				materialItem.quantity = x.Sum((MaterialView.MaterialItem y) => y.quantity);
				return materialItem;
			}).ToList<MaterialView.MaterialItem>();
			list3.AddRange(collection);
			Utils.ShowCachedViews<MaterialView.MaterialItem, ResourceView>(this.resourcePrefab, list3, this.resourceViews, delegate(ResourceView view, MaterialView.MaterialItem item)
			{
				UserItem userItem = GameServerAPI.UserItems.SafeFind(item.itemID);
				view.Setup(item.itemID, userItem.quantity, userItem.quantity - item.quantity);
			});
		}

		// Token: 0x060066AB RID: 26283 RVA: 0x000D10DC File Offset: 0x000CF2DC
		private void ShowRates()
		{
			DataSystem instance = Locator<DataSystem>.Instance;
			List<ValueTuple<Sprite, string, string, bool, bool>> list = new List<ValueTuple<Sprite, string, string, bool, bool>>();
			list.Clear();
			RecipeTypeInfo recipeTypeInfo = instance.Get<RecipeTypeInfos>(null).Get(this.recipeInfo.id);
			Dictionary<string, float> dictionary = recipeTypeInfo.Apply(this.utilitySlots.ToArray());
			foreach (KeyValuePair<string, float> keyValuePair in dictionary)
			{
				float num = keyValuePair.Value / dictionary.Sum((KeyValuePair<string, float> x) => x.Value) * 100f;
				list.Add(new ValueTuple<Sprite, string, string, bool, bool>(null, keyValuePair.Key, string.Format("{0:F2}%", num), keyValuePair.Value > recipeTypeInfo.all[keyValuePair.Key], keyValuePair.Value < recipeTypeInfo.all[keyValuePair.Key]));
			}
			Utils.ShowCachedViews<ValueTuple<Sprite, string, string, bool, bool>, RecipeRateView>(this.ratePrefab, list, this.runeCharmRateViews, delegate(RecipeRateView view, [TupleElementNames(new string[]
			{
				"icon",
				"name",
				"rate",
				"isUp",
				"isDown"
			})] ValueTuple<Sprite, string, string, bool, bool> tuple)
			{
				view.tmpName.SafeText(I2L.SafeGet("CraftInfo/craft.output.name." + tuple.Item2, null, null));
				view.tmpRate.SafeText(tuple.Item3);
				view.iconUp.SafeActive(tuple.Item4);
				view.iconDown.SafeActive(tuple.Item5);
				if (tuple.Item4)
				{
					view.tmpRate.color = this.colorRateUp;
					return;
				}
				if (tuple.Item5)
				{
					view.tmpRate.color = this.colorRateDown;
					return;
				}
				view.tmpRate.color = this.colorRateNormal;
			});
			list.Clear();
			RecipeRarityInfo recipeRarityInfo = instance.Get<RecipeRarityInfos>(null).Get(this.recipeInfo.id);
			Dictionary<Rarity, float> dictionary2 = recipeRarityInfo.Apply(this.utilitySlots.ToArray());
			foreach (KeyValuePair<Rarity, float> keyValuePair2 in dictionary2)
			{
				float num2 = keyValuePair2.Value / dictionary2.Sum((KeyValuePair<Rarity, float> x) => x.Value) * 100f;
				list.Add(new ValueTuple<Sprite, string, string, bool, bool>(UnitySingleton<MasterAssetDB>.instance.GetSprite(string.Format("rarity/{0}.png", keyValuePair2.Key)), keyValuePair2.Key.ToString(), string.Format("{0:F2}%", num2), keyValuePair2.Value > recipeRarityInfo.allRarity[keyValuePair2.Key], keyValuePair2.Value < recipeRarityInfo.allRarity[keyValuePair2.Key]));
			}
			Utils.ShowCachedViews<ValueTuple<Sprite, string, string, bool, bool>, RecipeRateView>(this.ratePrefab, list, this.rarityRateViews, delegate(RecipeRateView view, [TupleElementNames(new string[]
			{
				"icon",
				"name",
				"rate",
				"isUp",
				"isDown"
			})] ValueTuple<Sprite, string, string, bool, bool> tuple)
			{
				view.icon.sprite = tuple.Item1;
				view.icon.SafeActive(tuple.Item1 != null);
				view.tmpName.SafeText(I2L.SafeGet("CraftInfo/craft.output.name." + tuple.Item2, null, null));
				view.tmpRate.SafeText(tuple.Item3);
				view.iconUp.SafeActive(tuple.Item4);
				view.iconDown.SafeActive(tuple.Item5);
				if (tuple.Item4)
				{
					view.tmpRate.color = this.colorRateUp;
					return;
				}
				if (tuple.Item5)
				{
					view.tmpRate.color = this.colorRateDown;
					return;
				}
				view.tmpRate.color = this.colorRateNormal;
			});
			list.Clear();
			RecipeClassInfo recipeClassInfo = instance.Get<RecipeClassInfos>(null).Get(this.recipeInfo.id);
			Dictionary<AxieClass, float> dictionary3 = recipeClassInfo.Apply(this.utilitySlots.ToArray());
			foreach (KeyValuePair<AxieClass, float> keyValuePair3 in dictionary3)
			{
				float num3 = keyValuePair3.Value / dictionary3.Sum((KeyValuePair<AxieClass, float> x) => x.Value) * 100f;
				list.Add(new ValueTuple<Sprite, string, string, bool, bool>(UnitySingleton<MasterAssetDB>.instance.GetSprite(string.Format("class/{0}.png", keyValuePair3.Key)), (keyValuePair3.Key == AxieClass.None) ? "Neutral" : keyValuePair3.Key.ToString(), string.Format("{0:F2}%", num3), keyValuePair3.Value > recipeClassInfo.all[keyValuePair3.Key], keyValuePair3.Value < recipeClassInfo.all[keyValuePair3.Key]));
			}
			Utils.ShowCachedViews<ValueTuple<Sprite, string, string, bool, bool>, RecipeRateView>(this.ratePrefab, list, this.classRateViews, delegate(RecipeRateView view, [TupleElementNames(new string[]
			{
				"icon",
				"name",
				"rate",
				"isUp",
				"isDown"
			})] ValueTuple<Sprite, string, string, bool, bool> tuple)
			{
				view.icon.sprite = tuple.Item1;
				view.icon.SafeActive(tuple.Item1 != null);
				view.tmpName.SafeText(I2L.SafeGet("CraftInfo/craft.output.name." + tuple.Item2, null, null));
				view.tmpRate.SafeText(tuple.Item3);
				view.iconUp.SafeActive(tuple.Item4);
				view.iconDown.SafeActive(tuple.Item5);
				if (tuple.Item4)
				{
					view.tmpRate.color = this.colorRateUp;
					return;
				}
				if (tuple.Item5)
				{
					view.tmpRate.color = this.colorRateDown;
					return;
				}
				view.tmpRate.color = this.colorRateNormal;
			});
		}

		// Token: 0x060066AC RID: 26284 RVA: 0x000D14C8 File Offset: 0x000CF6C8
		private void OnClickMaterial(MaterialView itemView)
		{
			if (itemView.material.itemID.IsOk())
			{
				if (this.utilitySlots.Contains(itemView.material.itemID))
				{
					this.utilitySlots.Remove(itemView.material.itemID);
					this.ShowMaterials();
					this.ShowRates();
					this.ShowQuantitySelector();
					return;
				}
			}
			else if (!itemView.material.levelLocked)
			{
				this.OnAddSlots();
			}
		}

		// Token: 0x060066AD RID: 26285 RVA: 0x000D153C File Offset: 0x000CF73C
		[Button]
		private void OnAddSlots()
		{
			CraftRuneCharmDetailView.<>c__DisplayClass40_0 CS$<>8__locals1 = new CraftRuneCharmDetailView.<>c__DisplayClass40_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.materialIds = CraftRuneCharmDetailView.GetItemMaterialIds();
			List<string> allowedUtilityItems = this.recipeInfo.allowedUtilityItems;
			CS$<>8__locals1.materialItems = new List<UserItem>();
			using (List<string>.Enumerator enumerator = CS$<>8__locals1.materialIds.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					string id = enumerator.Current;
					UserItem userItem = GameServerAPI.UserItems.Find(id);
					if (userItem != null && allowedUtilityItems.Contains(userItem.itemID))
					{
						int num = this.utilitySlots.Count((string r) => r == id) * this.quantitySelector.quantity;
						int num2 = userItem.quantity - num;
						if (num2 > 0)
						{
							CS$<>8__locals1.materialItems.Add(new UserItem
							{
								itemID = userItem.itemID,
								quantity = num2
							});
						}
					}
				}
			}
			if (CS$<>8__locals1.materialItems.Count <= 0)
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.notice, I2L.content_notice_out_of_material, false, null, true);
				return;
			}
			InventoryView.ViewData initData = new InventoryView.ViewData
			{
				items = (() => CS$<>8__locals1.materialItems),
				onSelect = new Action<UserItem>(CS$<>8__locals1.<OnAddSlots>g__OnSelect|0),
				buttonText = I2L.select,
				title = I2L.add_utility
			};
			UnitySingleton<UIManager>.instance.Show("Home/Inventory", LayerType.Panel, ViewTransitionType.Active, null, initData, LayerQueueType.FreezeAllOthers, "", 0f, false, null);
		}

		// Token: 0x060066AE RID: 26286 RVA: 0x000D16D4 File Offset: 0x000CF8D4
		private static List<string> GetItemMaterialIds()
		{
			DataSystem instance = Locator<DataSystem>.Instance;
			List<string> list = new List<string>();
			IEnumerable<string> collection = from x in instance.Get<CraftingItemTypeInfos>(null)
			select x.id;
			IEnumerable<string> collection2 = from x in instance.Get<CraftingItemRarityInfos>(null)
			select x.id;
			IEnumerable<string> collection3 = from x in instance.Get<CraftingItemClassInfos>(null)
			select x.id;
			list.AddRange(collection);
			list.AddRange(collection2);
			list.AddRange(collection3);
			return list.Distinct<string>().ToList<string>();
		}

		// Token: 0x060066AF RID: 26287 RVA: 0x000D1790 File Offset: 0x000CF990
		public void OnClickCraft()
		{
			int level = CraftingService.GetLevel();
			if (this.recipeInfo.craftingLevel > level)
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.invalid_input, true, null, true);
				return;
			}
			ToastManager.Lock();
			FluxAction action2 = FluxActions.CraftRuneCharm(this.recipeInfo.id, this.quantitySelector.quantity, this.utilitySlots);
			UnitySingleton<UIManager>.instance.ShowLoading("craft", -1f, null);
			GameServerAPI.Dispatch(action2, delegate(FluxAction action)
			{
				UnitySingleton<UIManager>.instance.HideLoading("craft");
				if (action.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
					return;
				}
				SignalHub.Emit<CraftRuneClickSignal>(new CraftRuneClickSignal());
			});
		}

		// Token: 0x040027CA RID: 10186
		private Coroutine coroutineUnock;

		// Token: 0x040027CB RID: 10187
		public TextMeshProUGUI unlockInTxt;

		// Token: 0x040027CC RID: 10188
		public Button buttonCraft;

		// Token: 0x040027CD RID: 10189
		public Image recipeIcon;

		// Token: 0x040027CE RID: 10190
		public TextMeshProUGUI tmpRecipeName;

		// Token: 0x040027CF RID: 10191
		public TextMeshProUGUI tmpRecipeDesc;

		// Token: 0x040027D0 RID: 10192
		public QuantitySelector quantitySelector;

		// Token: 0x040027D1 RID: 10193
		public MaterialView materialPrefab;

		// Token: 0x040027D2 RID: 10194
		public MaterialView utilityPrefab;

		// Token: 0x040027D3 RID: 10195
		public GameObject scholarLockIcon;

		// Token: 0x040027D4 RID: 10196
		public RecipeRateView ratePrefab;

		// Token: 0x040027D5 RID: 10197
		public Image rareSlider;

		// Token: 0x040027D6 RID: 10198
		public Image epicSlider;

		// Token: 0x040027D7 RID: 10199
		public Image mysticSlider;

		// Token: 0x040027D8 RID: 10200
		public TooltipSource pityTooltip;

		// Token: 0x040027D9 RID: 10201
		public TextMeshProUGUI pityText;

		// Token: 0x040027DA RID: 10202
		public ResourceView resourcePrefab;

		// Token: 0x040027DB RID: 10203
		public List<MaterialView> utilityViews = new List<MaterialView>();

		// Token: 0x040027DC RID: 10204
		public List<RecipeRateView> runeCharmRateViews = new List<RecipeRateView>();

		// Token: 0x040027DD RID: 10205
		public List<RecipeRateView> rarityRateViews = new List<RecipeRateView>();

		// Token: 0x040027DE RID: 10206
		public List<RecipeRateView> classRateViews = new List<RecipeRateView>();

		// Token: 0x040027DF RID: 10207
		public Color colorRateNormal = new Color32(113, 63, 40, byte.MaxValue);

		// Token: 0x040027E0 RID: 10208
		public Color colorRateUp = new Color32(46, 177, 0, byte.MaxValue);

		// Token: 0x040027E1 RID: 10209
		public Color colorRateDown = new Color32(byte.MaxValue, 15, 0, byte.MaxValue);

		// Token: 0x040027E2 RID: 10210
		private readonly List<string> utilitySlots = new List<string>();

		// Token: 0x040027E3 RID: 10211
		private readonly List<MaterialView> materialViews = new List<MaterialView>();

		// Token: 0x040027E4 RID: 10212
		private readonly List<ResourceView> resourceViews = new List<ResourceView>();

		// Token: 0x040027E5 RID: 10213
		private RecipeMaterialInfo recipeInfo;
	}
}
