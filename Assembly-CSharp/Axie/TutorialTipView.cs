using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Axie.Tutorial;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x020010C1 RID: 4289
	public class TutorialTipView : MonoBehaviour
	{
		// Token: 0x170016C5 RID: 5829
		// (get) Token: 0x06008364 RID: 33636 RVA: 0x0012F01D File Offset: 0x0012D21D
		public bool IsShowingPnl
		{
			get
			{
				return this.tipsPanel.activeInHierarchy;
			}
		}

		// Token: 0x06008365 RID: 33637 RVA: 0x0012F02C File Offset: 0x0012D22C
		public void Setup(BattleTutorialConfig config, bool isReplayTutorial)
		{
			if (config == null)
			{
				this.Hide();
				return;
			}
			this.txtTip.text = string.Empty;
			this.viewHolder.SafeActive(true);
			this.alertMessage.alpha = 0f;
			this.alertBadge.SafeActive(false);
			this.tipDatas = this.GetPreviousTutorialTipDatas(config);
			List<TutorialStep> steps = config.steps;
			if (isReplayTutorial)
			{
				foreach (TutorialStep step in steps)
				{
					TutorialTipView.TutorialTipData item = new TutorialTipView.TutorialTipData
					{
						step = step,
						isShown = true
					};
					this.tipDatas.Add(item);
				}
			}
			if (this.tipDatas.Count == 0)
			{
				this.Hide();
				return;
			}
			this.UpdateTipsTxt();
			this.alertCoroutine = Runner.StartCoroutine(this.ShowAlert(), null);
		}

		// Token: 0x06008366 RID: 33638 RVA: 0x0012F118 File Offset: 0x0012D318
		private void OnDestroy()
		{
			if (!Main.quitting)
			{
				Runner.StopCoroutine(this.alertCoroutine, null);
			}
		}

		// Token: 0x06008367 RID: 33639 RVA: 0x0012F12D File Offset: 0x0012D32D
		public void Hide()
		{
			this.HideTutorialTipPnl();
			this.viewHolder.SafeActive(false);
		}

		// Token: 0x06008368 RID: 33640 RVA: 0x0012F141 File Offset: 0x0012D341
		private IEnumerator ShowAlert()
		{
			for (;;)
			{
				TutorialTipView.<>c__DisplayClass16_0 CS$<>8__locals1 = new TutorialTipView.<>c__DisplayClass16_0();
				CS$<>8__locals1.currentShowingData = this.tipDatas.FirstOrDefault((TutorialTipView.TutorialTipData data) => data.WillShow());
				if (CS$<>8__locals1.currentShowingData != null)
				{
					List<string> tips = CS$<>8__locals1.currentShowingData.GetTips();
					foreach (string text in tips)
					{
						TutorialTipView.<>c__DisplayClass16_1 CS$<>8__locals2 = new TutorialTipView.<>c__DisplayClass16_1();
						CS$<>8__locals2.CS$<>8__locals1 = CS$<>8__locals1;
						this.txtAlertMessage.SafeText(text);
						this.alertMessage.DOFade(1f, 0.3f);
						float num = Time.realtimeSinceStartup + this.alertFloatingTime;
						while (Time.realtimeSinceStartup >= num)
						{
							if (CS$<>8__locals2.CS$<>8__locals1.currentShowingData.isShown)
							{
								this.alertMessage.alpha = 0f;
								break;
							}
						}
						CS$<>8__locals2.currentTipShown = false;
						TweenerCore<float, float, FloatOptions> tweenHide = this.alertMessage.DOFade(0f, 0.3f).SetDelay(this.alertFloatingTime).OnComplete(delegate
						{
							CS$<>8__locals2.currentTipShown = true;
						});
						yield return new WaitUntil(() => CS$<>8__locals2.CS$<>8__locals1.currentShowingData.isShown | CS$<>8__locals2.currentTipShown);
						if (CS$<>8__locals2.CS$<>8__locals1.currentShowingData.isShown)
						{
							tweenHide.Kill(false);
							break;
						}
						CS$<>8__locals2 = null;
						tweenHide = null;
					}
					List<string>.Enumerator enumerator = default(List<string>.Enumerator);
					this.alertMessage.alpha = 0f;
					CS$<>8__locals1.currentShowingData.isShown = true;
				}
				yield return null;
				CS$<>8__locals1 = null;
			}
			yield break;
			yield break;
		}

		// Token: 0x06008369 RID: 33641 RVA: 0x0012F150 File Offset: 0x0012D350
		public void OnStepStart(TutorialStep step)
		{
			this.HideTutorialTipPnl();
			this.UpdateReadyOldStepTips(step);
		}

		// Token: 0x0600836A RID: 33642 RVA: 0x0012F160 File Offset: 0x0012D360
		public void OnStepFinish(TutorialStep step)
		{
			if (step.tips2L.Count == 0)
			{
				return;
			}
			this.UpdateReadyOldStepTips(step);
			TutorialTipView.TutorialTipData tutorialTipData = this.tipDatas.FirstOrDefault((TutorialTipView.TutorialTipData data) => data.step == step);
			if (tutorialTipData == null)
			{
				tutorialTipData = new TutorialTipView.TutorialTipData
				{
					step = step
				};
				this.tipDatas.Add(tutorialTipData);
			}
			tutorialTipData.readyShow = true;
			tutorialTipData.isShown = false;
			bool flag = this.tipDatas.Any((TutorialTipView.TutorialTipData data) => data.WillShow());
			this.alertBadge.SafeActive(flag && !this.tipsPanel.activeInHierarchy);
			if (flag)
			{
				this.UpdateTipsTxt();
			}
		}

		// Token: 0x0600836B RID: 33643 RVA: 0x0012F234 File Offset: 0x0012D434
		private void UpdateReadyOldStepTips(TutorialStep currentStep)
		{
			foreach (TutorialTipView.TutorialTipData tutorialTipData in this.tipDatas)
			{
				if (tutorialTipData.step.index < currentStep.index)
				{
					tutorialTipData.readyShow = true;
				}
			}
		}

		// Token: 0x0600836C RID: 33644 RVA: 0x0012F29C File Offset: 0x0012D49C
		private void UpdateTipsTxt()
		{
			string tipsTxt = string.Empty;
			Dictionary<string, List<TutorialTipView.TutorialTipData>> dictionary = new Dictionary<string, List<TutorialTipView.TutorialTipData>>();
			foreach (TutorialTipView.TutorialTipData tutorialTipData in this.tipDatas)
			{
				if (tutorialTipData.readyShow && tutorialTipData.step.tips2L.Count > 0)
				{
					if (dictionary.ContainsKey(tutorialTipData.step.tip2L))
					{
						dictionary[tutorialTipData.step.tip2L].Add(tutorialTipData);
					}
					else
					{
						dictionary.Add(tutorialTipData.step.tip2L, new List<TutorialTipView.TutorialTipData>
						{
							tutorialTipData
						});
					}
				}
			}
			bool flag = true;
			Action<string> <>9__1;
			foreach (KeyValuePair<string, List<TutorialTipView.TutorialTipData>> keyValuePair in dictionary)
			{
				if (!flag)
				{
					tipsTxt += "\n";
				}
				flag = false;
				string key = keyValuePair.Key;
				if (!key.IsNullOrEmpty())
				{
					tipsTxt = tipsTxt + key + "\n";
				}
				IEnumerable<string> source = keyValuePair.Value.SelectMany((TutorialTipView.TutorialTipData data) => data.GetTips());
				Action<string> action;
				if ((action = <>9__1) == null)
				{
					action = (<>9__1 = delegate(string tip)
					{
						tipsTxt = tipsTxt + tip + "\n";
					});
				}
				source.ForEach(action);
			}
			this.txtTip.text = tipsTxt;
		}

		// Token: 0x0600836D RID: 33645 RVA: 0x0012F454 File Offset: 0x0012D654
		public void ShowTutorialTipPnl()
		{
			this.alertBadge.SafeActive(false);
			this.tipsPanel.SafeActive(true);
			foreach (TutorialTipView.TutorialTipData tutorialTipData in this.tipDatas)
			{
				if (tutorialTipData.readyShow)
				{
					tutorialTipData.isShown = true;
				}
			}
		}

		// Token: 0x0600836E RID: 33646 RVA: 0x0012F4C8 File Offset: 0x0012D6C8
		public void HideTutorialTipPnl()
		{
			this.tipsPanel.SafeActive(false);
		}

		// Token: 0x0600836F RID: 33647 RVA: 0x0012F4D8 File Offset: 0x0012D6D8
		private List<TutorialTipView.TutorialTipData> GetPreviousTutorialTipDatas(BattleTutorialConfig currentConfig)
		{
			List<TutorialTipView.TutorialTipData> list = new List<TutorialTipView.TutorialTipData>();
			if (currentConfig.unlockTipTutorials.IsNullOrEmpty<string>())
			{
				return list;
			}
			List<BattleTutorialConfig> list2 = new List<BattleTutorialConfig>();
			foreach (string thisIdNotTutorialID in currentConfig.unlockTipTutorials)
			{
				BattleTutorialConfig tutorialConfig = BattleTutorialManager.GetTutorialConfig(thisIdNotTutorialID);
				list2.Add(tutorialConfig);
			}
			list2.RemoveAll((BattleTutorialConfig config) => config == null || config.info.id == currentConfig.info.id);
			foreach (BattleTutorialConfig battleTutorialConfig in list2)
			{
				using (List<TutorialStep>.Enumerator enumerator3 = battleTutorialConfig.steps.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						TutorialStep step = enumerator3.Current;
						if (!step.tips2L.IsNullOrEmpty<string>())
						{
							TutorialTipView.TutorialTipData tutorialTipData = list.FirstOrDefault((TutorialTipView.TutorialTipData data) => data.step == step);
							if (tutorialTipData == null)
							{
								tutorialTipData = new TutorialTipView.TutorialTipData
								{
									step = step
								};
								list.Add(tutorialTipData);
							}
							tutorialTipData.readyShow = true;
							tutorialTipData.isShown = true;
						}
					}
				}
			}
			return list;
		}

		// Token: 0x04003CFE RID: 15614
		[SerializeField]
		private GameObject viewHolder;

		// Token: 0x04003CFF RID: 15615
		[SerializeField]
		private GameObject alertBadge;

		// Token: 0x04003D00 RID: 15616
		[SerializeField]
		private GameObject tipsPanel;

		// Token: 0x04003D01 RID: 15617
		[SerializeField]
		private TextMeshProUGUI txtAlertMessage;

		// Token: 0x04003D02 RID: 15618
		[SerializeField]
		private TextMeshProUGUI txtTip;

		// Token: 0x04003D03 RID: 15619
		[SerializeField]
		private CanvasGroup alertMessage;

		// Token: 0x04003D04 RID: 15620
		[SerializeField]
		private float alertFloatingTime = 5f;

		// Token: 0x04003D05 RID: 15621
		private List<TutorialTipView.TutorialTipData> tipDatas = new List<TutorialTipView.TutorialTipData>();

		// Token: 0x04003D06 RID: 15622
		private TutorialTipView.TutorialTipData currentTipData;

		// Token: 0x04003D07 RID: 15623
		private const float fadeTime = 0.3f;

		// Token: 0x04003D08 RID: 15624
		private Coroutine alertCoroutine;

		// Token: 0x020010C2 RID: 4290
		private class TutorialTipData
		{
			// Token: 0x06008371 RID: 33649 RVA: 0x0012F672 File Offset: 0x0012D872
			public bool WillShow()
			{
				return this.GetTips().Count > 0 && this.readyShow && !this.isShown;
			}

			// Token: 0x06008372 RID: 33650 RVA: 0x0012F698 File Offset: 0x0012D898
			public List<string> GetTips()
			{
				List<string> list = new List<string>();
				foreach (string text in this.step.tips2L)
				{
					if (text.IsOk())
					{
						list.Add(text);
					}
				}
				return list;
			}

			// Token: 0x04003D09 RID: 15625
			public TutorialStep step;

			// Token: 0x04003D0A RID: 15626
			public bool readyShow;

			// Token: 0x04003D0B RID: 15627
			public bool isShown;
		}
	}
}
