using System;

namespace Axie
{
	// Token: 0x020009A3 RID: 2467
	public class ScreenChangeSignal
	{
		// Token: 0x06006316 RID: 25366 RVA: 0x000C553D File Offset: 0x000C373D
		public ScreenChangeSignal(string currentScreen, string lastScreen)
		{
			this.currentScreen = currentScreen;
			this.lastScreen = lastScreen;
		}

		// Token: 0x04002556 RID: 9558
		public string currentScreen;

		// Token: 0x04002557 RID: 9559
		public string lastScreen;
	}
}
