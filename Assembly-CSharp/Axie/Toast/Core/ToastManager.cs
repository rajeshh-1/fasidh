using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Axie.Toast.Core
{
	// Token: 0x020012BA RID: 4794
	public abstract class ToastManager : MonoBehaviour, IToastManager
	{
		// Token: 0x06008C75 RID: 35957 RVA: 0x0014C751 File Offset: 0x0014A951
		private void Awake()
		{
			if (ToastManager.Instance == null)
			{
				ToastManager.Instance = this;
				UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
				return;
			}
			UnityEngine.Object.Destroy(base.gameObject);
		}

		// Token: 0x06008C76 RID: 35958 RVA: 0x0014C77D File Offset: 0x0014A97D
		private void Start()
		{
			this.Initialize();
		}

		// Token: 0x06008C77 RID: 35959 RVA: 0x0014C785 File Offset: 0x0014A985
		private void OnEnable()
		{
			base.StartCoroutine(this.Loop());
		}

		// Token: 0x06008C78 RID: 35960 RVA: 0x0014C794 File Offset: 0x0014A994
		private void OnDisable()
		{
			base.StopCoroutine(this.Loop());
		}

		// Token: 0x17001810 RID: 6160
		// (get) Token: 0x06008C79 RID: 35961 RVA: 0x0014C7A2 File Offset: 0x0014A9A2
		// (set) Token: 0x06008C7A RID: 35962 RVA: 0x0014C7A9 File Offset: 0x0014A9A9
		public static ToastManager Instance { get; private set; }

		// Token: 0x06008C7B RID: 35963 RVA: 0x0014C7B1 File Offset: 0x0014A9B1
		public static void Queue(IToastData data)
		{
			ToastManager.Instance.DoQueue(data);
		}

		// Token: 0x06008C7C RID: 35964 RVA: 0x0014C7BE File Offset: 0x0014A9BE
		public static void Queue(IToastData data, Type containerType)
		{
			data.ContainerType = containerType;
			ToastManager.Instance.DoQueue(data);
		}

		// Token: 0x06008C7D RID: 35965 RVA: 0x0014C7D2 File Offset: 0x0014A9D2
		public static void Lock()
		{
			ToastManager.Instance.DoLock();
		}

		// Token: 0x06008C7E RID: 35966 RVA: 0x0014C7DE File Offset: 0x0014A9DE
		public static void Unlock()
		{
			ToastManager.Instance.DoUnlock();
		}

		// Token: 0x06008C7F RID: 35967 RVA: 0x0014C7EA File Offset: 0x0014A9EA
		public static void SetMaxToast(int amount)
		{
			ToastManager.Instance.SetMaxShowingToast(amount);
		}

		// Token: 0x06008C80 RID: 35968 RVA: 0x0014C7F7 File Offset: 0x0014A9F7
		public static void SetMaxToast(int amount, Type containerType)
		{
			ToastManager.Instance.SetMaxShowingToast(amount, containerType);
		}

		// Token: 0x06008C81 RID: 35969 RVA: 0x0014C808 File Offset: 0x0014AA08
		private void Initialize()
		{
			foreach (GameObject gameObject in this.PrefabToastViews)
			{
				if (gameObject != null)
				{
					IToastView component = gameObject.GetComponent<IToastView>();
					if (component != null)
					{
						this.prefabByType[component.DataType] = gameObject;
					}
				}
			}
			foreach (Container container in this.containers)
			{
				container.SetMaxToast(this.maxShowingToast);
			}
		}

		// Token: 0x06008C82 RID: 35970 RVA: 0x0014C8C0 File Offset: 0x0014AAC0
		private IEnumerator Loop()
		{
			WaitForSeconds wait = new WaitForSeconds(0.05f);
			while (base.gameObject.activeSelf)
			{
				this.UpdateToasts();
				yield return wait;
			}
			yield break;
		}

		// Token: 0x06008C83 RID: 35971 RVA: 0x0014C8D0 File Offset: 0x0014AAD0
		private void UpdateToasts()
		{
			int i = 0;
			while (i < this.waitingShowDatas.Count)
			{
				IToastData data = this.waitingShowDatas[i];
				if (this.CanShowToast(data))
				{
					this.ShowToast(data);
					this.waitingShowDatas.RemoveAt(i);
				}
				else
				{
					i++;
				}
			}
			int j = 0;
			while (j < this.showingToasts.Count)
			{
				Tuple<IToastData, IToastView> tuple = this.showingToasts[j];
				IToastView item = tuple.Item2;
				if (tuple.Item1.ExpiredTime < Time.realtimeSinceStartup)
				{
					item.Hide();
					item.gameObject.SetActive(false);
					this.showingToasts.RemoveAt(j);
					item.Container.Hide(item);
					Log.Info("Toast", "Hide toast view: " + item.gameObject.name, null);
				}
				else
				{
					j++;
				}
			}
		}

		// Token: 0x17001811 RID: 6161
		// (get) Token: 0x06008C84 RID: 35972
		protected abstract List<GameObject> PrefabToastViews { get; }

		// Token: 0x06008C85 RID: 35973 RVA: 0x0014C9A8 File Offset: 0x0014ABA8
		public void SetMaxShowingToast(int amount)
		{
			this.maxShowingToast = amount;
			foreach (Container container in this.containers)
			{
				container.SetMaxToast(this.maxShowingToast);
			}
		}

		// Token: 0x06008C86 RID: 35974 RVA: 0x0014CA08 File Offset: 0x0014AC08
		public void SetMaxShowingToast(int amount, Type containerType)
		{
			Container container = this.GetContainer(containerType);
			if (container != null)
			{
				container.SetMaxToast(amount);
			}
		}

		// Token: 0x06008C87 RID: 35975 RVA: 0x0014CA2D File Offset: 0x0014AC2D
		public void DoQueue(IToastData toastData)
		{
			this.waitingShowDatas.Add(toastData);
			Log.Info("Toast", string.Format("Queue toast: {0}-[{1}]", toastData.GetType(), toastData.SessionId), null);
		}

		// Token: 0x06008C88 RID: 35976 RVA: 0x0014CA5C File Offset: 0x0014AC5C
		public void DoLock()
		{
			this.lockToast = true;
		}

		// Token: 0x06008C89 RID: 35977 RVA: 0x0014CA65 File Offset: 0x0014AC65
		public void DoUnlock()
		{
			this.lockToast = false;
		}

		// Token: 0x06008C8A RID: 35978 RVA: 0x0014CA70 File Offset: 0x0014AC70
		private Container GetContainer(Type containerType)
		{
			if (containerType != null)
			{
				foreach (Container container in this.containers)
				{
					if (container.Type == containerType)
					{
						return container;
					}
				}
			}
			return this.containers[0];
		}

		// Token: 0x06008C8B RID: 35979 RVA: 0x0014CAE8 File Offset: 0x0014ACE8
		private IToastView CreateToastView(IToastData data, IContainer container)
		{
			Type type = data.GetType();
			GameObject gameObject = null;
			if (this.prefabByType.TryGetValue(type, out gameObject))
			{
				IToastView component = UnityEngine.Object.Instantiate<GameObject>(gameObject, container.transform, false).GetComponent<IToastView>();
				component.TemplateName = gameObject.name;
				component.Container = container;
				return component;
			}
			return null;
		}

		// Token: 0x06008C8C RID: 35980 RVA: 0x0014CB38 File Offset: 0x0014AD38
		private bool CanShowToast(IToastData data)
		{
			bool flag = true;
			IContainer container = this.GetContainer(data.ContainerType);
			return flag & !this.lockToast & container.CanShow(data);
		}

		// Token: 0x06008C8D RID: 35981 RVA: 0x0014CB68 File Offset: 0x0014AD68
		private void ShowToast(IToastData data)
		{
			Type type = data.GetType();
			IContainer container = this.GetContainer(data.ContainerType);
			IToastView toastView = container.Obtain(type);
			if (toastView == null)
			{
				toastView = this.CreateToastView(data, container);
			}
			if (toastView != null)
			{
				toastView.gameObject.name = toastView.TemplateName + "-[" + data.SessionId + "]";
				toastView.gameObject.SetActive(true);
				toastView.FillData(data);
				data.ExpiredTime = Time.realtimeSinceStartup + data.Duration;
				container.Show(toastView);
				this.showingToasts.Add(new Tuple<IToastData, IToastView>(data, toastView));
				toastView.transform.SetAsLastSibling();
				toastView.Show();
				Log.Info("Toast", "Show toast view: " + toastView.gameObject.name, null);
				return;
			}
			Log.Warning("Toast", string.Format("Cannot create View for toast: {0}-[{1}]", data.GetType(), data.SessionId), null);
		}

		// Token: 0x0400431D RID: 17181
		[SerializeField]
		private List<Container> containers = new List<Container>();

		// Token: 0x0400431E RID: 17182
		[SerializeField]
		private int maxShowingToast = 3;

		// Token: 0x0400431F RID: 17183
		private Dictionary<Type, GameObject> prefabByType = new Dictionary<Type, GameObject>();

		// Token: 0x04004320 RID: 17184
		private List<IToastData> waitingShowDatas = new List<IToastData>();

		// Token: 0x04004321 RID: 17185
		private List<Tuple<IToastData, IToastView>> showingToasts = new List<Tuple<IToastData, IToastView>>();

		// Token: 0x04004322 RID: 17186
		private bool lockToast;
	}
}
