using System;
using System.Collections.Generic;
using Axie;
using Axie.Shopping;
using UnityEngine;

// Token: 0x02000062 RID: 98
public class StockItemViews : MonoBehaviour
{
	// Token: 0x06000215 RID: 533 RVA: 0x000072EE File Offset: 0x000054EE
	private void Start()
	{
	}

	// Token: 0x06000216 RID: 534 RVA: 0x00008ADC File Offset: 0x00006CDC
	public void SetItems(List<StockItem> items)
	{
		Utils.ShowCachedViews<StockItem, PriceItemView>(this._template, items, this._views, delegate(PriceItemView view, StockItem item)
		{
			view.SetIcon(item.ItemId);
			view.SetQuantityText(item.QuantityToString());
		});
	}

	// Token: 0x04000101 RID: 257
	[SerializeField]
	private PriceItemView _template;

	// Token: 0x04000102 RID: 258
	private List<PriceItemView> _views = new List<PriceItemView>();
}
