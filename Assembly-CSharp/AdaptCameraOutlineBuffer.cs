using System;
using UnityEngine;

// Token: 0x02000051 RID: 81
public class AdaptCameraOutlineBuffer : MonoBehaviour
{
	// Token: 0x060001CA RID: 458 RVA: 0x00007C36 File Offset: 0x00005E36
	private void Awake()
	{
		base.gameObject.GetComponent<Camera>().aspect = (float)Screen.width * 1f / (float)Screen.height;
	}
}
