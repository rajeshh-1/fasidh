using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core
{
	// Token: 0x020013AD RID: 5037
	public class DataCallback<T> : IDataCallback where T : Data
	{
		// Token: 0x0600911E RID: 37150 RVA: 0x0015BA59 File Offset: 0x00159C59
		public void Connect(Action<T> action)
		{
			this._actions.Add(action);
		}

		// Token: 0x0600911F RID: 37151 RVA: 0x0015BA67 File Offset: 0x00159C67
		public void Disconnect(Action<T> action)
		{
			this._actions.Remove(action);
		}

		// Token: 0x06009120 RID: 37152 RVA: 0x0015BA78 File Offset: 0x00159C78
		public void Emit(Data data)
		{
			try
			{
				foreach (Action<T> action in this._actions)
				{
					if (action != null)
					{
						action((T)((object)data));
					}
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}

		// Token: 0x0400469E RID: 18078
		private List<Action<T>> _actions = new List<Action<T>>();
	}
}
