using System;
using Axie;
using AxieCore.Singleton;
using UnityEngine;
using UnityEngine.UI;

namespace Home.HomePvE
{
	// Token: 0x02000185 RID: 389
	public class ChimeraAvatar : MonoBehaviour, IChimeraView
	{
		// Token: 0x06000A26 RID: 2598 RVA: 0x0001CEF0 File Offset: 0x0001B0F0
		private void OnValidate()
		{
			if (this.rawImage == null)
			{
				this.rawImage = base.GetComponentInChildren<Image>();
			}
			if (this.tooltipSource == null && this.rawImage != null)
			{
				this.tooltipSource = base.gameObject.AddComponent<TooltipSource>();
			}
			if (this.tooltipSource != null)
			{
				this.tooltipSource.type = TooltipType.Chimera;
			}
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06000A27 RID: 2599 RVA: 0x0001CF62 File Offset: 0x0001B162
		public ChimeraInfo Chimera
		{
			get
			{
				return this._chimera;
			}
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x0001CF6A File Offset: 0x0001B16A
		public void Setup(ChimeraInfo chimera)
		{
			this._chimera = chimera;
			if (this._chimera == null)
			{
				this.rawImage.sprite = null;
				return;
			}
			UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(this._chimera.avatar, delegate(string s, Sprite sprite)
			{
				this.rawImage.SafeSprite(sprite);
			}, null);
		}

		// Token: 0x0400061E RID: 1566
		public Image rawImage;

		// Token: 0x0400061F RID: 1567
		public TooltipSource tooltipSource;

		// Token: 0x04000620 RID: 1568
		private ChimeraInfo _chimera;
	}
}
