using System;
using System.Linq;
using AxieCore.Singleton;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000CB2 RID: 3250
	public class ItemView : MonoBehaviour, IItemView, IPointerClickHandler, IEventSystemHandler
	{
		// Token: 0x06007206 RID: 29190 RVA: 0x000F9D3C File Offset: 0x000F7F3C
		protected virtual void OnValidate()
		{
			if (this.selected == null)
			{
				Transform transform = base.transform.Find("Selected");
				this.selected = ((transform != null) ? transform.gameObject : null);
			}
			if (this.rawImage == null)
			{
				this.rawImage = base.GetComponentInChildren<Image>();
			}
			if (this.hasTooltip)
			{
				if (this.tooltipSource == null && this.rawImage != null)
				{
					this.tooltipSource = base.gameObject.AddComponent<TooltipSource>();
				}
				if (this.tooltipSource != null)
				{
					this.tooltipSource.type = TooltipType.Item;
				}
			}
		}

		// Token: 0x06007207 RID: 29191 RVA: 0x000F9DDA File Offset: 0x000F7FDA
		public void OnPointerClick(PointerEventData eventData)
		{
			ItemViewEvent onClicked = this.OnClicked;
			if (onClicked == null)
			{
				return;
			}
			onClicked.Invoke(this);
		}

		// Token: 0x06007208 RID: 29192 RVA: 0x000F9DF0 File Offset: 0x000F7FF0
		public virtual void Setup(UserItem theUserItem)
		{
			this.userItem = theUserItem;
			if (this.userItem != null)
			{
				ItemInfo itemInfo = Locator<DataSystem>.Instance.Get<ItemInfos>(null).Get(this.userItem.itemID);
				this.Setup(itemInfo);
				this.SetQuantity(this.userItem.quantity);
				int num = (itemInfo != null) ? itemInfo.maxCopies : -1;
				this.noticeMax.SafeActive(num > 0 && this.userItem.quantity >= num);
				return;
			}
			this.Setup(null);
		}

		// Token: 0x06007209 RID: 29193 RVA: 0x000F9E78 File Offset: 0x000F8078
		public virtual void Setup(ItemInfo theItem)
		{
			this.item = theItem;
			this.noticeMax.SafeActive(false);
			this.starImg.SafeActive(false);
			if (this.item == null)
			{
				this.tmpName.SafeText(string.Empty);
				this.tmpDescription.SafeText(string.Empty);
				this.tmpType.SafeText(string.Empty);
				this.rawImage.SafeSprite(null);
				this.iconExpire.SafeActive(false);
				this.noticeExpire.SafeActive(false);
				return;
			}
			this.tmpName.SafeText(this.item.LName());
			this.tmpDescription.SafeText(this.item.LDesc());
			this.tmpType.SafeText(string.Empty);
			UnitySingleton<MasterAssetDB>.instance.LoadAsync<Sprite>(this.item.image, delegate(string s, Sprite sprite)
			{
				this.rawImage.SafeSprite(sprite);
			}, null);
			Sprite sprite3 = UnitySingleton<MasterAssetDB>.instance.GetSprite(string.Format("rarity/{0}.png", this.item.rarity));
			if (sprite3 == null)
			{
				sprite3 = UnitySingleton<MasterAssetDB>.instance.GetSprite("rarity/Common.png");
			}
			this.rarityImg.SafeSprite(sprite3);
			this.SetItemType(this.item.category);
			this.CheckSetClassAndPPoints(this.item.id);
			this.blockchainImg.SafeActive(this.item.isNft);
			this.iconExpire.SafeActive(this.item.CanExpire() || this.item.seasonal);
			this.noticeExpire.SafeActive(this.item.WillExpireSoon());
			this.usableLocks.ForEach(delegate(GameObject x)
			{
				x.SafeActive(!this.item.IsUsable());
			});
			RuneInfo runeInfo;
			if (this.IsRuneInfo(out runeInfo))
			{
				Sprite sprite2 = Locators.AssetDB.Get<Sprite>("rarity/" + runeInfo.starImg);
				this.starImg.SafeSprite(sprite2);
				this.starImg.SafeActive(sprite2 != null);
			}
		}

		// Token: 0x0600720A RID: 29194 RVA: 0x000FA078 File Offset: 0x000F8278
		private bool IsRuneInfo(out RuneInfo runeInfo)
		{
			return Locators.DataSystem.Get<RuneInfos>(null).TryGet(this.item.id, out runeInfo);
		}

		// Token: 0x0600720B RID: 29195 RVA: 0x000FA078 File Offset: 0x000F8278
		private bool IsCharmInfo(out RuneInfo runeInfo)
		{
			return Locators.DataSystem.Get<RuneInfos>(null).TryGet(this.item.id, out runeInfo);
		}

		// Token: 0x0600720C RID: 29196 RVA: 0x000FA098 File Offset: 0x000F8298
		private void SetItemType(ItemCategory category)
		{
			string address = string.Empty;
			switch (category)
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
				if (Locator<DataSystem>.Instance.Get<RuneInfos>(null).Any((RuneInfo info) => info.itemId == this.item.id))
				{
					address = "icons/rune";
				}
				else if (Locator<DataSystem>.Instance.Get<CharmInfos>(null).Any((CharmInfo info) => info.itemId == this.item.id))
				{
					address = "icons/charm";
				}
				break;
			case ItemCategory.Cosmetic:
				address = "icons/cosmetic";
				break;
			}
			Sprite sprite = Locator<AssetDB>.Instance.Get<Sprite>(address);
			this.itemTypeImg.SafeSprite(sprite);
			this.itemTypeImg.SafeActive(sprite != null);
		}

		// Token: 0x0600720D RID: 29197 RVA: 0x000FA16C File Offset: 0x000F836C
		private void CheckSetClassAndPPoints(string itemId)
		{
			DataDict<CharmInfo> dataDict = Locator<DataSystem>.Instance.Get<CharmInfos>(null);
			bool flag = false;
			bool active = false;
			CharmInfo charmInfo;
			if (dataDict.TryGet(itemId, out charmInfo))
			{
				this.SetClassIcon(charmInfo.@class);
				flag = true;
				this.txtPotentialPoint.SafeText(charmInfo.potentialPoint);
				active = true;
			}
			RuneInfo runeInfo;
			if (!flag && Locator<DataSystem>.Instance.Get<RuneInfos>(null).TryGet(itemId, out runeInfo))
			{
				this.SetClassIcon(runeInfo.@class);
				flag = true;
			}
			this.iconClass.SafeActive(flag);
			this.txtPotentialPoint.SafeActive(active);
		}

		// Token: 0x0600720E RID: 29198 RVA: 0x000FA1F6 File Offset: 0x000F83F6
		private void SetClassIcon(AxieClass axieClass)
		{
			this.iconClass.SafeSprite(UnitySingleton<MasterAssetDB>.instance.GetSprite(string.Format("class/{0}.png", axieClass)));
		}

		// Token: 0x0600720F RID: 29199 RVA: 0x000FA21D File Offset: 0x000F841D
		public virtual void SetQuantity(int quantity)
		{
			this.tmpQuantity.SafeText(quantity);
			this.tmpQuantity.SafeActive(quantity >= 0);
		}

		// Token: 0x06007210 RID: 29200 RVA: 0x000FA242 File Offset: 0x000F8442
		public virtual void SetQuantity(string quantity)
		{
			this.tmpQuantity.SafeText(quantity);
			this.tmpQuantity.SafeActive(!string.IsNullOrEmpty(quantity));
		}

		// Token: 0x06007211 RID: 29201 RVA: 0x000FA264 File Offset: 0x000F8464
		public virtual void SetQuantityColor(Color color)
		{
			this.tmpQuantity.SafeColor(color);
		}

		// Token: 0x06007212 RID: 29202 RVA: 0x000FA274 File Offset: 0x000F8474
		public void SetQuantityNoLimitWithLocalize(int quantity)
		{
			string newValue = (quantity <= 0) ? ColorCodeConstants.Red : ColorCodeConstants.White;
			this.tmpQuantity.SafeText(I2L.rune_quantity_no_limit.Replace("{number}", quantity.Format()).Replace("{color}", newValue));
			this.tmpQuantity.SafeActive(quantity > 0);
		}

		// Token: 0x06007213 RID: 29203 RVA: 0x000FA2CC File Offset: 0x000F84CC
		public void SetQuantityWithLocalize(int quantity, int maxQuantity)
		{
			string newValue = (quantity <= 0) ? ColorCodeConstants.Red : ColorCodeConstants.White;
			this.tmpQuantity.SafeText(I2L.rune_quantity.Replace("{number}", quantity.Format()).Replace("{max}", maxQuantity.Format()).Replace("{color}", newValue));
			this.tmpQuantity.SafeActive(quantity > 0 || maxQuantity > 0);
		}

		// Token: 0x06007214 RID: 29204 RVA: 0x000FA33B File Offset: 0x000F853B
		public void SetActive(bool active)
		{
			this.selected.SafeActive(active);
		}

		// Token: 0x06007215 RID: 29205 RVA: 0x000FA34C File Offset: 0x000F854C
		public void CheckLockScholar(bool enable)
		{
			if (!enable)
			{
				this.lockScholarIcon.SafeActive(false);
				return;
			}
			if (this.item == null)
			{
				return;
			}
			this.lockScholarIcon.SafeActive(this.item.isNft && GameServerAPI.LoginState.payload.isScholar);
		}

		// Token: 0x1700134B RID: 4939
		// (get) Token: 0x06007216 RID: 29206 RVA: 0x000FA39C File Offset: 0x000F859C
		public ItemInfo Item
		{
			get
			{
				return this.item;
			}
		}

		// Token: 0x04002F9A RID: 12186
		public static Color colorNormal = new Color32(250, 230, 199, byte.MaxValue);

		// Token: 0x04002F9B RID: 12187
		public static Color colorUp = new Color32(46, 177, 0, byte.MaxValue);

		// Token: 0x04002F9C RID: 12188
		public static Color colorDown = new Color32(190, 34, 0, byte.MaxValue);

		// Token: 0x04002F9D RID: 12189
		public GameObject selected;

		// Token: 0x04002F9E RID: 12190
		public GameObject[] usableLocks;

		// Token: 0x04002F9F RID: 12191
		public Image rawImage;

		// Token: 0x04002FA0 RID: 12192
		public TextMeshProUGUI tmpName;

		// Token: 0x04002FA1 RID: 12193
		public TextMeshProUGUI tmpDescription;

		// Token: 0x04002FA2 RID: 12194
		public TextMeshProUGUI tmpQuantity;

		// Token: 0x04002FA3 RID: 12195
		public TextMeshProUGUI tmpType;

		// Token: 0x04002FA4 RID: 12196
		public bool hasTooltip = true;

		// Token: 0x04002FA5 RID: 12197
		public TooltipSource tooltipSource;

		// Token: 0x04002FA6 RID: 12198
		public GameObject lockScholarIcon;

		// Token: 0x04002FA7 RID: 12199
		public ItemViewEvent OnClicked;

		// Token: 0x04002FA8 RID: 12200
		public ItemInfo item;

		// Token: 0x04002FA9 RID: 12201
		public UserItem userItem;

		// Token: 0x04002FAA RID: 12202
		[SerializeField]
		private Image itemTypeImg;

		// Token: 0x04002FAB RID: 12203
		[SerializeField]
		protected Image rarityImg;

		// Token: 0x04002FAC RID: 12204
		[SerializeField]
		protected Image starImg;

		// Token: 0x04002FAD RID: 12205
		[SerializeField]
		private Image iconClass;

		// Token: 0x04002FAE RID: 12206
		[SerializeField]
		private TextMeshProUGUI txtPotentialPoint;

		// Token: 0x04002FAF RID: 12207
		[SerializeField]
		private Image iconExpire;

		// Token: 0x04002FB0 RID: 12208
		[SerializeField]
		private Image noticeExpire;

		// Token: 0x04002FB1 RID: 12209
		[SerializeField]
		private GameObject noticeMax;

		// Token: 0x04002FB2 RID: 12210
		[SerializeField]
		protected Image blockchainImg;
	}
}
