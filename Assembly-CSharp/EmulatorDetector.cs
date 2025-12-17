using System;
using UnityEngine;

// Token: 0x02000080 RID: 128
public static class EmulatorDetector
{
	// Token: 0x06000297 RID: 663 RVA: 0x0000A398 File Offset: 0x00008598
	public static bool IsEmulator()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return false;
		}
		AndroidJavaObject androidJavaObject = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity").Call<AndroidJavaObject>("getApplicationContext", Array.Empty<object>());
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.snail.antifake.jni.EmulatorDetectUtil");
		bool result;
		try
		{
			result = androidJavaClass.CallStatic<bool>("isEmulator", new object[]
			{
				androidJavaObject
			});
		}
		catch
		{
			result = androidJavaClass.CallStatic<bool>("isEmulator", Array.Empty<object>());
		}
		return result;
	}
}
