using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000048 RID: 72
public class MaterialExtension
{
	// Token: 0x0600019F RID: 415 RVA: 0x00006F5C File Offset: 0x0000515C
	public static Material AxieSplattingV2Material(Texture2D mainTex, Texture2D splat0Tex, Texture2D splat1Tex, string shaderName, List<string> keywords, int srcBlend, int dstBlend, int zTest, int renderQueuePadding)
	{
		Material material = new Material(Shader.Find(shaderName));
		material.hideFlags = HideFlags.HideAndDontSave;
		material.SetInt("_SrcBlend", srcBlend);
		material.SetInt("_DstBlend", dstBlend);
		material.SetTexture("_MainTex", mainTex);
		material.SetTexture("_SplatTex0", splat0Tex);
		material.SetTexture("_SplatTex1", splat1Tex);
		foreach (string keyword in keywords)
		{
			material.EnableKeyword(keyword);
		}
		material.SetInt("_ZTest", zTest);
		material.renderQueue = 3000 + renderQueuePadding;
		material.enableInstancing = true;
		return material;
	}

	// Token: 0x060001A0 RID: 416 RVA: 0x00007020 File Offset: 0x00005220
	public static Material AxieSplattingMaterial(Texture2D mainTex, Texture2D splat0Tex, Texture2D splat1Tex)
	{
		Material material = new Material(Shader.Find("Custom/Texture Splatting"));
		material.hideFlags = HideFlags.HideAndDontSave;
		material.SetInt("_SrcBlend", 5);
		material.SetInt("_DstBlend", 10);
		material.SetTexture("_MainTex", mainTex);
		material.SetTexture("_SplatTex0", splat0Tex);
		material.SetTexture("_SplatTex1", splat1Tex);
		material.renderQueue = 3000;
		material.enableInstancing = true;
		return material;
	}

	// Token: 0x060001A1 RID: 417 RVA: 0x00007094 File Offset: 0x00005294
	public static Material AxieSplattingDitheredMaterial(Texture2D mainTex, Texture2D splat0Tex, Texture2D splat1Tex)
	{
		Material material = new Material(Shader.Find("Custom/Texture Splatting"));
		material.hideFlags = HideFlags.HideAndDontSave;
		material.SetInt("_SrcBlend", 5);
		material.SetInt("_DstBlend", 10);
		material.EnableKeyword("_DITHERED");
		material.SetInt("_ZTest", 5);
		material.renderQueue = 3001;
		material.enableInstancing = true;
		return material;
	}

	// Token: 0x060001A2 RID: 418 RVA: 0x000070FC File Offset: 0x000052FC
	public static Material AxieSplattingOutlineBufferMaterial(Texture2D mainTex, Texture2D splat0Tex, Texture2D splat1Tex)
	{
		Material material = new Material(Shader.Find("Custom/Texture Splatting"));
		material.hideFlags = HideFlags.HideAndDontSave;
		material.SetInt("_SrcBlend", 5);
		material.SetInt("_DstBlend", 10);
		material.SetTexture("_MainTex", mainTex);
		material.SetTexture("_SplatTex0", splat0Tex);
		material.SetTexture("_SplatTex1", splat1Tex);
		material.EnableKeyword("_OUTLINE_BUFFER");
		material.SetInt("_ZTest", 8);
		material.renderQueue = 3002;
		material.enableInstancing = true;
		return material;
	}

	// Token: 0x060001A3 RID: 419 RVA: 0x00007188 File Offset: 0x00005388
	public static Material AxieSplattingGraphicMaterial(Texture2D mainTex, Texture2D splat0Tex, Texture2D splat1Tex)
	{
		Material material = new Material(Shader.Find("Custom/Texture Splatting Graphic"));
		material.hideFlags = HideFlags.HideAndDontSave;
		material.SetInt("_SrcBlend", 5);
		material.SetInt("_DstBlend", 10);
		material.SetTexture("_MainTex", mainTex);
		material.SetTexture("_SplatTex0", splat0Tex);
		material.SetTexture("_SplatTex1", splat1Tex);
		material.renderQueue = 3000;
		material.enableInstancing = false;
		return material;
	}
}
