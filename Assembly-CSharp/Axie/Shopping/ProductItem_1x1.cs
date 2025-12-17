using System;
using System.Collections.Generic;
using Core;
using UnityEngine;

namespace Axie.Shopping
{
	// Token: 0x020012CF RID: 4815
	public class ProductItem_1x1 : ProductItem
	{
		// Token: 0x06008D0E RID: 36110 RVA: 0x0014DE1D File Offset: 0x0014C01D
		protected override void Awake()
		{
			base.Awake();
		}

		// Token: 0x06008D0F RID: 36111 RVA: 0x0014DE25 File Offset: 0x0014C025
		protected override void Start()
		{
			base.Start();
			this._expireTimer.ContentShowMode = CountdownTimer_Text.ShowMode.Compact;
			this._resetTimer.ContentShowMode = CountdownTimer_Text.ShowMode.Compact;
			this._expireTimer.ShowBackground = false;
			this._resetTimer.ShowBackground = false;
		}

		// Token: 0x06008D10 RID: 36112 RVA: 0x0014DE60 File Offset: 0x0014C060
		protected override void OnSetProduct()
		{
			base.OnSetProduct();
			List<UserItem> items = this._product.items;
			ItemInfos itemInfos = Locator<DataSystem>.Instance.Get<ItemInfos>(null);
			List<Tuple<ItemInfo, UserItem>> list = new List<Tuple<ItemInfo, UserItem>>();
			foreach (UserItem userItem in items)
			{
				ItemInfo item;
				if (itemInfos.TryGet(userItem.itemID, out item))
				{
					list.Add(new Tuple<ItemInfo, UserItem>(item, userItem));
				}
			}
			this.SetItems(list);
		}

		// Token: 0x06008D11 RID: 36113 RVA: 0x0014DEF0 File Offset: 0x0014C0F0
		public void SetItems(List<Tuple<ItemInfo, UserItem>> tuples)
		{
			if (tuples.Count > 0)
			{
				int num = tuples.Count - 1;
				if (num > this._groups.Count - 1)
				{
					num = this._groups.Count - 1;
				}
				for (int i = 0; i < this._groups.Count; i++)
				{
					GameObject gameObject = this._groups[i];
					if (i == num)
					{
						gameObject.SetActive(true);
						ItemView[] componentsInChildren = gameObject.GetComponentsInChildren<ItemView>();
						this._itemViews.Clear();
						this._itemViews.AddRange(componentsInChildren);
					}
					else
					{
						gameObject.SetActive(false);
					}
				}
				foreach (ItemView itemView in this._itemViews)
				{
					itemView.ResetView();
				}
				int num2 = 0;
				while (num2 < tuples.Count && num2 < this._itemViews.Count)
				{
					this._itemViews[num2].Setup(tuples[num2].Item1, tuples[num2].Item2);
					num2++;
				}
			}
		}

		// Token: 0x0400437B RID: 17275
		[SerializeField]
		private List<GameObject> _groups = new List<GameObject>();

		// Token: 0x0400437C RID: 17276
		private List<ItemView> _itemViews = new List<ItemView>();
	}
}
