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
	// Token: 0x02000D24 RID: 3364
	public class MetamorphRevertConfirmPopup : BaseUIView
	{
		// Token: 0x1700144D RID: 5197
		// (get) Token: 0x060074FC RID: 29948 RVA: 0x00103895 File Offset: 0x00101A95
		public Button BtnClose
		{
			get
			{
				return this._linker.UnsafeGet<Button>(0);
			}
		}

		// Token: 0x1700144E RID: 5198
		// (get) Token: 0x060074FD RID: 29949 RVA: 0x001038A3 File Offset: 0x00101AA3
		public TextMeshProUGUI TextContent
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(1);
			}
		}

		// Token: 0x1700144F RID: 5199
		// (get) Token: 0x060074FE RID: 29950 RVA: 0x001038B1 File Offset: 0x00101AB1
		public Button BtnConfirm
		{
			get
			{
				return this._linker.UnsafeGet<Button>(2);
			}
		}

		// Token: 0x17001450 RID: 5200
		// (get) Token: 0x060074FF RID: 29951 RVA: 0x001038BF File Offset: 0x00101ABF
		public MonoBehaviourPool PoolPrice
		{
			get
			{
				return this._linker.UnsafeGet<MonoBehaviourPool>(3);
			}
		}

		// Token: 0x06007500 RID: 29952 RVA: 0x001038CD File Offset: 0x00101ACD
		private void Awake()
		{
			this.BtnClose.AddClickListener(new UnityAction(this.OnCloseClicked));
			this.BtnConfirm.AddClickListener(new UnityAction(this.OnRevertClicked));
		}

		// Token: 0x06007501 RID: 29953 RVA: 0x00103900 File Offset: 0x00101B00
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this._viewData = (MetamorphRevertConfirmPopup.ViewData)initData;
			MetamorphDetailView.MorphPartData morphPartData = this._viewData.model.MorphData as MetamorphDetailView.MorphPartData;
			if (morphPartData != null)
			{
				this.TextContent.text = I2L.SafeGet("metamorph_revert_text", null, null).Replace("{from}", morphPartData.FromPart.ToCard().LName()).Replace("{to}", morphPartData.ToPart.ToCard().LName());
			}
			else
			{
				MetamorphDetailView.MorphBodyData morphBodyData = this._viewData.model.MorphData as MetamorphDetailView.MorphBodyData;
				if (morphBodyData != null)
				{
					this.TextContent.text = I2L.SafeGet("metamorph_revert_text", null, null).Replace("{from}", morphBodyData.FromClass.LName()).Replace("{to}", morphBodyData.ToClass.LName());
				}
			}
			this.ShowPrice();
		}

		// Token: 0x06007502 RID: 29954 RVA: 0x001039E6 File Offset: 0x00101BE6
		private void OnCloseClicked()
		{
			base.HideAndDestroy();
			this._viewData.Complete(false);
		}

		// Token: 0x06007503 RID: 29955 RVA: 0x001039FA File Offset: 0x00101BFA
		private void OnRevertClicked()
		{
			base.HideAndDestroy();
			this._viewData.Complete(true);
		}

		// Token: 0x06007504 RID: 29956 RVA: 0x00103A10 File Offset: 0x00101C10
		private void ShowPrice()
		{
			this.PoolPrice.Clear();
			MetamorphDetailView.IMorphData morphData = this._viewData.model.MorphData;
			foreach (string text in from id in morphData.RequiredCurrencies.Keys
			orderby id
			select id)
			{
				new MorphMaterialView(this.PoolPrice.Get<ComponentLinker>()).Setup(new ItemQuantity
				{
					itemId = text,
					quantity = morphData.RequiredCurrencies[text]
				}, true);
			}
		}

		// Token: 0x04003135 RID: 12597
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04003136 RID: 12598
		private MetamorphRevertConfirmPopup.ViewData _viewData;

		// Token: 0x02000D25 RID: 3365
		public class ViewData
		{
			// Token: 0x06007506 RID: 29958 RVA: 0x00103AD0 File Offset: 0x00101CD0
			public Task<bool> WaitForResult()
			{
				MetamorphRevertConfirmPopup.ViewData.<WaitForResult>d__3 <WaitForResult>d__;
				<WaitForResult>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
				<WaitForResult>d__.<>4__this = this;
				<WaitForResult>d__.<>1__state = -1;
				<WaitForResult>d__.<>t__builder.Start<MetamorphRevertConfirmPopup.ViewData.<WaitForResult>d__3>(ref <WaitForResult>d__);
				return <WaitForResult>d__.<>t__builder.Task;
			}

			// Token: 0x06007507 RID: 29959 RVA: 0x00103B13 File Offset: 0x00101D13
			public void Complete(bool result)
			{
				this.isCompleted = true;
				this.isAcceptance = result;
			}

			// Token: 0x04003137 RID: 12599
			public MetamorphDetailView.Model model;

			// Token: 0x04003138 RID: 12600
			private bool isCompleted;

			// Token: 0x04003139 RID: 12601
			private bool isAcceptance;
		}
	}
}
