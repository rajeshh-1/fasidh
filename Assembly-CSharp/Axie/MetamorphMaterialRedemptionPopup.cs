using System;
using System.Collections.Generic;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000D1B RID: 3355
	public class MetamorphMaterialRedemptionPopup : BaseUIView
	{
		// Token: 0x17001434 RID: 5172
		// (get) Token: 0x060074BD RID: 29885 RVA: 0x00102D37 File Offset: 0x00100F37
		public Button BtnClose
		{
			get
			{
				return this._linker.UnsafeGet<Button>(0);
			}
		}

		// Token: 0x17001435 RID: 5173
		// (get) Token: 0x060074BE RID: 29886 RVA: 0x00102D45 File Offset: 0x00100F45
		public Button BtnConfirm
		{
			get
			{
				return this._linker.UnsafeGet<Button>(1);
			}
		}

		// Token: 0x17001436 RID: 5174
		// (get) Token: 0x060074BF RID: 29887 RVA: 0x00102D53 File Offset: 0x00100F53
		public TextMeshProUGUI TextInfo
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(2);
			}
		}

		// Token: 0x17001437 RID: 5175
		// (get) Token: 0x060074C0 RID: 29888 RVA: 0x00102D61 File Offset: 0x00100F61
		public MonoBehaviourPool PoolMaterial
		{
			get
			{
				return this._linker.UnsafeGet<MonoBehaviourPool>(3);
			}
		}

		// Token: 0x060074C1 RID: 29889 RVA: 0x00102D6F File Offset: 0x00100F6F
		private void Awake()
		{
			this.BtnClose.AddClickListener(new UnityAction(base.HideAndDestroy));
			this.BtnConfirm.AddClickListener(new UnityAction(base.HideAndDestroy));
		}

		// Token: 0x060074C2 RID: 29890 RVA: 0x00102DA0 File Offset: 0x00100FA0
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this._viewData = (MetamorphMaterialRedemptionPopup.ViewData)initData;
			this.TextInfo.text = I2L.SafeGet("metamorph_redemption_desc", null, null).Replace("{rate}", this._viewData.model.MorphData.MaterialFailureRefundRate.ToString());
			this.ShowMaterials();
		}

		// Token: 0x060074C3 RID: 29891 RVA: 0x00102E04 File Offset: 0x00101004
		private void ShowMaterials()
		{
			this.PoolMaterial.Clear();
			IEnumerable<ItemQuantity> refundItems = this._viewData.result.RefundItems;
			if (refundItems == null)
			{
				return;
			}
			foreach (ItemQuantity item in refundItems)
			{
				new MorphMaterialView(this.PoolMaterial.Get<ComponentLinker>()).Setup(item, false);
			}
		}

		// Token: 0x0400311E RID: 12574
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x0400311F RID: 12575
		private MetamorphMaterialRedemptionPopup.ViewData _viewData;

		// Token: 0x02000D1C RID: 3356
		public class ViewData
		{
			// Token: 0x04003120 RID: 12576
			public MetamorphDetailView.Model model;

			// Token: 0x04003121 RID: 12577
			public GameAPIService.BaseMorphResponse result;
		}
	}
}
