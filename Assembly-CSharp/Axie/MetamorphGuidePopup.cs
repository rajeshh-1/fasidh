using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Core;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000D16 RID: 3350
	public class MetamorphGuidePopup : BaseUIView
	{
		// Token: 0x17001424 RID: 5156
		// (get) Token: 0x06007499 RID: 29849 RVA: 0x001025CE File Offset: 0x001007CE
		public Button BtnClose
		{
			get
			{
				return this._linker.UnsafeGet<Button>(0);
			}
		}

		// Token: 0x17001425 RID: 5157
		// (get) Token: 0x0600749A RID: 29850 RVA: 0x001025DC File Offset: 0x001007DC
		public RectTransform TfLoading
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(1);
			}
		}

		// Token: 0x17001426 RID: 5158
		// (get) Token: 0x0600749B RID: 29851 RVA: 0x001025EA File Offset: 0x001007EA
		public CanvasGroup CanvasGroupContent
		{
			get
			{
				return this._linker.UnsafeGet<CanvasGroup>(2);
			}
		}

		// Token: 0x17001427 RID: 5159
		// (get) Token: 0x0600749C RID: 29852 RVA: 0x001025F8 File Offset: 0x001007F8
		public Image Img1
		{
			get
			{
				return this._linker.UnsafeGet<Image>(3);
			}
		}

		// Token: 0x17001428 RID: 5160
		// (get) Token: 0x0600749D RID: 29853 RVA: 0x00102606 File Offset: 0x00100806
		public Image Img2
		{
			get
			{
				return this._linker.UnsafeGet<Image>(4);
			}
		}

		// Token: 0x17001429 RID: 5161
		// (get) Token: 0x0600749E RID: 29854 RVA: 0x00102614 File Offset: 0x00100814
		public Image Img3
		{
			get
			{
				return this._linker.UnsafeGet<Image>(5);
			}
		}

		// Token: 0x1700142A RID: 5162
		// (get) Token: 0x0600749F RID: 29855 RVA: 0x00102622 File Offset: 0x00100822
		public Image Img4
		{
			get
			{
				return this._linker.UnsafeGet<Image>(6);
			}
		}

		// Token: 0x1700142B RID: 5163
		// (get) Token: 0x060074A0 RID: 29856 RVA: 0x00102630 File Offset: 0x00100830
		public Image Img5
		{
			get
			{
				return this._linker.UnsafeGet<Image>(7);
			}
		}

		// Token: 0x060074A1 RID: 29857 RVA: 0x0010263E File Offset: 0x0010083E
		private void Awake()
		{
			this.BtnClose.AddClickListener(new UnityAction(base.HideAndDestroy));
		}

		// Token: 0x060074A2 RID: 29858 RVA: 0x00102658 File Offset: 0x00100858
		protected override void OnBeforeShow(object initData)
		{
			MetamorphGuidePopup.<OnBeforeShow>d__19 <OnBeforeShow>d__;
			<OnBeforeShow>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnBeforeShow>d__.<>4__this = this;
			<OnBeforeShow>d__.initData = initData;
			<OnBeforeShow>d__.<>1__state = -1;
			<OnBeforeShow>d__.<>t__builder.Start<MetamorphGuidePopup.<OnBeforeShow>d__19>(ref <OnBeforeShow>d__);
		}

		// Token: 0x060074A3 RID: 29859 RVA: 0x00102698 File Offset: 0x00100898
		private Task PreloadSprites(params string[] addresses)
		{
			MetamorphGuidePopup.<PreloadSprites>d__20 <PreloadSprites>d__;
			<PreloadSprites>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<PreloadSprites>d__.addresses = addresses;
			<PreloadSprites>d__.<>1__state = -1;
			<PreloadSprites>d__.<>t__builder.Start<MetamorphGuidePopup.<PreloadSprites>d__20>(ref <PreloadSprites>d__);
			return <PreloadSprites>d__.<>t__builder.Task;
		}

		// Token: 0x060074A4 RID: 29860 RVA: 0x001026DB File Offset: 0x001008DB
		private void ShowLoading(bool isShow)
		{
			this.CanvasGroupContent.alpha = (float)(isShow ? 0 : 1);
			this.CanvasGroupContent.interactable = false;
			this.TfLoading.gameObject.SetActive(isShow);
		}

		// Token: 0x060074A5 RID: 29861 RVA: 0x00102710 File Offset: 0x00100910
		private void Update()
		{
			if (!this.TfLoading.gameObject.activeSelf)
			{
				return;
			}
			Vector3 eulerAngles = this.TfLoading.eulerAngles;
			eulerAngles.z += -180f * Time.deltaTime;
			this.TfLoading.eulerAngles = eulerAngles;
		}

		// Token: 0x0400310D RID: 12557
		private const float kLoadingRotateSpeed = -180f;

		// Token: 0x0400310E RID: 12558
		[SerializeField]
		private ComponentLinker _linker;
	}
}
