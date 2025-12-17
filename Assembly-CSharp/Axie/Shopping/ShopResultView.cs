using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie.Shopping
{
	// Token: 0x020012DC RID: 4828
	public class ShopResultView : BaseUIView
	{
		// Token: 0x06008D49 RID: 36169 RVA: 0x0014F02F File Offset: 0x0014D22F
		private void Awake()
		{
			this._refItemView.SafeActive(false);
			this._refCurrencyItem.SafeActive(false);
		}

		// Token: 0x06008D4A RID: 36170 RVA: 0x0014F04C File Offset: 0x0014D24C
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			if (initData != null)
			{
				this._viewData = (ShopResultView.ViewData)initData;
				this._contentSucceed.SafeActive(false);
				this._contentFailed.SafeActive(false);
				this._contentInsufficient.SafeActive(false);
				if (this._viewData.succeed)
				{
					this._contentSucceed.SafeActive(true);
					List<UserItem> items = this._viewData.items;
					ItemInfos itemInfos = Locator<DataSystem>.Instance.Get<ItemInfos>(null);
					List<Tuple<UserItem, ItemInfo>> list = new List<Tuple<UserItem, ItemInfo>>();
					foreach (UserItem userItem in items)
					{
						ItemInfo item2 = itemInfos.Get(userItem.itemID);
						list.Add(new Tuple<UserItem, ItemInfo>(userItem, item2));
					}
					this.FillItems(list);
				}
				else if (this._viewData.error != null && this._viewData.error.errorStatus == "ERR_INSUFFICIENT_BALANCE")
				{
					this._contentInsufficient.SafeActive(true);
					List<UserItem> newCurrencies = this._viewData.newCurrencies;
					if (newCurrencies.HasAnyElement<UserItem>())
					{
						UserItem userItem2 = newCurrencies[0];
						this._insufficientCurrency = userItem2;
						string text = "Shop/mini_shop_purchase_not_enough_" + userItem2.itemID + "_description_1";
						string text2 = "Shop/mini_shop_purchase_not_enough_" + userItem2.itemID + "_description_2";
						string text3 = "Shop/mini_shop_purchase_not_enough_" + userItem2.itemID + "_mavis_store_btn";
						this._txtInsufficientCaption.text = I2L.SafeGet(text, text, null);
						this._txtInsufficientMessage.text = I2L.SafeGet(text2, text2, null);
						this._txtInsufficientButton.text = I2L.SafeGet(text3, text3, null);
						this._txtInsufficientMessage.gameObject.SetActive(HttpConstants.Current.store.showGotoMarketInShop);
						this._btnGotoMarket.gameObject.SetActive(HttpConstants.Current.store.showGotoMarketInShop);
					}
				}
				else
				{
					this._contentFailed.SafeActive(true);
				}
			}
			List<UserItem> list2 = new List<UserItem>(this._viewData.newCurrencies);
			list2.Sort((UserItem a, UserItem b) => ItemIds.Currencies.IndexOf(a.itemID).CompareTo(ItemIds.Currencies.IndexOf(b.itemID)));
			Utils.ShowCachedViews<UserItem, CurrencyItemView>(this._refCurrencyItem, list2, this._currencyViews, delegate(CurrencyItemView view, UserItem item)
			{
				view.Animated = true;
				view.itemId = item.itemID;
			});
		}

		// Token: 0x06008D4B RID: 36171 RVA: 0x0014F2D0 File Offset: 0x0014D4D0
		protected override void OnShown()
		{
			base.OnShown();
			this.RebuildLayout_ForChildren((RectTransform)this._refCurrencyItem.transform.parent, null);
		}

		// Token: 0x06008D4C RID: 36172 RVA: 0x0014F2F4 File Offset: 0x0014D4F4
		private void FillItems(List<Tuple<UserItem, ItemInfo>> list)
		{
			this._items.DestroyChildren<SimpleItemView>();
			foreach (Tuple<UserItem, ItemInfo> tuple in list)
			{
				SimpleItemView simpleItemView = this._refItemView.CreateInstance(this._refItemView.transform.parent, false, true);
				simpleItemView.Setup(tuple.Item1, tuple.Item2);
				this._items.Add(simpleItemView);
			}
		}

		// Token: 0x06008D4D RID: 36173 RVA: 0x0014F384 File Offset: 0x0014D584
		public void OnClick_Support()
		{
			Application.OpenURL(HttpConstants.Current.helpCenterUrl);
		}

		// Token: 0x06008D4E RID: 36174 RVA: 0x0014F398 File Offset: 0x0014D598
		public void OnClick_Store()
		{
			if (this._insufficientCurrency != null)
			{
				base.HideAndDestroy();
				string itemId = this._insufficientCurrency.itemID;
				Env.CurrencyStore currencyStore = HttpConstants.Current.currencyStores.FirstOrDefault((Env.CurrencyStore e) => e.itemId == itemId);
				if (currencyStore != null && currencyStore.uri.IsOk())
				{
					string uri = currencyStore.uri;
					if (uri.StartsWith("http"))
					{
						Application.OpenURL(uri);
						return;
					}
					if (uri.StartsWith("Panel:") || uri.StartsWith("View:"))
					{
						Main.GoToFeaturePath(uri);
					}
				}
			}
		}

		// Token: 0x040043A9 RID: 17321
		[SerializeField]
		private Transform _contentSucceed;

		// Token: 0x040043AA RID: 17322
		[SerializeField]
		private Transform _contentFailed;

		// Token: 0x040043AB RID: 17323
		[SerializeField]
		private Transform _contentInsufficient;

		// Token: 0x040043AC RID: 17324
		[SerializeField]
		private GameObject _refItemView;

		// Token: 0x040043AD RID: 17325
		[SerializeField]
		private TMP_Text _txtInsufficientCaption;

		// Token: 0x040043AE RID: 17326
		[SerializeField]
		private TMP_Text _txtInsufficientMessage;

		// Token: 0x040043AF RID: 17327
		[SerializeField]
		private TMP_Text _txtInsufficientButton;

		// Token: 0x040043B0 RID: 17328
		[SerializeField]
		private CurrencyItemView _refCurrencyItem;

		// Token: 0x040043B1 RID: 17329
		[SerializeField]
		private Button _btnGotoMarket;

		// Token: 0x040043B2 RID: 17330
		private ShopResultView.ViewData _viewData;

		// Token: 0x040043B3 RID: 17331
		private UserItem _insufficientCurrency;

		// Token: 0x040043B4 RID: 17332
		private List<SimpleItemView> _items = new List<SimpleItemView>();

		// Token: 0x040043B5 RID: 17333
		private List<CurrencyItemView> _currencyViews = new List<CurrencyItemView>();

		// Token: 0x020012DD RID: 4829
		public class ViewData
		{
			// Token: 0x040043B6 RID: 17334
			public bool succeed;

			// Token: 0x040043B7 RID: 17335
			public ErrorMessage error;

			// Token: 0x040043B8 RID: 17336
			public List<UserItem> items = new List<UserItem>();

			// Token: 0x040043B9 RID: 17337
			public List<UserItem> newCurrencies = new List<UserItem>();
		}
	}
}
