using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000EB5 RID: 3765
	public class HomeJobSystem : MonoBehaviour
	{
		// Token: 0x06007A52 RID: 31314 RVA: 0x0010FFC8 File Offset: 0x0010E1C8
		public static void AddJob(Action action, HomeJobPriority priority)
		{
			HomeJobSystem.<>c__DisplayClass1_0 CS$<>8__locals1 = new HomeJobSystem.<>c__DisplayClass1_0();
			CS$<>8__locals1.action = action;
			HomeJobSystem.jobs.Add(new WorkJob
			{
				action = CS$<>8__locals1.<AddJob>g__run|0(),
				priority = (int)priority
			});
		}

		// Token: 0x06007A53 RID: 31315 RVA: 0x00110004 File Offset: 0x0010E204
		public static void AddJob(IEnumerator action, HomeJobPriority priority, bool onePerPriority = false)
		{
			if (onePerPriority && HomeJobSystem.jobs.Any((WorkJob x) => x.priority == (int)priority))
			{
				return;
			}
			HomeJobSystem.jobs.Add(new WorkJob
			{
				action = action,
				priority = (int)priority
			});
		}

		// Token: 0x06007A54 RID: 31316 RVA: 0x0011005C File Offset: 0x0010E25C
		public static bool AnyJobWith(HomeJobPriority priority)
		{
			return HomeJobSystem.jobs.Any((WorkJob job) => job.priority == (int)priority);
		}

		// Token: 0x06007A55 RID: 31317 RVA: 0x0011008C File Offset: 0x0010E28C
		private void OnEnable()
		{
			base.StartCoroutine(HomeJobSystem.ProcessJobAsync());
		}

		// Token: 0x06007A56 RID: 31318 RVA: 0x0011009A File Offset: 0x0010E29A
		private void OnDisable()
		{
			base.StopCoroutine("ProcessJobAsync");
		}

		// Token: 0x06007A57 RID: 31319 RVA: 0x001100A7 File Offset: 0x0010E2A7
		private static IEnumerator ProcessJobAsync()
		{
			for (;;)
			{
				if (HomeJobSystem.jobs.Count <= 0)
				{
					yield return null;
				}
				else
				{
					HomeJobSystem.jobs.Sort((WorkJob x, WorkJob y) => y.priority.CompareTo(x.priority));
					WorkJob workJob = HomeJobSystem.jobs.First<WorkJob>();
					HomeJobSystem.jobs.Remove(workJob);
					yield return workJob.action;
				}
			}
			yield break;
		}

		// Token: 0x040035AD RID: 13741
		private static readonly List<WorkJob> jobs = new List<WorkJob>();
	}
}
