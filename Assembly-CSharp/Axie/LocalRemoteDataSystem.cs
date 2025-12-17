using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Axie
{
	// Token: 0x0200108D RID: 4237
	public class LocalRemoteDataSystem : IRemoteDataSystem
	{
		// Token: 0x170016A5 RID: 5797
		// (get) Token: 0x06008261 RID: 33377 RVA: 0x0001EC0C File Offset: 0x0001CE0C
		public bool HasUpdate
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170016A6 RID: 5798
		// (get) Token: 0x06008262 RID: 33378 RVA: 0x0012A30A File Offset: 0x0012850A
		// (set) Token: 0x06008263 RID: 33379 RVA: 0x0012A312 File Offset: 0x00128512
		public Dictionary<string, byte[]> Content { get; set; }

		// Token: 0x06008264 RID: 33380 RVA: 0x0012A31B File Offset: 0x0012851B
		public LocalRemoteDataSystem(string localFolderPath)
		{
			this._localFolderPath = localFolderPath;
		}

		// Token: 0x06008265 RID: 33381 RVA: 0x0012A32C File Offset: 0x0012852C
		public Task InitAsync()
		{
			this.Content = new Dictionary<string, byte[]>();
			foreach (string text in Directory.GetFiles(this._localFolderPath, "*.*", SearchOption.AllDirectories))
			{
				string key = text.Replace(this._localFolderPath, string.Empty).Trim('/');
				this.Content[key] = File.ReadAllBytes(text);
			}
			return Task.CompletedTask;
		}

		// Token: 0x06008266 RID: 33382 RVA: 0x0012A398 File Offset: 0x00128598
		public Task<bool> CheckForUpdateAsync()
		{
			return Task.FromResult<bool>(false);
		}

		// Token: 0x06008267 RID: 33383 RVA: 0x000072EE File Offset: 0x000054EE
		public void ReleaseRawContent()
		{
		}

		// Token: 0x06008268 RID: 33384 RVA: 0x000072EE File Offset: 0x000054EE
		public void DeleteObsoleteFilesExcept(string etag)
		{
		}

		// Token: 0x04003BD5 RID: 15317
		private string _localFolderPath;
	}
}
