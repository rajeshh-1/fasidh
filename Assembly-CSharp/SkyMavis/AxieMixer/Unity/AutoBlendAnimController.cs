using System;
using Spine;
using Spine.Unity;
using UnityEngine;

namespace SkyMavis.AxieMixer.Unity
{
	// Token: 0x0200065D RID: 1629
	public class AutoBlendAnimController : MonoBehaviour
	{
		// Token: 0x060053E1 RID: 21473 RVA: 0x00087575 File Offset: 0x00085775
		private void Awake()
		{
			this.skeletonAnimation = base.gameObject.GetComponent<SkeletonAnimation>();
			this.skeletonAnimation.AnimationState.Start += this.HandleEvent;
		}

		// Token: 0x060053E2 RID: 21474 RVA: 0x000875A4 File Offset: 0x000857A4
		private void Start()
		{
			for (int i = 0; i < 7; i++)
			{
				BoneComboType boneComboType = (BoneComboType)i;
				string animationName = string.Format("action/mix/{0}-animation", boneComboType);
				Spine.Animation animation = this.skeletonAnimation.Skeleton.Data.FindAnimation(animationName);
				if (animation != null)
				{
					this.skeletonAnimation.AnimationState.AddAnimation(1 + i, animation, true, 0f);
				}
			}
		}

		// Token: 0x060053E3 RID: 21475 RVA: 0x00087608 File Offset: 0x00085808
		private void HandleEvent(TrackEntry trackEntry)
		{
			if (trackEntry.TrackIndex != 0)
			{
				return;
			}
			bool flag = trackEntry.Animation.Name == "action/idle/normal";
			this.isIdle = flag;
			for (int i = 0; i < 7; i++)
			{
				BoneComboType boneComboType = (BoneComboType)i;
				string animationName = string.Format("action/mix/normal-{0}-animation", boneComboType);
				Spine.Animation animation = this.skeletonAnimation.Skeleton.Data.FindAnimation(animationName);
				if (animation != null)
				{
					if (this.isIdle)
					{
						this.skeletonAnimation.AnimationState.AddAnimation(1 + i, animation, true, 0f);
					}
					else
					{
						this.skeletonAnimation.AnimationState.SetEmptyAnimation(1 + i, 0.1f);
					}
				}
			}
		}

		// Token: 0x04001717 RID: 5911
		private SkeletonAnimation skeletonAnimation;

		// Token: 0x04001718 RID: 5912
		private bool isIdle;
	}
}
