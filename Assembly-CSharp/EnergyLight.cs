using System;
using UnityEngine;

// Token: 0x0200004B RID: 75
public class EnergyLight : MonoBehaviour
{
	// Token: 0x17000098 RID: 152
	// (get) Token: 0x060001B2 RID: 434 RVA: 0x0000724B File Offset: 0x0000544B
	public RectTransform rectTransform
	{
		get
		{
			return base.GetComponent<RectTransform>();
		}
	}

	// Token: 0x04000098 RID: 152
	public GameObject normal;

	// Token: 0x04000099 RID: 153
	public GameObject broken;
}
