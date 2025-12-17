using System;
using System.Collections.Generic;
using Spine;
using Spine.Unity;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000BF5 RID: 3061
	public class FunnyAxiesController : MonoBehaviour
	{
		// Token: 0x06006DFF RID: 28159 RVA: 0x000E9C64 File Offset: 0x000E7E64
		public void Setup(List<SkeletonGraphic> spines)
		{
			foreach (SkeletonGraphic skeletonGraphic in spines)
			{
				if (!(skeletonGraphic == null) && !(skeletonGraphic.transform == null))
				{
					new FunnyAxiesController.AxieFunny().Init(skeletonGraphic, new Func<SkeletonGraphic, bool>(this.isValid));
				}
			}
		}

		// Token: 0x06006E00 RID: 28160 RVA: 0x000E9CDC File Offset: 0x000E7EDC
		private bool isValid(SkeletonGraphic axieFigure)
		{
			return axieFigure != null && axieFigure.transform != null && axieFigure.transform.parent != null;
		}

		// Token: 0x02000BF6 RID: 3062
		private class AxieFunny
		{
			// Token: 0x06006E02 RID: 28162 RVA: 0x000E9D08 File Offset: 0x000E7F08
			public void Init(SkeletonGraphic _figure, Func<SkeletonGraphic, bool> _isValid)
			{
				this.axieFigure = _figure;
				this.isValid = _isValid;
				Runner.RunAfterSeconds(1f, delegate
				{
					this.OnComplete(null);
				}, null);
			}

			// Token: 0x06006E03 RID: 28163 RVA: 0x000E9D30 File Offset: 0x000E7F30
			private void OnComplete(TrackEntry entry)
			{
				if (this.isValid(this.axieFigure) && this.axieFigure.AnimationState != null)
				{
					bool flag = (float)UnityEngine.Random.Range(0, 1) < 0.75f;
					if ((entry == null || entry.Animation.Name == "action/idle/normal") && flag)
					{
						int num = UnityEngine.Random.Range(0, this.listAnimations.Length - 1);
						this.axieFigure.AnimationState.SetAnimation(0, this.listAnimations[num], false).Complete += this.OnComplete;
						return;
					}
					this.axieFigure.AnimationState.SetAnimation(0, "action/idle/normal", false).Complete += this.OnComplete;
				}
			}

			// Token: 0x04002CDE RID: 11486
			private readonly string[] listAnimations = new string[]
			{
				"action/idle/random-02",
				"action/idle/random-03",
				"action/idle/random-04"
			};

			// Token: 0x04002CDF RID: 11487
			private SkeletonGraphic axieFigure;

			// Token: 0x04002CE0 RID: 11488
			private Func<SkeletonGraphic, bool> isValid;
		}
	}
}
