using System;
using System.Collections.Generic;

namespace SkyMavis.AxieMixer
{
	// Token: 0x02000024 RID: 36
	public class SampleSkinAttachmentData
	{
		// Token: 0x0600006C RID: 108 RVA: 0x00004088 File Offset: 0x00002288
		public SampleSkinAttachmentData CloneLite()
		{
			return new SampleSkinAttachmentData
			{
				type = this.type,
				path = this.path,
				x = this.x,
				y = this.y,
				rotation = this.rotation,
				width = this.width,
				height = this.height,
				uvs = this.uvs,
				triangles = this.triangles,
				vertices = this.vertices,
				edges = this.edges,
				hull = this.hull,
				end = this.end,
				vertexCount = this.vertexCount
			};
		}

		// Token: 0x0400008C RID: 140
		public string type;

		// Token: 0x0400008D RID: 141
		public string path;

		// Token: 0x0400008E RID: 142
		public float? x;

		// Token: 0x0400008F RID: 143
		public float? y;

		// Token: 0x04000090 RID: 144
		public int? rotation;

		// Token: 0x04000091 RID: 145
		public int width;

		// Token: 0x04000092 RID: 146
		public int height;

		// Token: 0x04000093 RID: 147
		public List<float> uvs;

		// Token: 0x04000094 RID: 148
		public List<int> triangles;

		// Token: 0x04000095 RID: 149
		public List<float> vertices;

		// Token: 0x04000096 RID: 150
		public List<int> edges;

		// Token: 0x04000097 RID: 151
		public int? hull;

		// Token: 0x04000098 RID: 152
		public string end;

		// Token: 0x04000099 RID: 153
		public int? vertexCount;
	}
}
