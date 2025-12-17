using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace Axie
{
	// Token: 0x020011DB RID: 4571
	public class HoldToRun : MonoBehaviour
	{
		// Token: 0x060087D8 RID: 34776 RVA: 0x0013C372 File Offset: 0x0013A572
		private void Start()
		{
			HoldToRun.SetupHoldButton(this.target, EventTriggerType.PointerDown, new UnityAction<BaseEventData>(this.OnPointerDown));
			HoldToRun.SetupHoldButton(this.target, EventTriggerType.PointerUp, new UnityAction<BaseEventData>(this.OnPointerUp));
		}

		// Token: 0x060087D9 RID: 34777 RVA: 0x0013C3A4 File Offset: 0x0013A5A4
		private void Update()
		{
			float num = Time.realtimeSinceStartup - this.startTime;
			if (this.startTime < 0f || num < 1f)
			{
				return;
			}
			int num2 = (int)(num / 2f);
			int num3 = 0;
			while ((double)num3 < Math.Pow(2.0, (double)num2))
			{
				UnityEvent unityEvent = this.callback;
				if (unityEvent != null)
				{
					unityEvent.Invoke();
				}
				num3++;
			}
		}

		// Token: 0x060087DA RID: 34778 RVA: 0x0013C40A File Offset: 0x0013A60A
		private void OnPointerDown(BaseEventData eventData)
		{
			if (this.startTime < 0f)
			{
				this.startTime = Time.realtimeSinceStartup;
			}
		}

		// Token: 0x060087DB RID: 34779 RVA: 0x0013C424 File Offset: 0x0013A624
		private void OnPointerUp(BaseEventData eventData)
		{
			this.startTime = -1f;
		}

		// Token: 0x060087DC RID: 34780 RVA: 0x0013C434 File Offset: 0x0013A634
		private static void SetupHoldButton(GameObject go, EventTriggerType type, UnityAction<BaseEventData> callback)
		{
			if (go == null)
			{
				return;
			}
			EventTrigger eventTrigger = go.GetComponent<EventTrigger>();
			if (eventTrigger == null)
			{
				eventTrigger = go.AddComponent<EventTrigger>();
			}
			EventTrigger.Entry entry = new EventTrigger.Entry
			{
				eventID = type,
				callback = new EventTrigger.TriggerEvent()
			};
			entry.callback.AddListener(callback);
			eventTrigger.triggers.Add(entry);
		}

		// Token: 0x04004054 RID: 16468
		public GameObject target;

		// Token: 0x04004055 RID: 16469
		public UnityEvent callback = new UnityEvent();

		// Token: 0x04004056 RID: 16470
		public float delay = 1f;

		// Token: 0x04004057 RID: 16471
		private float startTime = -1f;
	}
}
