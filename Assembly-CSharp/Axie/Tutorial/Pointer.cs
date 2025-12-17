using System;

namespace Axie.Tutorial
{
	// Token: 0x02001286 RID: 4742
	[Serializable]
	public class Pointer : Position
	{
		// Token: 0x04004291 RID: 17041
		public PointerAnimator.Anim anim;

		// Token: 0x04004292 RID: 17042
		public float dragInterval = 0.8f;

		// Token: 0x04004293 RID: 17043
		public float dragRatio;

		// Token: 0x04004294 RID: 17044
		public Position dragTarget;
	}
}
