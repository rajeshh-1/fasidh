using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core
{
	// Token: 0x020013F1 RID: 5105
	internal static class SignalProxyIndirect<T>
	{
		// Token: 0x0600927F RID: 37503 RVA: 0x0015EC85 File Offset: 0x0015CE85
		static SignalProxyIndirect()
		{
			Signal<T>.Bind(new Action<T>(SignalProxyIndirect<T>.OnSignalReceived));
			Runner.ScheduleLateUpdate(new Action(SignalProxyIndirect<T>.Dispatch));
		}

		// Token: 0x06009280 RID: 37504 RVA: 0x0015ECBD File Offset: 0x0015CEBD
		private static void OnSignalReceived(T signal)
		{
			SignalProxyIndirect<T>._signals.Add(signal);
		}

		// Token: 0x06009281 RID: 37505 RVA: 0x0015ECCC File Offset: 0x0015CECC
		private static void Dispatch()
		{
			if (SignalProxyIndirect<T>._signals.Count == 0)
			{
				return;
			}
			for (int i = SignalProxyIndirect<T>._subscribers.Count - 1; i >= 0; i--)
			{
				try
				{
					Action<List<T>> action = SignalProxyIndirect<T>._subscribers[i];
					if (action != null)
					{
						action(SignalProxyIndirect<T>._signals);
					}
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
				}
			}
			SignalProxyIndirect<T>._signals.Clear();
		}

		// Token: 0x06009282 RID: 37506 RVA: 0x0015ED3C File Offset: 0x0015CF3C
		public static void Bind(Action<List<T>> action)
		{
			SignalProxyIndirect<T>._subscribers.Add(action);
		}

		// Token: 0x06009283 RID: 37507 RVA: 0x0015ED49 File Offset: 0x0015CF49
		public static void Unbind(Action<List<T>> action)
		{
			SignalProxyIndirect<T>._subscribers.Remove(action);
		}

		// Token: 0x0400474A RID: 18250
		private static List<Action<List<T>>> _subscribers = new List<Action<List<T>>>();

		// Token: 0x0400474B RID: 18251
		private static List<T> _signals = new List<T>();
	}
}
