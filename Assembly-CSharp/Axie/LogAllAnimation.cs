using System;
using System.Linq;
using Spine;
using Spine.Unity;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000682 RID: 1666
	public class LogAllAnimation : MonoBehaviour
	{
		// Token: 0x06005483 RID: 21635 RVA: 0x0008B53A File Offset: 0x0008973A
		private void Start()
		{
			if (this.skeletonAnimation == null)
			{
				this.skeletonAnimation = base.GetComponentInChildren<SkeletonAnimation>();
			}
			if (this.skeletonGraphic == null)
			{
				this.skeletonGraphic = base.GetComponentInChildren<SkeletonGraphic>();
			}
		}

		// Token: 0x06005484 RID: 21636 RVA: 0x0008B570 File Offset: 0x00089770
		private void LogAllAnimations()
		{
			Skeleton skeleton = null;
			if (this.skeletonAnimation != null)
			{
				skeleton = this.skeletonAnimation.skeleton;
			}
			else if (this.skeletonGraphic != null)
			{
				skeleton = this.skeletonGraphic.Skeleton;
			}
			if (skeleton != null)
			{
				(from x in skeleton.Data.Animations
				select x.Name into x
				orderby x
				select x).Aggregate((string x, string y) => x + "\n" + y);
			}
		}

		// Token: 0x0400179E RID: 6046
		public SkeletonAnimation skeletonAnimation;

		// Token: 0x0400179F RID: 6047
		public SkeletonGraphic skeletonGraphic;
	}
}
