using System;
using System.Collections;
using System.Linq;
using AxieCore.Singleton;
using Core;
using EasyButtons;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000A05 RID: 2565
	public class StoryManager : MonoBehaviour
	{
		// Token: 0x17001138 RID: 4408
		// (get) Token: 0x060063C4 RID: 25540 RVA: 0x000C6D94 File Offset: 0x000C4F94
		private static StoryInfos storyInfos
		{
			get
			{
				return Locator<DataSystem>.Instance.Get<StoryInfos>(null);
			}
		}

		// Token: 0x17001139 RID: 4409
		// (get) Token: 0x060063C5 RID: 25541 RVA: 0x000C6DA1 File Offset: 0x000C4FA1
		private static StoryStepInfos storyStepInfos
		{
			get
			{
				return Locator<DataSystem>.Instance.Get<StoryStepInfos>(null);
			}
		}

		// Token: 0x060063C6 RID: 25542 RVA: 0x000C6DAE File Offset: 0x000C4FAE
		private void Start()
		{
			UIManager.onUIVisibleChanged.AddListener(new UnityAction<BaseLayerView, BaseUIView, UIMotion>(this.OnUIChange));
			GameServerAPI.RegisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemsChanged));
			this.Check();
		}

		// Token: 0x060063C7 RID: 25543 RVA: 0x000C6DDE File Offset: 0x000C4FDE
		private void OnDestroy()
		{
			if (Main.quitting)
			{
				return;
			}
			UIManager.onUIVisibleChanged.RemoveListener(new UnityAction<BaseLayerView, BaseUIView, UIMotion>(this.OnUIChange));
			GameServerAPI.UnregisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemsChanged));
		}

		// Token: 0x060063C8 RID: 25544 RVA: 0x000C6E10 File Offset: 0x000C5010
		private void OnUIChange(BaseLayerView layerView, BaseUIView _, UIMotion __)
		{
			if (!this.Check())
			{
				BaseUIView currentUI = this.GetCurrentUI();
				if (!(currentUI == null))
				{
					StoryView storyView = currentUI as StoryView;
				}
				return;
			}
		}

		// Token: 0x060063C9 RID: 25545 RVA: 0x000C6E3D File Offset: 0x000C503D
		private void OnUserItemsChanged(UserItemsData oldData, UserItemsData newData)
		{
			this.Check();
		}

		// Token: 0x060063CA RID: 25546 RVA: 0x000C6E48 File Offset: 0x000C5048
		private bool Check()
		{
			string currentUIName = this.GetCurrentUIName();
			if (string.IsNullOrEmpty(currentUIName))
			{
				return false;
			}
			UserItemsData userItems = GameServerAPI.UserItems;
			foreach (StoryInfo storyInfo in StoryManager.storyInfos)
			{
				if (!storyInfo.itemId.IsNullOrEmpty())
				{
					UserItem userItem = userItems.SafeFind(storyInfo.itemId);
					if (userItem != null && userItem.quantity == 1 && currentUIName == storyInfo.page)
					{
						if (HttpConstants.Current.common.skipStory)
						{
							StoryManager.SkipStory(storyInfo.id);
							return false;
						}
						StoryManager.ShowStory(storyInfo.id, null);
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060063CB RID: 25547 RVA: 0x000C6F14 File Offset: 0x000C5114
		private string GetCurrentUIName()
		{
			BaseUIView currentUI = this.GetCurrentUI();
			if (currentUI == null || currentUI is StoryView)
			{
				return null;
			}
			return currentUI.name.Replace("(Clone)", string.Empty).Trim();
		}

		// Token: 0x060063CC RID: 25548 RVA: 0x000C6F58 File Offset: 0x000C5158
		private BaseUIView GetCurrentUI()
		{
			foreach (LayerType layer in Enum.GetValues(typeof(LayerType)).Cast<LayerType>().Reverse<LayerType>())
			{
				BaseUIView topView = UnitySingleton<UIManager>.instance.GetTopView(layer);
				if (topView != null && topView.Active)
				{
					return topView;
				}
			}
			return null;
		}

		// Token: 0x060063CD RID: 25549 RVA: 0x000C6FD8 File Offset: 0x000C51D8
		public static IEnumerator JobShowStory(string storyId, Action<string, bool> onFinished)
		{
			bool finished = false;
			if ((from x in StoryManager.storyStepInfos
			where x.storyId == storyId
			select x).ToList<StoryStepInfo>().Count == 0)
			{
				StoryManager.SkipStory(storyId);
				Action<string, bool> onFinished2 = onFinished;
				if (onFinished2 != null)
				{
					onFinished2(storyId, false);
				}
				yield break;
			}
			UnitySingleton<UIManager>.instance.Show("Home/Story", LayerType.Sytem, ViewTransitionType.Active, null, new StoryView.ViewData
			{
				storyId = storyId,
				onHidden = delegate(string id, bool skipped)
				{
					finished = true;
					Action<string, bool> onFinished3 = onFinished;
					if (onFinished3 == null)
					{
						return;
					}
					onFinished3(id, skipped);
				}
			}, LayerQueueType.Normal, "", 0.01f, false, null);
			yield return new WaitUntil(() => finished);
			yield break;
		}

		// Token: 0x060063CE RID: 25550 RVA: 0x000C6FEE File Offset: 0x000C51EE
		[Button]
		public static void ShowStory(string storyId, Action<string, bool> onFinished)
		{
			HomeJobSystem.AddJob(StoryManager.JobShowStory(storyId, onFinished), HomeJobPriority.ShowStory, false);
		}

		// Token: 0x060063CF RID: 25551 RVA: 0x000C6FFF File Offset: 0x000C51FF
		private static void SkipStory(string storyId)
		{
			StoryManager.SetStoryViewed(storyId);
			GameServerAPI.Dispatch(FluxActions.CompleteStory(storyId), delegate(FluxAction action)
			{
			});
		}

		// Token: 0x060063D0 RID: 25552 RVA: 0x000072EE File Offset: 0x000054EE
		private static void SetStoryViewed(string storyId)
		{
		}
	}
}
