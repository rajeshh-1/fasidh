using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Core;

namespace Axie
{
	// Token: 0x02000F68 RID: 3944
	public class DownloadFile : AsyncJob
	{
		// Token: 0x17001642 RID: 5698
		// (get) Token: 0x06007DDD RID: 32221 RVA: 0x0011975C File Offset: 0x0011795C
		// (set) Token: 0x06007DDE RID: 32222 RVA: 0x00119764 File Offset: 0x00117964
		public byte[] Result { get; private set; }

		// Token: 0x06007DDF RID: 32223 RVA: 0x0011976D File Offset: 0x0011796D
		public DownloadFile(string url)
		{
			this._url = url;
		}

		// Token: 0x06007DE0 RID: 32224 RVA: 0x0011977C File Offset: 0x0011797C
		protected override Task ExecuteAsync()
		{
			DownloadFile.<ExecuteAsync>d__6 <ExecuteAsync>d__;
			<ExecuteAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ExecuteAsync>d__.<>4__this = this;
			<ExecuteAsync>d__.<>1__state = -1;
			<ExecuteAsync>d__.<>t__builder.Start<DownloadFile.<ExecuteAsync>d__6>(ref <ExecuteAsync>d__);
			return <ExecuteAsync>d__.<>t__builder.Task;
		}

		// Token: 0x04003859 RID: 14425
		private string _url;
	}
}
