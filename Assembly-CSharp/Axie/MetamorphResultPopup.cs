using System;
using AxieCore.Singleton;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000D22 RID: 3362
	public class MetamorphResultPopup : BaseUIView
	{
		// Token: 0x17001449 RID: 5193
		// (get) Token: 0x060074F0 RID: 29936 RVA: 0x0010366C File Offset: 0x0010186C
		public Image ImgBanner
		{
			get
			{
				return this._linker.UnsafeGet<Image>(0);
			}
		}

		// Token: 0x1700144A RID: 5194
		// (get) Token: 0x060074F1 RID: 29937 RVA: 0x0010367A File Offset: 0x0010187A
		public TextMeshProUGUI TextInfo
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(1);
			}
		}

		// Token: 0x1700144B RID: 5195
		// (get) Token: 0x060074F2 RID: 29938 RVA: 0x00103688 File Offset: 0x00101888
		public SpineRenderer Spine
		{
			get
			{
				return this._linker.UnsafeGet<SpineRenderer>(2);
			}
		}

		// Token: 0x1700144C RID: 5196
		// (get) Token: 0x060074F3 RID: 29939 RVA: 0x00103696 File Offset: 0x00101896
		public Button ButtonClose
		{
			get
			{
				return this._linker.UnsafeGet<Button>(3);
			}
		}

		// Token: 0x060074F4 RID: 29940 RVA: 0x001036A4 File Offset: 0x001018A4
		private void Awake()
		{
			this.ButtonClose.AddClickListener(new UnityAction(this.OnCloseClicked));
		}

		// Token: 0x060074F5 RID: 29941 RVA: 0x001036C0 File Offset: 0x001018C0
		private void OnCloseClicked()
		{
			base.HideAndDestroy();
			if (!this._viewData.result.success)
			{
				UnitySingleton<UIManager>.instance.Show("Metamorph/MetamorphMaterialRedemption", LayerType.Popup, ViewTransitionType.Active, null, new MetamorphMaterialRedemptionPopup.ViewData
				{
					model = this._viewData.model,
					result = this._viewData.result
				}, LayerQueueType.Normal, "", 0.8f, false, null);
			}
		}

		// Token: 0x060074F6 RID: 29942 RVA: 0x0010372C File Offset: 0x0010192C
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this._viewData = (MetamorphResultPopup.ViewData)initData;
			if (!this._viewData.result.success)
			{
				this.ShowMorphFailed();
				return;
			}
			if (this._viewData.result.isMorph)
			{
				this.ShowMorphSuccess();
				return;
			}
			this.ShowRevertSuccess();
		}

		// Token: 0x060074F7 RID: 29943 RVA: 0x00103784 File Offset: 0x00101984
		private void ShowMorphSuccess()
		{
			this.ImgBanner.sprite = Locators.AssetDB.Get<Sprite>("icons/banner_success");
			this.TextInfo.text = I2L.SafeGet("metamorph_morph_success_desc", null, null);
			this.Spine.RenderAsync(this._viewData.model.Axie);
		}

		// Token: 0x060074F8 RID: 29944 RVA: 0x001037E0 File Offset: 0x001019E0
		private void ShowRevertSuccess()
		{
			this.ImgBanner.sprite = Locators.AssetDB.Get<Sprite>("icons/banner_success");
			this.TextInfo.text = I2L.SafeGet("metamorph_revert_success_desc", null, null);
			this.Spine.RenderAsync(this._viewData.model.Axie);
		}

		// Token: 0x060074F9 RID: 29945 RVA: 0x0010383C File Offset: 0x00101A3C
		private void ShowMorphFailed()
		{
			this.ImgBanner.sprite = Locators.AssetDB.Get<Sprite>("icons/banner_failed");
			this.TextInfo.text = I2L.SafeGet("metamorph_morph_failed_desc", null, null);
			this.Spine.RenderAsync(this._viewData.model.Axie);
		}

		// Token: 0x04003131 RID: 12593
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04003132 RID: 12594
		private MetamorphResultPopup.ViewData _viewData;

		// Token: 0x02000D23 RID: 3363
		public class ViewData
		{
			// Token: 0x04003133 RID: 12595
			public MetamorphDetailView.Model model;

			// Token: 0x04003134 RID: 12596
			public GameAPIService.BaseMorphResponse result;
		}
	}
}
