using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

// Token: 0x020000AF RID: 175
public static class TaskExt
{
	// Token: 0x060005A5 RID: 1445 RVA: 0x0000F2E4 File Offset: 0x0000D4E4
	public static Task WaitUntil(Func<bool> action)
	{
		TaskExt.<WaitUntil>d__0 <WaitUntil>d__;
		<WaitUntil>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
		<WaitUntil>d__.action = action;
		<WaitUntil>d__.<>1__state = -1;
		<WaitUntil>d__.<>t__builder.Start<TaskExt.<WaitUntil>d__0>(ref <WaitUntil>d__);
		return <WaitUntil>d__.<>t__builder.Task;
	}
}
