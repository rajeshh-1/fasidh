using System;
using EasyButtons;
using UnityEngine;

// Token: 0x0200009C RID: 156
public class AlwaysFlipRight : MonoBehaviour
{
	// Token: 0x060002F7 RID: 759 RVA: 0x0000BDB4 File Offset: 0x00009FB4
	private void OnValidate()
	{
		this.Refresh();
	}

	// Token: 0x060002F8 RID: 760 RVA: 0x0000BDB4 File Offset: 0x00009FB4
	private void Start()
	{
		this.Refresh();
	}

	// Token: 0x060002F9 RID: 761 RVA: 0x0000BDB4 File Offset: 0x00009FB4
	private void OnEnable()
	{
		this.Refresh();
	}

	// Token: 0x060002FA RID: 762 RVA: 0x0000BDB4 File Offset: 0x00009FB4
	private void FixedUpdate()
	{
		this.Refresh();
	}

	// Token: 0x060002FB RID: 763 RVA: 0x0000BDBC File Offset: 0x00009FBC
	[Button]
	private void Refresh()
	{
		Vector3 parentFlips = AlwaysFlipRight.GetParentFlips(base.transform);
		Vector3 localScale = base.transform.localScale;
		localScale.x = ((parentFlips.x < 0f) ? (-Mathf.Abs(localScale.x)) : Mathf.Abs(localScale.x));
		localScale.y = ((parentFlips.y < 0f) ? (-Mathf.Abs(localScale.y)) : Mathf.Abs(localScale.y));
		base.transform.localScale = localScale;
	}

	// Token: 0x060002FC RID: 764 RVA: 0x0000BE47 File Offset: 0x0000A047
	private static Vector3 GetParentFlips(Transform child)
	{
		if (!(child.parent == null))
		{
			return AlwaysFlipRight.MergeVectors(child.parent.localScale, AlwaysFlipRight.GetParentFlips(child.parent));
		}
		return Vector3.one;
	}

	// Token: 0x060002FD RID: 765 RVA: 0x0000BE78 File Offset: 0x0000A078
	private static Vector3 MergeVectors(Vector3 v1, Vector3 v2)
	{
		return new Vector3(v1.x * v2.x, v1.y * v2.y, v1.z * v2.z);
	}
}
