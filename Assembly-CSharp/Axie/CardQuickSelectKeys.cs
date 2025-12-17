using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200113F RID: 4415
	public static class CardQuickSelectKeys
	{
		// Token: 0x06008554 RID: 34132 RVA: 0x00134384 File Offset: 0x00132584
		public static void CheckNumberKeys(Func<int, bool> OnKeyNumber)
		{
			for (int i = 256; i <= 265; i++)
			{
				if (Input.GetKeyDown((KeyCode)i))
				{
					int arg = i - 256;
					if (OnKeyNumber(arg))
					{
						return;
					}
				}
			}
			for (int j = 48; j <= 57; j++)
			{
				if (Input.GetKeyDown((KeyCode)j))
				{
					int arg2 = j - 48;
					if (OnKeyNumber(arg2))
					{
						return;
					}
				}
			}
		}
	}
}
