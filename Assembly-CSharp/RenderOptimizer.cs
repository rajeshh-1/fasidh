using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000086 RID: 134
public class RenderOptimizer : MonoBehaviour
{
	// Token: 0x060002B0 RID: 688 RVA: 0x0000AAA6 File Offset: 0x00008CA6
	private void Start()
	{
		if (this.dontDestroy)
		{
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}
		Screen.sleepTimeout = -1;
		QualitySettings.vSyncCount = 0;
		Application.targetFrameRate = this.targetFps;
		OnDemandRendering.renderFrameInterval = this.targetFps / this.lowFps;
	}

	// Token: 0x060002B1 RID: 689 RVA: 0x0000AAE4 File Offset: 0x00008CE4
	private void Update()
	{
		if (Input.GetMouseButton(0) || Input.touchCount > 0)
		{
			OnDemandRendering.renderFrameInterval = 1;
			return;
		}
		OnDemandRendering.renderFrameInterval = this.targetFps / this.lowFps;
	}

	// Token: 0x060002B2 RID: 690 RVA: 0x0000AB10 File Offset: 0x00008D10
	private void OnGUI()
	{
		if (!this.showEffectiveFps)
		{
			return;
		}
		if (this.labelStyle == null)
		{
			this.labelStyle = new GUIStyle(GUI.skin.label);
			this.labelStyle.fontSize = 20;
			this.labelStyle.padding = new RectOffset(4, 4, 2, 2);
			this.labelStyle.normal.textColor = Color.green;
		}
		GUILayout.Label(OnDemandRendering.effectiveRenderFrameRate.ToString() ?? "", this.labelStyle, Array.Empty<GUILayoutOption>());
	}

	// Token: 0x04000179 RID: 377
	public int lowFps = 30;

	// Token: 0x0400017A RID: 378
	public int targetFps = 60;

	// Token: 0x0400017B RID: 379
	public bool showEffectiveFps;

	// Token: 0x0400017C RID: 380
	public bool dontDestroy;

	// Token: 0x0400017D RID: 381
	private GUIStyle labelStyle;
}
