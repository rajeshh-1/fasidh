using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Core;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E12 RID: 3602
	[JsonObject]
	public class DataList<T> : Data, IDataList, IEnumerable, IEnumerable<T>
	{
		// Token: 0x17001529 RID: 5417
		// (get) Token: 0x060078DE RID: 30942 RVA: 0x0010D891 File Offset: 0x0010BA91
		[JsonIgnore]
		public int Count
		{
			get
			{
				return this._items.Count;
			}
		}

		// Token: 0x1700152A RID: 5418
		// (get) Token: 0x060078DF RID: 30943 RVA: 0x0010D89E File Offset: 0x0010BA9E
		[JsonIgnore]
		public virtual ReadOnlyCollection<T> Items
		{
			get
			{
				return this._items.AsReadOnly();
			}
		}

		// Token: 0x1700152B RID: 5419
		// (get) Token: 0x060078E0 RID: 30944 RVA: 0x0010D8AB File Offset: 0x0010BAAB
		[JsonIgnore]
		public List<T> UnsafeItems
		{
			get
			{
				return this._items ?? new List<T>();
			}
		}

		// Token: 0x1700152C RID: 5420
		// (get) Token: 0x060078E1 RID: 30945 RVA: 0x0010D8BC File Offset: 0x0010BABC
		[JsonIgnore]
		public Type DataType
		{
			get
			{
				return typeof(T);
			}
		}

		// Token: 0x060078E2 RID: 30946 RVA: 0x0010D8C8 File Offset: 0x0010BAC8
		public virtual void SetItems(IEnumerable<T> items)
		{
			this._items = new List<T>(items);
		}

		// Token: 0x060078E3 RID: 30947 RVA: 0x0010D8D6 File Offset: 0x0010BAD6
		public virtual void Add(T item)
		{
			this._items.Add(item);
		}

		// Token: 0x060078E4 RID: 30948 RVA: 0x0010D8E4 File Offset: 0x0010BAE4
		public virtual void AddRange(IEnumerable<T> items)
		{
			this._items.AddRange(items);
		}

		// Token: 0x060078E5 RID: 30949 RVA: 0x0010D8F2 File Offset: 0x0010BAF2
		public void SetItems(IEnumerable<object> items)
		{
			this.SetItems(items.Cast<T>());
		}

		// Token: 0x060078E6 RID: 30950 RVA: 0x0010D900 File Offset: 0x0010BB00
		public T Find(Predicate<T> match)
		{
			return this._items.Find(match);
		}

		// Token: 0x060078E7 RID: 30951 RVA: 0x0010D90E File Offset: 0x0010BB0E
		public void Sort(Comparison<T> comparison)
		{
			this._items.Sort(comparison);
		}

		// Token: 0x060078E8 RID: 30952 RVA: 0x0010D91C File Offset: 0x0010BB1C
		public List<T> FindAll(Predicate<T> match)
		{
			return this._items.FindAll(match);
		}

		// Token: 0x060078E9 RID: 30953 RVA: 0x0010D92A File Offset: 0x0010BB2A
		public int FindIndex(Predicate<T> match)
		{
			return this._items.FindIndex(match);
		}

		// Token: 0x060078EA RID: 30954 RVA: 0x0010D938 File Offset: 0x0010BB38
		public IEnumerator<T> GetEnumerator()
		{
			return this._items.GetEnumerator();
		}

		// Token: 0x060078EB RID: 30955 RVA: 0x0010D938 File Offset: 0x0010BB38
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this._items.GetEnumerator();
		}

		// Token: 0x040033E8 RID: 13288
		[JsonProperty]
		protected List<T> _items = new List<T>();
	}
}
