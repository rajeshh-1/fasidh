using System;
using System.Collections;
using System.IO;
using System.IO.Compression;
using Core;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000C1E RID: 3102
	public class FetchZipReplayJob : CoroutineJob
	{
		// Token: 0x06006EF2 RID: 28402 RVA: 0x000EDBCA File Offset: 0x000EBDCA
		public FetchZipReplayJob(string url)
		{
			this._url = url;
		}

		// Token: 0x06006EF3 RID: 28403 RVA: 0x000EDBD9 File Offset: 0x000EBDD9
		protected override IEnumerator ExecuteCoroutine()
		{
			DownloadFileJob downloadFileJob = new DownloadFileJob(this._url, null, false);
			yield return downloadFileJob.StartAndWait();
			if (!downloadFileJob.Success)
			{
				yield break;
			}
			try
			{
				using (MemoryStream memoryStream = new MemoryStream())
				{
					using (MemoryStream memoryStream2 = new MemoryStream(downloadFileJob.Result))
					{
						using (DeflateStream deflateStream = new DeflateStream(memoryStream2, CompressionMode.Decompress))
						{
							deflateStream.CopyTo(memoryStream);
							this.Result = memoryStream.ToArray();
						}
					}
				}
				yield break;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				yield break;
			}
			yield break;
		}

		// Token: 0x04002D97 RID: 11671
		private readonly string _url;

		// Token: 0x04002D98 RID: 11672
		public byte[] Result;
	}
}
