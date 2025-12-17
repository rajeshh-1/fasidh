using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using EasyButtons;
using Origin.State;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000709 RID: 1801
	public class BattleFunnyController
	{
		// Token: 0x0600578B RID: 22411 RVA: 0x00097A4C File Offset: 0x00095C4C
		public BattleFunnyController(BattleController battleController)
		{
			this.controller = battleController;
		}

		// Token: 0x0600578C RID: 22412 RVA: 0x00097A9C File Offset: 0x00095C9C
		public void Funny_OnNewRawMessage(ActionMessage message)
		{
			this.idling = false;
			if (this.coroutineIdling != null)
			{
				this.controller.StopCoroutine(this.coroutineIdling);
			}
		}

		// Token: 0x0600578D RID: 22413 RVA: 0x00097AC0 File Offset: 0x00095CC0
		public void OnEmptyPendingActions()
		{
			if (this.controller == null || this.controller.gameObject == null)
			{
				return;
			}
			this.idling = true;
			this.idleStartTime = Time.realtimeSinceStartup;
			if (this.coroutineIdling != null)
			{
				this.controller.StopCoroutine(this.coroutineIdling);
			}
			foreach (Coroutine routine in this.coroutineFighterIdlings)
			{
				this.controller.StopCoroutine(routine);
			}
			this.coroutineFighterIdlings.Clear();
			this.coroutineIdling = this.controller.StartCoroutine(this.WaitPlayFunny());
		}

		// Token: 0x0600578E RID: 22414 RVA: 0x00097B88 File Offset: 0x00095D88
		private IEnumerator WaitPlayFunny()
		{
			WaitForSeconds wait = new WaitForSeconds(1f);
			for (;;)
			{
				yield return wait;
				int num = Mathf.CeilToInt(Time.realtimeSinceStartup - this.idleStartTime);
				if (num >= 8 && num % 8 == 0)
				{
					this.PlayFunnyFighters();
				}
				if (num >= 12 && num % 6 == 0)
				{
					this.ShakeSomethings();
				}
			}
			yield break;
		}

		// Token: 0x0600578F RID: 22415 RVA: 0x00097B98 File Offset: 0x00095D98
		private void PlayFunnyFighters()
		{
			if (!this.idling)
			{
				return;
			}
			using (List<FighterFigure>.Enumerator enumerator = this.controller.fighterViews.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					FighterFigure view = enumerator.Current;
					if (view.IsAlive() && view.IsIdle())
					{
						float seconds = UnityEngine.Random.Range(0f, 4f);
						Coroutine item = this.controller.StartCoroutine(this.RunAfterSeconds(seconds, delegate
						{
							bool flag = UnityEngine.Random.Range(0, 2) % 2 == 0;
							if (this.idling && flag && view.IsAlive() && view.IsIdle())
							{
								int num = UnityEngine.Random.Range(0, this.funnyAnimations.Length);
								view.figure.PlayAnimation(this.funnyAnimations[num]);
							}
						}));
						this.coroutineFighterIdlings.Add(item);
					}
				}
			}
		}

		// Token: 0x06005790 RID: 22416 RVA: 0x00097C5C File Offset: 0x00095E5C
		[Button]
		private void ShakeSomethings()
		{
			EnergyView energyView = this.controller.playerInfos[this.controller.mainViewTeam].energyView;
			if (!energyView || energyView.gameObject == null)
			{
				return;
			}
			RectTransform rect = energyView.GetComponent<RectTransform>();
			if (rect != null && !this.energyShaking && (long)this.controller.mainViewTeam == (long)((ulong)this.controller.battleState.TurnPlayerIndex))
			{
				this.energyShaking = true;
				TweenCallback <>9__5;
				TweenCallback <>9__4;
				TweenCallback <>9__3;
				TweenCallback <>9__2;
				TweenCallback <>9__1;
				rect.DOLocalRotate(new Vector3(0f, 0f, -20f), 0.2f, RotateMode.Fast).SetEase(Ease.InOutQuad).OnComplete(delegate
				{
					TweenerCore<Quaternion, Vector3, QuaternionOptions> t = rect.DOLocalRotate(new Vector3(0f, 0f, 15f), 0.16666667f, RotateMode.Fast).SetEase(Ease.InOutQuad);
					TweenCallback action;
					if ((action = <>9__1) == null)
					{
						action = (<>9__1 = delegate()
						{
							TweenerCore<Quaternion, Vector3, QuaternionOptions> t2 = rect.DOLocalRotate(new Vector3(0f, 0f, -10f), 0.13333334f, RotateMode.Fast).SetEase(Ease.InOutQuad);
							TweenCallback action2;
							if ((action2 = <>9__2) == null)
							{
								action2 = (<>9__2 = delegate()
								{
									TweenerCore<Quaternion, Vector3, QuaternionOptions> t3 = rect.DOLocalRotate(new Vector3(0f, 0f, 5f), 0.1f, RotateMode.Fast).SetEase(Ease.InOutQuad);
									TweenCallback action3;
									if ((action3 = <>9__3) == null)
									{
										action3 = (<>9__3 = delegate()
										{
											TweenerCore<Quaternion, Vector3, QuaternionOptions> t4 = rect.DOLocalRotate(new Vector3(0f, 0f, -2f), 0.06666667f, RotateMode.Fast).SetEase(Ease.InOutQuad);
											TweenCallback action4;
											if ((action4 = <>9__4) == null)
											{
												action4 = (<>9__4 = delegate()
												{
													TweenerCore<Quaternion, Vector3, QuaternionOptions> t5 = rect.DOLocalRotate(new Vector3(0f, 0f, 0f), 0.06666667f, RotateMode.Fast).SetEase(Ease.InOutQuad);
													TweenCallback action5;
													if ((action5 = <>9__5) == null)
													{
														action5 = (<>9__5 = delegate()
														{
															this.energyShaking = false;
														});
													}
													t5.OnComplete(action5);
												});
											}
											t4.OnComplete(action4);
										});
									}
									t3.OnComplete(action3);
								});
							}
							t2.OnComplete(action2);
						});
					}
					t.OnComplete(action);
				});
			}
		}

		// Token: 0x06005791 RID: 22417 RVA: 0x00097D33 File Offset: 0x00095F33
		private IEnumerator RunAfterSeconds(float seconds, System.Action action)
		{
			if (seconds > 0f)
			{
				yield return new WaitForSeconds(seconds);
			}
			if (action != null)
			{
				action();
			}
			yield break;
		}

		// Token: 0x0400196D RID: 6509
		private readonly string[] funnyAnimations = new string[]
		{
			"action/idle/random-02",
			"action/idle/random-03",
			"action/idle/random-04"
		};

		// Token: 0x0400196E RID: 6510
		private BattleController controller;

		// Token: 0x0400196F RID: 6511
		private readonly List<Coroutine> coroutineFighterIdlings = new List<Coroutine>();

		// Token: 0x04001970 RID: 6512
		private Coroutine coroutineIdling;

		// Token: 0x04001971 RID: 6513
		private bool energyShaking;

		// Token: 0x04001972 RID: 6514
		private float idleStartTime;

		// Token: 0x04001973 RID: 6515
		private bool idling = true;
	}
}
