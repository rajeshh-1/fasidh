using System;
using System.IO;
using Axie;
using EasyButtons;
using UnityEngine;

// Token: 0x0200009A RID: 154
public class CaptureCameraToFile : MonoBehaviour
{
	// Token: 0x060002EC RID: 748 RVA: 0x0000BB99 File Offset: 0x00009D99
	private void Awake()
	{
		this.texture = new Texture2D((int)this.captureRect.width, (int)this.captureRect.height, TextureFormat.RGBA32, false);
	}

	// Token: 0x060002ED RID: 749 RVA: 0x0000BBC0 File Offset: 0x00009DC0
	private void Start()
	{
		this.captureCamera.targetTexture = this.renderTexture;
	}

	// Token: 0x060002EE RID: 750 RVA: 0x0000BBD4 File Offset: 0x00009DD4
	[Button]
	public void Capture(string fileName)
	{
		if (fileName.IsNullOrEmpty())
		{
			fileName = Time.realtimeSinceStartupAsDouble.ToString() + ".png";
		}
		this.CopyFromRT(this.renderTexture);
		byte[] bytes = this.texture.EncodeToPNG();
		File.WriteAllBytes(fileName, bytes);
	}

	// Token: 0x060002EF RID: 751 RVA: 0x0000BC21 File Offset: 0x00009E21
	private void CopyFromRT(RenderTexture rTex)
	{
		RenderTexture.active = rTex;
		this.texture.ReadPixels(this.captureRect, 0, 0);
		this.texture.Apply();
		RenderTexture.active = null;
	}

	// Token: 0x04000196 RID: 406
	public Camera captureCamera;

	// Token: 0x04000197 RID: 407
	public RenderTexture renderTexture;

	// Token: 0x04000198 RID: 408
	public Rect captureRect = new Rect(261f, 192f, 456f, 706f);

	// Token: 0x04000199 RID: 409
	private Texture2D texture;
}
