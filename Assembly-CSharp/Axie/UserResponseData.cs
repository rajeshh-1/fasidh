using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02001071 RID: 4209
	public class UserResponseData<T> : ResponseData where T : IUserData
	{
		// Token: 0x17001695 RID: 5781
		// (get) Token: 0x060081E5 RID: 33253 RVA: 0x00128862 File Offset: 0x00126A62
		[JsonIgnore]
		public ReadOnlyCollection<T> Items
		{
			get
			{
				return this._items.AsReadOnly();
			}
		}

		// Token: 0x060081E6 RID: 33254 RVA: 0x0012886F File Offset: 0x00126A6F
		public void SetItems(List<T> items)
		{
			this._items = items;
			this._itemDict.Clear();
			this.UpdateDict(this._items);
		}

		// Token: 0x060081E7 RID: 33255 RVA: 0x00128890 File Offset: 0x00126A90
		private void UpdateDict(IReadOnlyList<T> items)
		{
			foreach (T value in items)
			{
				this._itemDict[value.Id] = value;
			}
		}

		// Token: 0x17001696 RID: 5782
		// (get) Token: 0x060081E8 RID: 33256 RVA: 0x001288EC File Offset: 0x00126AEC
		// (set) Token: 0x060081E9 RID: 33257 RVA: 0x0012891D File Offset: 0x00126B1D
		[JsonIgnore]
		public Range Range
		{
			get
			{
				if (this._range != null)
				{
					return this._range;
				}
				if (this._metadata != null)
				{
					return this._metadata;
				}
				this._range = new Range();
				return this._range;
			}
			set
			{
				this._range = value;
				this._metadata = null;
			}
		}

		// Token: 0x17001697 RID: 5783
		// (get) Token: 0x060081EA RID: 33258 RVA: 0x0012892D File Offset: 0x00126B2D
		public int count
		{
			get
			{
				return this.Items.Count;
			}
		}

		// Token: 0x060081EB RID: 33259 RVA: 0x0012893A File Offset: 0x00126B3A
		public virtual void Reset()
		{
			this._items.Clear();
			this._itemDict.Clear();
			this.Range = new Range();
		}

		// Token: 0x060081EC RID: 33260 RVA: 0x00128960 File Offset: 0x00126B60
		public void AddOrReplace(IReadOnlyList<T> list)
		{
			foreach (T t in list)
			{
				T item;
				if (this._itemDict.TryGetValue(t.Id, out item))
				{
					this._items.Remove(item);
					this._itemDict.Remove(t.Id);
				}
			}
			this.AddRange(list);
		}

		// Token: 0x060081ED RID: 33261 RVA: 0x001289EC File Offset: 0x00126BEC
		public virtual UserResponseData<T> AddRange(IReadOnlyList<T> list)
		{
			this._items.AddRange(list);
			this.UpdateDict(list);
			return this;
		}

		// Token: 0x060081EE RID: 33262 RVA: 0x00128A02 File Offset: 0x00126C02
		public virtual UserResponseData<T> Add(T item)
		{
			if (this._itemDict.TryAdd(item.Id, item))
			{
				this._items.Add(item);
			}
			return this;
		}

		// Token: 0x060081EF RID: 33263 RVA: 0x00128A2C File Offset: 0x00126C2C
		public void AddOrReplace(T item)
		{
			this.Remove(item.Id);
			this.Add(item);
		}

		// Token: 0x060081F0 RID: 33264 RVA: 0x00128A4C File Offset: 0x00126C4C
		public virtual void Remove(string id)
		{
			T t = this.Find(id);
			if (t == null)
			{
				return;
			}
			this._items.Remove(t);
			this._itemDict.Remove(id);
		}

		// Token: 0x060081F1 RID: 33265 RVA: 0x00128A84 File Offset: 0x00126C84
		public List<T> FindAll(Predicate<T> match)
		{
			return this._items.FindAll(match);
		}

		// Token: 0x060081F2 RID: 33266 RVA: 0x00128A94 File Offset: 0x00126C94
		public void RemoveAll(Predicate<T> match)
		{
			for (int i = this._items.Count - 1; i >= 0; i--)
			{
				T obj = this._items[i];
				if (match(obj))
				{
					this._itemDict.Remove(obj.Id);
					this._items.RemoveAt(i);
				}
			}
		}

		// Token: 0x060081F3 RID: 33267 RVA: 0x00128AF4 File Offset: 0x00126CF4
		public virtual T Find(int id)
		{
			string idString = id.ToString();
			return this.Items.FirstOrDefault((T x) => x.Id == idString);
		}

		// Token: 0x060081F4 RID: 33268 RVA: 0x00128B2C File Offset: 0x00126D2C
		public virtual T Find(string id)
		{
			if (id.IsNullOrEmpty())
			{
				return default(T);
			}
			T result;
			this._itemDict.TryGetValue(id, out result);
			return result;
		}

		// Token: 0x060081F5 RID: 33269 RVA: 0x00128B5C File Offset: 0x00126D5C
		public virtual bool Contains(string hash)
		{
			return !string.IsNullOrEmpty(hash) && this.Items.Any((T x) => x.Id == hash);
		}

		// Token: 0x060081F6 RID: 33270 RVA: 0x00128B9C File Offset: 0x00126D9C
		[OnDeserialized]
		private void OnDeserialized(StreamingContext _)
		{
			this.UpdateDict(this._items);
		}

		// Token: 0x060081F7 RID: 33271 RVA: 0x00128BAC File Offset: 0x00126DAC
		public virtual UserResponseData<T> MergeOld(UserResponseData<T> oldData)
		{
			if (this._items != null)
			{
				ReadOnlyCollection<T> items = oldData.Items;
				int i = 0;
				int count = items.Count;
				while (i < count)
				{
					T t = items[i];
					T t2;
					if (t != null && (!this._itemDict.TryGetValue(t.Id, out t2) || t2 == null))
					{
						this._items.Add(t);
						this._itemDict[t.Id] = t;
					}
					i++;
				}
			}
			return this;
		}

		// Token: 0x04003B8D RID: 15245
		[JsonProperty("_items")]
		protected List<T> _items = new List<T>();

		// Token: 0x04003B8E RID: 15246
		protected Dictionary<string, T> _itemDict = new Dictionary<string, T>();

		// Token: 0x04003B8F RID: 15247
		[JsonProperty("_range")]
		private Range _range;

		// Token: 0x04003B90 RID: 15248
		[JsonProperty("_metadata")]
		private Range _metadata;
	}
}
