using System;
using UnityEngine;

namespace Core
{
	// Token: 0x020013D2 RID: 5074
	public class JobDebugInfo
	{
		// Token: 0x170018B4 RID: 6324
		// (get) Token: 0x060091C5 RID: 37317 RVA: 0x0015D272 File Offset: 0x0015B472
		private static LogChannel Logger
		{
			get
			{
				return Log.Get("Job");
			}
		}

		// Token: 0x170018B5 RID: 6325
		// (get) Token: 0x060091C6 RID: 37318 RVA: 0x0015D373 File Offset: 0x0015B573
		public float CreateTime
		{
			get
			{
				return this._createTime;
			}
		}

		// Token: 0x170018B6 RID: 6326
		// (get) Token: 0x060091C7 RID: 37319 RVA: 0x0015D37B File Offset: 0x0015B57B
		public float StartTime
		{
			get
			{
				return this._startTime;
			}
		}

		// Token: 0x170018B7 RID: 6327
		// (get) Token: 0x060091C8 RID: 37320 RVA: 0x0015D383 File Offset: 0x0015B583
		public float EndTime
		{
			get
			{
				return this._endTime;
			}
		}

		// Token: 0x170018B8 RID: 6328
		// (get) Token: 0x060091C9 RID: 37321 RVA: 0x0015D38B File Offset: 0x0015B58B
		public float Duration
		{
			get
			{
				return this._endTime - this._startTime;
			}
		}

		// Token: 0x170018B9 RID: 6329
		// (get) Token: 0x060091CA RID: 37322 RVA: 0x0015D39A File Offset: 0x0015B59A
		public Job Job
		{
			get
			{
				return this._job;
			}
		}

		// Token: 0x170018BA RID: 6330
		// (get) Token: 0x060091CB RID: 37323 RVA: 0x0015D3A2 File Offset: 0x0015B5A2
		public string Name
		{
			get
			{
				return this._job.Name;
			}
		}

		// Token: 0x170018BB RID: 6331
		// (get) Token: 0x060091CC RID: 37324 RVA: 0x0015D3B0 File Offset: 0x0015B5B0
		public string Path
		{
			get
			{
				if (string.IsNullOrEmpty(this._path))
				{
					this._path = this._job.Name;
					if (this._parentInfo != null)
					{
						this._path = this._parentInfo.Path + "/" + this._path;
					}
				}
				return this._path;
			}
		}

		// Token: 0x060091CD RID: 37325 RVA: 0x0015D40C File Offset: 0x0015B60C
		public JobDebugInfo(Job job, JobDebugInfo parentInfo)
		{
			this._job = job;
			this._parentInfo = parentInfo;
			this._createTime = Time.realtimeSinceStartup;
			Job job2 = this._job;
			job2.OnStart = (Action<Job>)Delegate.Combine(job2.OnStart, new Action<Job>(this.OnJobStarted));
			Job job3 = this._job;
			job3.OnComplete = (Action<Job>)Delegate.Combine(job3.OnComplete, new Action<Job>(this.OnJobEnded));
		}

		// Token: 0x060091CE RID: 37326 RVA: 0x0015D486 File Offset: 0x0015B686
		[HideInCallstack]
		private void OnJobStarted(Job _)
		{
			this._startTime = Time.realtimeSinceStartup;
		}

		// Token: 0x060091CF RID: 37327 RVA: 0x0015D493 File Offset: 0x0015B693
		[HideInCallstack]
		private void OnJobEnded(Job _)
		{
			this._endTime = Time.realtimeSinceStartup;
		}

		// Token: 0x040046ED RID: 18157
		private Job _job;

		// Token: 0x040046EE RID: 18158
		private JobDebugInfo _parentInfo;

		// Token: 0x040046EF RID: 18159
		private float _createTime;

		// Token: 0x040046F0 RID: 18160
		private float _startTime;

		// Token: 0x040046F1 RID: 18161
		private float _endTime;

		// Token: 0x040046F2 RID: 18162
		private string _path;
	}
}
