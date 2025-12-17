using System;
using System.Collections.Generic;

namespace Axie.Sandbox
{
	// Token: 0x0200133B RID: 4923
	public class SandboxDefine
	{
		// Token: 0x0400451A RID: 17690
		public static Func<bool> isOn = () => true;

		// Token: 0x0400451B RID: 17691
		public const string you = "you";

		// Token: 0x0400451C RID: 17692
		public const string opponent = "opponent";

		// Token: 0x0400451D RID: 17693
		public static readonly List<string> players = new List<string>
		{
			"you",
			"opponent"
		};

		// Token: 0x0400451E RID: 17694
		public static readonly List<string> positions = new List<string>
		{
			"0",
			"1",
			"2",
			"3",
			"4",
			"5"
		};
	}
}
