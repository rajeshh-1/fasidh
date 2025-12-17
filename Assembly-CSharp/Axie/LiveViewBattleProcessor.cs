using System;

namespace Axie
{
	// Token: 0x0200068E RID: 1678
	public class LiveViewBattleProcessor : LiveBattleProcessor
	{
		// Token: 0x060054C2 RID: 21698 RVA: 0x0008C224 File Offset: 0x0008A424
		protected override void OnJsonMessage(IResponseJson responseJson)
		{
			base.OnJsonMessage(responseJson);
			if (responseJson.messageType == 11)
			{
				this.controller.QuitToHome(2f, false);
			}
		}

		// Token: 0x060054C3 RID: 21699 RVA: 0x0008C248 File Offset: 0x0008A448
		public override void RequestGameReady()
		{
			Log.Warning("LiveView: send ready (do nothing)", null);
		}

		// Token: 0x060054C4 RID: 21700 RVA: 0x0008C258 File Offset: 0x0008A458
		public void RequestCancelViewBattle()
		{
			RequestJson requestJson = RequestJsons.CancelLiveView();
			RequestingJson requestingJson = BattleConnector.instance.SendRequest(requestJson);
			if (requestingJson != null)
			{
				this.sentRequests.Add(requestingJson.id, requestJson);
			}
		}
	}
}
