using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Core
{
	// Token: 0x020013CD RID: 5069
	[Serializable]
	public class SequenceJobs : GroupJobs
	{
		// Token: 0x060091B1 RID: 37297 RVA: 0x0015CED1 File Offset: 0x0015B0D1
		public SequenceJobs(string name = null) : base(name)
		{
		}

		// Token: 0x060091B2 RID: 37298 RVA: 0x0015CEDA File Offset: 0x0015B0DA
		public SequenceJobs(string name, params Job[] jobs) : base(name)
		{
			this.Add(jobs);
		}

		// Token: 0x060091B3 RID: 37299 RVA: 0x0015CEEA File Offset: 0x0015B0EA
		public SequenceJobs(params Job[] jobs)
		{
			this.Add(jobs);
		}

		// Token: 0x060091B4 RID: 37300 RVA: 0x0015D078 File Offset: 0x0015B278
		protected override IEnumerator ExecuteCoroutine()
		{
			using (List<Job>.Enumerator enumerator = this._jobs.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					SequenceJobs.<>c__DisplayClass3_0 CS$<>8__locals1 = new SequenceJobs.<>c__DisplayClass3_0();
					CS$<>8__locals1.job = enumerator.Current;
					Job job = CS$<>8__locals1.job;
					job.OnProgressed = (Action<Job, float>)Delegate.Combine(job.OnProgressed, new Action<Job, float>(base.OnProgressUpdated));
					CS$<>8__locals1.job.Start();
					if (CS$<>8__locals1.job.State != JobState.Completed)
					{
						yield return new WaitUntil(() => CS$<>8__locals1.job.State == JobState.Completed);
					}
					Job job2 = CS$<>8__locals1.job;
					job2.OnProgressed = (Action<Job, float>)Delegate.Remove(job2.OnProgressed, new Action<Job, float>(base.OnProgressUpdated));
					CS$<>8__locals1 = null;
				}
			}
			List<Job>.Enumerator enumerator = default(List<Job>.Enumerator);
			yield break;
			yield break;
		}
	}
}
