using System;
using System.Collections.Generic;
using System.Linq;
using EasyButtons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020000B3 RID: 179
public class PopupFrame : MonoBehaviour
{
	// Token: 0x060005AB RID: 1451 RVA: 0x0000F51A File Offset: 0x0000D71A
	[Button]
	public void SetTitleType(bool isRoll)
	{
		this.titleRoll.SafeActive(isRoll);
		this.titleBoard.SafeActive(!isRoll);
	}

	// Token: 0x060005AC RID: 1452 RVA: 0x0000F538 File Offset: 0x0000D738
	[Button]
	public void SetTitleColor(PopupFrame.TitleColor color)
	{
		Image image = this.titleRoll;
		Sprite sprite;
		switch (color)
		{
		case PopupFrame.TitleColor.Success:
			sprite = this.sprSuccess;
			break;
		case PopupFrame.TitleColor.General:
			sprite = this.sprGeneral;
			break;
		case PopupFrame.TitleColor.Info:
			sprite = this.sprInfo;
			break;
		case PopupFrame.TitleColor.Warning:
			sprite = this.sprWarning;
			break;
		case PopupFrame.TitleColor.Error:
			sprite = this.sprError;
			break;
		default:
			sprite = this.titleRoll.sprite;
			break;
		}
		image.sprite = sprite;
	}

	// Token: 0x060005AD RID: 1453 RVA: 0x0000F5A8 File Offset: 0x0000D7A8
	private void OnEnable()
	{
		this.updateCount = 10;
	}

	// Token: 0x060005AE RID: 1454 RVA: 0x0000F5B4 File Offset: 0x0000D7B4
	private void Update()
	{
		if (!this.autoTitleColor)
		{
			return;
		}
		if (this.updateCount < 0)
		{
			return;
		}
		this.updateCount--;
		if (this.activeTitle == null)
		{
			this.activeTitle = this.tmpTitles.FirstOrDefault((TextMeshProUGUI x) => x.gameObject.activeInHierarchy);
		}
		if (this.activeTitle == null)
		{
			return;
		}
		PopupFrame.TitleColor titleColor;
		if (this.activeTitle.text == I2L.success)
		{
			titleColor = PopupFrame.TitleColor.Success;
		}
		else if (this.activeTitle.text == I2L.warning || this.activeTitle.text == I2L.generic_confirm)
		{
			titleColor = PopupFrame.TitleColor.Warning;
		}
		else if (this.activeTitle.text == I2L.error)
		{
			titleColor = PopupFrame.TitleColor.Error;
		}
		else
		{
			titleColor = PopupFrame.TitleColor.Info;
		}
		if (titleColor == this.lastColor)
		{
			return;
		}
		this.lastColor = titleColor;
		this.SetTitleColor(titleColor);
	}

	// Token: 0x04000306 RID: 774
	public Image titleRoll;

	// Token: 0x04000307 RID: 775
	public Image titleBoard;

	// Token: 0x04000308 RID: 776
	public List<TextMeshProUGUI> tmpTitles = new List<TextMeshProUGUI>();

	// Token: 0x04000309 RID: 777
	public Button buttonClose;

	// Token: 0x0400030A RID: 778
	public List<Button> buttons = new List<Button>();

	// Token: 0x0400030B RID: 779
	public Sprite sprError;

	// Token: 0x0400030C RID: 780
	public Sprite sprWarning;

	// Token: 0x0400030D RID: 781
	public Sprite sprInfo;

	// Token: 0x0400030E RID: 782
	public Sprite sprGeneral;

	// Token: 0x0400030F RID: 783
	public Sprite sprSuccess;

	// Token: 0x04000310 RID: 784
	public bool autoTitleColor;

	// Token: 0x04000311 RID: 785
	private PopupFrame.TitleColor lastColor;

	// Token: 0x04000312 RID: 786
	private TextMeshProUGUI activeTitle;

	// Token: 0x04000313 RID: 787
	private int updateCount = 10;

	// Token: 0x020000B4 RID: 180
	public enum TitleColor
	{
		// Token: 0x04000315 RID: 789
		Success,
		// Token: 0x04000316 RID: 790
		General,
		// Token: 0x04000317 RID: 791
		Info,
		// Token: 0x04000318 RID: 792
		Warning,
		// Token: 0x04000319 RID: 793
		Error
	}
}
