using System;
using System.Collections.Generic;
using System.IO;
using Core;
using ICSharpCode.SharpZipLib.Core;
using ICSharpCode.SharpZipLib.Zip;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000FC6 RID: 4038
	public class UnzipFromMemoryJob : Job
	{
		// Token: 0x06007EF4 RID: 32500 RVA: 0x0011CE84 File Offset: 0x0011B084
		public UnzipFromMemoryJob(byte[] buffer)
		{
			this._buffer = buffer;
		}

		// Token: 0x06007EF5 RID: 32501 RVA: 0x0011CEA0 File Offset: 0x0011B0A0
		protected override void Execute()
		{
			try
			{
				using (MemoryStream memoryStream = new MemoryStream(this._buffer))
				{
					using (ZipInputStream zipInputStream = new ZipInputStream(memoryStream))
					{
						for (;;)
						{
							ZipEntry nextEntry = zipInputStream.GetNextEntry();
							if (nextEntry == null)
							{
								break;
							}
							string fileName = Path.GetFileName(nextEntry.Name);
							if (!string.IsNullOrEmpty(fileName))
							{
								byte[] array = new byte[nextEntry.Size];
								StreamUtils.ReadFully(zipInputStream, array);
								this.Result.Add(fileName, array);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				this.ErrorMessage = ex.Message;
				Debug.LogException(ex);
			}
		}

		// Token: 0x04003914 RID: 14612
		private readonly byte[] _buffer;

		// Token: 0x04003915 RID: 14613
		public Dictionary<string, byte[]> Result = new Dictionary<string, byte[]>();

		// Token: 0x04003916 RID: 14614
		public string ErrorMessage;
	}
}
