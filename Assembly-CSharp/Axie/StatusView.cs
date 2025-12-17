using System;
using AxieCore.Singleton;
using Core;
using DG.Tweening;
using EasyButtons;
using Origin.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000856 RID: 2134
	public class StatusView : MonoBehaviour
	{
		// Token: 0x06005D94 RID: 23956 RVA: 0x000B19D7 File Offset: 0x000AFBD7
		private void Start()
		{
			this.RegisterCardBattleListener(CardBattleEventID.RevealStatus, new Action<object>(this.OnRevealStatus));
			this.ShowOnStart();
		}

		// Token: 0x06005D95 RID: 23957 RVA: 0x000B19F3 File Offset: 0x000AFBF3
		private void OnDestroy()
		{
			this.RemoveCardBattleListener(CardBattleEventID.RevealStatus, new Action<object>(this.OnRevealStatus));
		}

		// Token: 0x06005D96 RID: 23958 RVA: 0x000B1A09 File Offset: 0x000AFC09
		private void OnRevealStatus(object theId)
		{
			if (this.id == (uint)theId && base.gameObject.activeSelf)
			{
				this.Emphasize();
			}
		}

		// Token: 0x06005D97 RID: 23959 RVA: 0x000B1A2C File Offset: 0x000AFC2C
		[Button]
		public void Emphasize()
		{
			base.transform.DOKill(false);
			base.transform.localScale = Vector3.one;
			base.transform.DOPunchScale(Vector3.one * 2f, 1.2f, 2, 1f).OnComplete(delegate
			{
				base.transform.localScale = Vector3.one;
			}).SetTarget(base.transform);
		}

		// Token: 0x06005D98 RID: 23960 RVA: 0x000B1A98 File Offset: 0x000AFC98
		public void Setup(StatusState theState)
		{
			this.state = theState;
			this.id = this.state.Info.Id;
			this.type = this.state.Info.statusCode;
			this.stack = (this.state.ShouldShowStacks ? this.state.Stacks : 0U);
			this.turn = (this.state.ShouldShowTurns ? this.state.Turns : 0U);
			this.active = this.state.IsActive;
			base.gameObject.SetActive(true);
			this.textName.SafeActive(true);
			this.textStack.SafeActive(this.stack > 1U);
			this.textStack.SafeText(this.stack.ToString());
			this.textTurn.SafeActive(this.turn > 0U);
			this.textTurn.SafeText(this.turn.ToString());
			StatusInfo statusInfo = Locator<DataSystem>.Instance.Get<StatusInfos>(null).Get(this.type);
			this.textDescription.SafeText(statusInfo.LDesc());
			this.textName.SafeText(statusInfo.LName());
			UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(statusInfo.image, delegate(string _, Sprite spr)
			{
				if (this.icon != null)
				{
					this.icon.sprite = spr;
					return;
				}
				Log.Error("Not found buff icon: " + this.type, null);
			}, null);
		}

		// Token: 0x06005D99 RID: 23961 RVA: 0x000B1BED File Offset: 0x000AFDED
		public void SetTooltipVisible(bool visible)
		{
			if (visible && this.tooltipSource != null)
			{
				this.tooltipSource.staticText = this.type;
			}
		}

		// Token: 0x06005D9A RID: 23962 RVA: 0x000B1C14 File Offset: 0x000AFE14
		public void SetupStackAndNameFighterInfo(int totalStatuses, int max = 3)
		{
			bool flag = totalStatuses <= max;
			this.textName.SafeActive(flag);
			this.textStack.SafeActive(!flag && this.stack > 1U);
			this.textTurn.SafeActive(!flag && this.turn > 1U);
			StatusInfo statusInfo = Locator<DataSystem>.Instance.Get<StatusInfos>(null).Get(this.type);
			string text = statusInfo.LName();
			if (statusInfo.showTurn && this.turn > 0U)
			{
				text = string.Format("<color=#F9DB0A>{0}</color> ", this.turn) + text;
			}
			if (statusInfo.showStack && this.stack > 1U)
			{
				text = string.Format("{0} ", this.stack) + text;
			}
			this.textName.SafeText(text);
		}

		// Token: 0x06005D9B RID: 23963 RVA: 0x000B1CEC File Offset: 0x000AFEEC
		public void ShowOnStart()
		{
			if (!this.showOnStart)
			{
				return;
			}
			StatusInfo statusInfo = Locator<DataSystem>.Instance.Get<StatusInfos>(null).Get(this.type);
			if (statusInfo == null)
			{
				return;
			}
			this.textName.SafeText(statusInfo.LName());
			this.textDescription.SafeText(statusInfo.LDesc());
			this.textStack.SafeActive(this.stack > 1U);
			this.textStack.SafeText(this.stack.ToString());
			this.textTurn.SafeActive(this.turn > 0U);
			this.textTurn.SafeText(this.turn.ToString());
			if (this.tooltipSource)
			{
				this.tooltipSource.staticText = this.type;
			}
			UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(statusInfo.image, delegate(string _, Sprite spr)
			{
				if (this.icon != null)
				{
					this.icon.sprite = spr;
				}
				this.icon.SafeActive(this.icon.sprite != null);
			}, null);
		}

		// Token: 0x04001E93 RID: 7827
		public Image icon;

		// Token: 0x04001E94 RID: 7828
		public TextMeshProUGUI textName;

		// Token: 0x04001E95 RID: 7829
		public TextMeshProUGUI textDescription;

		// Token: 0x04001E96 RID: 7830
		public TextMeshProUGUI textStack;

		// Token: 0x04001E97 RID: 7831
		public TextMeshProUGUI textTurn;

		// Token: 0x04001E98 RID: 7832
		public TooltipSource tooltipSource;

		// Token: 0x04001E99 RID: 7833
		public bool showOnStart;

		// Token: 0x04001E9A RID: 7834
		public uint id;

		// Token: 0x04001E9B RID: 7835
		public string type;

		// Token: 0x04001E9C RID: 7836
		public uint stack;

		// Token: 0x04001E9D RID: 7837
		public uint turn;

		// Token: 0x04001E9E RID: 7838
		public bool active;

		// Token: 0x04001E9F RID: 7839
		public StatusState state;
	}
}
