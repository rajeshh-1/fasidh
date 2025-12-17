using System;
using System.IO;
using Core;
using ICSharpCode.SharpZipLib.Core;
using ICSharpCode.SharpZipLib.Zip;

namespace Axie
{
	// Token: 0x02000FC5 RID: 4037
	public class UnzipFileJob : Job
	{
		// Token: 0x06007EF2 RID: 32498 RVA: 0x0011CD85 File Offset: 0x0011AF85
		public UnzipFileJob(string zipPath, string outputFolderPath)
		{
			this.zipPath = zipPath;
			this.outputFolderPath = outputFolderPath;
		}

		// Token: 0x06007EF3 RID: 32499 RVA: 0x0011CD9C File Offset: 0x0011AF9C
		protected override void Execute()
		{
			using (MemoryStream memoryStream = new MemoryStream(File.ReadAllBytes(this.zipPath)))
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
							byte[] buffer = new byte[4096];
							string path = Path.Combine(this.outputFolderPath, fileName);
							string directoryName = Path.GetDirectoryName(path);
							if (directoryName.Length > 0)
							{
								Directory.CreateDirectory(directoryName);
							}
							if (Path.GetFileName(path).Length != 0)
							{
								using (FileStream fileStream = File.Create(path))
								{
									StreamUtils.Copy(zipInputStream, fileStream, buffer);
									continue;
								}
								break;
							}
						}
					}
				}
			}
		}

		// Token: 0x04003912 RID: 14610
		private readonly string zipPath;

		// Token: 0x04003913 RID: 14611
		private string outputFolderPath;
	}
}
