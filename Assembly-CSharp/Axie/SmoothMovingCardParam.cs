using System;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000831 RID: 2097
	public class SmoothMovingCardParam : TransitionCardParam
	{
		// Token: 0x06005CAF RID: 23727 RVA: 0x000AE4A0 File Offset: 0x000AC6A0
		public SmoothMovingCardParam()
		{
			this.cardInfo = null;
			this.isChangePosition = false;
			this.isChangeScale = false;
			this.isChangeAngle = false;
			this.canSkip = true;
			this.keepShowing = false;
			this.onBegin = null;
			this.onComplete = null;
			this.duration = 0.25f;
		}

		// Token: 0x17001075 RID: 4213
		// (get) Token: 0x06005CB0 RID: 23728 RVA: 0x000AE4F6 File Offset: 0x000AC6F6
		// (set) Token: 0x06005CB1 RID: 23729 RVA: 0x000AE4FE File Offset: 0x000AC6FE
		public BattleCardInfo cardInfo { get; private set; }

		// Token: 0x17001076 RID: 4214
		// (get) Token: 0x06005CB2 RID: 23730 RVA: 0x000AE507 File Offset: 0x000AC707
		// (set) Token: 0x06005CB3 RID: 23731 RVA: 0x000AE50F File Offset: 0x000AC70F
		public bool isChangePosition { get; private set; }

		// Token: 0x17001077 RID: 4215
		// (get) Token: 0x06005CB4 RID: 23732 RVA: 0x000AE518 File Offset: 0x000AC718
		// (set) Token: 0x06005CB5 RID: 23733 RVA: 0x000AE520 File Offset: 0x000AC720
		public Vector3 initPosition { get; private set; }

		// Token: 0x17001078 RID: 4216
		// (get) Token: 0x06005CB6 RID: 23734 RVA: 0x000AE529 File Offset: 0x000AC729
		// (set) Token: 0x06005CB7 RID: 23735 RVA: 0x000AE531 File Offset: 0x000AC731
		public Vector3 targetPosition { get; private set; }

		// Token: 0x17001079 RID: 4217
		// (get) Token: 0x06005CB8 RID: 23736 RVA: 0x000AE53A File Offset: 0x000AC73A
		// (set) Token: 0x06005CB9 RID: 23737 RVA: 0x000AE542 File Offset: 0x000AC742
		public bool isChangeScale { get; private set; }

		// Token: 0x1700107A RID: 4218
		// (get) Token: 0x06005CBA RID: 23738 RVA: 0x000AE54B File Offset: 0x000AC74B
		// (set) Token: 0x06005CBB RID: 23739 RVA: 0x000AE553 File Offset: 0x000AC753
		public float initScale { get; private set; }

		// Token: 0x1700107B RID: 4219
		// (get) Token: 0x06005CBC RID: 23740 RVA: 0x000AE55C File Offset: 0x000AC75C
		// (set) Token: 0x06005CBD RID: 23741 RVA: 0x000AE564 File Offset: 0x000AC764
		public float targetScale { get; private set; }

		// Token: 0x1700107C RID: 4220
		// (get) Token: 0x06005CBE RID: 23742 RVA: 0x000AE56D File Offset: 0x000AC76D
		// (set) Token: 0x06005CBF RID: 23743 RVA: 0x000AE575 File Offset: 0x000AC775
		public bool isChangeAngle { get; private set; }

		// Token: 0x1700107D RID: 4221
		// (get) Token: 0x06005CC0 RID: 23744 RVA: 0x000AE57E File Offset: 0x000AC77E
		// (set) Token: 0x06005CC1 RID: 23745 RVA: 0x000AE586 File Offset: 0x000AC786
		public float initAngle { get; private set; }

		// Token: 0x1700107E RID: 4222
		// (get) Token: 0x06005CC2 RID: 23746 RVA: 0x000AE58F File Offset: 0x000AC78F
		// (set) Token: 0x06005CC3 RID: 23747 RVA: 0x000AE597 File Offset: 0x000AC797
		public float targetAngle { get; private set; }

		// Token: 0x1700107F RID: 4223
		// (get) Token: 0x06005CC4 RID: 23748 RVA: 0x000AE5A0 File Offset: 0x000AC7A0
		// (set) Token: 0x06005CC5 RID: 23749 RVA: 0x000AE5A8 File Offset: 0x000AC7A8
		public bool canSkip { get; private set; }

		// Token: 0x17001080 RID: 4224
		// (get) Token: 0x06005CC6 RID: 23750 RVA: 0x000AE5B1 File Offset: 0x000AC7B1
		// (set) Token: 0x06005CC7 RID: 23751 RVA: 0x000AE5B9 File Offset: 0x000AC7B9
		public bool keepShowing { get; private set; }

		// Token: 0x17001081 RID: 4225
		// (get) Token: 0x06005CC8 RID: 23752 RVA: 0x000AE5C2 File Offset: 0x000AC7C2
		// (set) Token: 0x06005CC9 RID: 23753 RVA: 0x000AE5CA File Offset: 0x000AC7CA
		public UnityAction onBegin { get; private set; }

		// Token: 0x17001082 RID: 4226
		// (get) Token: 0x06005CCA RID: 23754 RVA: 0x000AE5D3 File Offset: 0x000AC7D3
		// (set) Token: 0x06005CCB RID: 23755 RVA: 0x000AE5DB File Offset: 0x000AC7DB
		public UnityAction onComplete { get; private set; }

		// Token: 0x17001083 RID: 4227
		// (get) Token: 0x06005CCC RID: 23756 RVA: 0x000AE5E4 File Offset: 0x000AC7E4
		// (set) Token: 0x06005CCD RID: 23757 RVA: 0x000AE5EC File Offset: 0x000AC7EC
		public float duration { get; private set; }

		// Token: 0x17001084 RID: 4228
		// (get) Token: 0x06005CCE RID: 23758 RVA: 0x000AE5F5 File Offset: 0x000AC7F5
		// (set) Token: 0x06005CCF RID: 23759 RVA: 0x000AE5FD File Offset: 0x000AC7FD
		public CommonCard sourceCard { get; private set; }

		// Token: 0x06005CD0 RID: 23760 RVA: 0x0001EC0C File Offset: 0x0001CE0C
		public override TransitionCardParam.TransitionType GetCode()
		{
			return TransitionCardParam.TransitionType.Moving;
		}

		// Token: 0x06005CD1 RID: 23761 RVA: 0x000AE606 File Offset: 0x000AC806
		public SmoothMovingCardParam Move(Vector3 initPosition, Vector3 targetPosition)
		{
			this.isChangePosition = true;
			this.initPosition = initPosition;
			this.targetPosition = targetPosition;
			return this;
		}

		// Token: 0x06005CD2 RID: 23762 RVA: 0x000AE61E File Offset: 0x000AC81E
		public SmoothMovingCardParam Scale(float initScale, float targetScale)
		{
			this.isChangeScale = true;
			this.initScale = initScale;
			this.targetScale = targetScale;
			return this;
		}

		// Token: 0x06005CD3 RID: 23763 RVA: 0x000AE636 File Offset: 0x000AC836
		public SmoothMovingCardParam Rotate(float initAngle, float targetAngle)
		{
			this.isChangeAngle = true;
			this.initAngle = initAngle;
			this.targetAngle = targetAngle;
			return this;
		}

		// Token: 0x06005CD4 RID: 23764 RVA: 0x000AE64E File Offset: 0x000AC84E
		public SmoothMovingCardParam SetCanSkip(bool canSkip)
		{
			this.canSkip = canSkip;
			return this;
		}

		// Token: 0x06005CD5 RID: 23765 RVA: 0x000AE658 File Offset: 0x000AC858
		public SmoothMovingCardParam SetDuration(float duration)
		{
			this.duration = duration;
			return this;
		}

		// Token: 0x06005CD6 RID: 23766 RVA: 0x000AE662 File Offset: 0x000AC862
		public SmoothMovingCardParam SetKeepShowing(bool keepShowing)
		{
			this.keepShowing = keepShowing;
			return this;
		}

		// Token: 0x06005CD7 RID: 23767 RVA: 0x000AE66C File Offset: 0x000AC86C
		public SmoothMovingCardParam SetOnBegin(UnityAction onBegin)
		{
			this.onBegin = onBegin;
			return this;
		}

		// Token: 0x06005CD8 RID: 23768 RVA: 0x000AE676 File Offset: 0x000AC876
		public SmoothMovingCardParam SetOnComplete(UnityAction onComplete)
		{
			this.onComplete = onComplete;
			return this;
		}

		// Token: 0x06005CD9 RID: 23769 RVA: 0x000AE680 File Offset: 0x000AC880
		public SmoothMovingCardParam SetCardInfo(BattleCardInfo cardInfo)
		{
			this.cardInfo = cardInfo;
			return this;
		}

		// Token: 0x06005CDA RID: 23770 RVA: 0x000AE68A File Offset: 0x000AC88A
		public SmoothMovingCardParam SetCard(CommonCard card)
		{
			this.sourceCard = card;
			return this;
		}
	}
}
