using System;
using System.Collections.Generic;
using Axie.Crafting;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x020008BC RID: 2236
	public class DisenchantConfirmPopup : BaseUIView
	{
		// Token: 0x06005FB2 RID: 24498 RVA: 0x000B8540 File Offset: 0x000B6740
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this._viewData = (DisenchantConfirmPopup.ViewData)initData;
			int runes = this._viewData.runes;
			int chamrs = this._viewData.chamrs;
			List<UserItem> items2 = this._viewData.items;
			this._txtMessage.text = I2L.disenchant_confirm.Replace("{totalRune}", runes.ToString()).Replace("{totalCharm}", chamrs.ToString());
			ItemInfos items = Locator<DataSystem>.Instance.Get<ItemInfos>(null);
			Utils.ShowCachedViews<UserItem, GainedItemView>(this._refItemView, items2, this._itemViews, delegate(GainedItemView view, UserItem item)
			{
				ItemInfo item2;
				items.TryGet(item.itemID, out item2);
				view.Setup(item2, item.quantity, 0);
			});
		}

		// Token: 0x06005FB3 RID: 24499 RVA: 0x000B85EB File Offset: 0x000B67EB
		protected override void OnShown()
		{
			base.OnShown();
			this.RebuildLayout_ForChildren((RectTransform)this._refItemView.transform.parent, null);
		}

		// Token: 0x06005FB4 RID: 24500 RVA: 0x000B860F File Offset: 0x000B680F
		public void OnClick_Yes()
		{
			Action<bool> callback = this._viewData.callback;
			if (callback != null)
			{
				callback(true);
			}
			this.Hide();
		}

		// Token: 0x06005FB5 RID: 24501 RVA: 0x000B862E File Offset: 0x000B682E
		public void OnClick_No()
		{
			Action<bool> callback = this._viewData.callback;
			if (callback != null)
			{
				callback(false);
			}
			this.Hide();
		}

		// Token: 0x040020B1 RID: 8369
		[SerializeField]
		private TMP_Text _txtMessage;

		// Token: 0x040020B2 RID: 8370
		[SerializeField]
		private GainedItemView _refItemView;

		// Token: 0x040020B3 RID: 8371
		private DisenchantConfirmPopup.ViewData _viewData;

		// Token: 0x040020B4 RID: 8372
		private List<GainedItemView> _itemViews = new List<GainedItemView>();

		// Token: 0x020008BD RID: 2237
		public class ViewData
		{
			// Token: 0x040020B5 RID: 8373
			public int runes;

			// Token: 0x040020B6 RID: 8374
			public int chamrs;

			// Token: 0x040020B7 RID: 8375
			public List<UserItem> items = new List<UserItem>();

			// Token: 0x040020B8 RID: 8376
			public Action<bool> callback;
		}
	}
}
