using System;
using System.Collections.Generic;
using UnityEngine;

namespace Axie.Shopping
{
	// Token: 0x020012C9 RID: 4809
	public class PriceItemViews : MonoBehaviour
	{
		// Token: 0x06008CF2 RID: 36082 RVA: 0x000072EE File Offset: 0x000054EE
		private void Start()
		{
		}

		// Token: 0x06008CF3 RID: 36083 RVA: 0x0014D8A4 File Offset: 0x0014BAA4
		public void SetPrices(List<UserItem> prices, bool balanceCheck = false)
		{
			Utils.ShowCachedViews<UserItem, PriceItemView>(this._template, prices, this._views, delegate(PriceItemView view, UserItem item)
			{
				view.SetUserItem(item.ItemId, item.quantity, balanceCheck);
			});
		}

		// Token: 0x04004357 RID: 17239
		[SerializeField]
		private PriceItemView _template;

		// Token: 0x04004358 RID: 17240
		private List<PriceItemView> _views = new List<PriceItemView>();
	}
}
