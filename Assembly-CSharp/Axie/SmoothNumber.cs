using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02001155 RID: 4437
	public class SmoothNumber
	{
		// Token: 0x17001731 RID: 5937
		// (get) Token: 0x060085B5 RID: 34229 RVA: 0x001355D8 File Offset: 0x001337D8
		// (set) Token: 0x060085B6 RID: 34230 RVA: 0x001355E0 File Offset: 0x001337E0
		public int currentValue { get; private set; }

		// Token: 0x17001732 RID: 5938
		// (get) Token: 0x060085B7 RID: 34231 RVA: 0x001355E9 File Offset: 0x001337E9
		// (set) Token: 0x060085B8 RID: 34232 RVA: 0x001355F1 File Offset: 0x001337F1
		private int initValue { get; set; }

		// Token: 0x17001733 RID: 5939
		// (get) Token: 0x060085B9 RID: 34233 RVA: 0x001355FA File Offset: 0x001337FA
		// (set) Token: 0x060085BA RID: 34234 RVA: 0x00135602 File Offset: 0x00133802
		public int targetValue { get; private set; }

		// Token: 0x17001734 RID: 5940
		// (get) Token: 0x060085BB RID: 34235 RVA: 0x0013560B File Offset: 0x0013380B
		public bool isDone
		{
			get
			{
				return this.t < 0f;
			}
		}

		// Token: 0x060085BC RID: 34236 RVA: 0x0013561A File Offset: 0x0013381A
		public void ForceValue(int v)
		{
			this.currentValue = v;
			this.targetValue = v;
			this.initValue = v;
			this.duration = -1f;
		}

		// Token: 0x060085BD RID: 34237 RVA: 0x0013563C File Offset: 0x0013383C
		public void SetValue(float v, float theDuration = 0.5f)
		{
			this.targetValue = (int)v;
			this.initValue = this.currentValue;
			this.t = theDuration;
			this.duration = theDuration;
		}

		// Token: 0x060085BE RID: 34238 RVA: 0x00135660 File Offset: 0x00133860
		public void OnUpdate(float dtTime)
		{
			if (this.t > 0f)
			{
				this.t -= dtTime;
				this.currentValue = (int)Mathf.Lerp((float)this.targetValue, (float)this.initValue, this.t / this.duration);
			}
		}

		// Token: 0x04003EDF RID: 16095
		public float duration;

		// Token: 0x04003EE0 RID: 16096
		public float t;
	}
}
