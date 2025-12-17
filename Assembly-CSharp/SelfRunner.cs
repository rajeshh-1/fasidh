using System;
using System.Collections.Generic;
using Axie;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x02000087 RID: 135
public static class SelfRunner
{
	// Token: 0x060002B4 RID: 692 RVA: 0x0000ABB7 File Offset: 0x00008DB7
	public static void StopCoroutine(this MonoBehaviour target, Coroutine coroutine)
	{
		Runner.StopCoroutine(coroutine, target);
	}

	// Token: 0x060002B5 RID: 693 RVA: 0x0000ABC0 File Offset: 0x00008DC0
	public static Coroutine PostRequest(this MonoBehaviour target, string url, Dictionary<string, object> data, Action<string, UnityWebRequest> callback)
	{
		return Runner.PostRequest(url, data, callback, null);
	}

	// Token: 0x060002B6 RID: 694 RVA: 0x0000ABCB File Offset: 0x00008DCB
	public static Coroutine GetRequest(this MonoBehaviour target, string url, Action<string, UnityWebRequest> callback)
	{
		return Runner.GetRequest(url, callback, target);
	}

	// Token: 0x060002B7 RID: 695 RVA: 0x0000ABD5 File Offset: 0x00008DD5
	public static void DownloadTexture(this MonoBehaviour target, string url, Action<string, Texture2D> callback, int tryCount = 3)
	{
		Runner.DownloadTexture(url, callback, tryCount, target);
	}

	// Token: 0x060002B8 RID: 696 RVA: 0x0000ABE0 File Offset: 0x00008DE0
	public static void DownloadText(this MonoBehaviour target, string url, Action<string> callback, Dictionary<string, string> headers = null, int tryCount = 3)
	{
		Runner.DownloadText(url, callback, headers, tryCount, target);
	}

	// Token: 0x060002B9 RID: 697 RVA: 0x0000ABED File Offset: 0x00008DED
	public static void DownloadFile(this MonoBehaviour target, string url, Action<byte[]> callback, int tryCount = 3)
	{
		Runner.DownloadFile(url, callback, tryCount, target);
	}

	// Token: 0x060002BA RID: 698 RVA: 0x0000ABF8 File Offset: 0x00008DF8
	public static Coroutine RunAfterFrames(this MonoBehaviour target, int frame, Action action)
	{
		return Runner.RunAfterFrames(frame, action, target);
	}

	// Token: 0x060002BB RID: 699 RVA: 0x0000AC02 File Offset: 0x00008E02
	public static Coroutine RunAfterSeconds(this MonoBehaviour target, float seconds, Action action)
	{
		return Runner.RunAfterSeconds(seconds, action, target);
	}

	// Token: 0x060002BC RID: 700 RVA: 0x0000AC0C File Offset: 0x00008E0C
	public static void RunInterval(this MonoBehaviour target, float intervalSeconds, int times, Action<int> action)
	{
		Runner.RunInterval(intervalSeconds, times, action, target);
	}

	// Token: 0x060002BD RID: 701 RVA: 0x0000AC17 File Offset: 0x00008E17
	public static Coroutine RunAfterCheck(this MonoBehaviour target, Func<bool> ifOk, Action thenRun)
	{
		return Runner.RunAfterCheck(ifOk, thenRun, target, float.MaxValue, null);
	}
}
