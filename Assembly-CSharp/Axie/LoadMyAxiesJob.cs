using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Core;

namespace Axie
{
	// Token: 0x02000F98 RID: 3992
	public class LoadMyAxiesJob : AsyncJob
	{
		// Token: 0x1700165A RID: 5722
		// (get) Token: 0x06007E77 RID: 32375 RVA: 0x0011B8CC File Offset: 0x00119ACC
		public override float Weight
		{
			get
			{
				return 5f;
			}
		}

		// Token: 0x06007E78 RID: 32376 RVA: 0x0011B8D4 File Offset: 0x00119AD4
		protected override Task ExecuteAsync()
		{
			LoadMyAxiesJob.<ExecuteAsync>d__2 <ExecuteAsync>d__;
			<ExecuteAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ExecuteAsync>d__.<>1__state = -1;
			<ExecuteAsync>d__.<>t__builder.Start<LoadMyAxiesJob.<ExecuteAsync>d__2>(ref <ExecuteAsync>d__);
			return <ExecuteAsync>d__.<>t__builder.Task;
		}
	}
}
