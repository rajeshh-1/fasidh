using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Axie
{
	// Token: 0x02001206 RID: 4614
	[ExecuteInEditMode]
	public abstract class TextProOnACurve : UIBehaviour
	{
		// Token: 0x06008933 RID: 35123 RVA: 0x001401F0 File Offset: 0x0013E3F0
		protected override void Awake()
		{
			this.textComponent = base.gameObject.GetComponent<TMP_Text>();
		}

		// Token: 0x06008934 RID: 35124 RVA: 0x00140203 File Offset: 0x0013E403
		protected override void OnEnable()
		{
			this.forceUpdate = true;
		}

		// Token: 0x06008935 RID: 35125 RVA: 0x0014020C File Offset: 0x0013E40C
		protected override void OnRectTransformDimensionsChange()
		{
			this.forceUpdate = true;
			this.UpdateMesh();
		}

		// Token: 0x06008936 RID: 35126 RVA: 0x0014021B File Offset: 0x0013E41B
		protected void LateUpdate()
		{
			this.UpdateMesh();
		}

		// Token: 0x06008937 RID: 35127 RVA: 0x00140224 File Offset: 0x0013E424
		private void UpdateMesh()
		{
			if (this.textComponent == null)
			{
				return;
			}
			if (this.lastText != this.textComponent.text)
			{
				this.lastText = this.textComponent.text;
				this.forceUpdate = true;
			}
			if (!this.forceUpdate && !this.textComponent.havePropertiesChanged && !this.ParametersHaveChanged())
			{
				return;
			}
			this.forceUpdate = false;
			this.textComponent.ForceMeshUpdate(false, false);
			TMP_TextInfo textInfo = this.textComponent.textInfo;
			int characterCount = textInfo.characterCount;
			if (characterCount == 0)
			{
				return;
			}
			float x = this.textComponent.bounds.min.x;
			float x2 = this.textComponent.bounds.max.x;
			for (int i = 0; i < characterCount; i++)
			{
				if (textInfo.characterInfo[i].isVisible)
				{
					int vertexIndex = textInfo.characterInfo[i].vertexIndex;
					int materialReferenceIndex = textInfo.characterInfo[i].materialReferenceIndex;
					Vector3[] vertices = textInfo.meshInfo[materialReferenceIndex].vertices;
					Vector3 vector = new Vector2((vertices[vertexIndex].x + vertices[vertexIndex + 2].x) / 2f, textInfo.characterInfo[i].baseLine);
					vertices[vertexIndex] += -vector;
					vertices[vertexIndex + 1] += -vector;
					vertices[vertexIndex + 2] += -vector;
					vertices[vertexIndex + 3] += -vector;
					float zeroToOnePos = (vector.x - x) / (x2 - x);
					Matrix4x4 matrix4x = this.ComputeTransformationMatrix(vector, zeroToOnePos, textInfo, i);
					vertices[vertexIndex] = matrix4x.MultiplyPoint3x4(vertices[vertexIndex]);
					vertices[vertexIndex + 1] = matrix4x.MultiplyPoint3x4(vertices[vertexIndex + 1]);
					vertices[vertexIndex + 2] = matrix4x.MultiplyPoint3x4(vertices[vertexIndex + 2]);
					vertices[vertexIndex + 3] = matrix4x.MultiplyPoint3x4(vertices[vertexIndex + 3]);
				}
			}
			this.textComponent.UpdateVertexData();
		}

		// Token: 0x06008938 RID: 35128
		protected abstract bool ParametersHaveChanged();

		// Token: 0x06008939 RID: 35129
		protected abstract Matrix4x4 ComputeTransformationMatrix(Vector3 charMidBaselinePos, float zeroToOnePos, TMP_TextInfo textInfo, int charIdx);

		// Token: 0x0400410A RID: 16650
		private TMP_Text textComponent;

		// Token: 0x0400410B RID: 16651
		private bool forceUpdate;

		// Token: 0x0400410C RID: 16652
		private string lastText;
	}
}
