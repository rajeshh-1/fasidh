using System;
using System.Collections.Generic;
using AxieCore.Singleton;
using Core;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;

namespace Axie.Shopping
{
	// Token: 0x020012D5 RID: 4821
	public class ShopDetailView : BaseUIView
	{
		// Token: 0x06008D23 RID: 36131 RVA: 0x0014E2A0 File Offset: 0x0014C4A0
		private void Awake()
		{
			this._quantityUpdown.ValueChangedEvent.AddListener(new UnityAction(this.UpdatePrice));
		}

		// Token: 0x06008D24 RID: 36132 RVA: 0x0014E2C0 File Offset: 0x0014C4C0
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this._quantityUpdown.SafeActive(HttpConstants.Current.common.enableBuyMultipleItemsInShop);
			if (initData != null)
			{
				this._viewData = (ShopDetailView.ViewData)initData;
				this._product = this._viewData.product;
				this.FillData();
			}
		}

		// Token: 0x06008D25 RID: 36133 RVA: 0x0014E314 File Offset: 0x0014C514
		protected override void OnShown()
		{
			base.OnShown();
			this.RebuildLayout_ForChildren((RectTransform)this._refCurrencyItem.transform.parent, null);
		}

		// Token: 0x06008D26 RID: 36134 RVA: 0x0014E338 File Offset: 0x0014C538
		protected override void OnBeforeHide()
		{
			base.OnBeforeHide();
			if (this._viewData != null)
			{
				Action<string, string> callback = this._viewData.callback;
				if (callback == null)
				{
					return;
				}
				callback(this._product.tabID, this._product.id);
			}
		}

		// Token: 0x06008D27 RID: 36135 RVA: 0x0014E374 File Offset: 0x0014C574
		private void FillData()
		{
			ItemInfos itemInfos = Locator<DataSystem>.Instance.Get<ItemInfos>(null);
			List<UserItem> items = this._product.items;
			this.UpdateQuantityMinMax();
			this.UpdatePrice();
			this.UpdateBankroll();
			List<Tuple<UserItem, ItemInfo>> list = new List<Tuple<UserItem, ItemInfo>>();
			List<Tuple<UserItem, ItemInfo>> list2 = new List<Tuple<UserItem, ItemInfo>>();
			foreach (UserItem userItem in items)
			{
				ItemInfo itemInfo = itemInfos.Get(userItem.itemID);
				if (itemInfo != null)
				{
					if (itemInfo.itemType == ItemType.Axie)
					{
						list.Add(new Tuple<UserItem, ItemInfo>(userItem, itemInfo));
					}
					else
					{
						list2.Add(new Tuple<UserItem, ItemInfo>(userItem, itemInfo));
					}
				}
			}
			this._contentItem.SafeActive(false);
			this._contentComplex.SafeActive(false);
			if (list.Count > 0 && list2.Count > 0)
			{
				this.ShowItems(this._contentComplex, list2, list);
				return;
			}
			if (list.Count > 0)
			{
				this.ShowItems(this._contentComplex, list2, list);
				return;
			}
			this.ShowItems(this._contentItem, list2, list);
		}

		// Token: 0x06008D28 RID: 36136 RVA: 0x0014E48C File Offset: 0x0014C68C
		private void UpdateQuantityMinMax()
		{
			int num = (this._viewData.product.buyLimit > 0) ? this._viewData.product.buyLimit : int.MaxValue;
			this._quantityUpdown.Min = 1;
			this._quantityUpdown.Max = num;
			if (this._product.priceType == "game_currency")
			{
				UserItem userItem = this._product.prices[0];
				int num2 = Mathf.FloorToInt((float)GameServerAPI.UserItems.GetQuantity(userItem.itemID) / (float)userItem.quantity);
				this._quantityUpdown.Max = Mathf.Min(new int[]
				{
					num,
					num2,
					HttpConstants.Current.common.maxItemPurchaseShop
				});
				this._quantityUpdown.Max = Mathf.Max(this._quantityUpdown.Max, this._quantityUpdown.Min);
			}
			this._quantityUpdown.Value = 1;
		}

		// Token: 0x06008D29 RID: 36137 RVA: 0x0014E58C File Offset: 0x0014C78C
		private void UpdatePrice()
		{
			this._priceItemView.TxtPrice.color = new Color(1f, 0.898f, 0f, 1f);
			string priceType = this._product.priceType;
			if (priceType == "game_currency")
			{
				UserItem userItem = this._product.prices[0];
				int num = this._quantityUpdown.Value * userItem.quantity;
				this._priceItemView.SetUserItem(userItem.itemID, num, false);
				if (GameServerAPI.UserItems.GetQuantity(userItem.itemID) < num)
				{
					this._priceItemView.TxtPrice.color = new Color(1f, 0.168f, 0.227f, 1f);
					return;
				}
			}
			else if (priceType == "free")
			{
				this._priceItemView.SetTextOnly(I2L.free.ToUpper());
			}
		}

