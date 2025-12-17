using System;
using AxieCore.Singleton;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000919 RID: 2329
	public class ClassCheckbox : MyToggle
	{
		// Token: 0x06006183 RID: 24963 RVA: 0x000BEAC4 File Offset: 0x000BCCC4
		public void Setup(AxieClass theAxieClass, bool isTurnOn)
		{
			this.Class = theAxieClass;
			this.classImg.SafeSprite(UnitySingleton<MasterAssetDB>.instance.GetSprite(string.Format("class/{0}.png", theAxieClass)));
			string text = (theAxieClass != AxieClass.None) ? I2L.SafeGet("class_" + theAxieClass.ToString().ToLower(), "class_" + theAxieClass.ToString().ToLower(), null) : I2L.neutral;
			this.classTxt.SafeText(text);
			base.isOn = isTurnOn;
			this.OnValidate();
		}

		// Token: 0x0400224A RID: 8778
		[SerializeField]
		private Image classImg;

		// Token: 0x0400224B RID: 8779
		public TextMeshProUGUI classTxt;

		// Token: 0x0400224C RID: 8780
		public AxieClass Class;
	}
}
