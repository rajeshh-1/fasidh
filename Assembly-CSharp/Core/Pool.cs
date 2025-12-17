using System;
using System.Collections.Generic;

namespace Core
{
	// Token: 0x020013E4 RID: 5092
	public class Pool<T> : IPool<T>
	{
		// Token: 0x170018C7 RID: 6343
		// (get) Token: 0x06009216 RID: 37398 RVA: 0x0015DF32 File Offset: 0x0015C132
		// (set) Token: 0x06009217 RID: 37399 RVA: 0x0015DF3A File Offset: 0x0015C13A
		public Action<T> ActionOnInit { get; set; }

		// Token: 0x170018C8 RID: 6344
		// (get) Token: 0x06009218 RID: 37400 RVA: 0x0015DF43 File Offset: 0x0015C143
		// (set) Token: 0x06009219 RID: 37401 RVA: 0x0015DF4B File Offset: 0x0015C14B
		public Action<T> ActionOnRelease { get; set; }

		// Token: 0x170018C9 RID: 6345
		// (get) Token: 0x0600921A RID: 37402 RVA: 0x0015DF54 File Offset: 0x0015C154
		// (set) Token: 0x0600921B RID: 37403 RVA: 0x0015DF5C File Offset: 0x0015C15C
		public Action<T> ActionOnDestroy { get; set; }

		// Token: 0x0600921C RID: 37404 RVA: 0x0015DF65 File Offset: 0x0015C165
		public Pool(Func<T> FuncCreateItem)
		{
			this._funcCreateItem = FuncCreateItem;
		}

		// Token: 0x0600921D RID: 37405 RVA: 0x0015DF80 File Offset: 0x0015C180
		public void Populate(int capacity)
		{
			for (int i = this._items.Count; i < capacity; i++)
			{
				this._items.Enqueue(this.CreateItem());
			}
		}

		// Token: 0x0600921E RID: 37406 RVA: 0x0015DFB4 File Offset: 0x0015C1B4
		public T Get()
		{
			T t;
			if (!this._items.TryDequeue(out t))
			{
				t = this.CreateItem();
			}
			Action<T> actionOnInit = this.ActionOnInit;
			if (actionOnInit != null)
			{
				actionOnInit(t);
			}
			return t;
		}

		// Token: 0x0600921F RID: 37407 RVA: 0x0015DFEA File Offset: 0x0015C1EA
		private T CreateItem()
		{
			return this._funcCreateItem();
		}

		// Token: 0x06009220 RID: 37408 RVA: 0x0015DFF7 File Offset: 0x0015C1F7
		public void Release(T item)
		{
			Action<T> actionOnRelease = this.ActionOnRelease;
			if (actionOnRelease != null)
			{
				actionOnRelease(item);
			}
			this._items.Enqueue(item);
		}

		// Token: 0x06009221 RID: 37409 RVA: 0x0015E018 File Offset: 0x0015C218
		public void Release(IEnumerable<T> items)
		{
			foreach (T item in items)
			{
				this.Release(item);
			}
		}

		// Token: 0x06009222 RID: 37410 RVA: 0x0015E060 File Offset: 0x0015C260
		public void Clear()
		{
			foreach (T obj in this._items)
			{
				Action<T> actionOnDestroy = this.ActionOnDestroy;
				if (actionOnDestroy != null)
				{
					actionOnDestroy(obj);
				}
			}
			this._items.Clear();
		}

		// Token: 0x0400471A RID: 18202
		private Queue<T> _items = new Queue<T>();

		// Token: 0x0400471B RID: 18203
		private Func<T> _funcCreateItem;
	}
}
