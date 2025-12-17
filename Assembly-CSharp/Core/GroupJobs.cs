using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using UnityEngine;

namespace Core
{
	// Token: 0x020013C0 RID: 5056
	public abstract class GroupJobs : CoroutineJob
	{
		// Token: 0x170018A2 RID: 6306
		// (get) Token: 0x06009178 RID: 37240 RVA: 0x0015CAAA File Offset: 0x0015ACAA
		public override string Name
		{
			get
			{
				if (string.IsNullOrEmpty(this._name))
				{
					return base.Name;
				}
				return this._name;
			}
		}

		// Token: 0x170018A3 RID: 6307
		// (get) Token: 0x06009179 RID: 37241 RVA: 0x0015CAC6 File Offset: 0x0015ACC6
		public override float Weight
		{
			get
			{
				return this._jobs.Sum((Job job) => job.Weight);
			}
		}

		// Token: 0x0600917A RID: 37242 RVA: 0x0015CAF2 File Offset: 0x0015ACF2
		public GroupJobs()
		{
		}

		// Token: 0x0600917B RID: 37243 RVA: 0x0015CB05 File Offset: 0x0015AD05
		public GroupJobs(string name)
		{
			this._name = name;
		}

		// Token: 0x170018A4 RID: 6308
		// (get) Token: 0x0600917C RID: 37244 RVA: 0x0015CB1F File Offset: 0x0015AD1F
		public ReadOnlyCollection<Job> Jobs
		{
			get
			{
				return this._jobs.AsReadOnly();
			}
		}

		// Token: 0x0600917D RID: 37245 RVA: 0x0015CB2C File Offset: 0x0015AD2C
		public virtual void Add(params Job[] jobs)
		{
			this._jobs.AddRange(jobs);
		}

		// Token: 0x0600917E RID: 37246 RVA: 0x0015CB3C File Offset: 0x0015AD3C
		protected void OnProgressUpdated(Job _, float progress)
		{
			float num = this._jobs.Sum((Job job) => job.Weight);
			float num2 = this._jobs.Sum((Job job) => job.Progress * job.Weight);
			this.Progress = num2 / num;
		}

		// Token: 0x040046C5 RID: 18117
		protected string _name;

		// Token: 0x040046C6 RID: 18118
		[SerializeReference]
		protected List<Job> _jobs = new List<Job>();
	}
}
