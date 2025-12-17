using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Core
{
	// Token: 0x020013B1 RID: 5041
	public class DataStorage : IDataRepository
	{
		// Token: 0x0600912F RID: 37167 RVA: 0x0015BD4C File Offset: 0x00159F4C
		public DataStorage(Type baseType, string profile)
		{
			if (string.IsNullOrEmpty(profile))
			{
				throw new Exception("Profile can not be null!");
			}
			if (baseType == null)
			{
				throw new Exception("Data type can not be null!");
			}
			this._baseType = baseType;
			this._profile = profile;
			DataStorageUtils.EnsureFolder(this._profile);
			this._fileEntryMap = DataStorageUtils.GetFileEntries(this._profile);
		}

		// Token: 0x06009130 RID: 37168 RVA: 0x0015BDB6 File Offset: 0x00159FB6
		public void Init(DataSystem system)
		{
			system.OnChange.Connect<Data>(new Action<Data>(this.OnDataChanged));
			system.OnRemove.Connect<Data>(new Action<Data>(this.OnDataChanged));
		}

		// Token: 0x06009131 RID: 37169 RVA: 0x0015BDE8 File Offset: 0x00159FE8
		public bool CanGet(Type type, string key)
		{
			if (!DataStorageUtils.IsTypeInherit(this._baseType, type))
			{
				return false;
			}
			List<long> list;
			this._fileEntryMap.TryGetValue(DataStorageUtils.GetFileKey(type, key), out list);
			return list != null && list.Count > 0;
		}

		// Token: 0x06009132 RID: 37170 RVA: 0x0001EC0C File Offset: 0x0001CE0C
		public bool CanGetAsync(Type type, string key)
		{
			return false;
		}

		// Token: 0x06009133 RID: 37171 RVA: 0x0012453E File Offset: 0x0012273E
		public Task<Data> GetAsync(Type type, string key)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06009134 RID: 37172 RVA: 0x0015BE28 File Offset: 0x0015A028
		public Data Get(Type type, string key)
		{
			string fileKey = DataStorageUtils.GetFileKey(type, key);
			List<long> source;
			if (!this._fileEntryMap.TryGetValue(fileKey, out source))
			{
				return null;
			}
			foreach (long version in from v in source
			orderby v descending
			select v)
			{
				try
				{
					Data data = this.Load(fileKey, version);
					if (data != null)
					{
						return data;
					}
					this.DeleteFile(fileKey, version);
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
				}
			}
			return null;
		}

		// Token: 0x06009135 RID: 37173 RVA: 0x0015BEE0 File Offset: 0x0015A0E0
		private Data Load(string fileKey, long version)
		{
			string filePath = DataStorageUtils.GetFilePath(this._profile, fileKey, version);
			if (!File.Exists(filePath))
			{
				return null;
			}
			Log.Info("DataStorage", "Load file: " + Path.GetFileName(filePath), null);
			string json = File.ReadAllText(filePath);
			return this._serializer.Deserialize(json);
		}

		// Token: 0x06009136 RID: 37174 RVA: 0x0015BF33 File Offset: 0x0015A133
		private void OnDataChanged(Data data)
		{
			if (!DataStorageUtils.IsTypeInherit(this._baseType, data.GetType()))
			{
				return;
			}
			this.Save(data);
		}

		// Token: 0x06009137 RID: 37175 RVA: 0x0015BF50 File Offset: 0x0015A150
		private void OnDataRemoved(Data data)
		{
			if (!DataStorageUtils.IsTypeInherit(this._baseType, data.GetType()))
			{
				return;
			}
			string fileKey = DataStorageUtils.GetFileKey(data);
			List<long> list;
			this._fileEntryMap.TryGetValue(fileKey, out list);
			if (list != null)
			{
				list.ForEach(delegate(long version)
				{
					this.DeleteFile(fileKey, version);
				});
			}
		}

		// Token: 0x06009138 RID: 37176 RVA: 0x0015BFB4 File Offset: 0x0015A1B4
		private void Save(Data data)
		{
			string filePath = DataStorageUtils.GetFilePath(this._profile, data);
			string contents = this._serializer.Serialize(data);
			File.WriteAllText(filePath, contents);
			Log.Info("[DataStorage] Save file: " + Path.GetFileName(filePath), null);
			string fileKey = DataStorageUtils.GetFileKey(data);
			List<long> list;
			this._fileEntryMap.TryGetValue(fileKey, out list);
			if (list == null)
			{
				list = new List<long>();
			}
			list.Add(data.Version);
			while (list.Count > 3)
			{
				this.DeleteFile(fileKey, list.Min());
			}
		}

		// Token: 0x06009139 RID: 37177 RVA: 0x0015C03C File Offset: 0x0015A23C
		private void DeleteFile(string fileKey, long version)
		{
			string filePath = DataStorageUtils.GetFilePath(this._profile, fileKey, version);
			if (File.Exists(filePath))
			{
				File.Delete(filePath);
			}
			Log.Info("[DataStorage] Delete file: " + Path.GetFileName(filePath), null);
			List<long> list;
			this._fileEntryMap.TryGetValue(fileKey, out list);
			if (list != null)
			{
				list.Remove(version);
			}
		}

		// Token: 0x040046A3 RID: 18083
		private const int kMaxBackup = 3;

		// Token: 0x040046A4 RID: 18084
		private readonly string _profile;

		// Token: 0x040046A5 RID: 18085
		private readonly DataSerializer _serializer = new DataSerializer();

		// Token: 0x040046A6 RID: 18086
		private Dictionary<string, List<long>> _fileEntryMap;

		// Token: 0x040046A7 RID: 18087
		private readonly Type _baseType;
	}
}
