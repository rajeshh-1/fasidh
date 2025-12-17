using System;
using System.Linq;
using Axie;
using AxieCore.Singleton;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Home.HomePvE
{
	// Token: 0x02000183 RID: 387
	public class CharmView : ItemView
	{
		// Token: 0x06000A16 RID: 2582 RVA: 0x0001CA00 File Offset: 0x0001AC00
		public override void Setup(ItemInfo theItem)
		{
			base.Setup(theItem);
			if (theItem != null)
			{
				this.maxItemCopies = theItem.maxCopies;
				this.CharmInfo = Locator<DataSystem>.Instance.Get<CharmInfos>(null).FirstOrDefault((CharmInfo x) => x.itemId == theItem.id);
				TMP_Text tmp = this.tmpPotentialPoint;
				CharmInfo charmInfo = this.CharmInfo;
				tmp.SafeText(((charmInfo != null) ? charmInfo.potentialPoint.ToString() : null) ?? "");
				this.userItem = GameServerAPI.UserItems.Find(this.item.id);
				UserItem userItem = this.userItem;
				this.SetQuantity((userItem != null) ? userItem.quantity : -1);
				this.SetDescription(theItem);
				CharmInfo charmInfo2 = this.CharmInfo;
				this.SetSeason((charmInfo2 != null) ? charmInfo2.Season() : null);
				Component mono = this.uncraftableImg;
				CharmInfo charmInfo3 = this.CharmInfo;
				mono.SafeActive(charmInfo3 != null && !charmInfo3.craftable);
				GameObject gameObject = this.disenchantableObj;
				CharmInfo charmInfo4 = this.CharmInfo;
				gameObject.SafeActive(charmInfo4 != null && !charmInfo4.disenchantable);
			}
			else
			{
				this.CharmInfo = null;
				this.tmpPotentialPoint.SafeText("");
				this.SetQuantity(-1);
			}
			if (this.tooltipSource != null)
			{
				this.tooltipSource.type = TooltipType.Charm;
			}
			this.imageClass.SafeActive(this.CharmInfo != null);
			if (this.CharmInfo != null)
			{
				this.imageClass.SafeSprite(UnitySingleton<MasterAssetDB>.instance.GetSprite(string.Format("class/{0}.png", this.CharmInfo.@class)));
			}
			this.SetupButtonEquips(0, 0, null, null);
			this.SetupCharmNoti(false);
			ItemInfo theItem2 = theItem;
			this.SetupBg((theItem2 != null) ? theItem2.id : null);
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x0001CBD8 File Offset: 0x0001ADD8
		public override void SetQuantity(int quantity)
		{
			this.charmQuantity = quantity;
			if (this.maxItemCopies > -1)
			{
				this.tmpQuantity.SafeText(quantity.Format() + "/" + (this.maxItemCopies + 1).Format());
			}
			else
			{
				this.tmpQuantity.SafeText(quantity.Format());
			}
			this.tmpQuantity.SafeActive(quantity >= 0);
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x0001CC44 File Offset: 0x0001AE44
		private void SetDescription(ItemInfo theItem)
		{
			if (this.tmpDescription != null)
			{
				if (this.rarityImg != null)
				{
					if (this.rarityImg.sprite != null)
					{
						string colorHexFromRarity = GameDefines.GetColorHexFromRarity(theItem.rarity);
						string text = I2L.SafeGet("rarity_" + theItem.rarity.ToString().ToLower(), null, null);
						this.tmpDescription.text = string.Concat(new string[]
						{
							"<b><size=110%><color=",
							colorHexFromRarity,
							">",
							text,
							"</color></b></size>\n<color=#D5D3D4>",
							theItem.LDesc(),
							"</color>"
						});
						return;
					}
					this.tmpDescription.text = "<color=#D5D3D4>" + theItem.LDesc() + "</color>";
					return;
				}
				else
				{
					this.tmpDescription.text = theItem.LDesc();
				}
			}
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x0001CD34 File Offset: 0x0001AF34
		private void SetSeason(SeasonInfo season)
		{
			this.seasonTxt.SafeText((season == null) ? I2L.season_none : season.LShortName());
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x0001CD51 File Offset: 0x0001AF51
		public void SetSeasonColor(Color color)
		{
			this.seasonTxt.color = color;
			if (this.blockchainImg != null)
			{
				this.blockchainImg.color = color;
			}
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x0001CD79 File Offset: 0x0001AF79
		public void SetPotentialPointColor(Color color)
		{
			this.tmpPotentialPoint.SafeColor(color);
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x0001CD87 File Offset: 0x0001AF87
		public void SetAlpha(float alpha)
		{
			if (this.canvasGroup != null)
			{
				this.canvasGroup.alpha = alpha;
			}
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x0001CDA3 File Offset: 0x0001AFA3
		public void SetGrayScale(bool isGrayScale)
		{
			if (this.charmGrayScale != null)
			{
				this.charmGrayScale.SetGrayscaleForce((float)(isGrayScale ? 1 : 0));
			}
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x0001CDC8 File Offset: 0x0001AFC8
		public void SetupButtonEquips(int remain, int total, Action<CharmInfo> onClickEquipCb, Action<CharmInfo> onClickUnequipCb)
		{
			this.btnEquip.SafeActive(onClickEquipCb != null);
			this.btnUnequip.SafeActive(onClickUnequipCb != null);
			if (onClickEquipCb != null)
			{
				this.btnEquip.SafeInteractable(remain > 0);
			}
			if (onClickUnequipCb != null)
			{
				this.btnUnequip.SafeInteractable(total - remain > 0);
			}
			this.onClickEquip = onClickEquipCb;
			this.onClickUnequip = onClickUnequipCb;
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x0001CE2A File Offset: 0x0001B02A
		public void SetupCharmNoti(bool isOn)
		{
			this.charmNoti.SafeActive(isOn);
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x0001CE38 File Offset: 0x0001B038
		public void OnClickEquip()
		{
			Action<CharmInfo> action = this.onClickEquip;
			if (action == null)
			{
				return;
			}
			action(this.CharmInfo);
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x0001CE50 File Offset: 0x0001B050
		public void OnClickUnequip()
		{
			Action<CharmInfo> action = this.onClickUnequip;
			if (action == null)
			{
				return;
			}
			action(this.CharmInfo);
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x0001CE68 File Offset: 0x0001B068
		private void SetupBg(string itemId)
		{
			if (this.itemBg == null || itemId.IsNullOrEmpty())
			{
				return;
			}
			if (this.CharmInfo != null)
			{
				string address = string.Format("item-bg/season-{0}", Mathf.Max(0, this.CharmInfo.seasonId));
				Sprite sprite = Locator<AssetDB>.Instance.Get<Sprite>(address);
				this.itemBg.SafeSprite(sprite);
			}
		}

		// Token: 0x0400060D RID: 1549
		public CanvasGroup canvasGroup;

		// Token: 0x0400060E RID: 1550
		public Image imageClass;

		// Token: 0x0400060F RID: 1551
		public TextMeshProUGUI tmpPotentialPoint;

		// Token: 0x04000610 RID: 1552
		public CharmInfo CharmInfo;

		// Token: 0x04000611 RID: 1553
		private int maxItemCopies;

		// Token: 0x04000612 RID: 1554
		[NonSerialized]
		public int charmQuantity;

		// Token: 0x04000613 RID: 1555
		[SerializeField]
		private TextMeshProUGUI seasonTxt;

		// Token: 0x04000614 RID: 1556
		[SerializeField]
		private UIGrayScale charmGrayScale;

		// Token: 0x04000615 RID: 1557
		[SerializeField]
		private Image uncraftableImg;

		// Token: 0x04000616 RID: 1558
		[SerializeField]
		private GameObject disenchantableObj;

		// Token: 0x04000617 RID: 1559
		[SerializeField]
		private Button btnEquip;

		// Token: 0x04000618 RID: 1560
		[SerializeField]
		private Button btnUnequip;

		// Token: 0x04000619 RID: 1561
		private Action<CharmInfo> onClickEquip;

		// Token: 0x0400061A RID: 1562
		private Action<CharmInfo> onClickUnequip;

		// Token: 0x0400061B RID: 1563
		[SerializeField]
		private Image charmNoti;

		// Token: 0x0400061C RID: 1564
		[SerializeField]
		private Image itemBg;
	}
}
