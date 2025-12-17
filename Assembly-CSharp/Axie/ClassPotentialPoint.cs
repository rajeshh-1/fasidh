using System;
using System.Collections.Generic;
using AxieCore.Singleton;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000AE7 RID: 2791
	public class ClassPotentialPoint : MonoBehaviour
	{
		// Token: 0x0600686F RID: 26735 RVA: 0x000D7CEC File Offset: 0x000D5EEC
		public void Setup(AxieClass class0, int number0)
		{
			this.@class = class0;
			this.number = number0;
			this.classSprite = UnitySingleton<MasterAssetDB>.instance.GetSprite(string.Format("class/{0}.png", this.@class));
			this.text.SafeText(number0);
			this.SetupStack(number0);
		}

		// Token: 0x06006870 RID: 26736 RVA: 0x000D7D44 File Offset: 0x000D5F44
		private void SetupStack(int stackCount)
		{
			this.stackImage.SafeActive(this.disableStack);
			if (this.disableStack)
			{
				this.stackImage.sprite = this.classSprite;
				foreach (Image mono in this.listStackImage)
				{
					mono.SafeActive(false);
				}
				return;
			}
			int i = 0;
			int num = Mathf.Max(1, stackCount);
			while (i < num)
			{
				Image image;
				if (i < this.listStackImage.Count)
				{
					image = this.listStackImage[i];
				}
				else
				{
					image = UnityEngine.Object.Instantiate<Image>(this.stackImage, this.stackImage.transform.parent);
					this.listStackImage.Add(image);
				}
				image.SafeActive(true);
				image.sprite = this.classSprite;
				i++;
			}
			while (i < this.listStackImage.Count)
			{
				this.listStackImage[i].SafeActive(false);
				i++;
			}
		}

		// Token: 0x04002986 RID: 10630
		public TextMeshProUGUI text;

		// Token: 0x04002987 RID: 10631
		public AxieClass @class;

		// Token: 0x04002988 RID: 10632
		public int number;

		// Token: 0x04002989 RID: 10633
		private Sprite classSprite;

		// Token: 0x0400298A RID: 10634
		[SerializeField]
		private Image stackImage;

		// Token: 0x0400298B RID: 10635
		private List<Image> listStackImage = new List<Image>();

		// Token: 0x0400298C RID: 10636
		[SerializeField]
		public bool disableStack;
	}
}
