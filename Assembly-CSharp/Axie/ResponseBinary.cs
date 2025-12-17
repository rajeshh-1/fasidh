using System;
using Origin.State;
using Steit.Codec;

namespace Axie
{
	// Token: 0x02000F50 RID: 3920
	public class ResponseBinary : IResponseBinary, IResponse
	{
		// Token: 0x1700162B RID: 5675
		// (get) Token: 0x06007D75 RID: 32117 RVA: 0x001187E8 File Offset: 0x001169E8
		// (set) Token: 0x06007D76 RID: 32118 RVA: 0x001187F0 File Offset: 0x001169F0
		public int messageIndex { get; set; }

		// Token: 0x1700162C RID: 5676
		// (get) Token: 0x06007D77 RID: 32119 RVA: 0x001187F9 File Offset: 0x001169F9
		// (set) Token: 0x06007D78 RID: 32120 RVA: 0x00118801 File Offset: 0x00116A01
		public string messageName { get; set; }

		// Token: 0x1700162D RID: 5677
		// (get) Token: 0x06007D79 RID: 32121 RVA: 0x0011880A File Offset: 0x00116A0A
		// (set) Token: 0x06007D7A RID: 32122 RVA: 0x00118812 File Offset: 0x00116A12
		public BinaryMessage binaryMessage { get; set; }

		// Token: 0x06007D7B RID: 32123 RVA: 0x0011881B File Offset: 0x00116A1B
		public string ResponseType()
		{
			return "ResponseBinary";
		}

		// Token: 0x1700162E RID: 5678
		// (get) Token: 0x06007D7C RID: 32124 RVA: 0x00118822 File Offset: 0x00116A22
		// (set) Token: 0x06007D7D RID: 32125 RVA: 0x0011882A File Offset: 0x00116A2A
		public byte[] data { get; private set; }

		// Token: 0x06007D7E RID: 32126 RVA: 0x00118834 File Offset: 0x00116A34
		public static ResponseBinary Create(byte[] data)
		{
			BinaryMessage binaryMessage = BinaryMessage.Deserialize(new ByteReader(data), null);
			if (binaryMessage == null)
			{
				Log.Error("Can not deserialize BinaryMessage", null);
				return null;
			}
			int messageIndex = -1;
			if (binaryMessage.TheActionMessageVariant != null)
			{
				messageIndex = (int)binaryMessage.TheActionMessageVariant.Message.Index;
			}
			return new ResponseBinary
			{
				data = data,
				binaryMessage = binaryMessage,
				messageName = binaryMessage.Variant.GetType().Name,
				messageIndex = messageIndex
			};
		}
	}
}
