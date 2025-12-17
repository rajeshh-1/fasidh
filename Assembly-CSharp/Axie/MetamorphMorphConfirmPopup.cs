using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000D1D RID: 3357
	public class MetamorphMorphConfirmPopup : BaseUIView
	{
		// Token: 0x17001438 RID: 5176
		// (get) Token: 0x060074C6 RID: 29894 RVA: 0x00102E7C File Offset: 0x0010107C
		public Button BtnClose
		{
			get
			{
				return this._linker.UnsafeGet<Button>(0);
			}
		}

		// Token: 0x17001439 RID: 5177
		// (get) Token: 0x060074C7 RID: 29895 RVA: 0x00102E8A File Offset: 0x0010108A
		public Button BtnMorph
		{
			get
			{
				return this._linker.UnsafeGet<Button>(1);
			}
		}

		// Token: 0x1700143A RID: 5178
		// (get) Token: 0x060074C8 RID: 29896 RVA: 0x00102E98 File Offset: 0x00101098
		public TextMeshProUGUI TextMain
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(2);
			}
		}

		// Token: 0x1700143B RID: 5179
		// (get) Token: 0x060074C9 RID: 29897 RVA: 0x00102EA6 File Offset: 0x001010A6
		public TextMeshProUGUI TextInfo
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(3);
			}
		}

		// Token: 0x1700143C RID: 5180
		// (get) Token: 0x060074CA RID: 29898 RVA: 0x00102EB4 File Offset: 0x001010B4
		public MonoBehaviourPool PoolMaterial
		{
			get
			{
				return this._linker.UnsafeGet<MonoBehaviourPool>(4);
			}
		}

		// Token: 0x1700143D RID: 5181
		// (get) Token: 0x060074CB RID: 29899 RVA: 0x00102EC2 File Offset: 0x001010C2
		public TextMeshProUGUI TextRate
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(5);
			}
		}

		// Token: 0x1700143E RID: 5182
		// (get) Token: 0x060074CC RID: 29900 RVA: 0x00102ED0 File Offset: 0x001010D0
		public MonoBehaviourPool PoolPrice
		{
			get
			{
				return this._linker.UnsafeGet<MonoBehaviourPool>(6);
			}
		}

		// Token: 0x060074CD RID: 29901 RVA: 0x00102EDE File Offset: 0x001010DE
		private void Awake()
		{
			this.BtnClose.AddClickListener(new UnityAction(this.OnCloseClicked));
			this.BtnMorph.AddClickListener(new UnityAction(this.OnMorphClicked));
		}

		// Token: 0x060074CE RID: 29902 RVA: 0x00102F10 File Offset: 0x00101110
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this._viewData = (MetamorphMorphConfirmPopup.ViewData)initData;
			MetamorphDetailView.MorphPartData morphPartData = this._viewData.model.MorphData as MetamorphDetailView.MorphPartData;
			if (morphPartData != null)
			{
				this.TextMain.text = I2L.SafeGet("metamorph_confirm_text", null, null).Replace("{from}", morphPartData.FromPart.ToCard().LName()).Replace("{to}", morphPartData.ToPart.ToCard().LName());
			}
			else
			{
				MetamorphDetailView.MorphBodyData morphBodyData = this._viewData.model.MorphData as MetamorphDetailView.MorphBodyData;
				if (morphBodyData != null)
				{
					this.TextMain.text = I2L.SafeGet("metamorph_confirm_text", null, null).Replace("{from}", morphBodyData.FromClass.LName()).Replace("{to}", morphBodyData.ToClass.LName());
				}
			}
			int num = this._viewData.model.UseTicket ? 100 : this._viewData.model.MorphData.Rate;
			string newValue = this._viewData.model.MorphData.MaterialFailureRefundRate.ToString();
			this.TextRate.text = string.Format("{0}%", num);
			if (this._viewData.model.UseTicket)
			{
				this.TextInfo.text = I2L.SafeGet("metamorph_use_ticket_confirm_notice", null, null);
			}
			else
			{
				this.TextInfo.text = I2L.SafeGet("metamorph_confirm_notice", null, null).Replace("{rate}", newValue);
			}
			this.ShowMaterials();
			this.ShowPrice();
		}

		// Token: 0x060074CF RID: 29903 RVA: 0x001030AF File Offset: 0x001012AF
		private void OnMorphClicked()
		{
			base.HideAndDestroy();
			this._viewData.Complete(true);
		}

		// Token: 0x060074D0 RID: 29904 RVA: 0x001030C3 File Offset: 0x001012C3
		private void OnCloseClicked()
		{
			base.HideAndDestroy();
			this._viewData.Complete(false);
		}

		// Token: 0x060074D1 RID: 29905 RVA: 0x001030D8 File Offset: 0x001012D8
		private void ShowMaterials()
		{
			this.PoolMaterial.Clear();
			bool useTicket = this._viewData.model.UseTicket;
			MetamorphDetailView.IMorphData morphData = this._viewData.model.MorphData;
			if (useTicket)
			{
				new MorphMaterialView(this.PoolMaterial.Get<ComponentLinker>()).Setup(new ItemQuantity
				{
					itemId = morphData.MorphTicket,
					quantity = 1
				}, true);
				return;
			}
			foreach (string text in from id in morphData.RequiredMaterials.Keys
			orderby id
			select id)
			{
				new MorphMaterialView(this.PoolMaterial.Get<ComponentLinker>()).Setup(new ItemQuantity
				{
					itemId = text,
					quantity = morphData.RequiredMaterials[text]
				}, true);
			}
		}

		// Token: 0x060074D2 RID: 29906 RVA: 0x001031D8 File Offset: 0x001013D8
		private void ShowPrice()
		{
			this.PoolPrice.Clear();
			bool useTicket = this._viewData.model.UseTicket;
			MetamorphDetailView.IMorphData morphData = this._viewData.model.MorphData;
			foreach (string text in from id in morphData.RequiredCurrencies.Keys
			orderby id
			select id)
			{
				new MorphMaterialView(this.PoolPrice.Get<ComponentLinker>()).Setup(new ItemQuantity
				{
					itemId = text,
					quantity = (useTicket ? 0 : morphData.RequiredCurrencies[text])
				}, true);
			}
		}

		// Token: 0x04003122 RID: 12578
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04003123 RID: 12579
		private MetamorphMorphConfirmPopup.ViewData _viewData;

		// Token: 0x02000D1E RID: 3358
		public class ViewData
		{
			// Token: 0x060074D4 RID: 29908 RVA: 0x001032B0 File Offset: 0x001014B0
			public Task<bool> WaitForResult()
			{
				MetamorphMorphConfirmPopup.ViewData.<WaitForResult>d__3 <WaitForResult>d__;
				<WaitForResult>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
				<WaitForResult>d__.<>4__this = this;
				<WaitForResult>d__.<>1__state = -1;
				<WaitForResult>d__.<>t__builder.Start<MetamorphMorphConfirmPopup.ViewData.<WaitForResult>d__3>(ref <WaitForResult>d__);
				return <WaitForResult>d__.<>t__builder.Task;
			}

			// Token: 0x060074D5 RID: 29909 RVA: 0x001032F3 File Offset: 0x001014F3
			public void Complete(bool result)
			{
				this.isCompleted = true;
				this.isAcceptance = result;
			}

			// Token: 0x04003124 RID: 12580
			public MetamorphDetailView.Model model;

			// Token: 0x04003125 RID: 12581
			private bool isCompleted;

			// Token: 0x04003126 RID: 12582
			private bool isAcceptance;
		}
	}
}
