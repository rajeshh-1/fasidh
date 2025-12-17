using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x020011EC RID: 4588
	internal class ObjectPool<T> where T : new()
	{
		// Token: 0x06008858 RID: 34904 RVA: 0x0013D1F2 File Offset: 0x0013B3F2
		public ObjectPool(UnityAction<T> actionOnGet, UnityAction<T> actionOnRelease)
		{
			this.m_ActionOnGet = actionOnGet;
			this.m_ActionOnRelease = actionOnRelease;
		}

		// Token: 0x17001774 RID: 6004
		// (get) Token: 0x06008859 RID: 34905 RVA: 0x0013D213 File Offset: 0x0013B413
		// (set) Token: 0x0600885A RID: 34906 RVA: 0x0013D21B File Offset: 0x0013B41B
		public int countAll { get; private set; }

		// Token: 0x17001775 RID: 6005
		// (get) Token: 0x0600885B RID: 34907 RVA: 0x0013D224 File Offset: 0x0013B424
		public int countActive
		{
			get
			{
				return this.countAll - this.countInactive;
			}
		}

		// Token: 0x17001776 RID: 6006
		// (get) Token: 0x0600885C RID: 34908 RVA: 0x0013D233 File Offset: 0x0013B433
		public int countInactive
		{
			get
			{
				return this.m_Stack.Count;
			}
		}

		// Token: 0x0600885D RID: 34909 RVA: 0x0013D240 File Offset: 0x0013B440
		public T Get()
		{
			T t;
			if (this.m_Stack.Count == 0)
			{
				t = Activator.CreateInstance<T>();
				int countAll = this.countAll;
				this.countAll = countAll + 1;
			}
			else
			{
				t = this.m_Stack.Pop();
			}
			if (this.m_ActionOnGet != null)
			{
				this.m_ActionOnGet(t);
			}
			return t;
		}

		// Token: 0x0600885E RID: 34910 RVA: 0x0013D294 File Offset: 0x0013B494
		public void Release(T element)
		{
			if (this.m_Stack.Count > 0 && this.m_Stack.Peek() == element)
			{
				Debug.LogError("Internal error. Trying to destroy object that is already released to pool.");
			}
			if (this.m_ActionOnRelease != null)
			{
				this.m_ActionOnRelease(element);
			}
			this.m_Stack.Push(element);
		}

		// Token: 0x0400408F RID: 16527
		private readonly UnityAction<T> m_ActionOnGet;

		// Token: 0x04004090 RID: 16528
		private readonly UnityAction<T> m_ActionOnRelease;

		// Token: 0x04004091 RID: 16529
		private readonly Stack<T> m_Stack = new Stack<T>();
	}
}
