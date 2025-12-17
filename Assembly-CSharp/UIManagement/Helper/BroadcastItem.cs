using System;
using UnityEngine;

namespace UIManagement.Helper
{
	// Token: 0x020001DE RID: 478
	public class BroadcastItem : MonoBehaviour
	{
		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06000BF6 RID: 3062 RVA: 0x0002258C File Offset: 0x0002078C
		// (set) Token: 0x06000BF7 RID: 3063 RVA: 0x00022594 File Offset: 0x00020794
		public BroadCastItemData BaseData { get; protected set; }

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06000BF8 RID: 3064 RVA: 0x0002259D File Offset: 0x0002079D
		// (set) Token: 0x06000BF9 RID: 3065 RVA: 0x000225A5 File Offset: 0x000207A5
		public bool IsRunning { get; protected set; }

		// Token: 0x06000BFA RID: 3066 RVA: 0x000225AE File Offset: 0x000207AE
		public virtual void Init(BroadCastItemData theData)
		{
			this.IsRunning = false;
			this.BaseData = theData;
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x000225BE File Offset: 0x000207BE
		public virtual void Run()
		{
			this.IsRunning = true;
			base.gameObject.SetActive(true);
		}
	}
}
