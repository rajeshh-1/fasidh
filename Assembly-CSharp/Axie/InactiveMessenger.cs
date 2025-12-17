using System;
using System.Reflection;
using UnityEngine;

namespace Axie
{
	// Token: 0x02001170 RID: 4464
	public static class InactiveMessenger
	{
		// Token: 0x06008611 RID: 34321 RVA: 0x0013675C File Offset: 0x0013495C
		public static void InvokeIfExists(this object objectToCheck, string methodName, params object[] parameters)
		{
			Type type = objectToCheck.GetType();
			MethodInfo method = type.GetMethod(methodName);
			if (method != null && type.GetMethod(methodName) != null)
			{
				method.Invoke(objectToCheck, parameters);
			}
		}

		// Token: 0x06008612 RID: 34322 RVA: 0x0013679C File Offset: 0x0013499C
		public static void BroadcastToAll(this GameObject gameobject, string methodName, params object[] parameters)
		{
			foreach (MonoBehaviour objectToCheck in gameobject.GetComponents<MonoBehaviour>())
			{
				try
				{
					objectToCheck.InvokeIfExists(methodName, parameters);
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
				}
			}
		}

		// Token: 0x06008613 RID: 34323 RVA: 0x001367E4 File Offset: 0x001349E4
		public static void BroadcastToAll(this Component component, string methodName, params object[] parameters)
		{
			component.gameObject.BroadcastToAll(methodName, parameters);
		}

		// Token: 0x06008614 RID: 34324 RVA: 0x001367F4 File Offset: 0x001349F4
		public static void SendMessageToAll(this GameObject gameobject, string methodName, params object[] parameters)
		{
			foreach (MonoBehaviour objectToCheck in gameobject.GetComponentsInChildren<MonoBehaviour>(true))
			{
				try
				{
					objectToCheck.InvokeIfExists(methodName, parameters);
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
				}
			}
		}

		// Token: 0x06008615 RID: 34325 RVA: 0x0013683C File Offset: 0x00134A3C
		public static void SendMessageToAll(this Component component, string methodName, params object[] parameters)
		{
			component.gameObject.SendMessageToAll(methodName, parameters);
		}

		// Token: 0x06008616 RID: 34326 RVA: 0x0013684C File Offset: 0x00134A4C
		public static void SendMessageUpwardsToAll(this GameObject gameobject, string methodName, params object[] parameters)
		{
			Transform transform = gameobject.transform;
			while (transform != null)
			{
				transform.gameObject.BroadcastToAll(methodName, parameters);
				transform = transform.parent;
			}
		}

		// Token: 0x06008617 RID: 34327 RVA: 0x0013687F File Offset: 0x00134A7F
		public static void SendMessageUpwardsToAll(this Component component, string methodName, params object[] parameters)
		{
			component.gameObject.SendMessageUpwardsToAll(methodName, parameters);
		}
	}
}
