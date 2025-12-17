using System;
using AxieCore.Singleton;
using DG.Tweening;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000FF6 RID: 4086
	public class StickerView : MonoBehaviour
	{
		// Token: 0x06007FBE RID: 32702 RVA: 0x0011FD20 File Offset: 0x0011DF20
		public void Setup(StickerInfo theSticker)
		{
			this.sticker = theSticker;
			if (this.sticker.prefab.IsOk())
			{
				this.image.SafeAlpha(0f);
				string prefabAddress = this.sticker.prefab;
				UnitySingleton<MasterAssetDB>.instance.LoadAsync<GameObject>(prefabAddress, delegate(string address, GameObject prefab)
				{
					if (this.sticker.prefab != prefabAddress)
					{
						return;
					}
					if (prefab != null)
					{
						this.animated = UnityEngine.Object.Instantiate<GameObject>(prefab, this.image.transform.parent);
						this.animated.transform.localScale = this.image.transform.localScale * 0.8f;
						SkeletonGraphic componentInChildren = this.animated.GetComponentInChildren<SkeletonGraphic>();
						if (componentInChildren != null)
						{
							componentInChildren.allowMultipleCanvasRenderers = true;
							return;
						}
					}
					else
					{
						this.LoadSprite(this.sticker.image, this.image);
					}
				}, null);
				return;
			}
			this.LoadSprite(this.sticker.image, this.image);
		}

		// Token: 0x06007FBF RID: 32703 RVA: 0x0011FDA9 File Offset: 0x0011DFA9
		public void Release()
		{
			if (this.animated != null)
			{
				UnityEngine.Object.Destroy(this.animated);
				return;
			}
			this.image.SafeAlpha(0f);
		}

		// Token: 0x06007FC0 RID: 32704 RVA: 0x0011FDD8 File Offset: 0x0011DFD8
		private void LoadSprite(string path, Image imgSticker)
		{
			UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(path, delegate(string _, Sprite sprite)
			{
				if (imgSticker != null && sprite != null)
				{
					imgSticker.sprite = sprite;
					imgSticker.color = new Color(1f, 1f, 1f, 0f);
					imgSticker.DOFade(1f, 0.2f);
					AspectRatioFitter component = imgSticker.GetComponent<AspectRatioFitter>();
					if (component != null)
					{
						component.aspectRatio = sprite.rect.width / sprite.rect.height;
					}
				}
				imgSticker.SafeAlpha((float)((sprite != null) ? 1 : 0));
			}, null);
		}

		// Token: 0x06007FC1 RID: 32705 RVA: 0x0011FE0A File Offset: 0x0011E00A
		public void OnClick()
		{
			Action<string> action = this.onClick;
			if (action == null)
			{
				return;
			}
			StickerInfo stickerInfo = this.sticker;
			action((stickerInfo != null) ? stickerInfo.image : null);
		}

		// Token: 0x040039B6 RID: 14774
		public Image image;

		// Token: 0x040039B7 RID: 14775
		private GameObject animated;

		// Token: 0x040039B8 RID: 14776
		private StickerInfo sticker;

		// Token: 0x040039B9 RID: 14777
		public Action<string> onClick;
	}
}
