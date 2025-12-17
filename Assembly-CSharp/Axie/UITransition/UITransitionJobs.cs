using System;
using Core;
using UnityEngine;

namespace Axie.UITransition
{
	// Token: 0x02001267 RID: 4711
	[Serializable]
	public class UITransitionJobs
	{
		// Token: 0x170017D1 RID: 6097
		// (get) Token: 0x06008B06 RID: 35590 RVA: 0x00146894 File Offset: 0x00144A94
		public string TransitionName
		{
			get
			{
				return this.transitionName;
			}
		}

		// Token: 0x170017D2 RID: 6098
		// (get) Token: 0x06008B07 RID: 35591 RVA: 0x0014689C File Offset: 0x00144A9C
		public UITransitionTriggerType TriggerType
		{
			get
			{
				return this.triggerType;
			}
		}

		// Token: 0x170017D3 RID: 6099
		// (get) Token: 0x06008B08 RID: 35592 RVA: 0x001468A4 File Offset: 0x00144AA4
		public Job[] Jobs
		{
			get
			{
				return this.jobs;
			}
		}

		// Token: 0x06008B09 RID: 35593 RVA: 0x001468AC File Offset: 0x00144AAC
		public SequenceJobs GetSequenceJob()
		{
			return new SequenceJobs(this.jobs);
		}

		// Token: 0x040041FF RID: 16895
		[SerializeField]
		private string transitionName;

		// Token: 0x04004200 RID: 16896
		[SerializeField]
		private UITransitionTriggerType triggerType;

		// Token: 0x04004201 RID: 16897
		[SerializeReference]
		[SubclassSelector]
		private Job[] jobs;
	}
}
