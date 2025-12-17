using System;
using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Axie
{
	// Token: 0x020011DC RID: 4572
	public class HoverPlaySpine : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
	{
		// Token: 0x060087DE RID: 34782 RVA: 0x0013C4BB File Offset: 0x0013A6BB
		private void Awake()
		{
			this.skeleton = base.GetComponentInChildren<SkeletonGraphic>();
		}

		// Token: 0x060087DF RID: 34783 RVA: 0x0013C4C9 File Offset: 0x0013A6C9
		private void OnDisable()
		{
			this.StopAnimation();
		}

		// Token: 0x060087E0 RID: 34784 RVA: 0x000072EE File Offset: 0x000054EE
		public void OnPointerDown(PointerEventData eventData)
		{
		}

		// Token: 0x060087E1 RID: 34785 RVA: 0x0013C4D1 File Offset: 0x0013A6D1
		public void OnPointerEnter(PointerEventData eventData)
		{
			this.PlayAnimation();
		}

		// Token: 0x060087E2 RID: 34786 RVA: 0x0013C4C9 File Offset: 0x0013A6C9
		public void OnPointerExit(PointerEventData eventData)
		{
			this.StopAnimation();
		}

		// Token: 0x060087E3 RID: 34787 RVA: 0x0013C4C9 File Offset: 0x0013A6C9
		public void OnPointerUp(PointerEventData eventData)
		{
			this.StopAnimation();
		}

		// Token: 0x060087E4 RID: 34788 RVA: 0x0013C4D9 File Offset: 0x0013A6D9
		private void PlayAnimation()
		{
			SkeletonGraphic skeletonGraphic = this.skeleton;
			if (skeletonGraphic == null)
			{
				return;
			}
			Spine.AnimationState animationState = skeletonGraphic.AnimationState;
			if (animationState == null)
			{
				return;
			}
			animationState.SetAnimation(0, this.animName, true);
		}

		// Token: 0x060087E5 RID: 34789 RVA: 0x0013C4FE File Offset: 0x0013A6FE
		private void StopAnimation()
		{
			SkeletonGraphic skeletonGraphic = this.skeleton;
			if (skeletonGraphic == null)
			{
				return;
			}
			Spine.AnimationState animationState = skeletonGraphic.AnimationState;
			if (animationState == null)
			{
				return;
			}
			animationState.SetEmptyAnimation(0, 0f);
		}

		// Token: 0x04004058 RID: 16472
		[SerializeField]
		private string animName = "hover";

		// Token: 0x04004059 RID: 16473
		private SkeletonGraphic skeleton;
	}
}
