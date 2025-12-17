using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Pool;

namespace Core
{
	// Token: 0x020013D3 RID: 5075
	public class JobGroupDebugInfo
	{
		// Token: 0x060091D0 RID: 37328 RVA: 0x0015D4A0 File Offset: 0x0015B6A0
		public JobGroupDebugInfo(Job mainJob)
		{
			this._mainJob = mainJob;
			Job mainJob2 = this._mainJob;
			mainJob2.OnStart = (Action<Job>)Delegate.Combine(mainJob2.OnStart, new Action<Job>(delegate(Job _)
			{
				this._mainStartTime = Time.realtimeSinceStartup;
			}));
			Job mainJob3 = this._mainJob;
			mainJob3.OnComplete = (Action<Job>)Delegate.Combine(mainJob3.OnComplete, new Action<Job>(delegate(Job _)
			{
				this.OnCompleted();
			}));
			this.Watch(this._mainJob, null);
		}

		// Token: 0x060091D1 RID: 37329 RVA: 0x0015D520 File Offset: 0x0015B720
		private void Watch(Job job, JobDebugInfo parentInfo = null)
		{
			JobDebugInfo jobDebugInfo = new JobDebugInfo(job, parentInfo);
			this._jobInfos.Add(jobDebugInfo);
			GroupJobs groupJobs = job as GroupJobs;
			if (groupJobs != null)
			{
				foreach (Job job2 in groupJobs.Jobs)
				{
					this.Watch(job2, jobDebugInfo);
				}
			}
		}

		// Token: 0x060091D2 RID: 37330 RVA: 0x0015D58C File Offset: 0x0015B78C
		private void OnCompleted()
		{
			StringBuilder stringBuilder;
			using (GenericPool<StringBuilder>.Get(out stringBuilder))
			{
				stringBuilder.Clear();
				stringBuilder.AppendLine("JobDebugger:");
				foreach (JobDebugInfo jobDebugInfo in this._jobInfos)
				{
					float num = jobDebugInfo.StartTime - this._mainStartTime;
					stringBuilder.Append(new string('.', (int)(num * 3f)));
					stringBuilder.Append(string.Format("{0:F2}---", num));
					stringBuilder.Append(new string('.', (int)(jobDebugInfo.Duration * 3f)));
					stringBuilder.Append(string.Format("{0:F2}   ", jobDebugInfo.Duration));
					stringBuilder.Append(jobDebugInfo.Name);
					stringBuilder.AppendLine();
				}
			}
		}

		// Token: 0x060091D3 RID: 37331 RVA: 0x0015D69C File Offset: 0x0015B89C
		public string GetStates()
		{
			StringBuilder stringBuilder;
			string result;
			using (GenericPool<StringBuilder>.Get(out stringBuilder))
			{
				stringBuilder.Clear();
				stringBuilder.AppendLine("[" + this._mainJob.Name + "] States:");
				foreach (JobDebugInfo jobDebugInfo in this._jobInfos)
				{
					int num = jobDebugInfo.Path.Count((char c) => c == '/');
					for (int i = 0; i < num; i++)
					{
						stringBuilder.Append("____");
					}
					stringBuilder.AppendLine(jobDebugInfo.Name + ": " + this.GetStateWithColor(jobDebugInfo.Job.State));
				}
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x060091D4 RID: 37332 RVA: 0x0015D7B4 File Offset: 0x0015B9B4
		private string GetStateWithColor(JobState state)
		{
			string result;
			switch (state)
			{
			case JobState.Idle:
				result = string.Format("<color=#f1c40f>{0}</color>", state);
				break;
			case JobState.Running:
				result = string.Format("<color=#e67e22>{0}</color>", state);
				break;
			case JobState.Completed:
				result = string.Format("<color=#27ae60>{0}</color>", state);
				break;
			default:
				result = state.ToString();
				break;
			}
			return result;
		}

		// Token: 0x040046F3 RID: 18163
		private Job _mainJob;

		// Token: 0x040046F4 RID: 18164
		private List<JobDebugInfo> _jobInfos = new List<JobDebugInfo>();

		// Token: 0x040046F5 RID: 18165
		private float _mainStartTime;
	}
}
