using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

namespace Core
{
	// Token: 0x020013E2 RID: 5090
	public class MonoPool<T> : IPool<T> where T : Component
	{
		// Token: 0x170018C5 RID: 6341
		// (get) Token: 0x0600920A RID: 37386 RVA: 0x0015DDF0 File Offset: 0x0015BFF0
		public Pool<T> Pool
		{
			get
			{
				return this._pool;
			}
		}

		// Token: 0x170018C6 RID: 6342
		// (get) Token: 0x0600920B RID: 37387 RVA: 0x0015DDF8 File Offset: 0x0015BFF8
		public ReadOnlyCollection<T> ActiveItems
		{
			get
			{
				return this._activeItems.AsReadOnly();
			}
		}

		// Token: 0x0600920C RID: 37388 RVA: 0x0015DE08 File Offset: 0x0015C008
		public MonoPool(Func<T> FuncCreateItem)
		{
			Pool<T> pool = new Pool<T>(FuncCreateItem);
			pool.ActionOnInit = delegate(T mono)
			{
				mono.gameObject.SetActive(true);
			};
			pool.ActionOnRelease = delegate(T mono)
			{
				mono.gameObject.SetActive(false);
			};
			this._pool = pool;
		}

		// Token: 0x0600920D RID: 37389 RVA: 0x0012453E File Offset: 0x0012273E
		public void Clear()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600920E RID: 37390 RVA: 0x0015DE7C File Offset: 0x0015C07C
		public T Get()
		{
			T t = this._pool.Get();
			t.transform.SetAsLastSibling();
			this._activeItems.Add(t);
			return t;
		}

		// Token: 0x0600920F RID: 37391 RVA: 0x0015DEB2 File Offset: 0x0015C0B2
		public void Release(T item)
		{
			this._activeItems.Remove(item);
			this._pool.Release(item);
		}

		// Token: 0x06009210 RID: 37392 RVA: 0x0015DECD File Offset: 0x0015C0CD
		public void ReleaseActiveItems()
		{
			List<T> list = ListPool<T>.Get();
			list.AddRange(this._activeItems);
			list.ForEach(delegate(T item)
			{
				this.Release(item);
			});
			ListPool<T>.Release(list);
		}

		// Token: 0x04004715 RID: 18197
		private Pool<T> _pool;

		// Token: 0x04004716 RID: 18198
		private List<T> _activeItems = new List<T>();
	}
}
