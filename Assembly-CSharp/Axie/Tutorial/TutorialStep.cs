using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

namespace Axie.Tutorial
{
	// Token: 0x0200127E RID: 4734
	[Serializable]
	public class TutorialStep
	{
		// Token: 0x170017E9 RID: 6121
		// (get) Token: 0x06008B8E RID: 35726 RVA: 0x00148AD3 File Offset: 0x00146CD3
		[JsonIgnore]
		public string tip2L
		{
			get
			{
				return Utils.FormatWithUserInfo(I2L.SafeGet(this.tipTitle, null, TutorialStep.px));
			}
		}

		// Token: 0x170017EA RID: 6122
		// (get) Token: 0x06008B8F RID: 35727 RVA: 0x00148AEB File Offset: 0x00146CEB
		[JsonIgnore]
		public List<string> tips2L
		{
			get
			{
				return (from x in this.tips
				select Utils.FormatWithUserInfo(I2L.SafeGet("Tutorial/" + x, null, TutorialStep.px))).ToList<string>();
			}
		}

		// Token: 0x170017EB RID: 6123
		// (get) Token: 0x06008B90 RID: 35728 RVA: 0x00148B1C File Offset: 0x00146D1C
		private static string px
		{
			get
			{
				if (!Application.isMobilePlatform)
				{
					return null;
				}
				return "mobile";
			}
		}

		// Token: 0x04004258 RID: 16984
		public int index;

		// Token: 0x04004259 RID: 16985
		public string page;

		// Token: 0x0400425A RID: 16986
		public List<Script> preScripts = new List<Script>();

		// Token: 0x0400425B RID: 16987
		public List<Script> postScripts = new List<Script>();

		// Token: 0x0400425C RID: 16988
		public List<Script> updateScripts = new List<Script>();

		// Token: 0x0400425D RID: 16989
		public readonly List<string> enablePermanents = new List<string>();

		// Token: 0x0400425E RID: 16990
		public readonly List<string> enables = new List<string>();

		// Token: 0x0400425F RID: 16991
		public readonly List<string> disables = new List<string>();

		// Token: 0x04004260 RID: 16992
		public readonly List<string> highlights = new List<string>();

		// Token: 0x04004261 RID: 16993
		public readonly List<string> locks = new List<string>();

		// Token: 0x04004262 RID: 16994
		public Pointer pointer;

		// Token: 0x04004263 RID: 16995
		public readonly List<Bubble> bubbles = new List<Bubble>();

		// Token: 0x04004264 RID: 16996
		public Ribbon ribbon;

		// Token: 0x04004265 RID: 16997
		public readonly List<FloatingText> texts = new List<FloatingText>();

		// Token: 0x04004266 RID: 16998
		public List<DynamicImage> images;

		// Token: 0x04004267 RID: 16999
		public bool transparent;

		// Token: 0x04004268 RID: 17000
		public float alpha = 0.75f;

		// Token: 0x04004269 RID: 17001
		public bool anywhere;

		// Token: 0x0400426A RID: 17002
		public bool pause;

		// Token: 0x0400426B RID: 17003
		public float delay;

		// Token: 0x0400426C RID: 17004
		public float timeout;

		// Token: 0x0400426D RID: 17005
		public bool require = true;

		// Token: 0x0400426E RID: 17006
		public bool isAddButton;

		// Token: 0x0400426F RID: 17007
		public Position skip;

		// Token: 0x04004270 RID: 17008
		public string storyId;

		// Token: 0x04004271 RID: 17009
		[JsonProperty]
		private string tipTitle = string.Empty;

		// Token: 0x04004272 RID: 17010
		[JsonProperty]
		private List<string> tips = new List<string>();

		// Token: 0x04004273 RID: 17011
		public List<Arrow> arrows = new List<Arrow>();

		// Token: 0x04004274 RID: 17012
		public Battle battle;

		// Token: 0x04004275 RID: 17013
		public ReplayBattle replay;

		// Token: 0x04004276 RID: 17014
		public bool trackUI = true;
	}
}
