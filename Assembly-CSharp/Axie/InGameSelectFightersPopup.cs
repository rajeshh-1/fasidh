using System;
using JetBrains.Annotations;
using TMPro;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000850 RID: 2128
	public class InGameSelectFightersPopup : BaseUIView
	{
		// Token: 0x06005D7D RID: 23933 RVA: 0x000B1548 File Offset: 0x000AF748
		private void OnEnable()
		{
			this.PostCardBattleEvent(CardBattleEventID.ActiveSelectFighter, false);
		}

		// Token: 0x06005D7E RID: 23934 RVA: 0x000B1558 File Offset: 0x000AF758
		private void OnDisable()
		{
			this.PostCardBattleEvent(CardBattleEventID.ActiveSelectFighter, true);
		}

		// Token: 0x06005D7F RID: 23935 RVA: 0x000B1568 File Offset: 0x000AF768
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			InGameSelectFightersPopup.ViewData viewData = initData as InGameSelectFightersPopup.ViewData;
			if (viewData != null)
			{
				this.OnSelectFighter = viewData.onSelectFighter;
				this.content.text = viewData.message;
				return;
			}
			this.Hide();
		}

		// Token: 0x06005D80 RID: 23936 RVA: 0x000B15AC File Offset: 0x000AF7AC
		[UsedImplicitly]
		public void OnBeginInput()
		{
			Vector2 tapPosition = Utils.GetTapPosition();
			Ray ray = Camera.main.ScreenPointToRay(tapPosition);
			RaycastHit2D raycastHit2D = Physics2D.Raycast(ray.origin, ray.direction, float.PositiveInfinity);
			if (raycastHit2D.collider != null)
			{
				FighterFigure component = raycastHit2D.collider.transform.parent.gameObject.GetComponent<FighterFigure>();
				if (component != null && component.IsAlive())
				{
					this.OnSelectFighter(component);
				}
			}
		}

		// Token: 0x04001E7F RID: 7807
		public TextMeshProUGUI content;

		// Token: 0x04001E80 RID: 7808
		public Action<FighterFigure> OnSelectFighter;

		// Token: 0x02000851 RID: 2129
		public class ViewData
		{
			// Token: 0x04001E81 RID: 7809
			public string message;

			// Token: 0x04001E82 RID: 7810
			public Action<FighterFigure> onSelectFighter;
		}
	}
}
