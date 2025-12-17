using System;
using AxieCore.Singleton;
using Core;
using EasyButtons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000855 RID: 2133
	public class PartTypeView : MonoBehaviour
	{
		// Token: 0x06005D91 RID: 23953 RVA: 0x000B18A4 File Offset: 0x000AFAA4
		[Button]
		public void Setup(AxieClass axieClass, PartType partType)
		{
			if (this.partIcon != null && axieClass != AxieClass.None && partType != PartType.None)
			{
				this.partIcon.sprite = UnitySingleton<MasterAssetDB>.instance.GetSprite(string.Format("part/{0}_{1}.png", PartLevel.Golden, partType));
			}
			if (this.partIconBorder != null && partType != PartType.None)
			{
				this.partIconBorder.sprite = UnitySingleton<MasterAssetDB>.instance.GetSprite(string.Format("part-border/{0}.png", partType));
			}
			this.tmpTypeName.SafeText(I2L.SafeGet(string.Format("part.{0}", partType), null, null));
		}

		// Token: 0x06005D92 RID: 23954 RVA: 0x000B194C File Offset: 0x000AFB4C
		[Button]
		private void SetupOffline(PartType partType)
		{
			if (partType == PartType.None)
			{
				return;
			}
			TMP_Localized tmp_Localized = this.tmpTypeName.SafeGetComponent<TMP_Localized>();
			if (tmp_Localized)
			{
				tmp_Localized.SetKey("part.{partType}");
			}
			ImageLoader imageLoader = this.partIcon.SafeGetComponent<ImageLoader>();
			if (imageLoader)
			{
				imageLoader.imagePath = string.Format("part/{0}_{1}.png", PartLevel.Golden, partType);
			}
			ImageLoader imageLoader2 = this.partIconBorder.SafeGetComponent<ImageLoader>();
			if (imageLoader2)
			{
				imageLoader2.imagePath = string.Format("part-border/{0}.png", partType);
			}
		}

		// Token: 0x04001E90 RID: 7824
		public Image partIcon;

		// Token: 0x04001E91 RID: 7825
		public Image partIconBorder;

		// Token: 0x04001E92 RID: 7826
		public TextMeshProUGUI tmpTypeName;
	}
}
