using System;
using System.Collections.Generic;
using Axie;
using EasyButtons;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200009B RID: 155
[ExecuteInEditMode]
public class AlphaChangeByToggle : MonoBehaviour
{
	// Token: 0x060002F1 RID: 753 RVA: 0x0000BC74 File Offset: 0x00009E74
	private void OnValidate()
	{
		this.Refresh();
	}

	// Token: 0x060002F2 RID: 754 RVA: 0x0000BC74 File Offset: 0x00009E74
	private void Awake()
	{
		this.Refresh();
	}

	// Token: 0x060002F3 RID: 755 RVA: 0x0000BC7C File Offset: 0x00009E7C
	private void Update()
	{
		if (this.toggle != null)
		{
			bool isOn = this.toggle.isOn;
			if (isOn != this.isToggleOn)
			{
				this.OnToggleChange(isOn);
				return;
			}
		}
		if (this.myToggle != null)
		{
			bool isOn2 = this.myToggle.isOn;
			if (isOn2 != this.isToggleOn)
			{
				this.OnToggleChange(isOn2);
			}
		}
	}

	// Token: 0x060002F4 RID: 756 RVA: 0x0000BC74 File Offset: 0x00009E74
	private void OnToggleChange(bool _)
	{
		this.Refresh();
	}

	// Token: 0x060002F5 RID: 757 RVA: 0x0000BCE0 File Offset: 0x00009EE0
	[Button]
	private void Refresh()
	{
		if (this.toggle != null)
		{
			this.isToggleOn = this.toggle.isOn;
		}
		if (this.myToggle != null)
		{
			this.isToggleOn = this.myToggle.isOn;
		}
		foreach (Graphic graphic in this.listGraphicsToChangeAlpha)
		{
			graphic.SafeAlpha(this.isToggleOn ? this.activeAlpha : this.inactiveAlpha);
		}
		if (this.canvasGroup != null)
		{
			this.canvasGroup.alpha = (this.isToggleOn ? this.activeAlpha : this.inactiveAlpha);
		}
	}

	// Token: 0x0400019A RID: 410
	[SerializeField]
	private Toggle toggle;

	// Token: 0x0400019B RID: 411
	[SerializeField]
	private MyToggle myToggle;

	// Token: 0x0400019C RID: 412
	[SerializeField]
	[Range(0f, 1f)]
	private float activeAlpha;

	// Token: 0x0400019D RID: 413
	[Range(0f, 1f)]
	[SerializeField]
	private float inactiveAlpha;

	// Token: 0x0400019E RID: 414
	[SerializeField]
	private List<Graphic> listGraphicsToChangeAlpha;

	// Token: 0x0400019F RID: 415
	[SerializeField]
	private CanvasGroup canvasGroup;

	// Token: 0x040001A0 RID: 416
	private bool isToggleOn;
}
