using System;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000D5A RID: 3418
	public class BuyGauntletTicketPopup : BaseUIView
	{
		// Token: 0x17001468 RID: 5224
		// (get) Token: 0x06007610 RID: 30224 RVA: 0x00106510 File Offset: 0x00104710
		public TextMeshProUGUI TextTitle
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(0);
			}
		}

		// Token: 0x17001469 RID: 5225
		// (get) Token: 0x06007611 RID: 30225 RVA: 0x0010651E File Offset: 0x0010471E
		public TextMeshProUGUI TextCancel
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(1);
			}
		}

		// Token: 0x1700146A RID: 5226
		// (get) Token: 0x06007612 RID: 30226 RVA: 0x0010652C File Offset: 0x0010472C
		public TextMeshProUGUI TextOK
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(2);
			}
		}

		// Token: 0x1700146B RID: 5227
		// (get) Token: 0x06007613 RID: 30227 RVA: 0x0010653A File Offset: 0x0010473A
		public TextMeshProUGUI TextCurrency
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(3);
			}
		}

		// Token: 0x1700146C RID: 5228
		// (get) Token: 0x06007614 RID: 30228 RVA: 0x00106548 File Offset: 0x00104748
		public Image ImgCurrency
		{
			get
			{
				return this._linker.UnsafeGet<Image>(4);
			}
		}

		// Token: 0x1700146D RID: 5229
		// (get) Token: 0x06007615 RID: 30229 RVA: 0x00106556 File Offset: 0x00104756
		public Button BtnClose
		{
			get
			{
				return this._linker.UnsafeGet<Button>(5);
			}
		}

		// Token: 0x1700146E RID: 5230
		// (get) Token: 0x06007616 RID: 30230 RVA: 0x00106564 File Offset: 0x00104764
		public Button BtnOK
		{
			get
			{
				return this._linker.UnsafeGet<Button>(6);
			}
		}

		// Token: 0x1700146F RID: 5231
		// (get) Token: 0x06007617 RID: 30231 RVA: 0x00106572 File Offset: 0x00104772
		public Button BtnCancel
		{
			get
			{
				return this._linker.UnsafeGet<Button>(7);
			}
		}

		// Token: 0x17001470 RID: 5232
		// (get) Token: 0x06007618 RID: 30232 RVA: 0x00106580 File Offset: 0x00104780
		public MonoBehaviourPool PoolBankroll
		{
			get
			{
				return this._linker.UnsafeGet<MonoBehaviourPool>(8);
			}
		}

		// Token: 0x17001471 RID: 5233
		// (get) Token: 0x06007619 RID: 30233 RVA: 0x0010658E File Offset: 0x0010478E
		public RectTransform TfCurrency
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(9);
			}
		}

		// Token: 0x17001472 RID: 5234
		// (get) Token: 0x0600761A RID: 30234 RVA: 0x0010659D File Offset: 0x0010479D
		public TextMeshProUGUI TextDescription
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(10);
			}
		}

		// Token: 0x17001473 RID: 5235
		// (get) Token: 0x0600761B RID: 30235 RVA: 0x001065AC File Offset: 0x001047AC
		public TextMeshProUGUI TxtStamina
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(11);
			}
		}

		// Token: 0x0600761C RID: 30236 RVA: 0x001065BC File Offset: 0x001047BC
		private void Awake()
		{
			this.BtnClose.onClick.AddListener(new UnityAction(this.OnCloseClicked));
			this.BtnCancel.onClick.AddListener(new UnityAction(this.OnCloseClicked));
			this.BtnOK.onClick.AddListener(new UnityAction(this.OnConfirmClicked));
		}

		// Token: 0x0600761D RID: 30237 RVA: 0x00106620 File Offset: 0x00104820
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this._viewData = (BuyGauntletTicketPopup.ViewData)initData;
			UserItem currency = this.GetCurrency(this._viewData.gauntletConfig.currency);
			ItemInfo itemInfo;
			Locator<DataSystem>.Instance.Get<ItemInfos>(null).TryGet(this._viewData.gauntletConfig.currency, out itemInfo);
			this.TextTitle.text = I2L.SafeGet(this._viewData.textTitle, null, null);
			this.TextCancel.text = I2L.SafeGet(this._viewData.textCancel, null, null);
			this.TextOK.text = I2L.SafeGet(this._viewData.textConfirm, null, null);
			this.ImgCurrency.LoadSpriteAsync(itemInfo.image, null);
			this.TextDescription.text = I2L.SafeGet("gauntlet_buy_ticket_desc", null, null);
			this.TxtStamina.text = string.Format("{0}", this._viewData.gauntletConfig.entryStaminaCost);
			int remaining = GameServerAPI.PlayerStats.stamina.remaining;
			bool flag = currency.quantity >= this._viewData.gauntletConfig.entryFeeQuantity;
			flag &= (remaining >= this._viewData.gauntletConfig.entryStaminaCost);
			string arg = flag ? "<color=#FAE6C7>" : "<color=#F72A39>";
			this.TextCurrency.text = string.Format("{0}{1}", arg, this._viewData.gauntletConfig.entryFeeQuantity);
			this.BtnOK.interactable = flag;
			this.PoolBankroll.Clear();
			if (this._viewData.gauntletConfig.entryStaminaCost > 0)
			{
				this.AddStaminaBankRoll();
			}
			this.AddBankroll(itemInfo);
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.PoolBankroll.Root as RectTransform);
		}

		// Token: 0x0600761E RID: 30238 RVA: 0x001067F0 File Offset: 0x001049F0
		private void AddBankroll(ItemInfo currency)
		{
			UserItem currency2 = this.GetCurrency(currency.id);
			BuyGauntletTicketPopup.BankrollView bankrollView = new BuyGauntletTicketPopup.BankrollView(this.PoolBankroll.Get<ComponentLinker>());
			bankrollView.ImgIcon.LoadSpriteAsync(currency.image, null);
			bankrollView.TextQuantity.text = currency2.quantity.ToString();
			bankrollView.TooltipSource.staticText = currency.id;
		}

		// Token: 0x0600761F RID: 30239 RVA: 0x00106854 File Offset: 0x00104A54
		private void AddStaminaBankRoll()
		{
			PlayerStats.Stamina stamina = GameServerAPI.PlayerStats.stamina;
			BuyGauntletTicketPopup.BankrollView bankrollView = new BuyGauntletTicketPopup.BankrollView(this.PoolBankroll.Get<ComponentLinker>());
			bankrollView.ImgIcon.LoadSpriteAsync("icons/icon_stamina", null);
			bankrollView.TextQuantity.text = string.Format("{0}/{1}", stamina.remaining, stamina.total);
			bankrollView.TooltipSource.staticText = string.Empty;
		}

		// Token: 0x06007620 RID: 30240 RVA: 0x001068C7 File Offset: 0x00104AC7
		private UserItem GetCurrency(string itemId)
		{
			UserItem result;
			if ((result = GameServerAPI.UserItems.Find(itemId)) == null)
			{
				(result = new UserItem()).itemID = itemId;
			}
			return result;
		}

		// Token: 0x06007621 RID: 30241 RVA: 0x001068E4 File Offset: 0x00104AE4
		private void OnCloseClicked()
		{
			this.Hide();
			Action onCancel = this._viewData.onCancel;
			if (onCancel == null)
			{
				return;
			}
			onCancel();
		}

		// Token: 0x06007622 RID: 30242 RVA: 0x00106901 File Offset: 0x00104B01
		private void OnConfirmClicked()
		{
			this.Hide();
			Action onConfirm = this._viewData.onConfirm;
			if (onConfirm == null)
			{
				return;
			}
			onConfirm();
		}

		// Token: 0x040031AB RID: 12715
		private const string kQuantityNormalColorTag = "<color=#FAE6C7>";

		// Token: 0x040031AC RID: 12716
		private const string kQuantityNECColorTag = "<color=#F72A39>";

		// Token: 0x040031AD RID: 12717
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x040031AE RID: 12718
		private BuyGauntletTicketPopup.ViewData _viewData;

		// Token: 0x02000D5B RID: 3419
		public class ViewData
		{
			// Token: 0x040031AF RID: 12719
			public string textTitle;

			// Token: 0x040031B0 RID: 12720
			public string textCancel = "cancel";

			// Token: 0x040031B1 RID: 12721
			public string textConfirm = "confirm";

			// Token: 0x040031B2 RID: 12722
			public GauntletConfigInfo gauntletConfig;

			// Token: 0x040031B3 RID: 12723
			public Action onCancel;

			// Token: 0x040031B4 RID: 12724
			public Action onConfirm;
		}

		// Token: 0x02000D5C RID: 3420
		private class BankrollView
		{
			// Token: 0x17001474 RID: 5236
			// (get) Token: 0x06007625 RID: 30245 RVA: 0x0010693C File Offset: 0x00104B3C
			public Image ImgIcon
			{
				get
				{
					return this._linker.UnsafeGet<Image>(0);
				}
			}

			// Token: 0x17001475 RID: 5237
			// (get) Token: 0x06007626 RID: 30246 RVA: 0x0010694A File Offset: 0x00104B4A
			public TextMeshProUGUI TextQuantity
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(1);
				}
			}

			// Token: 0x17001476 RID: 5238
			// (get) Token: 0x06007627 RID: 30247 RVA: 0x00106958 File Offset: 0x00104B58
			public TooltipSource TooltipSource
			{
				get
				{
					return this._linker.UnsafeGet<TooltipSource>(2);
				}
			}

			// Token: 0x06007628 RID: 30248 RVA: 0x00106966 File Offset: 0x00104B66
			public BankrollView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x040031B5 RID: 12725
			private ComponentLinker _linker;
		}
	}
}
