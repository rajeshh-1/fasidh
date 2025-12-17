using System;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;

namespace Axie.Tutorial
{
	// Token: 0x02001289 RID: 4745
	[Serializable]
	public class SizeableText : Sizeable
	{
		// Token: 0x170017EE RID: 6126
		// (get) Token: 0x06008B9F RID: 35743 RVA: 0x00148CE2 File Offset: 0x00146EE2
		public string textI2
		{
			get
			{
				return Utils.FormatWithUserInfo(I2L.SafeGet("Tutorial/" + this.text, this.text, Application.isMobilePlatform ? "mobile" : null));
			}
		}

		// Token: 0x04004297 RID: 17047
		[JsonProperty]
		private string text;

		// Token: 0x04004298 RID: 17048
		public float hideAfter = -1f;

		// Token: 0x04004299 RID: 17049
		public TextAlignmentOptions alignment = TextAlignmentOptions.Center;
	}
}
