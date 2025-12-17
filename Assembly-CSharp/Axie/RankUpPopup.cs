using System;
using System.Collections.Generic;
using Axie.Shopping;
using AxieCore.Singleton;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000F56 RID: 3926
	public class RankUpPopup : BaseUIView
	{
		// Token: 0x06007D94 RID: 32148 RVA: 0x00118D06 File Offset: 0x00116F06
		protected override void OnBeforeShow(object initData)
		{
			this._viewData = (RankUpPopup.ViewData)initData;
			this.FillData();
		}

		// Token: 0x06007D95 RID: 32149 RVA: 0x00118D1C File Offset: 0x00116F1C
		private void FillData()
		{
			if (this._viewData == null)
			{
				return;
			}
			DataSystem instance = Locator<DataSystem>.Instance;
			VstarRankInfos vstarRankInfos = instance.Get<VstarRankInfos>(null);
			UserRank yourRank = instance.Get<UserRankData>(null).yourRank;
			VstarRankInfo vstarRankInfo = vstarRankInfos.Get(yourRank.rank, yourRank.tier);
			string text = string.Format("<sprite name=\"icon#star\"> {0}", yourRank.vstar);
			this._txtRank.SafeText(yourRank.LRankTier());
			this._txtVstar.SafeText(text);
			UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(vstarRankInfo.image, delegate(string _, Sprite spr)
			{
				this._imgRank.SafeSprite(spr);
			}, null);
			Utils.ShowCachedViews<ItemQuantity, SimpleItemView>(this._refItemView, this._viewData.rewards, this._itemViews, delegate(SimpleItemView view, ItemQuantity itemQuantity)
			{
				view.Setup(itemQuantity);
			});
			this._rewards.SafeActive(this._viewData.rewards.Count > 0);
		}

		// Token: 0x04003828 RID: 14376
		[SerializeField]
		private TMP_Text _txtRank;

		// Token: 0x04003829 RID: 14377
		[SerializeField]
		private Image _imgRank;

		// Token: 0x0400382A RID: 14378
		[SerializeField]
		private TMP_Text _txtVstar;

		// Token: 0x0400382B RID: 14379
		[SerializeField]
		private SimpleItemView _refItemView;

		// Token: 0x0400382C RID: 14380
		[SerializeField]
		private RectTransform _rewards;

		// Token: 0x0400382D RID: 14381
		private RankUpPopup.ViewData _viewData;

		// Token: 0x0400382E RID: 14382
		private List<SimpleItemView> _itemViews = new List<SimpleItemView>();

		// Token: 0x02000F57 RID: 3927
		public class ViewData
		{
			// Token: 0x0400382F RID: 14383
			public List<ItemQuantity> rewards = new List<ItemQuantity>();
		}
	}
}
