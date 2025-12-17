using System;

namespace Axie
{
	// Token: 0x0200082E RID: 2094
	public class HideCardParam : TransitionCardParam
	{
		// Token: 0x06005CA5 RID: 23717 RVA: 0x0001F933 File Offset: 0x0001DB33
		public override TransitionCardParam.TransitionType GetCode()
		{
			return TransitionCardParam.TransitionType.Hide;
		}

		// Token: 0x04001DDA RID: 7642
		public CommonCard focusingCard;
	}
}
