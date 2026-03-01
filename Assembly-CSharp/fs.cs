using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using <PrivateImplementationDetails>{C44006B3-5E18-4FDF-83B7-40FD29B03D55};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200018F RID: 399
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public static class fs
{
	// Token: 0x06001F16 RID: 7958 RVA: 0x000FCD20 File Offset: 0x000FAF20
	// Note: this type is marked as 'beforefieldinit'.
	static fs()
	{
		b.b();
		fs.kpi = a.noq();
		fs.kpj = a.nor();
		fs.kpk = Encoding.UTF8.GetBytes(a.nos());
	}

	// Token: 0x06001F17 RID: 7959 RVA: 0x000FCD50 File Offset: 0x000FAF50
	public static bool lnc(string a)
	{
		if (!File.Exists(a))
		{
			return false;
		}
		bool flag;
		try
		{
			using (FileStream fileStream = new FileStream(a, FileMode.Open, FileAccess.Read))
			{
				byte[] array = new byte[fs.kpk.Length];
				if (fileStream.Read(array, 0, array.Length) != array.Length)
				{
					flag = false;
				}
				else
				{
					flag = fs.djn(array, fs.kpk);
				}
			}
		}
		catch
		{
			flag = false;
		}
		return flag;
	}

	// Token: 0x06001F18 RID: 7960 RVA: 0x000FCDCC File Offset: 0x000FAFCC
	public static bool djj(byte[] a)
	{
		if (a == null || a.Length < fs.kpk.Length)
		{
			return false;
		}
		for (int i = 0; i < fs.kpk.Length; i++)
		{
			if (a[i] != fs.kpk[i])
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001F19 RID: 7961 RVA: 0x000FCE0C File Offset: 0x000FB00C
	public static byte[] idc(string a)
	{
		byte[] array3;
		try
		{
			using (Aes aes = Aes.Create())
			{
				aes.KeySize = -93;
				aes.Mode = CipherMode.CBC;
				aes.Padding = PaddingMode.PKCS7;
				aes.Key = fs.djl(fs.kpi, 91);
				aes.GenerateIV();
				byte[] bytes = Encoding.UTF8.GetBytes(a);
				byte[] array;
				using (ICryptoTransform cryptoTransform = aes.CreateEncryptor())
				{
					using (MemoryStream memoryStream = new MemoryStream())
					{
						using (CryptoStream cryptoStream = new CryptoStream(memoryStream, cryptoTransform, CryptoStreamMode.Write))
						{
							cryptoStream.Write(bytes, 0, bytes.Length);
							cryptoStream.FlushFinalBlock();
							array = memoryStream.ToArray();
						}
					}
				}
				byte[] array2 = fs.djm(array, aes.IV);
				using (MemoryStream memoryStream2 = new MemoryStream())
				{
					memoryStream2.Write(fs.kpk, 0, fs.kpk.Length);
					memoryStream2.Write(BitConverter.GetBytes(aes.IV.Length), 0, 4);
					memoryStream2.Write(aes.IV, 0, aes.IV.Length);
					memoryStream2.Write(BitConverter.GetBytes(array2.Length), 0, 4);
					memoryStream2.Write(array2, 0, array2.Length);
					memoryStream2.Write(array, 0, array.Length);
					array3 = memoryStream2.ToArray();
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.not() + ex.Message);
			throw new Exception(a.nou(), ex);
		}
		return array3;
	}

	// Token: 0x06001F1A RID: 7962 RVA: 0x000FD014 File Offset: 0x000FB214
	private static bool lje(byte[] a, byte[] b)
	{
		if (a == null || b == null || a.Length != b.Length)
		{
			return false;
		}
		int num = 0;
		for (int i = 0; i < a.Length; i++)
		{
			num |= (int)(a[i] ^ b[i]);
		}
		return num == 0;
	}

	// Token: 0x06001F1B RID: 7963 RVA: 0x000FD050 File Offset: 0x000FB250
	public static byte[] hax(string a)
	{
		byte[] array3;
		try
		{
			using (Aes aes = Aes.Create())
			{
				aes.KeySize = -47;
				aes.Mode = CipherMode.CBC;
				aes.Padding = PaddingMode.PKCS7;
				aes.Key = fs.djl(fs.kpi, 77);
				aes.GenerateIV();
				byte[] bytes = Encoding.UTF8.GetBytes(a);
				byte[] array;
				using (ICryptoTransform cryptoTransform = aes.CreateEncryptor())
				{
					using (MemoryStream memoryStream = new MemoryStream())
					{
						using (CryptoStream cryptoStream = new CryptoStream(memoryStream, cryptoTransform, CryptoStreamMode.Write))
						{
							cryptoStream.Write(bytes, 0, bytes.Length);
							cryptoStream.FlushFinalBlock();
							array = memoryStream.ToArray();
						}
					}
				}
				byte[] array2 = fs.djm(array, aes.IV);
				using (MemoryStream memoryStream2 = new MemoryStream())
				{
					memoryStream2.Write(fs.kpk, 0, fs.kpk.Length);
					memoryStream2.Write(BitConverter.GetBytes(aes.IV.Length), 0, 4);
					memoryStream2.Write(aes.IV, 0, aes.IV.Length);
					memoryStream2.Write(BitConverter.GetBytes(array2.Length), 0, 4);
					memoryStream2.Write(array2, 0, array2.Length);
					memoryStream2.Write(array, 0, array.Length);
					array3 = memoryStream2.ToArray();
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.nov() + ex.Message);
			throw new Exception(a.now(), ex);
		}
		return array3;
	}

	// Token: 0x06001F1C RID: 7964 RVA: 0x000FD258 File Offset: 0x000FB458
	private static bool djn(byte[] a, byte[] b)
	{
		if (a == null || b == null || a.Length != b.Length)
		{
			return false;
		}
		int num = 0;
		for (int i = 0; i < a.Length; i++)
		{
			num |= (int)(a[i] ^ b[i]);
		}
		return num == 0;
	}

	// Token: 0x06001F1D RID: 7965 RVA: 0x000FD294 File Offset: 0x000FB494
	public static bool ig(string a)
	{
		if (!File.Exists(a))
		{
			return false;
		}
		bool flag;
		try
		{
			using (FileStream fileStream = new FileStream(a, FileMode.Open, FileAccess.Read))
			{
				byte[] array = new byte[fs.kpk.Length];
				if (fileStream.Read(array, 0, array.Length) != array.Length)
				{
					flag = false;
				}
				else
				{
					flag = fs.djn(array, fs.kpk);
				}
			}
		}
		catch
		{
			flag = false;
		}
		return flag;
	}

	// Token: 0x06001F1E RID: 7966 RVA: 0x000FD310 File Offset: 0x000FB510
	public static byte[] lku(string a)
	{
		byte[] array3;
		try
		{
			using (Aes aes = Aes.Create())
			{
				aes.KeySize = -40;
				aes.Mode = CipherMode.CBC;
				aes.Padding = PaddingMode.PKCS7;
				aes.Key = fs.djl(fs.kpi, 3);
				aes.GenerateIV();
				byte[] bytes = Encoding.UTF8.GetBytes(a);
				byte[] array;
				using (ICryptoTransform cryptoTransform = aes.CreateEncryptor())
				{
					using (MemoryStream memoryStream = new MemoryStream())
					{
						using (CryptoStream cryptoStream = new CryptoStream(memoryStream, cryptoTransform, CryptoStreamMode.Write))
						{
							cryptoStream.Write(bytes, 0, bytes.Length);
							cryptoStream.FlushFinalBlock();
							array = memoryStream.ToArray();
						}
					}
				}
				byte[] array2 = fs.djm(array, aes.IV);
				using (MemoryStream memoryStream2 = new MemoryStream())
				{
					memoryStream2.Write(fs.kpk, 0, fs.kpk.Length);
					memoryStream2.Write(BitConverter.GetBytes(aes.IV.Length), 0, 4);
					memoryStream2.Write(aes.IV, 0, aes.IV.Length);
					memoryStream2.Write(BitConverter.GetBytes(array2.Length), 0, 4);
					memoryStream2.Write(array2, 0, array2.Length);
					memoryStream2.Write(array, 0, array.Length);
					array3 = memoryStream2.ToArray();
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.nox() + ex.Message);
			throw new Exception(a.noy(), ex);
		}
		return array3;
	}

	// Token: 0x06001F1F RID: 7967 RVA: 0x000FD518 File Offset: 0x000FB718
	public static string jwd(byte[] a)
	{
		string text;
		try
		{
			using (MemoryStream memoryStream = new MemoryStream(a))
			{
				byte[] array = new byte[fs.kpk.Length];
				if (memoryStream.Read(array, 0, array.Length) != array.Length)
				{
					throw new Exception(a.noz());
				}
				if (!fs.djn(array, fs.kpk))
				{
					throw new Exception(a.npa());
				}
				byte[] array2 = new byte[4];
				memoryStream.Read(array2, 0, 4);
				int num = BitConverter.ToInt32(array2, 0);
				byte[] array3 = new byte[num];
				memoryStream.Read(array3, 0, num);
				byte[] array4 = new byte[4];
				memoryStream.Read(array4, 0, 4);
				int num2 = BitConverter.ToInt32(array4, 0);
				byte[] array5 = new byte[num2];
				memoryStream.Read(array5, 0, num2);
				byte[] array6 = new byte[memoryStream.Length - memoryStream.Position];
				memoryStream.Read(array6, 0, array6.Length);
				byte[] array7 = fs.djm(array6, array3);
				if (!fs.djn(array5, array7))
				{
					throw new Exception(a.npb());
				}
				using (Aes aes = Aes.Create())
				{
					aes.KeySize = 43;
					aes.Mode = CipherMode.CBC;
					aes.Padding = PaddingMode.PKCS7;
					aes.Key = fs.djl(fs.kpi, 13);
					aes.IV = array3;
					using (ICryptoTransform cryptoTransform = aes.CreateDecryptor())
					{
						using (MemoryStream memoryStream2 = new MemoryStream(array6))
						{
							using (CryptoStream cryptoStream = new CryptoStream(memoryStream2, cryptoTransform, CryptoStreamMode.Read))
							{
								using (StreamReader streamReader = new StreamReader(cryptoStream, Encoding.UTF8))
								{
									text = streamReader.ReadToEnd();
								}
							}
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.npc() + ex.Message);
			throw new Exception(a.npd(), ex);
		}
		return text;
	}

	// Token: 0x06001F20 RID: 7968 RVA: 0x000FD79C File Offset: 0x000FB99C
	private static bool hkj(byte[] a, byte[] b)
	{
		if (a == null || b == null || a.Length != b.Length)
		{
			return false;
		}
		int num = 0;
		for (int i = 0; i < a.Length; i++)
		{
			num |= (int)(a[i] ^ b[i]);
		}
		return num == 0;
	}

	// Token: 0x06001F21 RID: 7969 RVA: 0x000FD7D8 File Offset: 0x000FB9D8
	private static byte[] djm(byte[] a, byte[] b)
	{
		byte[] array;
		using (HMACSHA256 hmacsha = new HMACSHA256(fs.djl(fs.kpj, 32)))
		{
			using (MemoryStream memoryStream = new MemoryStream())
			{
				memoryStream.Write(b, 0, b.Length);
				memoryStream.Write(a, 0, a.Length);
				array = hmacsha.ComputeHash(memoryStream.ToArray());
			}
		}
		return array;
	}

	// Token: 0x06001F22 RID: 7970 RVA: 0x000FD854 File Offset: 0x000FBA54
	public static bool us(string a)
	{
		if (!File.Exists(a))
		{
			return false;
		}
		bool flag;
		try
		{
			using (FileStream fileStream = new FileStream(a, FileMode.Open, FileAccess.Read))
			{
				byte[] array = new byte[fs.kpk.Length];
				if (fileStream.Read(array, 0, array.Length) != array.Length)
				{
					flag = false;
				}
				else
				{
					flag = fs.djn(array, fs.kpk);
				}
			}
		}
		catch
		{
			flag = false;
		}
		return flag;
	}

	// Token: 0x06001F23 RID: 7971 RVA: 0x000FD8D0 File Offset: 0x000FBAD0
	public static string djo(int a = 32)
	{
		string text;
		using (RandomNumberGenerator randomNumberGenerator = RandomNumberGenerator.Create())
		{
			byte[] array = new byte[a];
			randomNumberGenerator.GetBytes(array);
			char[] array2 = new char[a];
			for (int i = 0; i < a; i++)
			{
				array2[i] = a.npe()[(int)array[i] % a.npe().Length];
			}
			text = new string(array2);
		}
		return text;
	}

	// Token: 0x06001F24 RID: 7972 RVA: 0x000FD948 File Offset: 0x000FBB48
	public static byte[] djh(string a)
	{
		byte[] array3;
		try
		{
			using (Aes aes = Aes.Create())
			{
				aes.KeySize = 256;
				aes.Mode = CipherMode.CBC;
				aes.Padding = PaddingMode.PKCS7;
				aes.Key = fs.djl(fs.kpi, 32);
				aes.GenerateIV();
				byte[] bytes = Encoding.UTF8.GetBytes(a);
				byte[] array;
				using (ICryptoTransform cryptoTransform = aes.CreateEncryptor())
				{
					using (MemoryStream memoryStream = new MemoryStream())
					{
						using (CryptoStream cryptoStream = new CryptoStream(memoryStream, cryptoTransform, CryptoStreamMode.Write))
						{
							cryptoStream.Write(bytes, 0, bytes.Length);
							cryptoStream.FlushFinalBlock();
							array = memoryStream.ToArray();
						}
					}
				}
				byte[] array2 = fs.djm(array, aes.IV);
				using (MemoryStream memoryStream2 = new MemoryStream())
				{
					memoryStream2.Write(fs.kpk, 0, fs.kpk.Length);
					memoryStream2.Write(BitConverter.GetBytes(aes.IV.Length), 0, 4);
					memoryStream2.Write(aes.IV, 0, aes.IV.Length);
					memoryStream2.Write(BitConverter.GetBytes(array2.Length), 0, 4);
					memoryStream2.Write(array2, 0, array2.Length);
					memoryStream2.Write(array, 0, array.Length);
					array3 = memoryStream2.ToArray();
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.kqe() + ex.Message);
			throw new Exception(a.npf(), ex);
		}
		return array3;
	}

	// Token: 0x06001F25 RID: 7973 RVA: 0x000FDB54 File Offset: 0x000FBD54
	public static string lh(int a = 32)
	{
		string text;
		using (RandomNumberGenerator randomNumberGenerator = RandomNumberGenerator.Create())
		{
			byte[] array = new byte[a];
			randomNumberGenerator.GetBytes(array);
			char[] array2 = new char[a];
			for (int i = 0; i < a; i++)
			{
				array2[i] = a.npg()[(int)array[i] % a.nph().Length];
			}
			text = new string(array2);
		}
		return text;
	}

	// Token: 0x06001F26 RID: 7974 RVA: 0x000FDBCC File Offset: 0x000FBDCC
	public static byte[] iyf(string a)
	{
		byte[] array3;
		try
		{
			using (Aes aes = Aes.Create())
			{
				aes.KeySize = 94;
				aes.Mode = CipherMode.CBC;
				aes.Padding = PaddingMode.PKCS7;
				aes.Key = fs.djl(fs.kpi, 47);
				aes.GenerateIV();
				byte[] bytes = Encoding.UTF8.GetBytes(a);
				byte[] array;
				using (ICryptoTransform cryptoTransform = aes.CreateEncryptor())
				{
					using (MemoryStream memoryStream = new MemoryStream())
					{
						using (CryptoStream cryptoStream = new CryptoStream(memoryStream, cryptoTransform, CryptoStreamMode.Write))
						{
							cryptoStream.Write(bytes, 0, bytes.Length);
							cryptoStream.FlushFinalBlock();
							array = memoryStream.ToArray();
						}
					}
				}
				byte[] array2 = fs.djm(array, aes.IV);
				using (MemoryStream memoryStream2 = new MemoryStream())
				{
					memoryStream2.Write(fs.kpk, 0, fs.kpk.Length);
					memoryStream2.Write(BitConverter.GetBytes(aes.IV.Length), 0, 4);
					memoryStream2.Write(aes.IV, 0, aes.IV.Length);
					memoryStream2.Write(BitConverter.GetBytes(array2.Length), 0, 4);
					memoryStream2.Write(array2, 0, array2.Length);
					memoryStream2.Write(array, 0, array.Length);
					array3 = memoryStream2.ToArray();
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.npi() + ex.Message);
			throw new Exception(a.npj(), ex);
		}
		return array3;
	}

	// Token: 0x06001F27 RID: 7975 RVA: 0x000FDDD4 File Offset: 0x000FBFD4
	private static bool ci(byte[] a, byte[] b)
	{
		if (a == null || b == null || a.Length != b.Length)
		{
			return false;
		}
		int num = 0;
		for (int i = 0; i < a.Length; i++)
		{
			num |= (int)(a[i] ^ b[i]);
		}
		return num == 0;
	}

	// Token: 0x06001F28 RID: 7976 RVA: 0x000FDE10 File Offset: 0x000FC010
	public static string nsw(byte[] a)
	{
		string text;
		try
		{
			using (MemoryStream memoryStream = new MemoryStream(a))
			{
				byte[] array = new byte[fs.kpk.Length];
				if (memoryStream.Read(array, 0, array.Length) != array.Length)
				{
					throw new Exception(a.npk());
				}
				if (!fs.djn(array, fs.kpk))
				{
					throw new Exception(a.npl());
				}
				byte[] array2 = new byte[4];
				memoryStream.Read(array2, 0, 4);
				int num = BitConverter.ToInt32(array2, 0);
				byte[] array3 = new byte[num];
				memoryStream.Read(array3, 0, num);
				byte[] array4 = new byte[4];
				memoryStream.Read(array4, 0, 4);
				int num2 = BitConverter.ToInt32(array4, 0);
				byte[] array5 = new byte[num2];
				memoryStream.Read(array5, 0, num2);
				byte[] array6 = new byte[memoryStream.Length - memoryStream.Position];
				memoryStream.Read(array6, 0, array6.Length);
				byte[] array7 = fs.djm(array6, array3);
				if (!fs.djn(array5, array7))
				{
					throw new Exception(a.npm());
				}
				using (Aes aes = Aes.Create())
				{
					aes.KeySize = -75;
					aes.Mode = CipherMode.CBC;
					aes.Padding = PaddingMode.PKCS7;
					aes.Key = fs.djl(fs.kpi, -93);
					aes.IV = array3;
					using (ICryptoTransform cryptoTransform = aes.CreateDecryptor())
					{
						using (MemoryStream memoryStream2 = new MemoryStream(array6))
						{
							using (CryptoStream cryptoStream = new CryptoStream(memoryStream2, cryptoTransform, CryptoStreamMode.Read))
							{
								using (StreamReader streamReader = new StreamReader(cryptoStream, Encoding.UTF8))
								{
									text = streamReader.ReadToEnd();
								}
							}
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.npn() + ex.Message);
			throw new Exception(a.npo(), ex);
		}
		return text;
	}

	// Token: 0x06001F29 RID: 7977 RVA: 0x000FE094 File Offset: 0x000FC294
	public static string dji(byte[] a)
	{
		string text;
		try
		{
			using (MemoryStream memoryStream = new MemoryStream(a))
			{
				byte[] array = new byte[fs.kpk.Length];
				if (memoryStream.Read(array, 0, array.Length) != array.Length)
				{
					throw new Exception(a.npp());
				}
				if (!fs.djn(array, fs.kpk))
				{
					throw new Exception(a.npq());
				}
				byte[] array2 = new byte[4];
				memoryStream.Read(array2, 0, 4);
				int num = BitConverter.ToInt32(array2, 0);
				byte[] array3 = new byte[num];
				memoryStream.Read(array3, 0, num);
				byte[] array4 = new byte[4];
				memoryStream.Read(array4, 0, 4);
				int num2 = BitConverter.ToInt32(array4, 0);
				byte[] array5 = new byte[num2];
				memoryStream.Read(array5, 0, num2);
				byte[] array6 = new byte[memoryStream.Length - memoryStream.Position];
				memoryStream.Read(array6, 0, array6.Length);
				byte[] array7 = fs.djm(array6, array3);
				if (!fs.djn(array5, array7))
				{
					throw new Exception(a.npr());
				}
				using (Aes aes = Aes.Create())
				{
					aes.KeySize = 256;
					aes.Mode = CipherMode.CBC;
					aes.Padding = PaddingMode.PKCS7;
					aes.Key = fs.djl(fs.kpi, 32);
					aes.IV = array3;
					using (ICryptoTransform cryptoTransform = aes.CreateDecryptor())
					{
						using (MemoryStream memoryStream2 = new MemoryStream(array6))
						{
							using (CryptoStream cryptoStream = new CryptoStream(memoryStream2, cryptoTransform, CryptoStreamMode.Read))
							{
								using (StreamReader streamReader = new StreamReader(cryptoStream, Encoding.UTF8))
								{
									text = streamReader.ReadToEnd();
								}
							}
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.nps() + ex.Message);
			throw new Exception(a.kqs(), ex);
		}
		return text;
	}

	// Token: 0x06001F2A RID: 7978 RVA: 0x000FE31C File Offset: 0x000FC51C
	public static bool djk(string a)
	{
		if (!File.Exists(a))
		{
			return false;
		}
		bool flag;
		try
		{
			using (FileStream fileStream = new FileStream(a, FileMode.Open, FileAccess.Read))
			{
				byte[] array = new byte[fs.kpk.Length];
				if (fileStream.Read(array, 0, array.Length) != array.Length)
				{
					flag = false;
				}
				else
				{
					flag = fs.djn(array, fs.kpk);
				}
			}
		}
		catch
		{
			flag = false;
		}
		return flag;
	}

	// Token: 0x06001F2B RID: 7979 RVA: 0x000FE398 File Offset: 0x000FC598
	private static byte[] djl(string a, int b)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(a.npt());
		byte[] bytes2;
		using (Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(a, bytes, 10000))
		{
			bytes2 = rfc2898DeriveBytes.GetBytes(b);
		}
		return bytes2;
	}

	// Token: 0x06001F2C RID: 7980 RVA: 0x000FE3E8 File Offset: 0x000FC5E8
	public static bool bld(string a)
	{
		if (!File.Exists(a))
		{
			return false;
		}
		bool flag;
		try
		{
			using (FileStream fileStream = new FileStream(a, FileMode.Open, FileAccess.Read))
			{
				byte[] array = new byte[fs.kpk.Length];
				if (fileStream.Read(array, 0, array.Length) != array.Length)
				{
					flag = false;
				}
				else
				{
					flag = fs.djn(array, fs.kpk);
				}
			}
		}
		catch
		{
			flag = false;
		}
		return flag;
	}

	// Token: 0x06001F2D RID: 7981 RVA: 0x000FE464 File Offset: 0x000FC664
	private static byte[] nau(string a, int b)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(a.npu());
		byte[] bytes2;
		using (Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(a, bytes, -61))
		{
			bytes2 = rfc2898DeriveBytes.GetBytes(b);
		}
		return bytes2;
	}

	// Token: 0x06001F2E RID: 7982 RVA: 0x000FE4B0 File Offset: 0x000FC6B0
	public static bool cck(byte[] a)
	{
		if (a == null || a.Length < fs.kpk.Length)
		{
			return false;
		}
		for (int i = 0; i < fs.kpk.Length; i++)
		{
			if (a[i] != fs.kpk[i])
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x04000953 RID: 2387
	private static readonly string kpi;

	// Token: 0x04000954 RID: 2388
	private static readonly string kpj;

	// Token: 0x04000955 RID: 2389
	private static readonly byte[] kpk;
}
