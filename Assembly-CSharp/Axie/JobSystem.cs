using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000EBD RID: 3773
	public class JobSystem : MonoBehaviour
	{
		// Token: 0x06007A70 RID: 31344 RVA: 0x00110224 File Offset: 0x0010E424
		public static void AddJob(Action action, int priority)
		{
			JobSystem.<>c__DisplayClass1_0 CS$<>8__locals1 = new JobSystem.<>c__DisplayClass1_0();
			CS$<>8__locals1.action = action;
			JobSystem.jobs.Add(new WorkJob
			{
				action = CS$<>8__locals1.<AddJob>g__run|0(),
				priority = priority
			});
		}

		// Token: 0x06007A71 RID: 31345 RVA: 0x00110260 File Offset: 0x0010E460
		public static void AddJob(IEnumerator action, int priority)
		{
			JobSystem.jobs.Add(new WorkJob
			{
				action = action,
				priority = priority
			});
		}

		// Token: 0x06007A72 RID: 31346 RVA: 0x0011027F File Offset: 0x0010E47F
		private void OnEnable()
		{
			base.StartCoroutine(JobSystem.ProcessJobAsync());
		}

		// Token: 0x06007A73 RID: 31347 RVA: 0x0011009A File Offset: 0x0010E29A
		private void OnDisable()
		{
			base.StopCoroutine("ProcessJobAsync");
		}

		// Token: 0x06007A74 RID: 31348 RVA: 0x0011028D File Offset: 0x0010E48D
		private static IEnumerator ProcessJobAsync()
		{
			for (;;)
			{
				if (JobSystem.jobs.Count <= 0)
				{
					yield return null;
				}
				else
				{
					JobSystem.jobs.Sort((WorkJob x, WorkJob y) => y.priority.CompareTo(x.priority));
					WorkJob workJob = JobSystem.jobs.First<WorkJob>();
					JobSystem.jobs.Remove(workJob);
					yield return workJob.action;
				}
			}
			yield break;
		}

		// Token: 0x040035BA RID: 13754
		private static readonly List<WorkJob> jobs = new List<WorkJob>();
	}
}
