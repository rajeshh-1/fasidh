using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AxieCore.Singleton;
using Core;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x020009F7 RID: 2551
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, false, "", false, new string[]
	{
		"Splash"
	})]
	public class ShopService : UnitySingleton<ShopService>
	{
		// Token: 0x140002EA RID: 746
		// (add) Token: 0x06006390 RID: 25488 RVA: 0x000C6314 File Offset: 0x000C4514
		// (remove) Token: 0x06006391 RID: 25489 RVA: 0x000C634C File Offset: 0x000C454C
		public event ShopService.ShopsDataEvent onShopsDataChanged;

		// Token: 0x140002EB RID: 747
		// (add) Token: 0x06006392 RID: 25490 RVA: 0x000C6384 File Offset: 0x000C4584
		// (remove) Token: 0x06006393 RID: 25491 RVA: 0x000C63BC File Offset: 0x000C45BC
		public event ShopService.ProductEvent onProductChanged;

		// Token: 0x06006394 RID: 25492 RVA: 0x000C63F1 File Offset: 0x000C45F1
		private void Start()
		{
			this.LoadShowedProduct();
		}

		// Token: 0x06006395 RID: 25493 RVA: 0x000C63FC File Offset: 0x000C45FC
		public void Load(Action onComplete)
		{
			ShopService.<Load>d__10 <Load>d__;
			<Load>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<Load>d__.<>4__this = this;
			<Load>d__.onComplete = onComplete;
			<Load>d__.<>1__state = -1;
			<Load>d__.<>t__builder.Start<ShopService.<Load>d__10>(ref <Load>d__);
		}

		// Token: 0x06006396 RID: 25494 RVA: 0x000C643C File Offset: 0x000C463C
		private void GetProducts(string shopId, string tabId, Action<List<Product>> onCompleted)
		{
			ShopService.<GetProducts>d__11 <GetProducts>d__;
			<GetProducts>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<GetProducts>d__.shopId = shopId;
			<GetProducts>d__.tabId = tabId;
			<GetProducts>d__.onCompleted = onCompleted;
			<GetProducts>d__.<>1__state = -1;
			<GetProducts>d__.<>t__builder.Start<ShopService.<GetProducts>d__11>(ref <GetProducts>d__);
		}

		// Token: 0x06006397 RID: 25495 RVA: 0x000C6484 File Offset: 0x000C4684
		public void BuyProduct(string shopID, string tabID, string productID, int quantity, Action<bool, ErrorMessage> onComplete)
		{
			Shop shop = this.shopsData.Find(shopID);
			if (shop == null)
			{
				Action<bool, ErrorMessage> onComplete2 = onComplete;
				if (onComplete2 == null)
				{
					return;
				}
				onComplete2(false, null);
				return;
			}
			else
			{
				ShopTab shopTab = shop.tabs.FirstOrDefault((ShopTab x) => x.id == tabID);
				if (shopTab == null)
				{
					Action<bool, ErrorMessage> onComplete3 = onComplete;
					if (onComplete3 == null)
					{
						return;
					}
					onComplete3(false, null);
					return;
				}
				else
				{
					Product product = shopTab.products.FirstOrDefault((Product x) => x.id == productID);
					if (product != null)
					{
						GameServerAPI.Dispatch(FluxActions.BuyProduct(shopID, tabID, productID, quantity), delegate(FluxAction action)
						{
							if (action.error == null)
							{
								ShopService.BuyProductResponse buyProductResponse = JsonConvert.DeserializeObject<ShopService.BuyProductResponse>(action.response);
								Product product = product;
								int? num;
								if (buyProductResponse == null)
								{
									num = null;
								}
								else
								{
									Product product2 = buyProductResponse.product;
									num = ((product2 != null) ? new int?(product2.remaining) : null);
								}
								product.remaining = (num ?? Math.Max(0, product.remaining - quantity));
								ShopService.ProductEvent productEvent = this.onProductChanged;
								if (productEvent != null)
								{
									productEvent(product);
								}
							}
							Action<bool, ErrorMessage> onComplete5 = onComplete;
							if (onComplete5 == null)
							{
								return;
							}
							onComplete5(action.error == null, action.error);
						});
						return;
					}
					Action<bool, ErrorMessage> onComplete4 = onComplete;
					if (onComplete4 == null)
					{
						return;
					}
					onComplete4(false, null);
					return;
				}
			}
		}

		// Token: 0x17001137 RID: 4407
		// (get) Token: 0x06006398 RID: 25496 RVA: 0x000C656E File Offset: 0x000C476E
		private UserShopData UserShopData
		{
			get
			{
				return Locator<DataSystem>.Instance.Get<UserShopData>(null);
			}
		}

		// Token: 0x06006399 RID: 25497 RVA: 0x000C657B File Offset: 0x000C477B
		public bool IsShowed(string id)
		{
			return this.UserShopData.viewItemIds.Contains(id);
		}

		// Token: 0x0600639A RID: 25498 RVA: 0x000C658E File Offset: 0x000C478E
		public void AppendShowedProduct(string id)
		{
			if (this.UserShopData.viewItemIds.TryAdd(id))
			{
				this.UserShopData.MarkDirty();
			}
		}

		// Token: 0x0600639B RID: 25499 RVA: 0x000C65AE File Offset: 0x000C47AE
		public void AppendShowedProduct(List<string> showedProducts)
		{
			showedProducts.ForEach(delegate(string id)
			{
				this.AppendShowedProduct(id);
			});
		}

		// Token: 0x0600639C RID: 25500 RVA: 0x000C65C4 File Offset: 0x000C47C4
		public void LoadShowedProduct()
		{
			UserShopData userShopData = this.UserShopData;
			int dayOfYear = DateTime.UtcNow.DayOfYear;
			if (dayOfYear != userShopData.viewDay)
			{
				userShopData.viewDay = dayOfYear;
				userShopData.viewItemIds.Clear();
				userShopData.MarkDirty();
			}
		}

		// Token: 0x0600639D RID: 25501 RVA: 0x000C6607 File Offset: 0x000C4807
		public void SetSelectedTab(string tabId)
		{
			this.UserShopData.selectingTabId = tabId;
			this.UserShopData.MarkDirty();
		}

		// Token: 0x0600639E RID: 25502 RVA: 0x000C6620 File Offset: 0x000C4820
		public string GetSelectedTab()
		{
			return this.UserShopData.selectingTabId;
		}

		// Token: 0x040025B8 RID: 9656
		public ShopsData shopsData = new ShopsData();

		// Token: 0x020009F8 RID: 2552
		// (Invoke) Token: 0x060063A2 RID: 25506
		public delegate void ShopsDataEvent(ShopsData shopsData);

		// Token: 0x020009F9 RID: 2553
		// (Invoke) Token: 0x060063A6 RID: 25510
		public delegate void ProductEvent(Product product);

		// Token: 0x020009FA RID: 2554
		public class BuyProductResponse
		{
			// Token: 0x040025BB RID: 9659
			public Product product;
		}
	}
}
