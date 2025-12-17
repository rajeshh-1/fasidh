using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using EasyButtons;
using UnityEngine;

namespace Axie.Vfx
{
	// Token: 0x0200137A RID: 4986
	[RequireComponent(typeof(FighterEffect))]
	public class FighterMover : MonoBehaviour
	{
		// Token: 0x06009024 RID: 36900 RVA: 0x0015957B File Offset: 0x0015777B
		private void Awake()
		{
			this.OnValidate();
		}

		// Token: 0x06009025 RID: 36901 RVA: 0x00159583 File Offset: 0x00157783
		private void OnValidate()
		{
			if (this.fighter == null)
			{
				this.fighter = base.GetComponent<FighterEffect>();
			}
		}

		// Token: 0x06009026 RID: 36902 RVA: 0x001595A0 File Offset: 0x001577A0
		[Button]
		public void MoveForward(Vector3 target, TweenCallback callback)
		{
			float x;
			if (base.transform.position.x < target.x)
			{
				x = target.x - this.meleeDistance;
			}
			else
			{
				x = target.x + this.meleeDistance;
			}
			Vector3 endValue = new Vector3(x, target.y, target.z);
			base.transform.DOMove(endValue, this.moveDuration, false).SetEase(Ease.OutSine).OnComplete(callback);
			this.fighter.skeletonAnimation.AnimationState.SetAnimation(0, "action/move-forward", false);
		}

		// Token: 0x06009027 RID: 36903 RVA: 0x00159634 File Offset: 0x00157834
		[Button]
		public void MoveBackward(TweenCallback callback)
		{
			base.transform.DOMove(this.fighter.originPosition, this.moveDuration, false).SetEase(Ease.OutSine).OnComplete(callback);
			this.fighter.skeletonAnimation.AnimationState.SetAnimation(0, "action/move-back", false);
		}

		// Token: 0x04004623 RID: 17955
		public FighterEffect fighter;

		// Token: 0x04004624 RID: 17956
		public float meleeDistance = 1.9f;

		// Token: 0x04004625 RID: 17957
		public float moveDuration = 0.35f;
	}
}
