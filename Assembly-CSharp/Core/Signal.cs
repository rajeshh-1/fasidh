using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core
{
	// Token: 0x020013EF RID: 5103
	internal static class Signal<T>
	{
		// Token: 0x06009275 RID: 37493 RVA: 0x0015EBD8 File Offset: 0x0015CDD8
		public static void Emit(T signal)
		{
			for (int i = Signal<T>._subscribers.Count - 1; i >= 0; i--)
			{
				try
				{
					Action<T> action = Signal<T>._subscribers[i];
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
		}

		// Token: 0x06009276 RID: 37494 RVA: 0x0015EC30 File Offset: 0x0015CE30
		public static void Bind(Action<T> action)
		{
			Signal<T>._subscribers.Add(action);
		}

		// Token: 0x06009277 RID: 37495 RVA: 0x0015EC3D File Offset: 0x0015CE3D
		public static void Unbind(Action<T> action)
		{
			Signal<T>._subscribers.Remove(action);
		}

		// Token: 0x04004749 RID: 18249
		private static List<Action<T>> _subscribers = new List<Action<T>>();
	}
}
