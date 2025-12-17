using System;
using Axie;
using UnityEngine;

namespace Home.RoguelikePVE
{
	// Token: 0x0200011C RID: 284
	public class RiddlerFighterData
	{
		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000813 RID: 2067 RVA: 0x0001649D File Offset: 0x0001469D
		// (set) Token: 0x06000814 RID: 2068 RVA: 0x000164A5 File Offset: 0x000146A5
		public int Index { get; set; }

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000815 RID: 2069 RVA: 0x000164AE File Offset: 0x000146AE
		// (set) Token: 0x06000816 RID: 2070 RVA: 0x000164B6 File Offset: 0x000146B6
		public string Title { get; set; }

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000817 RID: 2071 RVA: 0x000164BF File Offset: 0x000146BF
		// (set) Token: 0x06000818 RID: 2072 RVA: 0x000164C7 File Offset: 0x000146C7
		public string Message { get; set; }

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06000819 RID: 2073 RVA: 0x000164D0 File Offset: 0x000146D0
		// (set) Token: 0x0600081A RID: 2074 RVA: 0x000164D8 File Offset: 0x000146D8
		public RiddlerStatus Riddler { get; set; }

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x0600081B RID: 2075 RVA: 0x000164E1 File Offset: 0x000146E1
		// (set) Token: 0x0600081C RID: 2076 RVA: 0x000164E9 File Offset: 0x000146E9
		public Sprite Icon { get; set; }

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x0600081D RID: 2077 RVA: 0x000164F2 File Offset: 0x000146F2
		public bool IsLocked
		{
			get
			{
				return this.value == 0;
			}
		}

		// Token: 0x04000499 RID: 1177
		public const int VALUE_NOT_SHOW = 0;

		// Token: 0x0400049A RID: 1178
		public const int VALUE_SHOW = 1;

		// Token: 0x0400049B RID: 1179
		public const int VALUE_COMPLETED = 2;

		// Token: 0x0400049D RID: 1181
		public string code;

		// Token: 0x0400049E RID: 1182
		public string i2l_title_key;

		// Token: 0x0400049F RID: 1183
		public string i2l_message_key;

		// Token: 0x040004A0 RID: 1184
		public int value;
	}
}
