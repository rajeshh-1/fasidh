using System;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000D4D RID: 3405
	public abstract class NotificationView : MonoBehaviour, INotificationView
	{
		// Token: 0x060075C1 RID: 30145 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void Awake()
		{
		}

		// Token: 0x060075C2 RID: 30146 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void Start()
		{
		}

		// Token: 0x060075C3 RID: 30147 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void Update()
		{
		}

		// Token: 0x060075C4 RID: 30148 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void OnEnable()
		{
		}

		// Token: 0x060075C5 RID: 30149 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void OnDisable()
		{
		}

		// Token: 0x1700145A RID: 5210
		// (get) Token: 0x060075C6 RID: 30150 RVA: 0x0010583C File Offset: 0x00103A3C
		public UnityEvent<bool> OnValueChanged { get; } = new UnityEvent<bool>();

		// Token: 0x1700145B RID: 5211
		// (get) Token: 0x060075C7 RID: 30151 RVA: 0x00105844 File Offset: 0x00103A44
		public long CheckedTime
		{
			get
			{
				return this._checkedTime;
			}
		}

		// Token: 0x1700145C RID: 5212
		// (get) Token: 0x060075C8 RID: 30152 RVA: 0x0010584C File Offset: 0x00103A4C
		// (set) Token: 0x060075C9 RID: 30153 RVA: 0x00105854 File Offset: 0x00103A54
		public bool IsShow { get; private set; }

		// Token: 0x1700145D RID: 5213
		// (get) Token: 0x060075CA RID: 30154 RVA: 0x0010585D File Offset: 0x00103A5D
		// (set) Token: 0x060075CB RID: 30155 RVA: 0x00105865 File Offset: 0x00103A65
		public int Count
		{
			get
			{
				return this._count;
			}
			set
			{
				bool flag = this._count != value;
				this._count = value;
				this.IsShow = (this._count > 0);
				if (flag)
				{
					this.OnValueChanged.Invoke(this.IsShow);
				}
			}
		}

		// Token: 0x060075CC RID: 30156 RVA: 0x0010589C File Offset: 0x00103A9C
		public void CheckNotify()
		{
			this.DoCheckNotify();
			this.OnCheckedNotify();
			this._checkedTime = (long)(Time.realtimeSinceStartup * 10000f);
		}

		// Token: 0x060075CD RID: 30157
		public abstract void DoCheckNotify();

		// Token: 0x060075CE RID: 30158 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void OnCheckedNotify()
		{
		}

		// Token: 0x04003191 RID: 12689
		private long _checkedTime;

		// Token: 0x04003192 RID: 12690
		private int _count;
	}
}
