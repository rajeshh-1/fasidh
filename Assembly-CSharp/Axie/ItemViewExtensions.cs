using System;
using AxieCore.Singleton;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x0200122A RID: 4650
	public static class ItemViewExtensions
	{
		// Token: 0x06008A01 RID: 35329 RVA: 0x001436B4 File Offset: 0x001418B4
		public static void SetItemName(this IItemView itemView, TMP_Text text)
		{
			if (itemView == null || itemView.Item == null)
			{
				return;
			}
			text.SafeText(itemView.Item.LName());
		}

		// Token: 0x06008A02 RID: 35330 RVA: 0x001436D4 File Offset: 0x001418D4
		public static void SetItemIcon(this IItemView itemView, Image image)
		{
			if (itemView == null || itemView.Item == null)
			{
				return;
			}
			UnitySingleton<MasterAssetDB>.instance.LoadAsync<Sprite>(itemView.Item.image, delegate(string s, Sprite sprite)
			{
				image.SafeSprite(sprite);
			}, null);
		}

		// Token: 0x06008A03 RID: 35331 RVA: 0x0014371C File Offset: 0x0014191C
		public static void SetItemRarity(this IItemView itemView, Image image)
		{
			if (itemView == null || itemView.Item == null)
			{
				return;
			}
			Sprite sprite = UnitySingleton<MasterAssetDB>.instance.GetSprite(string.Format("rarity/{0}.png", itemView.Item.rarity));
			if (sprite == null)
			{
				sprite = UnitySingleton<MasterAssetDB>.instance.GetSprite("rarity/Common.png");
			}
			image.SafeSprite(sprite);
		}

		// Token: 0x06008A04 RID: 35332 RVA: 0x0014377C File Offset: 0x0014197C
		public static void SetItemType(this IItemView itemView, Image image)
		{
			if (itemView == null || itemView.Item == null)
			{
				return;
			}
			string address = "";
			switch (itemView.Item.category)
			{
			case ItemCategory.Resource:
				address = "icons/resource";
				break;
			case ItemCategory.Pack:
				address = "icons/pack";
				break;
			case ItemCategory.Material:
				address = "icons/material";
				break;
			case ItemCategory.Axie:
				address = "icons/axie";
				break;
			case ItemCategory.Special:
			{
				DataDict<RuneInfo> dataDict = Locator<DataSystem>.Instance.Get<RuneInfos>(null);
				CharmInfos charmInfos = Locator<DataSystem>.Instance.Get<CharmInfos>(null);
				if (dataDict.Has(itemView.Item.id))
				{
					address = "icons/rune";
				}
				else if (charmInfos.Has(itemView.Item.id))
				{
					address = "icons/charm";
				}
				break;
			}
			case ItemCategory.Cosmetic:
				address = "icons/cosmetic";
				break;
			}
			Sprite sprite = Locator<AssetDB>.Instance.Get<Sprite>(address);
			image.SafeSprite(sprite);
		}

		// Token: 0x06008A05 RID: 35333 RVA: 0x0014384E File Offset: 0x00141A4E
		public static void SetItemQuantity(this IItemView itemView, TMP_Text text, int quantity)
		{
			if (itemView == null || itemView.Item == null)
			{
				return;
			}
			text.SafeText(quantity);
		}
	}
}
