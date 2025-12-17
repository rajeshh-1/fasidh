using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using ICSharpCode.SharpZipLib.Core;
using ICSharpCode.SharpZipLib.Zip;
using UnityEngine;

namespace Axie
{
	// Token: 0x02001087 RID: 4231
	public class RemoteDataSystem : IRemoteDataSystem
	{
		// Token: 0x170016A0 RID: 5792
		// (get) Token: 0x06008244 RID: 33348 RVA: 0x00129B0F File Offset: 0x00127D0F
		private string FolderPath
		{
			get
			{
				return Path.Combine(Application.persistentDataPath, "remote");
			}
		}

		// Token: 0x170016A1 RID: 5793
		// (get) Token: 0x06008245 RID: 33349 RVA: 0x00129B20 File Offset: 0x00127D20
		// (set) Token: 0x06008246 RID: 33350 RVA: 0x00129B28 File Offset: 0x00127D28
		public string LocalETag { get; private set; }

		// Token: 0x170016A2 RID: 5794
		// (get) Token: 0x06008247 RID: 33351 RVA: 0x00129B31 File Offset: 0x00127D31
		// (set) Token: 0x06008248 RID: 33352 RVA: 0x00129B39 File Offset: 0x00127D39
		public string RemoteETag { get; private set; }

		// Token: 0x170016A3 RID: 5795
		// (get) Token: 0x06008249 RID: 33353 RVA: 0x00129B42 File Offset: 0x00127D42
		public bool HasUpdate
		{
			get
			{
				return this.LocalETag != this.RemoteETag;
			}
		}

		// Token: 0x170016A4 RID: 5796
		// (get) Token: 0x0600824A RID: 33354 RVA: 0x00129B55 File Offset: 0x00127D55
		// (set) Token: 0x0600824B RID: 33355 RVA: 0x00129B5D File Offset: 0x00127D5D
		public Dictionary<string, byte[]> Content { get; private set; }

		// Token: 0x0600824C RID: 33356 RVA: 0x00129B66 File Offset: 0x00127D66
		public RemoteDataSystem(string baseUrl)
		{
			this._baseUrl = baseUrl;
		}

