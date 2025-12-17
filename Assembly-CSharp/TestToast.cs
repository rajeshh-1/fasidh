using System;
using System.Collections;
using Axie.Toast.Core;
using Axie.Toast.Origin;
using EasyButtons;
using UnityEngine;

// Token: 0x0200007A RID: 122
public class TestToast : MonoBehaviour
{
	// Token: 0x06000280 RID: 640 RVA: 0x0000A121 File Offset: 0x00008321
	private IEnumerator Start()
	{
		yield return new WaitForSeconds(2f);
		ToastManager.SetMaxToast(3);
		yield break;
	}

	// Token: 0x06000281 RID: 641 RVA: 0x000072EE File Offset: 0x000054EE
	private void Update()
	{
	}

	// Token: 0x06000282 RID: 642 RVA: 0x0000A129 File Offset: 0x00008329
	[Button]
	private void ShowPopup()
	{
		ToastManager.Queue(new PopupToast(4f, string.Format("Message {0}", TestToast.counter++))
		{
			ContainerType = typeof(PopupContainer)
		});
	}

	// Token: 0x06000283 RID: 643 RVA: 0x0000A166 File Offset: 0x00008366
	[Button]
	private void ShowSimple()
	{
		ToastManager.Queue(new SimpleToast(UnityEngine.Random.Range(1f, 4f), string.Format("Message {0}", TestToast.counter++)));
	}

	// Token: 0x06000284 RID: 644 RVA: 0x0000A1A0 File Offset: 0x000083A0
	[Button]
	private void ShowClickable()
	{
		ToastManager.Queue(new ClickableToast(3f, string.Format("Click me! {0}", TestToast.counter++), delegate(ClickableToast data)
		{
			ToastManager.Queue(new SimpleToast(2f, "You click to: " + data.Message));
		}));
	}

	// Token: 0x04000164 RID: 356
	private static int counter = 1;
}
