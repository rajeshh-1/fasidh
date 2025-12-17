using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace Core
{
	// Token: 0x020013D0 RID: 5072
	public static class JobDebugger
	{
		// Token: 0x170018B2 RID: 6322
		// (get) Token: 0x060091BE RID: 37310 RVA: 0x0015D272 File Offset: 0x0015B472
		private static LogChannel Logger
		{
			get
			{
				return Log.Get("Job");
			}
		}

		// Token: 0x170018B3 RID: 6323
		// (get) Token: 0x060091BF RID: 37311 RVA: 0x0015D27E File Offset: 0x0015B47E
		public static ReadOnlyCollection<JobGroupDebugInfo> RunningJobs
		{
			get
			{
				return JobDebugger._runningJobs.AsReadOnly();
			}
		}

		// Token: 0x060091C0 RID: 37312 RVA: 0x0015D28C File Offset: 0x0015B48C
		[Conditional("DebugLog")]
		public static void Watch(Job job)
		{
			if (job.State == JobState.Completed)
			{
				JobDebugger.Logger.Error("[Job Debugger] Job [" + job.Name + "] already completed!", null);
				return;
			}
			JobGroupDebugInfo groupInfo = new JobGroupDebugInfo(job);
			job.OnComplete = (Action<Job>)Delegate.Combine(job.OnComplete, new Action<Job>(delegate(Job _)
			{
				JobDebugger._runningJobs.Remove(groupInfo);
			}));
			JobDebugger._runningJobs.Add(groupInfo);
		}

		// Token: 0x060091C1 RID: 37313 RVA: 0x0015D308 File Offset: 0x0015B508
		[Conditional("DebugLog")]
		public static void PrintStates()
		{
			foreach (JobGroupDebugInfo jobGroupDebugInfo in JobDebugger._runningJobs)
			{
			}
		}

		// Token: 0x040046EB RID: 18155
		private static List<JobGroupDebugInfo> _runningJobs = new List<JobGroupDebugInfo>();
	}
}
