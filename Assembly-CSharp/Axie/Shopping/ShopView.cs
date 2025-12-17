using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie.Shopping
{
	// Token: 0x020012E2 RID: 4834
	public class ShopView : BaseUIView
	{
		// Token: 0x06008D6B RID: 36203 RVA: 0x0014F99A File Offset: 0x0014DB9A
		private void Awake()
		{
			this._refTabTitle.SetActive(false);
			this._refTabContent.SafeActive(false);
			this._comingSoon.SafeActive(false);
			this._status.SafeActive(true);
		}

		// Token: 0x06008D6C RID: 36204 RVA: 0x0014F9CC File Offset: 0x0014DBCC
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			List<ShopTab> list = new List<ShopTab>();
			string id = "";
			string text = "";
			if (initData != null)
			{
				string[] array = ((string)initData).Split(':', StringSplitOptions.None);
				if (array.Length != 0)
				{
					id = array[0].Trim();
				}
				if (array.Length > 1)
				{
					text = array[1].Trim();
				}
				ShopsData shopsData = UnitySingleton<ShopService>.instance.shopsData;
				if (shopsData != null)
				{
					this._shopData = shopsData.Find(id);
					if (this._shopData != null)
					{
						list.AddRange(this._shopData.tabs);
					}
				}
			}
			this.FillTabs(list);
			if (this._tuples.Count > 0)
			{
				string tabId = text.IsOk() ? text : UnitySingleton<ShopService>.instance.GetSelectedTab();
				if (tabId.IsOk() && this._tuples.Any((Tuple<string, ShopTab, TabTitleView, TabContentView> tab) => tab.Item1 == tabId))
				{
					this._selectedTabId = tabId;
				}
				else
				{
					this._selectedTabId = this._tuples[0].Item1;
				}
				this.SelectTab(this._selectedTabId);
			}
			this.FillShopDetails();
			this.RebuildLayout_ForChildren(this._tabTitles, null);
		}

		// Token: 0x06008D6D RID: 36205 RVA: 0x0014FAFC File Offset: 0x0014DCFC
		protected override void OnShown()
		{
			base.OnShown();
			this.Resize_TabTitles();
		}

		// Token: 0x06008D6E RID: 36206 RVA: 0x0014FB0A File Offset: 0x0014DD0A
		protected override void OnBeforeHide()
		{
			base.OnBeforeHide();
			this.SaveShowedProduct("");
		}

		// Token: 0x06008D6F RID: 36207 RVA: 0x0014FB20 File Offset: 0x0014DD20
		private void FillShopDetails()
		{
			this._imgLimited.SafeActive(this._limitedBuy);
			this._comingSoon.SafeActive(this._isCommingSoon);
			this._status.SafeActive(!this._isCommingSoon);
			this._currencyIds.Sort((string a, string b) => ItemIds.Currencies.IndexOf(a).CompareTo(ItemIds.Currencies.IndexOf(b)));
			Utils.ShowCachedViews<string, CurrencyItemView>(this._refCurrencyItem, this._currencyIds, this._currencyItems, delegate(CurrencyItemView view, string itemId)
			{
				view.itemId = itemId;
				view.name = this._refCurrencyItem.name + "-" + itemId;
				view.Load();
			});
			if (this._shopData != null)
			{
				this._txtTitle.text = I2L.SafeGet(this._shopData.name, this._shopData.name, null);
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(this._refCurrencyItem.transform.parent as RectTransform);
		}

		// Token: 0x06008D70 RID: 36208 RVA: 0x0014FBFC File Offset: 0x0014DDFC
		private void CollectProductsInfo(ShopTab tab, TabContentView contentView)
		{
			this._limitedBuy = contentView.IsAllLimited;
			this._isCommingSoon = (tab.products.Count == 0);
			DateTime resetTime = contentView.ResetTime;
			DateTime expireTime = contentView.ExpireTime;
			CountdownTimer_Text.ShowMode contentShowMode = CountdownTimer_Text.ShowMode.Full;
			if (resetTime.Year > 2020 && expireTime.Year > 2020)
			{
				contentShowMode = CountdownTimer_Text.ShowMode.Normal;
			}
			this._timerReset.ContentShowMode = contentShowMode;
			this._timerExpired.ContentShowMode = contentShowMode;
			this._timerReset.SafeActive(resetTime.Year > 2020);
			this._timerReset.DateTime = resetTime;
			this._timerExpired.SafeActive(expireTime.Year > 2020);
			this._timerExpired.DateTime = expireTime;
			this._timerReset.ExpiredEvent.AddListener(delegate
			{
				this._timerReset.SafeActive(false);
				this.RebuildLayout_ForChildren(this._status, null);
			});
			this._timerReset.LengthChangedEvent.AddListener(delegate
			{
				this.RebuildLayout_ForChildren(this._status, null);
			});
			this._timerExpired.LengthChangedEvent.AddListener(delegate
			{
				this.RebuildLayout_ForChildren(this._status, null);
			});
			this.RebuildLayout_ForChildren(this._status, delegate
			{
				this.Resize_TabTitles();
			});
		}

		// Token: 0x06008D71 RID: 36209 RVA: 0x0014FD28 File Offset: 0x0014DF28
		private void Resize_TabTitles()
		{
			float width = this._content.rect.width - this._status.rect.width;
			this._tabTitles.SetWidth(width);
		}

		// Token: 0x06008D72 RID: 36210 RVA: 0x0014FD6C File Offset: 0x0014DF6C
		private void FillTabs(List<ShopTab> tabDatas)
		{
			this._tuples.DestroyChildren(delegate(Tuple<string, ShopTab, TabTitleView, TabContentView> e)
			{
				UnityEngine.Object.Destroy(e.Item3.gameObject);
				UnityEngine.Object.Destroy(e.Item4.gameObject);
			});
			tabDatas.Sort((ShopTab a, ShopTab b) => a.displayOrder.CompareTo(b.displayOrder));
			for (int i = 0; i < tabDatas.Count; i++)
			{
				ShopTab shopTab = tabDatas[i];
				if (shopTab.IsVisible())
				{
					TabTitleView tabTitleView = this._refTabTitle.CreateInstance(this._refTabTitle.transform.parent, false, true);
					tabTitleView.ShopId = shopTab.shopID;
					tabTitleView.Id = shopTab.id;
					tabTitleView.Text = I2L.SafeGet(shopTab.name, shopTab.name, null);
					tabTitleView.ClickedEvent.AddListener(delegate(TabTitleView t)
					{
						t.SetSelected(true);
						this.SelectTab(t.Id);
						this.FillShopDetails();
						base.StartCoroutine(this.SaveChangedTab(this._selectedTabId, t.Id));
					});
					tabTitleView.SetSelected(false);
					TabContentView tabContentView = this._refTabContent.CreateInstance(this._refTabContent.transform.parent, false, true);
					tabContentView.Id = shopTab.id;
					this._tuples.Add(new Tuple<string, ShopTab, TabTitleView, TabContentView>(shopTab.id, shopTab, tabTitleView, tabContentView));
				}
			}
			foreach (Tuple<string, ShopTab, TabTitleView, TabContentView> tuple in this._tuples)
			{
				List<Product> products = tuple.Item2.products;
				this.FillItems(products, tuple.Item4);
			}
		}

		// Token: 0x06008D73 RID: 36211 RVA: 0x0014FF00 File Offset: 0x0014E100
		private IEnumerator SaveChangedTab(string showedTabId, string selectedTabId)
		{
			yield return null;
			if (showedTabId.IsOk())
			{
				this.SaveShowedProduct(showedTabId);
			}
			UnitySingleton<ShopService>.instance.SetSelectedTab(selectedTabId);
			yield break;
		}

		// Token: 0x06008D74 RID: 36212 RVA: 0x0014FF20 File Offset: 0x0014E120
		private void FillItems(List<Product> productDatas, TabContentView contentView)
		{
			List<ShopView.SlotData> slotDatas = contentView.SlotDatas;
			List<SlotView> slotViews = contentView.SlotViews;
			List<ProductItem> productItems = contentView.ProductItems;
			GameObject prefabSlot = contentView.PrefabSlot;
			List<Product> list = new List<Product>();
			slotDatas.Clear();
			slotViews.DestroyChildren<SlotView>();
			productItems.DestroyChildren<ProductItem>();
			for (int i = 0; i < productDatas.Count; i++)
			{
				Product product = productDatas[i];
				if (product.IsSelling())
				{
					contentView.AddPriceTypes(product.prices);
					list.Add(product);
					if (!this.AssignToSlot(product, slotDatas))
					{
						slotDatas.Add(new ShopView.SlotData());
						this.AssignToSlot(product, slotDatas);
					}
				}
			}
			DateTime minValue = DateTime.MinValue;
			DateTime minValue2 = DateTime.MinValue;
			bool tabShowResetTime = ShopUtility.IsSameResetTime(list, ref minValue);
			bool tabShowExpireTime = ShopUtility.IsSameExpireTime(list, ref minValue2);
			bool flag = ShopUtility.IsAllLimited(list);
			contentView.ExpireTime = minValue2;
			contentView.ResetTime = minValue;
			contentView.IsAllLimited = flag;
			foreach (ShopView.SlotData slotData in slotDatas)
			{
				SlotView slotView = prefabSlot.CreateInstance(prefabSlot.transform.parent, false, true);
				slotViews.Add(slotView);
				for (int j = 0; j < slotData.rooms.Length; j++)
				{
					Tuple<Product, ShopView.ProductSize> tuple = slotData.rooms[j];
					if (tuple != null)
					{
						if (tuple.Item2 == ShopView.ProductSize.Size_1x2)
						{
							if (j == 1)
							{
								goto IL_1CD;
							}
							if (j == 3)
							{
								goto IL_1CD;
							}
						}
						else if (tuple.Item2 == ShopView.ProductSize.Size_2x1)
						{
							if (j == 2)
							{
								goto IL_1CD;
							}
							if (j == 3)
							{
								goto IL_1CD;
							}
						}
						else if (tuple.Item2 == ShopView.ProductSize.Size_2x2 && (j == 1 || j == 2 || j == 3))
						{
							goto IL_1CD;
						}
						Product item = tuple.Item1;
						ShopView.ProductSize item2 = tuple.Item2;
						ProductItem productItem = slotView.Add(j, item, item2);
						productItem.SetTabShowResetTime(tabShowResetTime);
						productItem.SetTabShowExpireTime(tabShowExpireTime);
						productItem.SetTabShowLimted(flag);
						productItem.ClickedEvent.AddListener(new UnityAction<ProductItem>(this.OnClick_Product));
						productItems.Add(productItem);
					}
					IL_1CD:;
				}
			}
		}

		// Token: 0x06008D75 RID: 36213 RVA: 0x00150148 File Offset: 0x0014E348
		private bool AssignToSlot(Product product, List<ShopView.SlotData> slotDatas)
		{
			ShopView.ProductSize productSize = ShopUtility.GetProductSize(product.frameSize);
			if (slotDatas.Count > 0)
			{
				ShopView.SlotData slotData = slotDatas[slotDatas.Count - 1];
				Tuple<Product, ShopView.ProductSize> tuple = new Tuple<Product, ShopView.ProductSize>(product, productSize);
				if (productSize == ShopView.ProductSize.Size_1x1)
				{
					if (slotData.rooms[0] == null)
					{
						slotData.rooms[0] = tuple;
						return true;
					}
					if (slotData.rooms[1] == null)
					{
						slotData.rooms[1] = tuple;
						return true;
					}
					if (slotData.rooms[2] == null)
					{
						slotData.rooms[2] = tuple;
						return true;
					}
					if (slotData.rooms[3] == null)
					{
						slotData.rooms[3] = tuple;
						return true;
					}
				}
				else if (productSize == ShopView.ProductSize.Size_2x1)
				{
					if (slotData.rooms[0] == null && slotData.rooms[2] == null)
					{
						slotData.rooms[0] = (slotData.rooms[2] = tuple);
						return true;
					}
					if (slotData.rooms[1] == null && slotData.rooms[3] == null)
					{
						if (slotData.rooms[2] == null)
						{
							return false;
						}
						slotData.rooms[1] = (slotData.rooms[3] = tuple);
						return true;
					}
				}
				else if (productSize == ShopView.ProductSize.Size_1x2)
				{
					if (slotData.rooms[0] == null && slotData.rooms[1] == null)
					{
						slotData.rooms[0] = (slotData.rooms[1] = tuple);
						return true;
					}
					if (slotData.rooms[2] == null && slotData.rooms[3] == null)
					{
						slotData.rooms[2] = (slotData.rooms[3] = tuple);
						return true;
					}
				}
				else
				{
					bool flag = true;
					for (int i = 0; i < slotData.rooms.Length; i++)
					{
						flag &= (slotData.rooms[i] == null);
					}
					if (flag)
					{
						for (int j = 0; j < slotData.rooms.Length; j++)
						{
							slotData.rooms[j] = tuple;
						}
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06008D76 RID: 36214 RVA: 0x001502F4 File Offset: 0x0014E4F4
		private void SelectTab(string tabId)
		{
			ShopTab shopTab = null;
			TabContentView tabContentView = null;
			foreach (Tuple<string, ShopTab, TabTitleView, TabContentView> tuple in this._tuples)
			{
				TabTitleView item = tuple.Item3;
				TabContentView item2 = tuple.Item4;
				item.SetSelected(item.Id == tabId);
				item2.SafeActive(item2.Id == tabId);
				if (tuple.Item1 == tabId)
				{
					shopTab = tuple.Item2;
					tabContentView = item2;
					this._currencyIds.Set(tabContentView.PriceTypes);
				}
			}
			if (shopTab != null)
			{
				UnitySingleton<ShopService>.instance.AppendShowedProduct(tabId);
				this.CollectProductsInfo(shopTab, tabContentView);
			}
		}

		// Token: 0x06008D77 RID: 36215 RVA: 0x001503BC File Offset: 0x0014E5BC
		private void OnClick_Product(ProductItem item)
		{
			Product product = item.Product;
			if (product.IsLimited() && !product.IsRemaining())
			{
				return;
			}
			if (product.IsExpired())
			{
				string title = I2L.SafeGet("notice", "notice", null);
				string message = I2L.SafeGet("Shop/mini_shop_pkg_expired_warning", "Shop/mini_shop_pkg_expired_warning", null);
				UnitySingleton<UIManager>.instance.ShowMessagePopup(title, message, true, null, true);
				return;
			}
			UnitySingleton<UIManager>.instance.Show("ShopDetailView", LayerType.Popup, ViewTransitionType.Active, null, new ShopDetailView.ViewData
			{
				callback = new Action<string, string>(this.OnBuy_Callback),
				product = product
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06008D78 RID: 36216 RVA: 0x0015045C File Offset: 0x0014E65C
		private void OnBuy_Callback(string tabId, string productId)
		{
			Tuple<string, ShopTab, TabTitleView, TabContentView> tuple = this._tuples.Find((Tuple<string, ShopTab, TabTitleView, TabContentView> e) => e.Item1 == tabId);
			if (tuple != null)
			{
				ProductItem productItem = tuple.Item4.ProductItems.Find((ProductItem e) => e.Product.id == productId);
				if (productItem != null)
				{
					productItem.RefreshUI();
				}
			}
		}

		// Token: 0x06008D79 RID: 36217 RVA: 0x001504C4 File Offset: 0x0014E6C4
		private void SaveShowedProduct(string tabId = "")
		{
			List<string> list = new List<string>();
			foreach (Tuple<string, ShopTab, TabTitleView, TabContentView> tuple in this._tuples)
			{
				string item = tuple.Item1;
				List<ProductItem> productItems = tuple.Item4.ProductItems;
				if (!tabId.IsOk() || item == tabId)
				{
					foreach (ProductItem productItem in productItems)
					{
						VisibilityStatus component = productItem.GetComponent<VisibilityStatus>();
						if (component != null && component.Showed)
						{
							list.Add(productItem.Product.UniqueId());
						}
					}
				}
			}
			UnitySingleton<ShopService>.instance.AppendShowedProduct(list);
		}

		// Token: 0x040043BE RID: 17342
		[SerializeField]
		private TextMeshProUGUI _txtTitle;

		// Token: 0x040043BF RID: 17343
		[SerializeField]
		private Image _imgLimited;

		// Token: 0x040043C0 RID: 17344
		[SerializeField]
		private CountdownTimer_Text _timerReset;

		// Token: 0x040043C1 RID: 17345
		[SerializeField]
		private CountdownTimer_Text _timerExpired;

		// Token: 0x040043C2 RID: 17346
		[SerializeField]
		private GameObject _refTabTitle;

		// Token: 0x040043C3 RID: 17347
		[SerializeField]
		private GameObject _refTabContent;

		// Token: 0x040043C4 RID: 17348
		[SerializeField]
		private CurrencyItemView _refCurrencyItem;

		// Token: 0x040043C5 RID: 17349
		[SerializeField]
		private Transform _comingSoon;

		// Token: 0x040043C6 RID: 17350
		[SerializeField]
		private RectTransform _status;

		// Token: 0x040043C7 RID: 17351
		[SerializeField]
		private RectTransform _content;

		// Token: 0x040043C8 RID: 17352
		[SerializeField]
		private RectTransform _tabTitles;

		// Token: 0x040043C9 RID: 17353
		private List<Tuple<string, ShopTab, TabTitleView, TabContentView>> _tuples = new List<Tuple<string, ShopTab, TabTitleView, TabContentView>>();

		// Token: 0x040043CA RID: 17354
		private List<string> _currencyIds = new List<string>();

		// Token: 0x040043CB RID: 17355
		private List<CurrencyItemView> _currencyItems = new List<CurrencyItemView>();

		// Token: 0x040043CC RID: 17356
		private string _selectedTabId;

		// Token: 0x040043CD RID: 17357
		private Shop _shopData;

		// Token: 0x040043CE RID: 17358
		private bool _limitedBuy;

		// Token: 0x040043CF RID: 17359
		private bool _isCommingSoon;

		// Token: 0x020012E3 RID: 4835
		public class SlotData
		{
			// Token: 0x040043D0 RID: 17360
			public Tuple<Product, ShopView.ProductSize>[] rooms = new Tuple<Product, ShopView.ProductSize>[4];
		}

		// Token: 0x020012E4 RID: 4836
		public enum ProductSize
		{
			// Token: 0x040043D2 RID: 17362
			Size_1x1,
			// Token: 0x040043D3 RID: 17363
			Size_2x1,
			// Token: 0x040043D4 RID: 17364
			Size_1x2,
			// Token: 0x040043D5 RID: 17365
			Size_2x2
		}
	}
}
