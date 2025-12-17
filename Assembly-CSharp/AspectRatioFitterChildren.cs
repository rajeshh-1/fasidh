using System;
using Unity.Collections;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000050 RID: 80
[ExecuteInEditMode]
[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(AspectRatioFitter))]
public class AspectRatioFitterChildren : MonoBehaviour
{
	// Token: 0x060001C6 RID: 454 RVA: 0x00007B28 File Offset: 0x00005D28
	private void Start()
	{
		if (this.rectTransform == null)
		{
			this.rectTransform = base.GetComponent<RectTransform>();
		}
		if (this.children == null && base.transform.childCount > 0)
		{
			this.children = base.transform.GetChild(0);
		}
		AspectRatioFitter component = base.GetComponent<AspectRatioFitter>();
		component.aspectRatio = this.screenSize.x / this.screenSize.y;
		component.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
	}

	// Token: 0x060001C7 RID: 455 RVA: 0x00007BA8 File Offset: 0x00005DA8
	public void Update()
	{
		if (this.children != null)
		{
			this.children.localScale = Vector3.one * this.scale * this.rectTransform.rect.width / this.screenSize.x;
		}
	}

	// Token: 0x060001C8 RID: 456 RVA: 0x00007C06 File Offset: 0x00005E06
	private void OnValidate()
	{
		this.Start();
	}

	// Token: 0x040000AF RID: 175
	public Vector2 screenSize = new Vector2(1280f, 720f);

	// Token: 0x040000B0 RID: 176
	[ReadOnly]
	public RectTransform rectTransform;

	// Token: 0x040000B1 RID: 177
	[ReadOnly]
	public Transform children;

	// Token: 0x040000B2 RID: 178
	public float scale = 1f;
}
