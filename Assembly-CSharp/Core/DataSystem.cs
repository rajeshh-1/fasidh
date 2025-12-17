using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Core
{
	// Token: 0x020013B5 RID: 5045
	public class DataSystem
	{
		// Token: 0x1700189D RID: 6301
		// (get) Token: 0x06009148 RID: 37192 RVA: 0x0015C1E4 File Offset: 0x0015A3E4
		private LogChannel Logger
		{
			get
			{
				return Log.Get("Data");
			}
		}

		// Token: 0x1700189E RID: 6302
		// (get) Token: 0x06009149 RID: 37193 RVA: 0x0015C1F0 File Offset: 0x0015A3F0
		public DataTypeCallback OnSet
		{
			get
			{
				return this._callbacks[DataEvent.Set];
			}
		}

		// Token: 0x1700189F RID: 6303
		// (get) Token: 0x0600914A RID: 37194 RVA: 0x0015C1FE File Offset: 0x0015A3FE
		public DataTypeCallback OnChange
		{
			get
			{
				return this._callbacks[DataEvent.Change];
			}
		}

		// Token: 0x170018A0 RID: 6304
		// (get) Token: 0x0600914B RID: 37195 RVA: 0x0015C20C File Offset: 0x0015A40C
		public DataTypeCallback OnRemove
		{
			get
			{
				return this._callbacks[DataEvent.Remove];
			}
		}

		// Token: 0x0600914C RID: 37196 RVA: 0x0015C21C File Offset: 0x0015A41C
		public DataSystem()
		{
			Runner.ScheduleLateUpdate(new Action(this.CheckDirty));
		}

		// Token: 0x0600914D RID: 37197 RVA: 0x0015C285 File Offset: 0x0015A485
		public void AddRepo(IDataRepository repository)
		{
			repository.Init(this);
			this._repositories.Add(repository);
		}

		// Token: 0x0600914E RID: 37198 RVA: 0x0015C29A File Offset: 0x0015A49A
		public T GetRepo<T>() where T : IDataRepository
		{
			return (T)((object)this._repositories.FirstOrDefault((IDataRepository repo) => repo.GetType() == typeof(T)));
		}

		// Token: 0x0600914F RID: 37199 RVA: 0x0015C2CB File Offset: 0x0015A4CB
		public bool Has<T>(string key = null) where T : Data
		{
			if (key == null)
			{
				key = string.Empty;
			}
			return this.GetCollection(typeof(T)).ContainsKey(key);
		}

		// Token: 0x06009150 RID: 37200 RVA: 0x0015C2F0 File Offset: 0x0015A4F0
		public void Set(Data data, string key = null)
		{
			if (data == null)
			{
				return;
			}
			if (key == null)
			{
				key = string.Empty;
			}
			Dictionary<string, Data> collection = this.GetCollection(data.GetType());
			if (collection.ContainsKey(key))
			{
				data.MarkDirty();
			}
			collection[key] = data;
			this._callbacks[DataEvent.Set].Emit(data);
		}

		// Token: 0x06009151 RID: 37201 RVA: 0x0015C33F File Offset: 0x0015A53F
		public bool TryGet<T>(out T value) where T : Data, new()
		{
			return this.TryGet<T>(null, out value);
		}

		// Token: 0x06009152 RID: 37202 RVA: 0x0015C349 File Offset: 0x0015A549
		public bool TryGet<T>(string key, out T value) where T : Data, new()
		{
			value = default(T);
			if (!this.Has<T>(key))
			{
				return false;
			}
			value = (T)((object)this.GetFromCache(typeof(T), key));
			return true;
		}

		// Token: 0x06009153 RID: 37203 RVA: 0x0015C37C File Offset: 0x0015A57C
		public T Get<T>(string key = null) where T : Data, new()
		{
			if (key == null)
			{
				key = string.Empty;
			}
			Type typeFromHandle = typeof(T);
			Data data = this.GetFromCache(typeFromHandle, key);
			if (data == null)
			{
				data = (this.GetFromRepo(typeFromHandle, key) ?? Activator.CreateInstance<T>());
				data.Key = key;
				this.Set(data, key);
			}
			return (T)((object)data);
		}

		// Token: 0x06009154 RID: 37204 RVA: 0x0015C3D8 File Offset: 0x0015A5D8
		public Task<T> GetAsync<T>(string key = null) where T : Data, new()
		{
			DataSystem.<GetAsync>d__19<T> <GetAsync>d__;
			<GetAsync>d__.<>t__builder = AsyncTaskMethodBuilder<T>.Create();
			<GetAsync>d__.<>4__this = this;
			<GetAsync>d__.key = key;
			<GetAsync>d__.<>1__state = -1;
			<GetAsync>d__.<>t__builder.Start<DataSystem.<GetAsync>d__19<T>>(ref <GetAsync>d__);
			return <GetAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06009155 RID: 37205 RVA: 0x0015C424 File Offset: 0x0015A624
		private Data GetFromCache(Type type, string key)
		{
			Data result;
			this.GetCollection(type).TryGetValue(key, out result);
			return result;
		}

		// Token: 0x06009156 RID: 37206 RVA: 0x0015C444 File Offset: 0x0015A644
		private Data GetFromRepo(Type type, string key)
		{
			IDataRepository dataRepository = this._repositories.FirstOrDefault((IDataRepository repo) => repo.CanGet(type, key));
			if (dataRepository == null)
			{
				return null;
			}
			return dataRepository.Get(type, key);
		}

		// Token: 0x06009157 RID: 37207 RVA: 0x0015C494 File Offset: 0x0015A694
		private Task<Data> GetFromRepoAsync(Type type, string key)
		{
			DataSystem.<GetFromRepoAsync>d__22 <GetFromRepoAsync>d__;
			<GetFromRepoAsync>d__.<>t__builder = AsyncTaskMethodBuilder<Data>.Create();
			<GetFromRepoAsync>d__.<>4__this = this;
			<GetFromRepoAsync>d__.type = type;
			<GetFromRepoAsync>d__.key = key;
			<GetFromRepoAsync>d__.<>1__state = -1;
			<GetFromRepoAsync>d__.<>t__builder.Start<DataSystem.<GetFromRepoAsync>d__22>(ref <GetFromRepoAsync>d__);
			return <GetFromRepoAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06009158 RID: 37208 RVA: 0x0015C4E8 File Offset: 0x0015A6E8
		public bool Remove<T>(string key = null) where T : Data
		{
			if (key == null)
			{
				key = string.Empty;
			}
			Type typeFromHandle = typeof(T);
			Dictionary<string, Data> collection = this.GetCollection(typeFromHandle);
			Data data;
			if (!collection.TryGetValue(key, out data))
			{
				return false;
			}
			collection.Remove(key);
			this._callbacks[DataEvent.Remove].Emit(data);
			return true;
		}

		// Token: 0x06009159 RID: 37209 RVA: 0x0015C53C File Offset: 0x0015A73C
		public int RemoveAll<T>() where T : Data
		{
			Type typeFromHandle = typeof(T);
			Dictionary<string, Data> collection = this.GetCollection(typeFromHandle);
			this._cache.Remove(typeFromHandle);
			collection.ForEach(delegate(KeyValuePair<string, Data> item)
			{
				this._callbacks[DataEvent.Remove].Emit(item.Value);
			});
			return collection.Count;
		}

		// Token: 0x0600915A RID: 37210 RVA: 0x0015C580 File Offset: 0x0015A780
		public IEnumerable<string> Keys<T>() where T : Data
		{
			return this.GetCollection(typeof(T)).Keys;
		}

		// Token: 0x0600915B RID: 37211 RVA: 0x0015C597 File Offset: 0x0015A797
		public IEnumerable<T> Values<T>() where T : Data
		{
			return this.GetCollection(typeof(T)).Values.Cast<T>();
		}

		// Token: 0x0600915C RID: 37212 RVA: 0x0015C5B4 File Offset: 0x0015A7B4
		public List<Data> UnsafeGetAllData()
		{
			List<Data> list = new List<Data>();
			foreach (Dictionary<string, Data> dictionary in this._cache.Values)
			{
				list.AddRange(dictionary.Values);
			}
			return list;
		}

		// Token: 0x0600915D RID: 37213 RVA: 0x0015C618 File Offset: 0x0015A818
		private Dictionary<string, Data> GetCollection(Type type)
		{
			Dictionary<string, Data> result;
			if (!this._cache.TryGetValue(type, out result))
			{
				result = (this._cache[type] = new Dictionary<string, Data>());
			}
			return result;
		}

		// Token: 0x0600915E RID: 37214 RVA: 0x0015C64C File Offset: 0x0015A84C
		public void CheckDirty()
		{
			foreach (Dictionary<string, Data> dictionary in this._cache.Values)
			{
				foreach (Data data in dictionary.Values)
				{
					if (data.IsDirty)
					{
						data.Version += 1L;
						data.IsDirty = false;
						this._callbacks[DataEvent.Change].Emit(data);
					}
				}
			}
		}

		// Token: 0x040046AD RID: 18093
		private Dictionary<Type, Dictionary<string, Data>> _cache = new Dictionary<Type, Dictionary<string, Data>>();

		// Token: 0x040046AE RID: 18094
		private readonly List<IDataRepository> _repositories = new List<IDataRepository>();

		// Token: 0x040046AF RID: 18095
		private Dictionary<DataEvent, DataTypeCallback> _callbacks = new Dictionary<DataEvent, DataTypeCallback>
		{
			{
				DataEvent.Set,
				new DataTypeCallback()
			},
			{
				DataEvent.Change,
				new DataTypeCallback()
			},
			{
				DataEvent.Remove,
				new DataTypeCallback()
			}
		};
	}
}
