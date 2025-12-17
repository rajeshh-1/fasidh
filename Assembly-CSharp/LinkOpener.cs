using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

// Token: 0x020000A0 RID: 160
[RequireComponent(typeof(TMP_Text))]
public class LinkOpener : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	// Token: 0x0600030B RID: 779 RVA: 0x0000BFE0 File Offset: 0x0000A1E0
	public void OnPointerClick(PointerEventData eventData)
	{
		TMP_Text component = base.GetComponent<TMP_Text>();
		int num = TMP_TextUtilities.FindIntersectingLink(component, eventData.position, Camera.main);
		if (num == -1)
		{
			return;
		}
		TMP_LinkInfo tmp_LinkInfo = component.textInfo.linkInfo[num];
		Application.OpenURL(tmp_LinkInfo.GetLinkID());
	}
}
