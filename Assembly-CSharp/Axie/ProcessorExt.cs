using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000767 RID: 1895
	public static class ProcessorExt
	{
		// Token: 0x060059AA RID: 22954 RVA: 0x000A153A File Offset: 0x0009F73A
		public static T CreateMono<T>(this object anything) where T : MonoBehaviour
		{
			if (ProcessorExt.instance == null)
			{
				ProcessorExt.instance = new GameObject("StateProcessor");
			}
			return ProcessorExt.instance.AddComponent<T>();
		}

		// Token: 0x04001A8D RID: 6797
		public static GameObject instance;
	}
}
