using System;
using System.Collections.Generic;
using UnityEngine;

namespace Axie.Shopping
{
	// Token: 0x020012C5 RID: 4805
	public class CurrencyViews : MonoBehaviour
	{
		// Token: 0x06008CDF RID: 36063 RVA: 0x000072EE File Offset: 0x000054EE
		private void Start()
		{
		}

		// Token: 0x06008CE0 RID: 36064 RVA: 0x0014D588 File Offset: 0x0014B788
		public void ShowCurrencies(List<string> currencyIds)
		{
			this._currencyIds.Set(currencyIds);
			this._currencyIds.Sort((string a, string b) => ItemIds.Currencies.IndexOf(a).CompareTo(ItemIds.Currencies.IndexOf(b)));
			Utils.ShowCachedViews<string, CurrencyItemView>(this._refCurrencyItem, this._currencyIds, this._currencyItems, delegate(CurrencyItemView view, string itemId)
			{
				view.itemId = itemId;
				view.name = this._refCurrencyItem.name + "-" + itemId;
				view.Load();
			});
			this.RebuildLayout_ForChildren(base.transform.ToRectTransform(), null);
		}

		// Token: 0x0400434B RID: 17227
		[SerializeField]
		private CurrencyItemView _refCurrencyItem;

		// Token: 0x0400434C RID: 17228
		private List<CurrencyItemView> _currencyItems = new List<CurrencyItemView>();

		// Token: 0x0400434D RID: 17229
		private List<string> _currencyIds = new List<string>();
	}
}