		// Token: 0x0600824D RID: 33357 RVA: 0x00129B78 File Offset: 0x00127D78
		public Task InitAsync()
		{
			RemoteDataSystem.<InitAsync>d__18 <InitAsync>d__;
			<InitAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<InitAsync>d__.<>4__this = this;
			<InitAsync>d__.<>1__state = -1;
			<InitAsync>d__.<>t__builder.Start<RemoteDataSystem.<InitAsync>d__18>(ref <InitAsync>d__);
			return <InitAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600824E RID: 33358 RVA: 0x00129BBB File Offset: 0x00127DBB
		public void ReleaseRawContent()
		{
			this.Content = null;
		}

		// Token: 0x0600824F RID: 33359 RVA: 0x00129BC4 File Offset: 0x00127DC4
		public Task<bool> CheckForUpdateAsync()
		{
			RemoteDataSystem.<CheckForUpdateAsync>d__20 <CheckForUpdateAsync>d__;
			<CheckForUpdateAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<CheckForUpdateAsync>d__.<>4__this = this;
			<CheckForUpdateAsync>d__.<>1__state = -1;
			<CheckForUpdateAsync>d__.<>t__builder.Start<RemoteDataSystem.<CheckForUpdateAsync>d__20>(ref <CheckForUpdateAsync>d__);
			return <CheckForUpdateAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06008250 RID: 33360 RVA: 0x00129C07 File Offset: 0x00127E07
		private byte[] TryLoadFromLocal(string localPath)
		{
			if (!File.Exists(localPath))
			{
				return null;
			}
			return File.ReadAllBytes(localPath);
		}

		// Token: 0x06008251 RID: 33361 RVA: 0x00129C1C File Offset: 0x00127E1C
		private Task<byte[]> TryDownloadFromRemote(string url)
		{
			RemoteDataSystem.<TryDownloadFromRemote>d__22 <TryDownloadFromRemote>d__;
			<TryDownloadFromRemote>d__.<>t__builder = AsyncTaskMethodBuilder<byte[]>.Create();
			<TryDownloadFromRemote>d__.url = url;
			<TryDownloadFromRemote>d__.<>1__state = -1;
			<TryDownloadFromRemote>d__.<>t__builder.Start<RemoteDataSystem.<TryDownloadFromRemote>d__22>(ref <TryDownloadFromRemote>d__);
			return <TryDownloadFromRemote>d__.<>t__builder.Task;
		}

		// Token: 0x06008252 RID: 33362 RVA: 0x00129C5F File Offset: 0x00127E5F
		private string GetFilePathWithEtag(string etag)
		{
			return Path.Combine(this.FolderPath, "remote.data." + etag);
		}

		// Token: 0x06008253 RID: 33363 RVA: 0x00129C78 File Offset: 0x00127E78
		public void DeleteObsoleteFilesExcept(string etag)
		{
			string filePathWithEtag = this.GetFilePathWithEtag(etag);
			foreach (string text in Directory.GetFiles(this.FolderPath, "remote.data.*"))
			{
				if (!(text == filePathWithEtag))
				{
					File.Delete(text);
				}
			}
		}

		// Token: 0x06008254 RID: 33364 RVA: 0x00129CBF File Offset: 0x00127EBF
		private void SaveFile(string etag, byte[] content)
		{
			string filePathWithEtag = this.GetFilePathWithEtag(etag);
			Directory.CreateDirectory(this.FolderPath);
			File.WriteAllBytes(filePathWithEtag, content);
		}

		// Token: 0x06008255 RID: 33365 RVA: 0x00129CDC File Offset: 0x00127EDC
		private Dictionary<string, byte[]> ParseResult(byte[] fileContent)
		{
			Dictionary<string, byte[]> result;
			try
			{
				Dictionary<string, byte[]> dictionary = new Dictionary<string, byte[]>();
				string text = "remote/";
				string[] source = new string[]
				{
					".csv",
					".json"
				};
				long num = 0L;
				using (MemoryStream memoryStream = new MemoryStream(fileContent))
				{
					using (ZipInputStream zipInputStream = new ZipInputStream(memoryStream))
					{
						zipInputStream.Password = "@xi31nf1n1ty";
						for (;;)
						{
							ZipEntry nextEntry = zipInputStream.GetNextEntry();
							if (nextEntry == null)
							{
								break;
							}
							string text2 = nextEntry.Name;
							if (!string.IsNullOrEmpty(text2))
							{
								string extension = Path.GetExtension(text2);
								if (source.Any((string ext) => extension == ext))
								{
									if (text2.StartsWith(text))
									{
										text2 = text2.Substring(text.Length);
									}
									byte[] array = new byte[nextEntry.Size];
									num += nextEntry.Size;
									StreamUtils.ReadFully(zipInputStream, array);
									dictionary.Add(text2, array);
								}
							}
						}
						result = dictionary;
					}
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				result = null;
			}
			return result;
		}

		// Token: 0x06008256 RID: 33366 RVA: 0x00129E14 File Offset: 0x00128014
		private Task<string> GetETagAsync()
		{
			RemoteDataSystem.<GetETagAsync>d__27 <GetETagAsync>d__;
			<GetETagAsync>d__.<>t__builder = AsyncTaskMethodBuilder<string>.Create();
			<GetETagAsync>d__.<>4__this = this;
			<GetETagAsync>d__.<>1__state = -1;
			<GetETagAsync>d__.<>t__builder.Start<RemoteDataSystem.<GetETagAsync>d__27>(ref <GetETagAsync>d__);
			return <GetETagAsync>d__.<>t__builder.Task;
		}

		// Token: 0x04003BBC RID: 15292
		private string _baseUrl;
	}
}
