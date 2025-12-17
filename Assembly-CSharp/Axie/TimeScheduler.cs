using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02001156 RID: 4438
	public class TimeScheduler
	{
		// Token: 0x060085C0 RID: 34240 RVA: 0x001356AF File Offset: 0x001338AF
		public TimeScheduler(GameObject gameObject, UnityAction action, float timer, string eventName, bool useUnscaledDeltaTime)
		{
			this.gameObject = gameObject;
			this.action = action;
			this.timer = timer;
			this.eventName = eventName;
			this.useUnscaledDeltaTime = useUnscaledDeltaTime;
		}

		// Token: 0x060085C1 RID: 34241 RVA: 0x001356DC File Offset: 0x001338DC
		private static void InitIfNeeded()
		{
			if (TimeScheduler.initGameObject == null)
			{
				TimeScheduler.initGameObject = new GameObject("TimeScheduler_InitGameObject", new Type[]
				{
					typeof(TimeScheduler.InstanceHook)
				});
				TimeScheduler.activeTimerList = new List<TimeScheduler>();
			}
		}

		// Token: 0x060085C2 RID: 34242 RVA: 0x00135718 File Offset: 0x00133918
		public static TimeScheduler Create(UnityAction action, float timer, string eventName = null, TimeScheduler.CreateMode createMode = TimeScheduler.CreateMode.Stack)
		{
			TimeScheduler.InitIfNeeded();
			if (createMode != TimeScheduler.CreateMode.CleanOld)
			{
				if (createMode == TimeScheduler.CreateMode.TriggerOld)
				{
					TimeScheduler.StopAllTimersWithName(eventName, true);
				}
			}
			else
			{
				TimeScheduler.StopAllTimersWithName(eventName, false);
			}
			GameObject gameObject = new GameObject("TimeSchedule", new Type[]
			{
				typeof(TimeScheduler.MonoBehaviourHook)
			});
			gameObject.transform.SetParent(TimeScheduler.initGameObject.transform);
			TimeScheduler timeScheduler = new TimeScheduler(gameObject, action, timer, eventName, false);
			gameObject.GetComponent<TimeScheduler.MonoBehaviourHook>().onUpdate = new UnityAction(timeScheduler.Update);
			TimeScheduler.activeTimerList.Add(timeScheduler);
			return timeScheduler;
		}

		// Token: 0x060085C3 RID: 34243 RVA: 0x001357A1 File Offset: 0x001339A1
		public static void RemoveTimer(TimeScheduler animTimer)
		{
			TimeScheduler.InitIfNeeded();
			TimeScheduler.activeTimerList.Remove(animTimer);
		}

		// Token: 0x060085C4 RID: 34244 RVA: 0x001357B4 File Offset: 0x001339B4
		public static void StopAllTimersWithName(string eventName, bool trigger)
		{
			TimeScheduler.InitIfNeeded();
			for (int i = 0; i < TimeScheduler.activeTimerList.Count; i++)
			{
				if (TimeScheduler.activeTimerList[i].eventName == eventName)
				{
					if (trigger)
					{
						TimeScheduler.activeTimerList[i].ForceTrigger();
					}
					else
					{
						TimeScheduler.activeTimerList[i].DestroySelf();
					}
					i--;
				}
			}
		}

		// Token: 0x060085C5 RID: 34245 RVA: 0x0013581C File Offset: 0x00133A1C
		private void Update()
		{
			if (this.useUnscaledDeltaTime)
			{
				this.timer -= Time.unscaledDeltaTime;
			}
			else
			{
				this.timer -= Time.deltaTime;
			}
			if (this.timer <= 0f)
			{
				UnityAction unityAction = this.action;
				if (unityAction != null)
				{
					unityAction();
				}
				this.DestroySelf();
			}
		}

		// Token: 0x060085C6 RID: 34246 RVA: 0x0013587B File Offset: 0x00133A7B
		private void ForceTrigger()
		{
			UnityAction unityAction = this.action;
			if (unityAction != null)
			{
				unityAction();
			}
			this.DestroySelf();
		}

		// Token: 0x060085C7 RID: 34247 RVA: 0x00135894 File Offset: 0x00133A94
		private void DestroySelf()
		{
			TimeScheduler.RemoveTimer(this);
			if (this.gameObject != null)
			{
				UnityEngine.Object.Destroy(this.gameObject);
			}
		}

		// Token: 0x060085C8 RID: 34248 RVA: 0x001358B5 File Offset: 0x00133AB5
		public static TimeScheduler.AnimationEventTimerObject CreateObject(UnityAction callback, float timer)
		{
			return new TimeScheduler.AnimationEventTimerObject(callback, timer);
		}

		// Token: 0x04003EE4 RID: 16100
		private static List<TimeScheduler> activeTimerList;

		// Token: 0x04003EE5 RID: 16101
		private static GameObject initGameObject;

		// Token: 0x04003EE6 RID: 16102
		private readonly UnityAction action;

		// Token: 0x04003EE7 RID: 16103
		private bool active;

		// Token: 0x04003EE8 RID: 16104
		private readonly string eventName;

		// Token: 0x04003EE9 RID: 16105
		private readonly GameObject gameObject;

		// Token: 0x04003EEA RID: 16106
		private float timer;

		// Token: 0x04003EEB RID: 16107
		private readonly bool useUnscaledDeltaTime;

		// Token: 0x02001157 RID: 4439
		public enum CreateMode
		{
			// Token: 0x04003EED RID: 16109
			Stack,
			// Token: 0x04003EEE RID: 16110
			CleanOld,
			// Token: 0x04003EEF RID: 16111
			TriggerOld
		}

		// Token: 0x02001158 RID: 4440
		private class MonoBehaviourHook : MonoBehaviour
		{
			// Token: 0x060085C9 RID: 34249 RVA: 0x001358BE File Offset: 0x00133ABE
			private void Update()
			{
				UnityAction unityAction = this.onUpdate;
				if (unityAction == null)
				{
					return;
				}
				unityAction();
			}

			// Token: 0x04003EF0 RID: 16112
			public UnityAction onUpdate;
		}

		// Token: 0x02001159 RID: 4441
		private class InstanceHook : MonoBehaviour
		{
			// Token: 0x060085CB RID: 34251 RVA: 0x001358D0 File Offset: 0x00133AD0
			private void OnDestroy()
			{
				if (TimeScheduler.initGameObject != null)
				{
					TimeScheduler.initGameObject = null;
					TimeScheduler.activeTimerList = null;
				}
			}
		}

		// Token: 0x0200115A RID: 4442
		public class AnimationEventTimerObject
		{
			// Token: 0x060085CD RID: 34253 RVA: 0x001358EB File Offset: 0x00133AEB
			public AnimationEventTimerObject(UnityAction callback, float timer)
			{
				this.callback = callback;
				this.timer = timer;
			}

			// Token: 0x060085CE RID: 34254 RVA: 0x00135901 File Offset: 0x00133B01
			public void Update()
			{
				this.Update(Time.deltaTime);
			}

			// Token: 0x060085CF RID: 34255 RVA: 0x0013590E File Offset: 0x00133B0E
			public void Update(float deltaTime)
			{
				this.timer -= deltaTime;
				if (this.timer <= 0f)
				{
					UnityAction unityAction = this.callback;
					if (unityAction == null)
					{
						return;
					}
					unityAction();
				}
			}

			// Token: 0x04003EF1 RID: 16113
			private readonly UnityAction callback;

			// Token: 0x04003EF2 RID: 16114
			private float timer;
		}
	}
}
