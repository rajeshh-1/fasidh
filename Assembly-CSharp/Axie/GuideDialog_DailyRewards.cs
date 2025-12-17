using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using AxieCore.Singleton;
using Core;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000AD3 RID: 2771
	public class GuideDialog_DailyRewards : BaseUIView
	{
		// Token: 0x170011B8 RID: 4536
		// (get) Token: 0x0600681C RID: 26652 RVA: 0x000D69E1 File Offset: 0x000D4BE1
		public GuideDialog_DailyRewards.LinkerView View
		{
			get
			{
				if (this._view == null)
				{
					this._view = new GuideDialog_DailyRewards.LinkerView(this._linker);
				}
				return this._view;
			}
		}

		// Token: 0x0600681D RID: 26653 RVA: 0x000D6A04 File Offset: 0x000D4C04
		public static void ShowPopup()
		{
			UnitySingleton<UIManager>.instance.Show("Guide/GuideDialog_DailyRewards", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x0600681E RID: 26654 RVA: 0x000D6A34 File Offset: 0x000D4C34
		protected override void OnBeforeShow(object initData)
		{
			GuideDialog_DailyRewards.<OnBeforeShow>d__7 <OnBeforeShow>d__;
			<OnBeforeShow>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnBeforeShow>d__.<>4__this = this;
			<OnBeforeShow>d__.<>1__state = -1;
			<OnBeforeShow>d__.<>t__builder.Start<GuideDialog_DailyRewards.<OnBeforeShow>d__7>(ref <OnBeforeShow>d__);
		}

		// Token: 0x0600681F RID: 26655 RVA: 0x000D6A6C File Offset: 0x000D4C6C
		private void ShowLoading(bool isShow)
		{
			this.View.CanvasGroupContent.alpha = (float)(isShow ? 0 : 1);
			this.View.CanvasGroupContent.interactable = false;
			this.View.TfLoading.gameObject.SetActive(isShow);
		}

		// Token: 0x06006820 RID: 26656 RVA: 0x000D6AB8 File Offset: 0x000D4CB8
		private Task PreloadSprites(params string[] addresses)
		{
			GuideDialog_DailyRewards.<PreloadSprites>d__9 <PreloadSprites>d__;
			<PreloadSprites>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<PreloadSprites>d__.addresses = addresses;
			<PreloadSprites>d__.<>1__state = -1;
			<PreloadSprites>d__.<>t__builder.Start<GuideDialog_DailyRewards.<PreloadSprites>d__9>(ref <PreloadSprites>d__);
			return <PreloadSprites>d__.<>t__builder.Task;
		}

		// Token: 0x06006821 RID: 26657 RVA: 0x000D6AFC File Offset: 0x000D4CFC
		private void Update()
		{
			if (!this.View.TfLoading.gameObject.activeSelf)
			{
				return;
			}
			Vector3 eulerAngles = this.View.TfLoading.eulerAngles;
			eulerAngles.z += -180f * Time.deltaTime;
			this.View.TfLoading.eulerAngles = eulerAngles;
		}

		// Token: 0x0400293D RID: 10557
		private GuideDialog_DailyRewards.LinkerView _view;

		// Token: 0x0400293E RID: 10558
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x0400293F RID: 10559
		private const float kLoadingRotateSpeed = -180f;

		// Token: 0x02000AD4 RID: 2772
		[Serializable]
		public class LinkerView
		{
			// Token: 0x06006823 RID: 26659 RVA: 0x000D6B59 File Offset: 0x000D4D59
			public LinkerView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x170011B9 RID: 4537
			// (get) Token: 0x06006824 RID: 26660 RVA: 0x000D6B68 File Offset: 0x000D4D68
			public Button BtnClose
			{
				get
				{
					return this._linker.UnsafeGet<Button>(0);
				}
			}

			// Token: 0x170011BA RID: 4538
			// (get) Token: 0x06006825 RID: 26661 RVA: 0x000D6B76 File Offset: 0x000D4D76
			public RectTransform TfLoading
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(1);
				}
			}

			// Token: 0x170011BB RID: 4539
			// (get) Token: 0x06006826 RID: 26662 RVA: 0x000D6B84 File Offset: 0x000D4D84
			public CanvasGroup CanvasGroupContent
			{
				get
				{
					return this._linker.UnsafeGet<CanvasGroup>(2);
				}
			}

			// Token: 0x170011BC RID: 4540
			// (get) Token: 0x06006827 RID: 26663 RVA: 0x000D6B92 File Offset: 0x000D4D92
			public Image Img21
			{
				get
				{
					return this._linker.UnsafeGet<Image>(3);
				}
			}

			// Token: 0x170011BD RID: 4541
			// (get) Token: 0x06006828 RID: 26664 RVA: 0x000D6BA0 File Offset: 0x000D4DA0
			public Image Img22
			{
				get
				{
					return this._linker.UnsafeGet<Image>(4);
				}
			}

			// Token: 0x170011BE RID: 4542
			// (get) Token: 0x06006829 RID: 26665 RVA: 0x000D6BAE File Offset: 0x000D4DAE
			public Image Img23
			{
				get
				{
					return this._linker.UnsafeGet<Image>(5);
				}
			}

			// Token: 0x170011BF RID: 4543
			// (get) Token: 0x0600682A RID: 26666 RVA: 0x000D6BBC File Offset: 0x000D4DBC
			public Image Img31
			{
				get
				{
					return this._linker.UnsafeGet<Image>(6);
				}
			}

			// Token: 0x170011C0 RID: 4544
			// (get) Token: 0x0600682B RID: 26667 RVA: 0x000D6BCA File Offset: 0x000D4DCA
			public Image Img51
			{
				get
				{
					return this._linker.UnsafeGet<Image>(7);
				}
			}

			// Token: 0x170011C1 RID: 4545
			// (get) Token: 0x0600682C RID: 26668 RVA: 0x000D6BD8 File Offset: 0x000D4DD8
			public Image Img52
			{
				get
				{
					return this._linker.UnsafeGet<Image>(8);
				}
			}

			// Token: 0x170011C2 RID: 4546
			// (get) Token: 0x0600682D RID: 26669 RVA: 0x000D6BE6 File Offset: 0x000D4DE6
			public Image Img53
			{
				get
				{
					return this._linker.UnsafeGet<Image>(9);
				}
			}

			// Token: 0x04002940 RID: 10560
			private ComponentLinker _linker;
		}
	}
}
