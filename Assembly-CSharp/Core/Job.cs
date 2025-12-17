using System;

namespace Core
{
	// Token: 0x020013C5 RID: 5061
	[Serializable]
	public abstract class Job
	{
		// Token: 0x170018A8 RID: 6312
		// (get) Token: 0x06009190 RID: 37264 RVA: 0x0015A5FD File Offset: 0x001587FD
		public virtual float Weight
		{
			get
			{
				return 1f;
			}
		}

		// Token: 0x170018A9 RID: 6313
		// (get) Token: 0x06009191 RID: 37265 RVA: 0x0001F936 File Offset: 0x0001DB36
		protected virtual bool CompleteAfterExecution
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170018AA RID: 6314
		// (get) Token: 0x06009192 RID: 37266 RVA: 0x0015CC62 File Offset: 0x0015AE62
		public virtual string Name
		{
			get
			{
				return base.GetType().Name;
			}
		}

		// Token: 0x170018AB RID: 6315
		// (get) Token: 0x06009193 RID: 37267 RVA: 0x0015CC6F File Offset: 0x0015AE6F
		// (set) Token: 0x06009194 RID: 37268 RVA: 0x0015CC77 File Offset: 0x0015AE77
		public virtual JobState State { get; protected set; }

		// Token: 0x170018AC RID: 6316
		// (get) Token: 0x06009195 RID: 37269 RVA: 0x0015CC80 File Offset: 0x0015AE80
		// (set) Token: 0x06009196 RID: 37270 RVA: 0x0015CC88 File Offset: 0x0015AE88
		public virtual float Progress
		{
			get
			{
				return this._progress;
			}
			protected set
			{
				this._progress = value;
				Action<Job, float> onProgressed = this.OnProgressed;
				if (onProgressed == null)
				{
					return;
				}
				onProgressed(this, this._progress);
			}
		}

		// Token: 0x06009197 RID: 37271 RVA: 0x0015CCA8 File Offset: 0x0015AEA8
		public virtual void Start()
		{
			this.Progress = 0f;
			this.State = JobState.Running;
			Action<Job> onStart = this.OnStart;
			if (onStart != null)
			{
				onStart(this);
			}
			this.Execute();
			if (this.CompleteAfterExecution)
			{
				this.Complete();
			}
		}

		// Token: 0x06009198 RID: 37272 RVA: 0x0015CCE2 File Offset: 0x0015AEE2
		protected void Complete()
		{
			this.Progress = 1f;
			this.State = JobState.Completed;
			Action<Job> onComplete = this.OnComplete;
			if (onComplete == null)
			{
				return;
			}
			onComplete(this);
		}

		// Token: 0x06009199 RID: 37273
		protected abstract void Execute();

		// Token: 0x040046D3 RID: 18131
		public Action<Job> OnStart;

		// Token: 0x040046D4 RID: 18132
		public Action<Job> OnComplete;

		// Token: 0x040046D5 RID: 18133
		public Action<Job, float> OnProgressed;

		// Token: 0x040046D7 RID: 18135
		protected float _trackTiming;

		// Token: 0x040046D8 RID: 18136
		protected float _progress;
	}
}
