using System;
using Newtonsoft.Json;
using UnityEngine;

namespace Axie.Tutorial
{
	// Token: 0x02001284 RID: 4740
	[Serializable]
	public class Ribbon
	{
		// Token: 0x170017EC RID: 6124
		// (get) Token: 0x06008B98 RID: 35736 RVA: 0x00148C43 File Offset: 0x00146E43
		public string textI2
		{
			get
			{
				return Utils.FormatWithUserInfo(I2L.SafeGet("Tutorial/" + this.text, this.text, Application.isMobilePlatform ? "mobile" : null));
			}
		}

		// Token: 0x170017ED RID: 6125
		// (get) Token: 0x06008B99 RID: 35737 RVA: 0x00148C74 File Offset: 0x00146E74
		public string avatarUrl
		{
			get
			{
				return "tutorial/" + this.avatar + ".png";
			}
		}

		// Token: 0x04004288 RID: 17032
		public float y;

		// Token: 0x04004289 RID: 17033
		[JsonProperty]
		private string text;

		// Token: 0x0400428A RID: 17034
		public float hideAfter = -1f;

		// Token: 0x0400428B RID: 17035
		[JsonProperty]
		private string avatar;

		// Token: 0x0400428C RID: 17036
		public bool hasBg;
	}
}
