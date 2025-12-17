using System;
using System.Collections.Generic;
using Axie.Toast.Core;
using AxieCore.Singleton;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000A90 RID: 2704
	public class CraftItemDetailView : MonoBehaviour
	{
		// Token: 0x06006695 RID: 26261 RVA: 0x000D0309 File Offset: 0x000CE509
		private void Awake()
		{
			SignalHub.Bind<LocalizationUpdateSignal>(new Action<LocalizationUpdateSignal>(this.OnLanguageChanged));
		}

		// Token: 0x06006696 RID: 26262 RVA: 0x000D031C File Offset: 0x000CE51C
		private void OnDestroy()
		{
			SignalHub.UnBind<LocalizationUpdateSignal>(new Action<LocalizationUpdateSignal>(this.OnLanguageChanged));
		}

		// Token: 0x06006697 RID: 26263 RVA: 0x000D0330 File Offset: 0x000CE530
		public void Setup(CraftingItemRecipeInfo recipe)
		{
			this.recipeInfo = recipe;
			UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(this.recipeInfo.Item().image, delegate(string s, Sprite sprite)
			{
				this.recipeIcon.SafeSprite(sprite);
			}, null);
			this.OnLanguageChanged(null);
			this.ShowQuantitySelector();
			this.OnChangeQuantity(this.quantitySelector.quantity);
			this.scholarLockIcon.SafeActive(recipe.IsNFT() && GameServerAPI.LoginState.payload.isScholar);
		}

		// Token: 0x06006698 RID: 26264 RVA: 0x000D03B0 File Offset: 0x000CE5B0
		private void ShowQuantitySelector()
		{
			int craftRuneMaxQuantity = HttpConstants.Current.common.craftRuneMaxQuantity;
			UserItemsData userItems = GameServerAPI.UserItems;
			int num = int.MaxValue;
			foreach (ItemPackEntry itemPackEntry in this.recipeInfo.ItemPack().entries)
			{
				int quantity = userItems.SafeFind(itemPackEntry.itemId).quantity;
				int minQuantity = itemPackEntry.minQuantity;
				int num2 = (minQuantity > 0) ? (quantity / minQuantity) : int.MaxValue;
				if (num2 < num)
				{
					num = num2;
				}
			}
			this.quantitySelector.onChange.RemoveListener(new UnityAction<int>(this.OnChangeQuantity));
			this.quantitySelector.onChange.AddListener(new UnityAction<int>(this.OnChangeQuantity));
			this.quantitySelector.Setup(this.quantitySelector.quantity, 1, craftRuneMaxQuantity, num, false);
		}

		// Token: 0x06006699 RID: 26265 RVA: 0x000D04B0 File Offset: 0x000CE6B0
		private void OnLanguageChanged(LocalizationUpdateSignal _ = null)
		{
			CraftingItemRecipeInfo craftingItemRecipeInfo = this.recipeInfo;
			ItemInfo itemInfo = (craftingItemRecipeInfo != null) ? craftingItemRecipeInfo.Item() : null;
			if (itemInfo != null)
			{
				this.tmpRecipeName.SafeText(itemInfo.LName());
				this.tmpRecipeDesc.SafeText(itemInfo.LDesc());
			}
		}

		// Token: 0x0600669A RID: 26266 RVA: 0x000D04F8 File Offset: 0x000CE6F8
		private void OnChangeQuantity(int quantity)
		{
			List<ItemPackEntry> entries = this.recipeInfo.ItemPack().entries;
			List<UserItem> list = new List<UserItem>();
			foreach (ItemPackEntry itemPackEntry in entries)
			{
				list.Add(new UserItem
				{
					itemID = itemPackEntry.itemId,
					quantity = itemPackEntry.minQuantity * quantity
				});
			}
			bool enoughMaterials = true;
			UserItemsData userItems = GameServerAPI.UserItems;
			Utils.ShowCachedViews<UserItem, ItemView>(this.materialPrefab, list, this.materialViews, delegate(ItemView view, UserItem material)
			{
				view.Setup(material);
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
					view.SetQuantityColor((userItem.quantity >= material.quantity) ? Color.black : Color.red);
					if (userItem.quantity < material.quantity)
					{
						enoughMaterials = false;
					}
				}
			});
			int level = CraftingService.GetLevel();
			bool flag = this.recipeInfo.craftingLevel <= level;
			bool isScholar = GameServerAPI.LoginState.payload.isScholar;
			bool flag2 = this.recipeInfo.IsNFT() && isScholar;
			bool flag3 = this.recipeInfo.IsUnlocked();
			this.buttonCraft.SafeInteractable(((flag3 && flag && quantity > 0) & enoughMaterials) && !flag2);
		}

		// Token: 0x0600669B RID: 26267 RVA: 0x000D0624 File Offset: 0x000CE824
		public void OnClickCraft()
		{
			int level = CraftingService.GetLevel();
			if (this.recipeInfo.craftingLevel > level)
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.invalid_input, true, null, true);
				return;
			}
			ToastManager.Lock();
			UnitySingleton<UIManager>.instance.ShowLoading("craft", -1f, null);
			GameServerAPI.Dispatch(FluxActions.CraftItem(this.recipeInfo.itemId, this.quantitySelector.quantity), delegate(FluxAction action)
			{
				UnitySingleton<UIManager>.instance.HideLoading("craft");
				if (action.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
					return;
				}
				SignalHub.Emit<ItemCraftSignal>(new ItemCraftSignal
				{
					item = this.recipeInfo.Item(),
					quantity = this.quantitySelector.quantity
				});
			});
		}

		// Token: 0x040027BF RID: 10175
		public Button buttonCraft;

		// Token: 0x040027C0 RID: 10176
		public Image recipeIcon;

		// Token: 0x040027C1 RID: 10177
		public TextMeshProUGUI tmpRecipeName;

		// Token: 0x040027C2 RID: 10178
		public TextMeshProUGUI tmpRecipeDesc;

		// Token: 0x040027C3 RID: 10179
		public QuantitySelector quantitySelector;

		// Token: 0x040027C4 RID: 10180
		public ItemView materialPrefab;

		// Token: 0x040027C5 RID: 10181
		public GameObject scholarLockIcon;

		// Token: 0x040027C6 RID: 10182
		private List<ItemView> materialViews = new List<ItemView>();

		// Token: 0x040027C7 RID: 10183
		private CraftingItemRecipeInfo recipeInfo;
	}
}
