using System;
using AxieCore.Singleton;
using EasyButtons;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020011E4 RID: 4580
	public class ImageLoader : MonoBehaviour
	{
		// Token: 0x0600881A RID: 34842 RVA: 0x0013CB5D File Offset: 0x0013AD5D
		private void OnValidate()
		{
			if (this.image == null)
			{
				this.image = base.GetComponentInChildren<Image>();
			}
		}

		// Token: 0x0600881B RID: 34843 RVA: 0x0013CB79 File Offset: 0x0013AD79
		private void Awake()
		{
			this.Load();
		}

		// Token: 0x0600881C RID: 34844 RVA: 0x0013CB81 File Offset: 0x0013AD81
		[Button]
		private void Load()
		{
			if (this.imagePath.IsNullOrEmpty())
			{
				return;
			}
			UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(this.imagePath, delegate(string _, Sprite spr)
			{
				this.image.SafeSprite(spr);
			}, null);
		}

		// Token: 0x04004079 RID: 16505
		public string imagePath;

		// Token: 0x0400407A RID: 16506
		public Image image;
	}
}
