using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02001162 RID: 4450
	public class CoreEventDispatcher
	{
		// Token: 0x060085E1 RID: 34273 RVA: 0x00135D14 File Offset: 0x00133F14
		public void RegisterListener(int eventID, Action<object> callback)
		{
			if (callback == null || eventID == 0)
			{
				return;
			}
			Dictionary<int, Action<object>> dictionary;
			if (this.listeners.ContainsKey(eventID))
			{
				dictionary = this.listeners;
				dictionary[eventID] = (Action<object>)Delegate.Combine(dictionary[eventID], callback);
				return;
			}
			this.listeners.Add(eventID, null);
			dictionary = this.listeners;
			dictionary[eventID] = (Action<object>)Delegate.Combine(dictionary[eventID], callback);
		}

		// Token: 0x060085E2 RID: 34274 RVA: 0x00135D88 File Offset: 0x00133F88
		public void PostEvent(int eventID, object param = null)
		{
			if (!this.listeners.ContainsKey(eventID))
			{
				return;
			}
			Action<object> action = this.listeners[eventID];
			if (action != null)
			{
				action(param);
				return;
			}
			this.listeners.Remove(eventID);
		}

		// Token: 0x060085E3 RID: 34275 RVA: 0x00135DCC File Offset: 0x00133FCC
		public void RemoveListener(int eventID, Action<object> callback)
		{
			if (callback == null || eventID == 0)
			{
				return;
			}
			if (this.listeners.ContainsKey(eventID))
			{
				Dictionary<int, Action<object>> dictionary = this.listeners;
				dictionary[eventID] = (Action<object>)Delegate.Remove(dictionary[eventID], callback);
			}
		}

		// Token: 0x060085E4 RID: 34276 RVA: 0x00135E10 File Offset: 0x00134010
		public void ClearAllListener()
		{
			this.listeners.Clear();
		}

		// Token: 0x04003F0A RID: 16138
		private readonly Dictionary<int, Action<object>> listeners = new Dictionary<int, Action<object>>();
	}
}
