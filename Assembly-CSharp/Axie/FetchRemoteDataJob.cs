using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Core;

namespace Axie
{
	// Token: 0x02000F76 RID: 3958
	public class FetchRemoteDataJob : AsyncJob
	{
		// Token: 0x1700164F RID: 5711
		// (get) Token: 0x06007E16 RID: 32278 RVA: 0x00119FDA File Offset: 0x001181DA
		public override float Weight
		{
			get
			{
				return 2f;
			}
		}

		// Token: 0x06007E17 RID: 32279 RVA: 0x00119FE4 File Offset: 0x001181E4
		protected override Task ExecuteAsync()
		{
			FetchRemoteDataJob.<ExecuteAsync>d__2 <ExecuteAsync>d__;
			<ExecuteAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ExecuteAsync>d__.<>4__this = this;
			<ExecuteAsync>d__.<>1__state = -1;
			<ExecuteAsync>d__.<>t__builder.Start<FetchRemoteDataJob.<ExecuteAsync>d__2>(ref <ExecuteAsync>d__);
			return <ExecuteAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06007E18 RID: 32280 RVA: 0x0011A028 File Offset: 0x00118228
		private Task ShowError()
		{
			FetchRemoteDataJob.<ShowError>d__3 <ShowError>d__;
			<ShowError>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ShowError>d__.<>1__state = -1;
			<ShowError>d__.<>t__builder.Start<FetchRemoteDataJob.<ShowError>d__3>(ref <ShowError>d__);
			return <ShowError>d__.<>t__builder.Task;
		}
	}
}
