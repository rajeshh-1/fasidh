using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Core
{
	// Token: 0x020013B4 RID: 5044
	internal static class DataStorageUtils
	{
		// Token: 0x0600913F RID: 37183 RVA: 0x0015C0B5 File Offset: 0x0015A2B5
		public static void EnsureFolder(string profile)
		{
			Directory.CreateDirectory(DataStorageUtils.GetFolderPath(profile));
		}

		// Token: 0x06009140 RID: 37184 RVA: 0x0015C0C3 File Offset: 0x0015A2C3
		public static string GetFolderPath(string profile)
		{
			return Path.Combine(Application.persistentDataPath, profile);
		}

		// Token: 0x06009141 RID: 37185 RVA: 0x0015C0D0 File Offset: 0x0015A2D0
		public static string GetFilePath(string profile, Data data)
		{
			return DataStorageUtils.GetFilePath(profile, DataStorageUtils.GetFileKey(data), data.Version);
		}

		// Token: 0x06009142 RID: 37186 RVA: 0x0015C0E4 File Offset: 0x0015A2E4
		public static string GetFilePath(string profile, string fileKey, long version)
		{
			string fileName = DataStorageUtils.GetFileName(fileKey, version);
			return Path.Combine(DataStorageUtils.GetFolderPath(profile), fileName);
		}

		// Token: 0x06009143 RID: 37187 RVA: 0x0015C105 File Offset: 0x0015A305
		public static string GetFileKey(Data data)
		{
			return DataStorageUtils.GetFileKey(data.GetType(), data.Key);
		}

		// Token: 0x06009144 RID: 37188 RVA: 0x0015C118 File Offset: 0x0015A318
		public static string GetFileKey(Type type, string key)
		{
			return type.FullName + "." + key;
		}

		// Token: 0x06009145 RID: 37189 RVA: 0x0015C12B File Offset: 0x0015A32B
		public static string GetFileName(string fileKey, long version)
		{
			return string.Format("{0}.{1}", fileKey, version);
		}

		// Token: 0x06009146 RID: 37190 RVA: 0x0015C140 File Offset: 0x0015A340
		public static Dictionary<string, List<long>> GetFileEntries(string profile)
		{
			Dictionary<string, List<long>> dictionary = new Dictionary<string, List<long>>();
			string[] files = Directory.GetFiles(DataStorageUtils.GetFolderPath(profile));
			for (int i = 0; i < files.Length; i++)
			{
				Match match = Regex.Match(Path.GetFileName(files[i]), "(.+)\\.([0-9]+)");
				long item;
				if (match.Success && long.TryParse(match.Groups[2].Value, out item))
				{
					string value = match.Groups[1].Value;
					List<long> list;
					if (!dictionary.TryGetValue(value, out list))
					{
						list = (dictionary[value] = new List<long>());
					}
					list.Add(item);
				}
			}
			return dictionary;
		}

		// Token: 0x06009147 RID: 37191 RVA: 0x0015C1DB File Offset: 0x0015A3DB
		public static bool IsTypeInherit(Type baseType, Type dataType)
		{
			return baseType.IsAssignableFrom(dataType);
		}

		// Token: 0x040046AC RID: 18092
		private const string kFilePattern = "(.+)\\.([0-9]+)";
	}
}
