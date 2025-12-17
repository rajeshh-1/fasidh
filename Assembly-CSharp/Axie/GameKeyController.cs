using System;
using System.Collections.Generic;
using Axie.Tutorial;
using AxieCore.Singleton;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x02001166 RID: 4454
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, false, "", false, new string[]
	{

	})]
	public class GameKeyController : UnitySingleton<GameKeyController>
	{
		// Token: 0x060085F7 RID: 34295 RVA: 0x001360C4 File Offset: 0x001342C4
		private void Update()
		{
			if (TutorialManager.isPlaying)
			{
				return;
			}
			if (this.timer > 0f)
			{
				this.timer -= Time.unscaledDeltaTime;
				return;
			}
			if (Input.GetKeyUp(KeyCode.Escape))
			{
				this.OnKeyListener(GameKeyActionType.Back);
			}
			if (Input.GetKeyUp(KeyCode.LeftArrow))
			{
				this.OnKeyListener(GameKeyActionType.Left);
			}
			if (Input.GetKeyUp(KeyCode.RightArrow))
			{
				this.OnKeyListener(GameKeyActionType.Right);
			}
			if (Input.GetKeyUp(KeyCode.UpArrow))
			{
				this.OnKeyListener(GameKeyActionType.Up);
			}
			if (Input.GetKeyUp(KeyCode.DownArrow))
			{
				this.OnKeyListener(GameKeyActionType.Down);
				return;
			}
			if (Input.GetKeyUp(KeyCode.Return) || Input.GetKeyUp(KeyCode.KeypadEnter))
			{
				this.OnKeyListener(GameKeyActionType.Confirm);
			}
		}

		// Token: 0x060085F8 RID: 34296 RVA: 0x00136174 File Offset: 0x00134374
		public void Register(GameKeyObserver ob)
		{
			if (!UnitySingleton<UIManager>.InstanceExists)
			{
				return;
			}
			BaseUIView currentView = UnitySingleton<UIManager>.instance.GetCurrentView();
			if (currentView == null)
			{
				return;
			}
			if (!this.dictObserver.ContainsKey(currentView))
			{
				this.dictObserver.Add(currentView, new List<GameKeyObserver>());
			}
			this.dictObserver[currentView].Add(ob);
		}

		// Token: 0x060085F9 RID: 34297 RVA: 0x001361D0 File Offset: 0x001343D0
		public void Deregister(GameKeyObserver ob)
		{
			if (!UnitySingleton<UIManager>.InstanceExists)
			{
				return;
			}
			BaseUIView currentView = UnitySingleton<UIManager>.instance.GetCurrentView();
			if (currentView == null)
			{
				return;
			}
			if (!this.dictObserver.ContainsKey(currentView))
			{
				return;
			}
			this.dictObserver[currentView].RemoveAll((GameKeyObserver r) => r == ob);
			if (this.dictObserver[currentView].Count == 0)
			{
				this.dictObserver.Remove(currentView);
			}
		}

		// Token: 0x060085FA RID: 34298 RVA: 0x00136254 File Offset: 0x00134454
		private void OnKeyListener(GameKeyActionType type)
		{
			if (!UnitySingleton<UIManager>.InstanceExists)
			{
				return;
			}
			BaseUIView currentView = UnitySingleton<UIManager>.instance.GetCurrentView();
			if (currentView == null || !this.dictObserver.ContainsKey(currentView))
			{
				return;
			}
			GameKeyObserver gameKeyObserver = this.dictObserver[currentView].FindLast((GameKeyObserver x) => x.type == type);
			if (gameKeyObserver == null)
			{
				return;
			}
			this.FireButton(gameKeyObserver);
		}

		// Token: 0x060085FB RID: 34299 RVA: 0x001362C8 File Offset: 0x001344C8
		private void FireButton(GameKeyObserver ob)
		{
			if (!ob.button.interactable || !ob.button.gameObject.activeInHierarchy)
			{
				return;
			}
			this.timer = 0.3f;
			ob.button.onClick.Invoke();
		}

		// Token: 0x04003F1B RID: 16155
		private const float DELAY_DETECTION = 0.3f;

		// Token: 0x04003F1C RID: 16156
		private float timer;

		// Token: 0x04003F1D RID: 16157
		private Dictionary<BaseUIView, List<GameKeyObserver>> dictObserver = new Dictionary<BaseUIView, List<GameKeyObserver>>();
	}
}
