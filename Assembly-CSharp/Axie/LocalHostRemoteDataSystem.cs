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
	// Token: 0x0200108E RID: 4238
	public class LocalHostRemoteDataSystem : IRemoteDataSystem
	{
		// Token: 0x06008269 RID: 33385 RVA: 0x0012A3A0 File Offset: 0x001285A0
		public LocalHostRemoteDataSystem(string url)
		{
			this._url = url;
		}

		// Token: 0x170016A7 RID: 5799
		// (get) Token: 0x0600826A RID: 33386 RVA: 0x0001EC0C File Offset: 0x0001CE0C
		public bool HasUpdate
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170016A8 RID: 5800
		// (get) Token: 0x0600826B RID: 33387 RVA: 0x0012A3AF File Offset: 0x001285AF
		// (set) Token: 0x0600826C RID: 33388 RVA: 0x0012A3B7 File Offset: 0x001285B7
		public Dictionary<string, byte[]> Content { get; set; }

		// Token: 0x0600826D RID: 33389 RVA: 0x0012A398 File Offset: 0x00128598
		public Task<bool> CheckForUpdateAsync()
		{
			return Task.FromResult<bool>(false);
		}

		// Token: 0x0600826E RID: 33390 RVA: 0x000072EE File Offset: 0x000054EE
		public void DeleteObsoleteFilesExcept(string etag)
		{
		}

		// Token: 0x0600826F RID: 33391 RVA: 0x0012A3C0 File Offset: 0x001285C0
		public Task InitAsync()
		{
			LocalHostRemoteDataSystem.<InitAsync>d__10 <InitAsync>d__;
			<InitAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<InitAsync>d__.<>4__this = this;
			<InitAsync>d__.<>1__state = -1;
			<InitAsync>d__.<>t__builder.Start<LocalHostRemoteDataSystem.<InitAsync>d__10>(ref <InitAsync>d__);
			return <InitAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06008270 RID: 33392 RVA: 0x0012A404 File Offset: 0x00128604
		private Task<byte[]> TryDownloadFromRemote(string url)
		{
			LocalHostRemoteDataSystem.<TryDownloadFromRemote>d__11 <TryDownloadFromRemote>d__;
			<TryDownloadFromRemote>d__.<>t__builder = AsyncTaskMethodBuilder<byte[]>.Create();
			<TryDownloadFromRemote>d__.url = url;
			<TryDownloadFromRemote>d__.<>1__state = -1;
			<TryDownloadFromRemote>d__.<>t__builder.Start<LocalHostRemoteDataSystem.<TryDownloadFromRemote>d__11>(ref <TryDownloadFromRemote>d__);
			return <TryDownloadFromRemote>d__.<>t__builder.Task;
		}

		// Token: 0x06008271 RID: 33393 RVA: 0x000072EE File Offset: 0x000054EE
		public void ReleaseRawContent()
		{
		}

		// Token: 0x06008272 RID: 33394 RVA: 0x0012A448 File Offset: 0x00128648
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

		// Token: 0x04003BD7 RID: 15319
		private string _url;
	}
}
