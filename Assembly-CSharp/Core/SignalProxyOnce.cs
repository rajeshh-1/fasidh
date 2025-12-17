using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core
{
	// Token: 0x020013F2 RID: 5106
	internal static class SignalProxyOnce<T>
	{
		// Token: 0x06009284 RID: 37508 RVA: 0x0015ED57 File Offset: 0x0015CF57
		static SignalProxyOnce()
		{
			Signal<T>.Bind(new Action<T>(SignalProxyOnce<T>.OnSignalReceived));
		}

		// Token: 0x06009285 RID: 37509 RVA: 0x0015ED74 File Offset: 0x0015CF74
		private static void OnSignalReceived(T signal)
		{
			for (int i = SignalProxyOnce<T>._subscribers.Count - 1; i >= 0; i--)
			{
				try
				{
					Action<T> action = SignalProxyOnce<T>._subscribers[i];
					if (action != null)
					{
						action(signal);
					}
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
				}
			}
			SignalProxyOnce<T>._subscribers.Clear();
		}

		// Token: 0x06009286 RID: 37510 RVA: 0x0015EDD4 File Offset: 0x0015CFD4
		public static void Bind(Action<T> action)
		{
			SignalProxyOnce<T>._subscribers.Add(action);
		}

		// Token: 0x06009287 RID: 37511 RVA: 0x0015EDE1 File Offset: 0x0015CFE1
		public static void Unbind(Action<T> action)
		{
			SignalProxyOnce<T>._subscribers.Remove(action);
		}

		// Token: 0x0400474C RID: 18252
		private static List<Action<T>> _subscribers = new List<Action<T>>();
	}
}
