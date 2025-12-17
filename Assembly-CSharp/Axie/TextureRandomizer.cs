using System;
using System.Collections.Generic;
using AxieCore.Singleton;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using EasyButtons;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000FEB RID: 4075
	public class TextureRandomizer : MonoBehaviour
	{
		// Token: 0x06007F8D RID: 32653 RVA: 0x0011F349 File Offset: 0x0011D549
		private void OnValidate()
		{
			if (this.targetImage == null)
			{
				this.targetImage = base.GetComponent<RawImage>();
			}
			if (this.ratioFitter == null)
			{
				this.ratioFitter = base.GetComponent<AspectRatioFitter>();
			}
		}

		// Token: 0x06007F8E RID: 32654 RVA: 0x0011F37F File Offset: 0x0011D57F
		private void Awake()
		{
			if (this.randomOnStart)
			{
				this.Random();
			}
		}

		// Token: 0x06007F8F RID: 32655 RVA: 0x0011F390 File Offset: 0x0011D590
		[Button]
		public void Random()
		{
			if (this.addresses.Count <= 0)
			{
				return;
			}
			int index = UnityEngine.Random.Range(0, this.addresses.Count);
			string address = this.addresses[index];
			UnitySingleton<MasterAssetDB>.instance.LoadAsync<Sprite>(address, delegate(string s, Sprite sprite)
			{
				this.Show(sprite);
			}, null);
		}

		// Token: 0x06007F90 RID: 32656 RVA: 0x0011F3E4 File Offset: 0x0011D5E4
		private void Show(Sprite spr)
		{
			this.fadeRadioFitter.aspectRatio = this.ratioFitter.aspectRatio;
			this.fadeImage.SafeTexture(this.targetImage.texture);
			this.fadeImage.SafeEnable(true);
			this.ratioFitter.aspectRatio = (float)spr.texture.width / (float)spr.texture.height;
			this.targetImage.SafeColor(new Color(1f, 1f, 1f, 0f));
			this.targetImage.SafeTexture(spr.texture);
			this.targetImage.DOFade(1f, this.fadeDuration).OnComplete(delegate
			{
				this.fadeImage.SafeEnable(false);
			});
		}

		// Token: 0x04003994 RID: 14740
		[Header("Main image")]
		public RawImage targetImage;

		// Token: 0x04003995 RID: 14741
		public AspectRatioFitter ratioFitter;

		// Token: 0x04003996 RID: 14742
		[Header("Fade Image")]
		public RawImage fadeImage;

		// Token: 0x04003997 RID: 14743
		public AspectRatioFitter fadeRadioFitter;

		// Token: 0x04003998 RID: 14744
		public List<string> addresses = new List<string>();

		// Token: 0x04003999 RID: 14745
		public bool randomOnStart = true;

		// Token: 0x0400399A RID: 14746
		public float fadeDuration = 0.5f;
	}
}
