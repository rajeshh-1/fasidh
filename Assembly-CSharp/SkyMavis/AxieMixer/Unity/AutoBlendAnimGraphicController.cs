using System;
using Spine;
using Spine.Unity;
using UnityEngine;

namespace SkyMavis.AxieMixer.Unity
{
	// Token: 0x0200065E RID: 1630
	public class AutoBlendAnimGraphicController : MonoBehaviour
	{
		// Token: 0x060053E5 RID: 21477 RVA: 0x000876B5 File Offset: 0x000858B5
		private void Awake()
		{
			this.skeletonGraphic = base.gameObject.GetComponent<SkeletonGraphic>();
			this.skeletonGraphic.AnimationState.Start += this.HandleEvent;
		}

		// Token: 0x060053E6 RID: 21478 RVA: 0x000876E4 File Offset: 0x000858E4
		private void Start()
		{
			for (int i = 0; i < 7; i++)
			{
				BoneComboType boneComboType = (BoneComboType)i;
				string animationName = string.Format("action/mix/{0}-animation", boneComboType);
				Spine.Animation animation = this.skeletonGraphic.Skeleton.Data.FindAnimation(animationName);
				if (animation != null)
				{
					this.skeletonGraphic.AnimationState.AddAnimation(1 + i, animation, true, 0f);
				}
			}
		}

		// Token: 0x060053E7 RID: 21479 RVA: 0x00087748 File Offset: 0x00085948
		private void HandleEvent(TrackEntry trackEntry)
		{
			if (trackEntry.TrackIndex != 0)
			{
				return;
			}
			bool flag = trackEntry.Animation.Name == "action/idle/normal";
			if (this.isIdle == flag)
			{
				return;
			}
			this.isIdle = flag;
			for (int i = 0; i < 7; i++)
			{
				BoneComboType boneComboType = (BoneComboType)i;
				string animationName = string.Format("action/mix/normal-{0}-animation", boneComboType);
				Spine.Animation animation = this.skeletonGraphic.Skeleton.Data.FindAnimation(animationName);
				if (animation != null)
				{
					if (this.isIdle)
					{
						this.skeletonGraphic.AnimationState.AddAnimation(1 + i, animation, true, 0f);
					}
					else
					{
						this.skeletonGraphic.AnimationState.ClearTrack(i + i);
					}
				}
			}
		}

		// Token: 0x04001719 RID: 5913
		private SkeletonGraphic skeletonGraphic;

		// Token: 0x0400171A RID: 5914
		private bool isIdle;
	}
}
