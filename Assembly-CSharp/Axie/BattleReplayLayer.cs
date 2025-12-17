using System;
using AxieCore.Singleton;
using EasyButtons;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020008B4 RID: 2228
	public class BattleReplayLayer : MonoBehaviour
	{
		// Token: 0x06005F91 RID: 24465 RVA: 0x000B7FF6 File Offset: 0x000B61F6
		private void Awake()
		{
			this.OnValidate();
		}

		// Token: 0x06005F92 RID: 24466 RVA: 0x000B7FFE File Offset: 0x000B61FE
		private void OnValidate()
		{
			if (this.buttonSpeed == null)
			{
				this.buttonSpeed = this.speedText.GetComponentInParent<Button>();
			}
		}

		// Token: 0x06005F93 RID: 24467 RVA: 0x000B801F File Offset: 0x000B621F
		private void OnEnable()
		{
			this.speedStep = 1;
			this.buttonSpeed.SafeActive(true);
			this.UpdateTimeScale();
		}

		// Token: 0x06005F94 RID: 24468 RVA: 0x000B803A File Offset: 0x000B623A
		private void OnDisable()
		{
			Time.timeScale = 1f;
		}

		// Token: 0x06005F95 RID: 24469 RVA: 0x000B8048 File Offset: 0x000B6248
		[Button]
		public void OnQuitButtonClicked()
		{
			this.SetPause(true);
			this.canvasGroup.alpha = 1f;
			string confirm_exit_replay = I2L.confirm_exit_replay;
			UnitySingleton<UIManager>.instance.ShowConfirmPopup(I2L.warning, confirm_exit_replay, false, I2L.exit, delegate(bool ok)
			{
				this.SetPause(false);
				if (!ok)
				{
					return;
				}
				BattleController battleController = UnityEngine.Object.FindObjectOfType<BattleController>();
				if (battleController != null)
				{
					battleController.QuitToHome(2f, false);
				}
			}, true);
		}

		// Token: 0x06005F96 RID: 24470 RVA: 0x000B8096 File Offset: 0x000B6296
		[Button]
		public void OnPauseButtonClicked()
		{
			this.SetPause(!this.isPausing);
		}

		// Token: 0x06005F97 RID: 24471 RVA: 0x000B80A7 File Offset: 0x000B62A7
		private void SetPause(bool b)
		{
			this.isPausing = b;
			this.UpdateTimeScale();
			this.playingLayer.SetActive(!this.isPausing);
			this.pausingLayer.SetActive(this.isPausing);
		}

		// Token: 0x06005F98 RID: 24472 RVA: 0x000B80DC File Offset: 0x000B62DC
		private void UpdateTimeScale()
		{
			Time.timeScale = (this.isPausing ? 0f : BattleReplayLayer.speedList[this.speedStep]);
			this.speedText.text = string.Format("x{0}", BattleReplayLayer.speedList[this.speedStep]);
		}

		// Token: 0x06005F99 RID: 24473 RVA: 0x000B812F File Offset: 0x000B632F
		[Button]
		public void OnSpeedButtonClicked()
		{
			this.speedStep = (this.speedStep + 1) % BattleReplayLayer.speedList.Length;
			this.UpdateTimeScale();
		}

		// Token: 0x04002098 RID: 8344
		private static readonly float[] speedList = new float[]
		{
			0.5f,
			1f,
			1.5f,
			2f,
			4f,
			10f
		};

		// Token: 0x04002099 RID: 8345
		public TextMeshProUGUI speedText;

		// Token: 0x0400209A RID: 8346
		public CanvasGroup canvasGroup;

		// Token: 0x0400209B RID: 8347
		public GameObject playingLayer;

		// Token: 0x0400209C RID: 8348
		public GameObject pausingLayer;

		// Token: 0x0400209D RID: 8349
		public Button buttonSpeed;

		// Token: 0x0400209E RID: 8350
		private bool isPausing;

		// Token: 0x0400209F RID: 8351
		private int speedStep = 1;
	}
}
