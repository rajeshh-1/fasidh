using System;
using System.Linq;
using Axie;
using AxieCore.Singleton;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Home.HomePvE
{
	// Token: 0x0200018D RID: 397
	public class RuneView : ItemView
	{
		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06000A49 RID: 2633 RVA: 0x0001D6EF File Offset: 0x0001B8EF
		public Image StarImg
		{
			get
			{
				return this.starImg;
			}
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x0001D6F7 File Offset: 0x0001B8F7
		public override void Setup(ItemInfo theItem)
		{
			base.Setup(theItem);
			if (this.tooltipSource != null)
			{
				this.tooltipSource.type = TooltipType.Rune;
			}
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x0001D720 File Offset: 0x0001B920
		public void SetupRuneView(ItemInfo theItem, UnityAction<ItemView> onClickEvent = null)
		{
			this.Setup(theItem);
			this.runeInfo = Locator<DataSystem>.Instance.Get<RuneInfos>(null).FirstOrDefault((RuneInfo x) => x.itemId == theItem.id);
			Sprite sprite = UnitySingleton<MasterAssetDB>.instance.GetSprite(string.Format("rarity/{0}.png", theItem.rarity));
			if (sprite == null)
			{
				sprite = UnitySingleton<MasterAssetDB>.instance.GetSprite("rarity/Common.png");
			}
			if (this.descriptionTxt != null)
			{
				if (sprite != null)
				{
					string rarityText = this.runeInfo.GetRarityText();
					this.descriptionTxt.text = string.Concat(new string[]
					{
						"<b><size=110%>",
						rarityText,
						"</b></size>\n<color=#D5D3D4>",
						theItem.LDesc(),
						"</color>"
					});
				}
				else
				{
					this.descriptionTxt.text = "<color=#D5D3D4>" + theItem.LDesc() + "</color>";
				}
			}
			this.starImg.SafeSprite(UnitySingleton<MasterAssetDB>.instance.GetSprite("rarity/" + this.runeInfo.starImg));
			this.starImg.SafeActive(this.starImg.sprite != null);
			Component mono = this.uncraftableImg;
			RuneInfo runeInfo = this.runeInfo;
			mono.SafeActive(runeInfo != null && !runeInfo.craftable);
			GameObject gameObject = this.disenchantableObj;
			RuneInfo runeInfo2 = this.runeInfo;
			gameObject.SafeActive(runeInfo2 != null && !runeInfo2.disenchantable);
			this.OnClicked.RemoveAllListeners();
			if (onClickEvent != null)
			{
				this.OnClicked.AddListener(onClickEvent);
			}
			this.SetupButtonEquips(0, 0, null, null);
			this.SetupRuneNoti(false);
			ItemInfo theItem2 = theItem;
			this.SetupBg((theItem2 != null) ? theItem2.id : null);
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x0001D8F9 File Offset: 0x0001BAF9
		public void SetClass(AxieClass @class)
		{
			this.classImg.SafeSprite(UnitySingleton<MasterAssetDB>.instance.GetSprite(string.Format("class/{0}.png", @class)));
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x0001D920 File Offset: 0x0001BB20
		public void SetSeason(SeasonInfo season)
		{
			this.seasonTxt.SafeText((season == null) ? I2L.season_none : season.LShortName());
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x0001D93D File Offset: 0x0001BB3D
		public void ShowButtonUpgrade(bool enable)
		{
			this.btnUpgrade.gameObject.SetActive(enable);
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x0001D950 File Offset: 0x0001BB50
		public void SetupButtonUpgrade(string text, bool interactable)
		{
			this.txtUpgrade.text = text;
			this.btnUpgrade.interactable = interactable;
			this.btnUpgrade.gameObject.SetActive(true);
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x0001D97B File Offset: 0x0001BB7B
		public void SetSeasonColor(Color color)
		{
			this.seasonTxt.color = color;
			if (this.blockchainImg != null)
			{
				this.blockchainImg.color = color;
			}
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x0001D9A4 File Offset: 0x0001BBA4
		public void SetAlpha(float alpha)
		{
			if (this.canvasGroup == null)
			{
				this.canvasGroup = base.GetComponent<CanvasGroup>();
			}
			if (this.canvasGroup == null)
			{
				this.canvasGroup = base.gameObject.AddComponent<CanvasGroup>();
			}
			this.canvasGroup.alpha = alpha;
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x0001D9F6 File Offset: 0x0001BBF6
		public void SetGrayScale(bool isGrayScale)
		{
			if (this.runeGrayScale != null)
			{
				this.runeGrayScale.SetGrayscaleForce((float)(isGrayScale ? 1 : 0));
			}
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x0001DA1C File Offset: 0x0001BC1C
		public void SetupButtonEquips(int remain, int total, Action<RuneInfo> onClickEquipCb, Action<RuneInfo> onClickUnequipCb)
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

		// Token: 0x06000A54 RID: 2644 RVA: 0x0001DA7E File Offset: 0x0001BC7E
		public void SetupRuneNoti(bool isOn)
		{
			this.runeNoti.SafeActive(isOn);
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x0001DA8C File Offset: 0x0001BC8C
		public void OnClickEquip()
		{
			Action<RuneInfo> action = this.onClickEquip;
			if (action == null)
			{
				return;
			}
			action(this.runeInfo);
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x0001DAA4 File Offset: 0x0001BCA4
		public void OnClickUnequip()
		{
			Action<RuneInfo> action = this.onClickUnequip;
			if (action == null)
			{
				return;
			}
			action(this.runeInfo);
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x0001DABC File Offset: 0x0001BCBC
		public void OnUpgradeClicked()
		{
			UnitySingleton<UIManager>.instance.ShowPanel("NewUI/RuneUpgrade", new RuneUpgradeView.ViewData
			{
				runeInfo = this.runeInfo
			}, null, null);
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x0001DAE0 File Offset: 0x0001BCE0
		private void SetupBg(string itemId)
		{
			if (this.itemBg == null || itemId.IsNullOrEmpty())
			{
				return;
			}
			if (this.runeInfo != null)
			{
				this.itemBg.sprite = this.runeInfo.GetSeasonalBGSprite();
			}
		}

		// Token: 0x04000640 RID: 1600
		public CanvasGroup canvasGroup;

		// Token: 0x04000641 RID: 1601
		[SerializeField]
		private TextMeshProUGUI descriptionTxt;

		// Token: 0x04000642 RID: 1602
		[SerializeField]
		private Image classImg;

		// Token: 0x04000643 RID: 1603
		[SerializeField]
		private TextMeshProUGUI seasonTxt;

		// Token: 0x04000644 RID: 1604
		[SerializeField]
		private UIGrayScale runeGrayScale;

		// Token: 0x04000645 RID: 1605
		private RuneInfo runeInfo;

		// Token: 0x04000646 RID: 1606
		[SerializeField]
		private Image uncraftableImg;

		// Token: 0x04000647 RID: 1607
		[SerializeField]
		private Button btnEquip;

		// Token: 0x04000648 RID: 1608
		[SerializeField]
		private Button btnUnequip;

		// Token: 0x04000649 RID: 1609
		[SerializeField]
		private Button btnUpgrade;

		// Token: 0x0400064A RID: 1610
		[SerializeField]
		private TMP_Text txtUpgrade;

		// Token: 0x0400064B RID: 1611
		private Action<RuneInfo> onClickEquip;

		// Token: 0x0400064C RID: 1612
		private Action<RuneInfo> onClickUnequip;

		// Token: 0x0400064D RID: 1613
		[SerializeField]
		private Image runeNoti;

		// Token: 0x0400064E RID: 1614
		[SerializeField]
		private Image itemBg;

		// Token: 0x0400064F RID: 1615
		[SerializeField]
		private GameObject disenchantableObj;
	}
}
