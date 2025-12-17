using System;

namespace Axie
{
	// Token: 0x0200082F RID: 2095
	public class DismissCardParam : TransitionCardParam
	{
		// Token: 0x06005CA7 RID: 23719 RVA: 0x0001F936 File Offset: 0x0001DB36
		public override TransitionCardParam.TransitionType GetCode()
		{
			return TransitionCardParam.TransitionType.Dismiss;
		}
	}
}
