using System;
using UnityEngine;

namespace Core.UIScrollView
{
	// Token: 0x02001405 RID: 5125
	public class ItemInfo
	{
		// Token: 0x170018E3 RID: 6371
		// (get) Token: 0x060092C9 RID: 37577 RVA: 0x00160028 File Offset: 0x0015E228
		public float Top
		{
			get
			{
				return this.position.y;
			}
		}

		// Token: 0x170018E4 RID: 6372
		// (get) Token: 0x060092CA RID: 37578 RVA: 0x00160035 File Offset: 0x0015E235
		public float Bottom
		{
			get
			{
				return this.position.y - this.size.y;
			}
		}

		// Token: 0x0400478C RID: 18316
		public int index;

		// Token: 0x0400478D RID: 18317
		public Vector2 size;

		// Token: 0x0400478E RID: 18318
		public Vector2 position;
	}
}
