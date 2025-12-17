using System;
using System.Collections.Generic;
using UnityEngine;

namespace Axie.Shopping
{
	// Token: 0x020012DB RID: 4827
	public class ShopDetail_ContentItem : ShopDetail_Content
	{
		// Token: 0x06008D45 RID: 36165 RVA: 0x0014EF40 File Offset: 0x0014D140
		protected override void Awake()
		{
			base.Awake();
			this._refItemView.SafeActive(false);
		}

		// Token: 0x06008D46 RID: 36166 RVA: 0x0014EF54 File Offset: 0x0014D154
		public override void SetItems(List<Tuple<UserItem, ItemInfo>> listItems, List<Tuple<UserItem, ItemInfo>> listAxies)
		{
			this.SetItems(listItems);
		}

		// Token: 0x06008D47 RID: 36167 RVA: 0x0014EF60 File Offset: 0x0014D160
		private void SetItems(List<Tuple<UserItem, ItemInfo>> listItems)
		{
			this._itemViews.DestroyChildren<ItemView>();
			foreach (Tuple<UserItem, ItemInfo> tuple in listItems)
			{
				ItemView itemView = this._refItemView.CreateInstance(this._refItemView.transform.parent, false, true);
				itemView.name = this._refItemView.name + "-" + tuple.Item1.itemID;
				itemView.SafeActive(true);
				this._itemViews.Add(itemView);
				itemView.Setup(tuple.Item2, tuple.Item1);
			}
		}

		// Token: 0x040043A7 RID: 17319
		[SerializeField]
		private ItemView _refItemView;

		// Token: 0x040043A8 RID: 17320
		private List<ItemView> _itemViews = new List<ItemView>();
	}
}
