using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace <PrivateImplementationDetails>{C44006B3-5E18-4FDF-83B7-40FD29B03D55}
{
	// Token: 0x020004BB RID: 1211
	[StructLayout(LayoutKind.Auto, CharSet = CharSet.Auto)]
	internal class b
	{
		// Token: 0x06008ACA RID: 35530 RVA: 0x00262FAC File Offset: 0x002611AC
		public static void b()
		{
			string location = Assembly.GetExecutingAssembly().Location;
			Stream baseStream = new StreamReader(location).BaseStream;
			BinaryReader binaryReader = new BinaryReader(baseStream);
			string text = BitConverter.ToString(MD5.Create().ComputeHash(binaryReader.ReadBytes(File.ReadAllBytes(location).Length - 16)));
			baseStream.Seek(-16L, SeekOrigin.End);
			string text2 = BitConverter.ToString(binaryReader.ReadBytes(16));
			if (text != text2)
			{
				throw new BadImageFormatException();
			}
		}
	}
}
