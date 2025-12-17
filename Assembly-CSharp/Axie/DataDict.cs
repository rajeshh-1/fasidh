using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E13 RID: 3603
	public class DataDict<T> : DataList<T> where T : IIdentifiable
	{
		// Token: 0x1700152D RID: 5421
		// (get) Token: 0x060078ED RID: 30957 RVA: 0x0010D95D File Offset: 0x0010BB5D
		[JsonIgnore]
		public Dictionary<string, T> UnsafeDict
		{
			get
			{
				return this._itemDict;
			}
		}

		// Token: 0x060078EE RID: 30958 RVA: 0x0010D965 File Offset: 0x0010BB65
		public override void SetItems(IEnumerable<T> items)
		{
			base.SetItems(items);
			this.UpdateDict();
		}

		// Token: 0x060078EF RID: 30959 RVA: 0x0010D974 File Offset: 0x0010BB74
		public bool Has(string id)
		{
			return this._itemDict.ContainsKey(id);
		}

		// Token: 0x060078F0 RID: 30960 RVA: 0x0010D984 File Offset: 0x0010BB84
		public T Get(string id)
		{
			T result;
			this.TryGet(id, out result);
			return result;
		}

		// Token: 0x060078F1 RID: 30961 RVA: 0x0010D99C File Offset: 0x0010BB9C
		public T Get(int id)
		{
			return this.Get(id.ToString());
		}

		// Token: 0x060078F2 RID: 30962 RVA: 0x0010D9AB File Offset: 0x0010BBAB
		public bool TryGet(int id, out T item)
		{
			return this.TryGet(id.ToString(), out item);
		}

		// Token: 0x060078F3 RID: 30963 RVA: 0x0010D9BB File Offset: 0x0010BBBB
		public bool TryGet(string id, out T item)
		{
			if (id == null)
			{
				item = default(T);
				return false;
			}
			return this._itemDict.TryGetValue(id, out item);
		}

		// Token: 0x060078F4 RID: 30964 RVA: 0x0010D9D6 File Offset: 0x0010BBD6
		public override void Add(T item)
		{
			base.Add(item);
			this._itemDict[item.Id] = item;
		}

		// Token: 0x060078F5 RID: 30965 RVA: 0x0010D9F8 File Offset: 0x0010BBF8
		public override void AddRange(IEnumerable<T> items)
		{
			base.AddRange(items);
			foreach (T value in items)
			{
				this._itemDict[value.Id] = value;
			}
		}

		// Token: 0x060078F6 RID: 30966 RVA: 0x0010DA5C File Offset: 0x0010BC5C
		[OnDeserialized]
		private void OnDeserialized(StreamingContext _)
		{
			this.OnDeserialized();
			this.UpdateDict();
		}

		// Token: 0x060078F7 RID: 30967 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void OnDeserialized()
		{
		}

		// Token: 0x060078F8 RID: 30968 RVA: 0x0010DA6A File Offset: 0x0010BC6A
		protected virtual void UpdateDict()
		{
			this._itemDict = this._items.ToSafeDictionary<T>();
		}

		// Token: 0x040033E9 RID: 13289
		[JsonIgnore]
		protected Dictionary<string, T> _itemDict = new Dictionary<string, T>();
	}
}