		// Token: 0x06008D2A RID: 36138 RVA: 0x0014E674 File Offset: 0x0014C874
		private void UpdateBankroll()
		{
			List<UserItem> list = new List<UserItem>(this._product.prices);
			list.Sort((UserItem a, UserItem b) => ItemIds.Currencies.IndexOf(a.itemID).CompareTo(ItemIds.Currencies.IndexOf(b.itemID)));
			this._refCurrencyItem.SafeActive(false);
			Utils.ShowCachedViews<UserItem, CurrencyItemView>(this._refCurrencyItem, list, this._currencyViews, delegate(CurrencyItemView view, UserItem item)
			{
				view.itemId = item.itemID;
			});
		}

		// Token: 0x06008D2B RID: 36139 RVA: 0x0014E6F4 File Offset: 0x0014C8F4
		private void ShowItems(ShopDetail_Content content, List<Tuple<UserItem, ItemInfo>> listItems, List<Tuple<UserItem, ItemInfo>> listAxies)
		{
			content.SafeActive(true);
			content.SetProduct(this._product);
			content.SetItems(listItems, listAxies);
		}

		// Token: 0x06008D2C RID: 36140 RVA: 0x0014E714 File Offset: 0x0014C914
		public void OnClick_Buy()
		{
			string shopID = this._product.shopID;
			string tabID = this._product.tabID;
			string id = this._product.id;
			List<UserItem> prices = this._product.prices;
			List<UserItem> list = new List<UserItem>();
			UnitySingleton<UIManager>.instance.ShowLoading("", -1f, null);
			UserItem userItem;
			using (List<UserItem>.Enumerator enumerator = prices.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					userItem = enumerator.Current;
					string itemID = userItem.itemID;
					UserItem userItem2 = GameServerAPI.UserItems.Find(itemID);
					list.Add(new UserItem
					{
						itemID = itemID,
						quantity = ((userItem2 != null) ? userItem2.quantity : 0) - userItem.quantity
					});
				}
			}
			list.Sort((UserItem a, UserItem b) => a.quantity.CompareTo(b.quantity));
			Action<UserItem> <>9__2;
			UnitySingleton<ShopService>.instance.BuyProduct(shopID, tabID, id, this._quantityUpdown.Value, delegate(bool succeed, ErrorMessage error)
			{
				UnitySingleton<UIManager>.instance.HideLoading("");
				if (succeed)
				{
					this.Hide();
				}
				List<UserItem> list = new List<UserItem>();
				foreach (UserItem userItem3 in this._product.items)
				{
					list.Add(new UserItem
					{
						itemID = userItem3.itemID,
						quantity = userItem3.quantity
					});
				}
				List<UserItem> list2 = list;
				Action<UserItem> action;
				if ((action = <>9__2) == null)
				{
					action = (<>9__2 = delegate(UserItem userItem)
					{
						userItem.quantity *= this._quantityUpdown.Value;
					});
				}
				list2.ForEach(action);
				UnitySingleton<UIManager>.instance.Show("ShopResultView", LayerType.Popup, ViewTransitionType.Active, null, new ShopResultView.ViewData
				{
					succeed = succeed,
					error = error,
					items = list,
					newCurrencies = list
				}, LayerQueueType.Normal, "", 0.8f, false, null);
			});
		}

		// Token: 0x04004386 RID: 17286
		[SerializeField]
		private PriceItemView _priceItemView;

		// Token: 0x04004387 RID: 17287
		[SerializeField]
		private ShopDetail_ContentItem _contentItem;

		// Token: 0x04004388 RID: 17288
		[SerializeField]
		private ShopDetail_ContentComplex _contentComplex;

		// Token: 0x04004389 RID: 17289
		[SerializeField]
		private QuantityUpDown _quantityUpdown;

		// Token: 0x0400438A RID: 17290
		[SerializeField]
		private CurrencyItemView _refCurrencyItem;

		// Token: 0x0400438B RID: 17291
		private ShopDetailView.ViewData _viewData;

		// Token: 0x0400438C RID: 17292
		private Product _product;

		// Token: 0x0400438D RID: 17293
		private List<CurrencyItemView> _currencyViews = new List<CurrencyItemView>();

		// Token: 0x020012D6 RID: 4822
		public class ViewData
		{
			// Token: 0x0400438E RID: 17294
			public Action<string, string> callback;

			// Token: 0x0400438F RID: 17295
			public Product product;
		}
	}
}
