using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Axie
{
	// Token: 0x02000B6B RID: 2923
	public abstract class DataFilterRule<T>
	{
		// Token: 0x17001266 RID: 4710
		// (get) Token: 0x06006B89 RID: 27529 RVA: 0x0001EC0C File Offset: 0x0001CE0C
		public virtual int Priority
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17001267 RID: 4711
		// (get) Token: 0x06006B8A RID: 27530 RVA: 0x000E2306 File Offset: 0x000E0506
		public ReadOnlyCollection<T> Items
		{
			get
			{
				return this._items.AsReadOnly();
			}
		}

		// Token: 0x17001268 RID: 4712
		// (get) Token: 0x06006B8B RID: 27531 RVA: 0x000E2313 File Offset: 0x000E0513
		// (set) Token: 0x06006B8C RID: 27532 RVA: 0x000E231B File Offset: 0x000E051B
		public bool Enable { get; set; }

		// Token: 0x17001269 RID: 4713
		// (get) Token: 0x06006B8D RID: 27533 RVA: 0x000E2324 File Offset: 0x000E0524
		// (set) Token: 0x06006B8E RID: 27534 RVA: 0x000E232C File Offset: 0x000E052C
		public bool IsModified { get; set; }

		// Token: 0x06006B8F RID: 27535 RVA: 0x000E2338 File Offset: 0x000E0538
		public ReadOnlyCollection<T> Filter(IEnumerable<T> items)
		{
			this._items.Clear();
			foreach (T item in items)
			{
				if (this.IsMatch(item))
				{
					this._items.Add(item);
				}
			}
			return this._items.AsReadOnly();
		}

		// Token: 0x06006B90 RID: 27536
		public abstract bool IsMatch(T item);

		// Token: 0x04002B44 RID: 11076
		private List<T> _items = new List<T>();
	}
}
