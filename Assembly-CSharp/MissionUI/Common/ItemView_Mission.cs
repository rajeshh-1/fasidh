using System;
using System.Linq;
using Axie;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MissionUI.Common
{
	// Token: 0x020000CE RID: 206
	public class ItemView_Mission : MonoBehaviour
	{
		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x000118EE File Offset: 0x0000FAEE
		public TooltipSource TooltipSource
		{
			get
			{
				return this.tooltipSource;
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000648 RID: 1608 RVA: 0x000118F6 File Offset: 0x0000FAF6
		public ItemInfo Item
		{
			get
			{
				return Locator<DataSystem>.Instance.Get<ItemInfos>(null).Get(this.itemId);
			}
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x0001190E File Offset: 0x0000FB0E
		public void SetItem(string itemID, int quantity)
		{
			this.tooltipSource.type = TooltipType.Item;
			this.SetItemId(itemID);
			this.SetItemIcon(this.GetItemSpriteAddress(itemID));
			this.SetItemQuantity(quantity);
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0001193B File Offset: 0x0000FB3B
		public void SetItem(UserItem userItem)
		{
			this.tooltipSource.type = TooltipType.MissionItem;
			this.SetItemId(userItem.itemID);
			this.SetItemIcon(this.GetItemSpriteAddress(userItem.itemID));
			this.SetItemQuantity(userItem.quantity);
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x00011977 File Offset: 0x0000FB77
		public void SetItem(RewardItem rewardItem)
		{
			this.tooltipSource.type = TooltipType.MissionItem;
			this.SetItemId(rewardItem.itemId);
			this.SetItemIcon(this.GetItemSpriteAddress(rewardItem.itemId));
			this.SetItemQuantity(rewardItem.quantity);
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x000119B3 File Offset: 0x0000FBB3
		public void SetItem(ChestRewardItem rewardItem)
		{
			this.tooltipSource.type = TooltipType.Node;
			this.SetItemId(string.Empty);
			this.SetItemIcon(rewardItem.chestImage);
			this.SetItemQuantity(rewardItem.quantity);
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x000119E8 File Offset: 0x0000FBE8
		public void SetItem(RewardPoint rewardItem)
		{
			this.tooltipSource.type = rewardItem.tooltipType;
			this.tooltipSource.additionType = rewardItem.missionType;
			this.SetItemId(rewardItem.itemId);
			this.SetItemIcon(rewardItem.itemId);
			this.SetItemQuantity(rewardItem.quantity);
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x00011A3B File Offset: 0x0000FC3B
		public void SetItemId(string id)
		{
			this.itemId = id;
			base.gameObject.name = this.itemId;
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x00011A55 File Offset: 0x0000FC55
		public void SetItemIcon(string address)
		{
			this.imageItemIcon.LoadSpriteAsync(address, null);
			base.gameObject.name = this.itemId;
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x00011A75 File Offset: 0x0000FC75
		public void SetItemQuantity(int quantity)
		{
			if (this.textQuantity != null)
			{
				this.textQuantity.SafeText(quantity);
			}
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x00011A96 File Offset: 0x0000FC96
		public void SetItemQuantity(string quantity)
		{
			if (this.textQuantity != null)
			{
				this.textQuantity.SafeText(quantity);
			}
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x00011AB4 File Offset: 0x0000FCB4
		private string GetItemSpriteAddress(string itemId)
		{
			ItemInfo itemInfo = Locator<DataSystem>.Instance.Get<ItemInfos>(null).FirstOrDefault((ItemInfo x) => x.id == itemId);
			return ((itemInfo != null) ? itemInfo.image : null) ?? itemId;
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x00011B00 File Offset: 0x0000FD00
		public void ShowIconInfo(ItemView_Mission.IconType type)
		{
			if (type == ItemView_Mission.IconType.None)
			{
				this.imageIconInfo.gameObject.SetActive(false);
				return;
			}
			Sprite gameObjectById = this.spriteDictionary.GetGameObjectById<Sprite>("item_icon_" + type.ToString().ToLower());
			this.imageIconInfo.sprite = gameObjectById;
			this.imageIconInfo.gameObject.SetActive(true);
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x00011B67 File Offset: 0x0000FD67
		public void SetOverlay(bool value)
		{
			this.imageItemIconOverlay.gameObject.SetActive(value);
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x00011B7C File Offset: 0x0000FD7C
		public void SetItemBG(string sprName)
		{
			Sprite gameObjectById = this.spriteDictionary.GetGameObjectById<Sprite>(sprName);
			this.imageItemBG.sprite = gameObjectById;
		}

		// Token: 0x04000389 RID: 905
		public const string kSprNormalBG = "item_bg_normal";

		// Token: 0x0400038A RID: 906
		public const string kSprCompletedBG = "item_bg_completed";

		// Token: 0x0400038B RID: 907
		[SerializeField]
		private Image imageItemBG;

		// Token: 0x0400038C RID: 908
		[SerializeField]
		private Image imageItemIcon;

		// Token: 0x0400038D RID: 909
		[SerializeField]
		private Image imageItemIconOverlay;

		// Token: 0x0400038E RID: 910
		[SerializeField]
		private TMP_Text textQuantity;

		// Token: 0x0400038F RID: 911
		[SerializeField]
		private Image imageIconInfo;

		// Token: 0x04000390 RID: 912
		[SerializeField]
		private ObjectDictionary spriteDictionary;

		// Token: 0x04000391 RID: 913
		[SerializeField]
		private TooltipSource tooltipSource;

		// Token: 0x04000392 RID: 914
		private string itemId;

		// Token: 0x020000CF RID: 207
		public enum IconType
		{
			// Token: 0x04000394 RID: 916
			None,
			// Token: 0x04000395 RID: 917
			Lock,
			// Token: 0x04000396 RID: 918
			Check
		}
	}
}
