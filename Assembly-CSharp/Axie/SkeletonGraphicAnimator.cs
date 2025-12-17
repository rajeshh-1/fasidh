using System;
using System.Collections.Generic;
using System.Linq;
using Spine.Unity;
using UnityEngine;

namespace Axie
{
	// Token: 0x020011B5 RID: 4533
	[RequireComponent(typeof(SkeletonGraphic))]
	public class SkeletonGraphicAnimator : MonoBehaviour
	{
		// Token: 0x0600871E RID: 34590 RVA: 0x0013A197 File Offset: 0x00138397
		private void OnValidate()
		{
			if (this.graphic == null)
			{
				this.graphic = base.GetComponent<SkeletonGraphic>();
			}
		}

		// Token: 0x0600871F RID: 34591 RVA: 0x0013A1B3 File Offset: 0x001383B3
		private void Awake()
		{
			this.PlayAnimation(MonoEvent.Awake);
		}

		// Token: 0x06008720 RID: 34592 RVA: 0x0013A1BC File Offset: 0x001383BC
		private void Start()
		{
			this.PlayAnimation(MonoEvent.Start);
		}

		// Token: 0x06008721 RID: 34593 RVA: 0x0013A1C5 File Offset: 0x001383C5
		private void OnEnable()
		{
			this.PlayAnimation(MonoEvent.OnEnable);
		}

		// Token: 0x06008722 RID: 34594 RVA: 0x0013A1CE File Offset: 0x001383CE
		private void OnDisable()
		{
			this.PlayAnimation(MonoEvent.OnDisable);
		}

		// Token: 0x06008723 RID: 34595 RVA: 0x0013A1D7 File Offset: 0x001383D7
		private void OnDestroy()
		{
			this.PlayAnimation(MonoEvent.OnDestroy);
		}

		// Token: 0x06008724 RID: 34596 RVA: 0x0013A1E0 File Offset: 0x001383E0
		private void PlayAnimation(MonoEvent eventName)
		{
			MonoEventAnimation monoEventAnimation = this.animations.FirstOrDefault((MonoEventAnimation x) => x.eventType == eventName);
			if (monoEventAnimation != null)
			{
				this.PlayAnimation(monoEventAnimation);
			}
		}

		// Token: 0x06008725 RID: 34597 RVA: 0x0013A21C File Offset: 0x0013841C
		private void PlayAnimation(MonoEventAnimation info)
		{
			SkeletonGraphicAnimator.<>c__DisplayClass9_0 CS$<>8__locals1 = new SkeletonGraphicAnimator.<>c__DisplayClass9_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.info = info;
			if (CS$<>8__locals1.info == null)
			{
				return;
			}
			Runner.RunAfterSeconds(CS$<>8__locals1.info.delay, new Action(CS$<>8__locals1.<PlayAnimation>g__play|1), this);
		}

		// Token: 0x06008726 RID: 34598 RVA: 0x0013A264 File Offset: 0x00138464
		private void OnComplete(MonoEventAnimation info)
		{
			if (string.IsNullOrEmpty(info.nextName))
			{
				return;
			}
			MonoEventAnimation monoEventAnimation = this.animations.FirstOrDefault((MonoEventAnimation x) => x.name == info.nextName);
			if (monoEventAnimation != null)
			{
				this.PlayAnimation(monoEventAnimation);
			}
		}

		// Token: 0x04003FEB RID: 16363
		public SkeletonGraphic graphic;

		// Token: 0x04003FEC RID: 16364
		public List<MonoEventAnimation> animations = new List<MonoEventAnimation>();
	}
}
