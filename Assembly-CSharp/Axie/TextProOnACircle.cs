using System;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x02001207 RID: 4615
	[ExecuteInEditMode]
	public class TextProOnACircle : TextProOnACurve
	{
		// Token: 0x0600893B RID: 35131 RVA: 0x001404B0 File Offset: 0x0013E6B0
		protected override bool ParametersHaveChanged()
		{
			bool result = this.m_radius != this.m_oldRadius || this.m_arcDegrees != this.m_oldArcDegrees || this.m_angularOffset != this.m_oldAngularOffset || this.m_oldMaxDegreesPerLetter != (float)this.m_maxDegreesPerLetter;
			this.m_oldRadius = this.m_radius;
			this.m_oldArcDegrees = this.m_arcDegrees;
			this.m_oldAngularOffset = this.m_angularOffset;
			this.m_oldMaxDegreesPerLetter = (float)this.m_maxDegreesPerLetter;
			return result;
		}

		// Token: 0x0600893C RID: 35132 RVA: 0x00140530 File Offset: 0x0013E730
		protected override Matrix4x4 ComputeTransformationMatrix(Vector3 charMidBaselinePos, float zeroToOnePos, TMP_TextInfo textInfo, int charIdx)
		{
			float num = Mathf.Min(this.m_arcDegrees, (float)(textInfo.characterCount / textInfo.lineCount * this.m_maxDegreesPerLetter));
			float f = ((zeroToOnePos - 0.5f) * num + this.m_angularOffset) * 0.017453292f;
			float num2 = Mathf.Cos(f);
			float num3 = Mathf.Sin(f);
			float num4 = this.m_radius - textInfo.lineInfo[0].lineExtents.max.y * (float)textInfo.characterInfo[charIdx].lineNumber;
			Vector2 vector = new Vector2(num2 * num4, -num3 * num4);
			return Matrix4x4.TRS(new Vector3(vector.x, vector.y, 0f), Quaternion.AngleAxis(-Mathf.Atan2(num3, num2) * 57.29578f - 90f, Vector3.forward), Vector3.one);
		}

		// Token: 0x0400410D RID: 16653
		[SerializeField]
		[Tooltip("The radius of the text circle arc")]
		private float m_radius = 10f;

		// Token: 0x0400410E RID: 16654
		[Tooltip("How much degrees the text arc should span")]
		[SerializeField]
		private float m_arcDegrees = 90f;

		// Token: 0x0400410F RID: 16655
		[Tooltip("The angular offset at which the arc should be centered, in degrees")]
		[SerializeField]
		private float m_angularOffset = -90f;

		// Token: 0x04004110 RID: 16656
		[SerializeField]
		[Tooltip("The maximum angular distance between letters, in degrees")]
		private int m_maxDegreesPerLetter = 360;

		// Token: 0x04004111 RID: 16657
		private float m_oldRadius = float.MaxValue;

		// Token: 0x04004112 RID: 16658
		private float m_oldArcDegrees = float.MaxValue;

		// Token: 0x04004113 RID: 16659
		private float m_oldAngularOffset = float.MaxValue;

		// Token: 0x04004114 RID: 16660
		private float m_oldMaxDegreesPerLetter = float.MaxValue;
	}
}
