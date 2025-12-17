using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using AxieCore.Singleton;
using EasyButtons;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x0200101F RID: 4127
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, false, "", false, new string[]
	{

	})]
	public class DataStore : UnitySingleton<DataStore>
	{
		// Token: 0x140002EC RID: 748
		// (add) Token: 0x060080A0 RID: 32928 RVA: 0x00124594 File Offset: 0x00122794
		// (remove) Token: 0x060080A1 RID: 32929 RVA: 0x001245C8 File Offset: 0x001227C8
		public static event DataStore.AllWorkDoneCall eventAllWorkDone;

		// Token: 0x140002ED RID: 749
		// (add) Token: 0x060080A2 RID: 32930 RVA: 0x001245FC File Offset: 0x001227FC
		// (remove) Token: 0x060080A3 RID: 32931 RVA: 0x00124630 File Offset: 0x00122830
		public static event DataStore.DataStoreChangeCall eventDataStoreChange;

		// Token: 0x140002EE RID: 750
		// (add) Token: 0x060080A4 RID: 32932 RVA: 0x00124664 File Offset: 0x00122864
		// (remove) Token: 0x060080A5 RID: 32933 RVA: 0x00124698 File Offset: 0x00122898
		public static event StateCollection.StateChangeCall eventStateChange;

		// Token: 0x17001674 RID: 5748
		// (get) Token: 0x060080A6 RID: 32934 RVA: 0x001246CB File Offset: 0x001228CB
		public static StateCollection Store
		{
			get
			{
				return UnitySingleton<DataStore>.instance.state;
			}
		}

		// Token: 0x060080A7 RID: 32935 RVA: 0x001246D7 File Offset: 0x001228D7
		private IEnumerator Process(DataStore.Work work)
		{
			DataStore.<>c__DisplayClass18_0 CS$<>8__locals1 = new DataStore.<>c__DisplayClass18_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.work = work;
			if (CS$<>8__locals1.work == null)
			{
				yield break;
			}
			this.doingWorks.Add(CS$<>8__locals1.work);
			while (CS$<>8__locals1.work != null)
			{
				if (!CS$<>8__locals1.work.IsWorking())
				{
					if (CS$<>8__locals1.work.IsMiddlewareDone())
					{
						bool flag = false;
						FluxAction action = CS$<>8__locals1.work.GetAction();
						foreach (BaseReducer baseReducer in this.reducers)
						{
							string name = baseReducer.GetName();
							ResponseData responseData = this.state.GetState(name);
							ResponseData responseData2 = baseReducer.Reduce(responseData, action);
							bool flag2 = responseData2 != null && responseData2.forceChanges;
							if (responseData2 != responseData || flag2)
							{
								responseData2.forceChanges = false;
								this.state.SetState(name, responseData2, true);
								flag = true;
							}
						}
						CS$<>8__locals1.work.Callback();
						CS$<>8__locals1.<Process>g__finish|0();
						if (flag)
						{
							DataStore.DataStoreChangeCall dataStoreChangeCall = DataStore.eventDataStoreChange;
							if (dataStoreChangeCall != null)
							{
								dataStoreChangeCall(this.state, this.state);
							}
						}
					}
					else
					{
						CS$<>8__locals1.work.SetWorking(true);
						DataStore.MiddlewareCall currentMiddleware = CS$<>8__locals1.work.GetCurrentMiddleware();
						StateCollection stateCollection = this.state;
						FluxAction action2 = CS$<>8__locals1.work.GetAction();
						Action<FluxAction> next;
						if ((next = CS$<>8__locals1.<>9__1) == null)
						{
							next = (CS$<>8__locals1.<>9__1 = delegate(FluxAction a)
							{
								CS$<>8__locals1.work.NextMiddleware(a);
							});
						}
						currentMiddleware(stateCollection, action2, next);
					}
				}
				else
				{
					yield return null;
				}
			}
			yield break;
		}

		// Token: 0x060080A8 RID: 32936 RVA: 0x001246F0 File Offset: 0x001228F0
		public void Initialize(StateCollection _state, DataStore.MiddlewareCall[] _middlewares, BaseReducer[] _reducers)
		{
			this.middlewares = _middlewares;
			this.reducers = _reducers;
			this.state = _state;
			this.state.eventStateChange += delegate(ResponseData oldData, ResponseData newData)
			{
				StateCollection.StateChangeCall stateChangeCall = DataStore.eventStateChange;
				if (stateChangeCall == null)
				{
					return;
				}
				stateChangeCall(oldData, newData);
			};
			foreach (BaseReducer baseReducer in this.reducers)
			{
				this.state.SetState(baseReducer.GetName(), baseReducer.GetDefault(), true);
			}
		}

		// Token: 0x060080A9 RID: 32937 RVA: 0x00124770 File Offset: 0x00122970
		public void Dispatch(FluxAction action, Action<FluxAction> callback)
		{
			if (action == null)
			{
				return;
			}
			DataStore.Work work = new DataStore.Work(this.middlewares, action, delegate(FluxAction fa)
			{
				Action<FluxAction> callback2 = callback;
				if (callback2 != null)
				{
					callback2(fa);
				}
				if (action.next != null)
				{
					FluxAction next = action.next;
					action.next = null;
					this.Dispatch(next, null);
				}
			});
			base.StartCoroutine(this.Process(work));
		}

		// Token: 0x060080AA RID: 32938 RVA: 0x001247D0 File Offset: 0x001229D0
		[Button]
		public void LogStore()
		{
			if (!Directory.Exists("store"))
			{
				Directory.CreateDirectory("store");
			}
			foreach (KeyValuePair<string, ResponseData> keyValuePair in this.state)
			{
				File.WriteAllText("store/" + keyValuePair.Key, JsonConvert.SerializeObject(keyValuePair.Value));
			}
		}

		// Token: 0x04003ACD RID: 15053
		private DataStore.MiddlewareCall[] middlewares;

		// Token: 0x04003ACE RID: 15054
		private BaseReducer[] reducers;

		// Token: 0x04003ACF RID: 15055
		private StateCollection state;

		// Token: 0x04003AD0 RID: 15056
		private List<DataStore.Work> doingWorks = new List<DataStore.Work>();

		// Token: 0x02001020 RID: 4128
		// (Invoke) Token: 0x060080AD RID: 32941
		public delegate void AllWorkDoneCall();

		// Token: 0x02001021 RID: 4129
		// (Invoke) Token: 0x060080B1 RID: 32945
		public delegate void DataStoreChangeCall(StateCollection oldState, StateCollection newState);

		// Token: 0x02001022 RID: 4130
		// (Invoke) Token: 0x060080B5 RID: 32949
		public delegate void MiddlewareCall(StateCollection state, FluxAction action, Action<FluxAction> next);

		// Token: 0x02001023 RID: 4131
		public class Work
		{
			// Token: 0x060080B8 RID: 32952 RVA: 0x0012486B File Offset: 0x00122A6B
			public Work(DataStore.MiddlewareCall[] middlewares, FluxAction action, Action<FluxAction> callback)
			{
				this.middlewares = middlewares;
				this.middlewareIndex = 0;
				this.action = action;
				this.isWorking = false;
				this.callback = callback;
			}

			// Token: 0x060080B9 RID: 32953 RVA: 0x00124896 File Offset: 0x00122A96
			public bool IsMiddlewareDone()
			{
				return this.middlewareIndex >= this.middlewares.Length && !this.isWorking;
			}

			// Token: 0x060080BA RID: 32954 RVA: 0x001248B3 File Offset: 0x00122AB3
			public void NextMiddleware(FluxAction action)
			{
				this.action = action;
				this.isWorking = false;
				this.middlewareIndex++;
			}

			// Token: 0x060080BB RID: 32955 RVA: 0x001248D1 File Offset: 0x00122AD1
			public DataStore.MiddlewareCall GetCurrentMiddleware()
			{
				return this.middlewares[this.middlewareIndex];
			}

			// Token: 0x060080BC RID: 32956 RVA: 0x001248E0 File Offset: 0x00122AE0
			public FluxAction GetAction()
			{
				return this.action;
			}

			// Token: 0x060080BD RID: 32957 RVA: 0x001248E8 File Offset: 0x00122AE8
			public void SetWorking(bool val)
			{
				this.isWorking = val;
			}

			// Token: 0x060080BE RID: 32958 RVA: 0x001248F1 File Offset: 0x00122AF1
			public bool IsWorking()
			{
				return this.isWorking;
			}

			// Token: 0x060080BF RID: 32959 RVA: 0x001248F9 File Offset: 0x00122AF9
			public void Callback()
			{
				Action<FluxAction> action = this.callback;
				if (action == null)
				{
					return;
				}
				action(this.action);
			}

			// Token: 0x04003AD1 RID: 15057
			private FluxAction action;

			// Token: 0x04003AD2 RID: 15058
			private readonly Action<FluxAction> callback;

			// Token: 0x04003AD3 RID: 15059
			private readonly DataStore.MiddlewareCall[] middlewares;

			// Token: 0x04003AD4 RID: 15060
			private int middlewareIndex;

			// Token: 0x04003AD5 RID: 15061
			private bool isWorking;
		}
	}
}
