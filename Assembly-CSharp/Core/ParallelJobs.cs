using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Core
{
	// Token: 0x020013CA RID: 5066
	[Serializable]
	public class ParallelJobs : GroupJobs
	{
		// Token: 0x060091A3 RID: 37283 RVA: 0x0015CED1 File Offset: 0x0015B0D1
		public ParallelJobs(string name = null) : base(name)
		{
		}

		// Token: 0x060091A4 RID: 37284 RVA: 0x0015CEDA File Offset: 0x0015B0DA
		public ParallelJobs(string name, params Job[] jobs) : base(name)
		{
			this.Add(jobs);
		}

		// Token: 0x060091A5 RID: 37285 RVA: 0x0015CEEA File Offset: 0x0015B0EA
		public ParallelJobs(params Job[] jobs)
		{
			this.Add(jobs);
		}

		// Token: 0x060091A6 RID: 37286 RVA: 0x0015CEF9 File Offset: 0x0015B0F9
		protected override IEnumerator ExecuteCoroutine()
		{
			Job job;
			using (List<Job>.Enumerator enumerator = this._jobs.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					job = enumerator.Current;
					job.OnProgressed = (Action<Job, float>)Delegate.Combine(job.OnProgressed, new Action<Job, float>(base.OnProgressUpdated));
					job.Start();
				}
			}
			yield return new WaitUntil(() => this._jobs.All((Job job) => job.State == JobState.Completed));
			using (List<Job>.Enumerator enumerator = this._jobs.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Job job2 = enumerator.Current;
					job2.OnProgressed = (Action<Job, float>)Delegate.Remove(job2.OnProgressed, new Action<Job, float>(base.OnProgressUpdated));
				}
				yield break;
			}
			yield break;
		}
	}
}
