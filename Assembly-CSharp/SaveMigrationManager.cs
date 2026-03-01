using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using <PrivateImplementationDetails>{C44006B3-5E18-4FDF-83B7-40FD29B03D55};
using Newtonsoft.Json.Linq;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000134 RID: 308
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class SaveMigrationManager : MonoBehaviour
{
	// Token: 0x060017F1 RID: 6129 RVA: 0x000CA114 File Offset: 0x000C8314
	private static List<string> lws(string a, string b)
	{
		List<string> list = new List<string>();
		string text = a;
		int num = 83;
		int num2 = 0;
		while (text != b && num2 < num)
		{
			if (!SaveMigrationManager.kii.ContainsKey(text))
			{
				return null;
			}
			string text2 = SaveMigrationManager.kii[text];
			list.Add(text2);
			text = text2;
			num2++;
		}
		if (!(text == b))
		{
			return null;
		}
		return list;
	}

	// Token: 0x060017F2 RID: 6130 RVA: 0x000CA178 File Offset: 0x000C8378
	private static bool ikg(string a, out VersionInfo b)
	{
		b = default(VersionInfo);
		if (string.IsNullOrEmpty(a))
		{
			return false;
		}
		string[] array = a.Split((char)(-86), StringSplitOptions.None);
		return array.Length == 3 && int.TryParse(array[0], out b.Major) && int.TryParse(array[1], out b.Minor) && int.TryParse(array[2], out b.Patch);
	}

	// Token: 0x060017F3 RID: 6131 RVA: 0x000CA1DC File Offset: 0x000C83DC
	public static string mer(string a)
	{
		string text2;
		try
		{
			if (!File.Exists(a))
			{
				throw new Exception(a.kpa() + a);
			}
			if (fs.djk(a))
			{
				string text = fs.dji(File.ReadAllBytes(a));
				Debug.Log(a.kpb() + Path.GetFileName(a));
				text2 = text;
			}
			else
			{
				string text3 = File.ReadAllText(a);
				Debug.Log(a.kpc() + Path.GetFileName(a));
				text2 = text3;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.kpd() + Path.GetFileName(a) + a.kpe() + ex.Message);
			throw new Exception(a.kpf() + Path.GetFileName(a), ex);
		}
		return text2;
	}

	// Token: 0x060017F4 RID: 6132 RVA: 0x000CA294 File Offset: 0x000C8494
	private static bool csc(string a, out VersionInfo b)
	{
		b = default(VersionInfo);
		if (string.IsNullOrEmpty(a))
		{
			return false;
		}
		string[] array = a.Split('.', StringSplitOptions.None);
		return array.Length == 3 && int.TryParse(array[0], out b.Major) && int.TryParse(array[1], out b.Minor) && int.TryParse(array[2], out b.Patch);
	}

	// Token: 0x060017F5 RID: 6133 RVA: 0x000CA2F8 File Offset: 0x000C84F8
	private static bool cry(JObject a)
	{
		bool flag;
		try
		{
			Debug.Log(a.kpg());
			if (a.ContainsKey(a.kph()))
			{
				JObject jobject = a[a.kph()] as JObject;
				if (jobject != null && jobject.ContainsKey(a.kpi()))
				{
					JArray jarray = jobject[a.kpi()] as JArray;
					if (jarray != null)
					{
						int num = 0;
						foreach (JToken jtoken in jarray)
						{
							JObject jobject2 = jtoken as JObject;
							if (jobject2 != null)
							{
								if (jobject2.ContainsKey(a.kpj()) && jobject2[a.kpj()].Value<bool>())
								{
									if (!jobject2.ContainsKey(a.kpk()))
									{
										jobject2[a.kpk()] = true;
										num++;
										Debug.Log(string.Format(a.kpl(), jobject2[a.kpm()], jobject2[a.kpn()]));
									}
								}
								else if (!jobject2.ContainsKey(a.kpk()))
								{
									jobject2[a.kpk()] = false;
									Debug.Log(string.Format(a.kpo(), jobject2[a.kpm()], jobject2[a.kpn()]));
								}
							}
						}
						Debug.Log(string.Format(a.kpp(), num));
					}
					else
					{
						Debug.LogWarning(a.kpq());
					}
				}
				else
				{
					Debug.LogWarning(a.kpr());
				}
			}
			else
			{
				Debug.LogWarning(a.kps());
			}
			Debug.Log(a.kpt());
			flag = true;
		}
		catch (Exception ex)
		{
			Debug.LogError(a.kpu() + ex.Message);
			flag = false;
		}
		return flag;
	}

	// Token: 0x060017F6 RID: 6134 RVA: 0x000CA4EC File Offset: 0x000C86EC
	public static ea imh(string a, string b)
	{
		VersionInfo versionInfo;
		VersionInfo versionInfo2;
		if (!SaveMigrationManager.csc(a, out versionInfo) || !SaveMigrationManager.csc(b, out versionInfo2))
		{
			return new ea
			{
				kij = false,
				kim = a.kpv()
			};
		}
		if (versionInfo.Major != versionInfo2.Major)
		{
			return new ea
			{
				kij = false,
				kim = a.kpw()
			};
		}
		if (a == b)
		{
			return new ea
			{
				kij = true,
				kik = false,
				kim = a.kpx()
			};
		}
		List<string> list = SaveMigrationManager.crw(a, b);
		if (list == null || list.Count == 0)
		{
			return new ea
			{
				kij = false,
				kim = a.kpy() + a + a.kpz() + b
			};
		}
		return new ea
		{
			kij = true,
			kik = true,
			kil = list,
			kim = a.kqa()
		};
	}

	// Token: 0x060017F7 RID: 6135 RVA: 0x000CA5D0 File Offset: 0x000C87D0
	private static bool kan(JObject a, string b, string c)
	{
		string text = b + a.kqb() + c;
		if (text == a.kqc())
		{
			return SaveMigrationManager.cry(a);
		}
		Debug.LogWarning(a.kqd() + text);
		return false;
	}

	// Token: 0x060017F8 RID: 6136 RVA: 0x000CA610 File Offset: 0x000C8810
	private static string csb(string a)
	{
		string text;
		try
		{
			text = Convert.ToBase64String(fs.djh(a));
		}
		catch (Exception ex)
		{
			Debug.LogError(a.kqe() + ex.Message);
			throw new Exception(a.kqf(), ex);
		}
		return text;
	}

	// Token: 0x060017F9 RID: 6137 RVA: 0x000CA660 File Offset: 0x000C8860
	public static string jex(byte[] a)
	{
		string text;
		try
		{
			if (!fs.djj(a))
			{
				string @string = Encoding.UTF8.GetString(a);
				try
				{
					JObject.Parse(@string);
					Debug.Log(a.kqg());
					return @string;
				}
				catch
				{
					throw new Exception(a.kqh());
				}
			}
			text = fs.dji(a);
		}
		catch (Exception ex)
		{
			Debug.LogError(a.kqi() + ex.Message);
			throw new Exception(a.kqj(), ex);
		}
		return text;
	}

	// Token: 0x060017FB RID: 6139 RVA: 0x000CA6EC File Offset: 0x000C88EC
	public static string csa(byte[] a)
	{
		string text;
		try
		{
			if (!fs.djj(a))
			{
				string @string = Encoding.UTF8.GetString(a);
				try
				{
					JObject.Parse(@string);
					Debug.Log(a.kqk());
					return @string;
				}
				catch
				{
					throw new Exception(a.kql());
				}
			}
			text = fs.dji(a);
		}
		catch (Exception ex)
		{
			Debug.LogError(a.kqm() + ex.Message);
			throw new Exception(a.kqn(), ex);
		}
		return text;
	}

	// Token: 0x060017FC RID: 6140 RVA: 0x000CA778 File Offset: 0x000C8978
	public static bool crv(string a, string b, string c)
	{
		bool flag;
		try
		{
			ea ea = SaveMigrationManager.cru(b, c);
			if (!ea.kij)
			{
				Debug.LogError(a.kqo() + ea.kim);
				flag = false;
			}
			else if (!ea.kik)
			{
				Debug.Log(a.kix());
				flag = true;
			}
			else
			{
				string text = Path.Combine(Path.GetDirectoryName(a), a.kqp());
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				string fileName = Path.GetFileName(a);
				string text2 = string.Format(a.kqq(), Path.GetFileNameWithoutExtension(fileName), DateTime.Now);
				string text3 = Path.Combine(text, text2);
				File.Copy(a, text3);
				Debug.Log(a.kqr() + text2);
				string text4 = SaveMigrationManager.crz(a);
				if (string.IsNullOrEmpty(text4))
				{
					Debug.LogError(a.kqs());
					flag = false;
				}
				else
				{
					JObject jobject;
					try
					{
						jobject = JObject.Parse(text4);
					}
					catch (Exception ex)
					{
						Debug.LogError(a.kqt() + ex.Message);
						return false;
					}
					string text5 = b;
					foreach (string text6 in ea.kil)
					{
						Debug.Log(a.kqu() + text5 + a.kqv() + text6);
						if (!SaveMigrationManager.crx(jobject, text5, text6))
						{
							Debug.LogError(a.kqo() + text5 + a.btz() + text6);
							return false;
						}
						jobject[a.kes()] = text6;
						text5 = text6;
					}
					string text7 = jobject.ToString();
					if (fs.djk(a))
					{
						byte[] array = fs.djh(text7);
						File.WriteAllBytes(a, array);
						Debug.Log(a.kqw() + fileName);
					}
					else
					{
						File.WriteAllText(a, text7);
						Debug.Log(a.kqx() + fileName);
					}
					Debug.Log(string.Concat(new string[]
					{
						a.kqy(),
						b,
						a.btz(),
						c,
						a.kqz(),
						fileName
					}));
					flag = true;
				}
			}
		}
		catch (Exception ex2)
		{
			Debug.LogError(a.kra() + ex2.Message);
			flag = false;
		}
		return flag;
	}

	// Token: 0x060017FD RID: 6141 RVA: 0x000CAA00 File Offset: 0x000C8C00
	// Note: this type is marked as 'beforefieldinit'.
	static SaveMigrationManager()
	{
		b.b();
		SaveMigrationManager.kii = new Dictionary<string, string>();
	}

	// Token: 0x060017FE RID: 6142 RVA: 0x000CAA14 File Offset: 0x000C8C14
	public static ea mwc(string a, string b)
	{
		VersionInfo versionInfo;
		VersionInfo versionInfo2;
		if (!SaveMigrationManager.csc(a, out versionInfo) || !SaveMigrationManager.csc(b, out versionInfo2))
		{
			return new ea
			{
				kij = false,
				kim = a.krb()
			};
		}
		if (versionInfo.Major != versionInfo2.Major)
		{
			return new ea
			{
				kij = false,
				kim = a.krc()
			};
		}
		if (a == b)
		{
			return new ea
			{
				kij = true,
				kik = false,
				kim = a.krd()
			};
		}
		List<string> list = SaveMigrationManager.crw(a, b);
		if (list == null || list.Count == 0)
		{
			return new ea
			{
				kij = false,
				kim = a.kre() + a + a.krf() + b
			};
		}
		return new ea
		{
			kij = true,
			kik = true,
			kil = list,
			kim = a.krg()
		};
	}

	// Token: 0x060017FF RID: 6143 RVA: 0x000CAAF8 File Offset: 0x000C8CF8
	private static List<string> crw(string a, string b)
	{
		List<string> list = new List<string>();
		string text = a;
		int num = 20;
		int num2 = 0;
		while (text != b && num2 < num)
		{
			if (!SaveMigrationManager.kii.ContainsKey(text))
			{
				return null;
			}
			string text2 = SaveMigrationManager.kii[text];
			list.Add(text2);
			text = text2;
			num2++;
		}
		if (!(text == b))
		{
			return null;
		}
		return list;
	}

	// Token: 0x06001800 RID: 6144 RVA: 0x000CAB5C File Offset: 0x000C8D5C
	private static List<string> gme(string a, string b)
	{
		List<string> list = new List<string>();
		string text = a;
		int num = 29;
		int num2 = 0;
		while (text != b && num2 < num)
		{
			if (!SaveMigrationManager.kii.ContainsKey(text))
			{
				return null;
			}
			string text2 = SaveMigrationManager.kii[text];
			list.Add(text2);
			text = text2;
			num2++;
		}
		if (!(text == b))
		{
			return null;
		}
		return list;
	}

	// Token: 0x06001801 RID: 6145 RVA: 0x000CABC0 File Offset: 0x000C8DC0
	private static List<string> gcu(string a, string b)
	{
		List<string> list = new List<string>();
		string text = a;
		int num = -51;
		int num2 = 0;
		while (text != b && num2 < num)
		{
			if (!SaveMigrationManager.kii.ContainsKey(text))
			{
				return null;
			}
			string text2 = SaveMigrationManager.kii[text];
			list.Add(text2);
			text = text2;
			num2++;
		}
		if (!(text == b))
		{
			return null;
		}
		return list;
	}

	// Token: 0x06001802 RID: 6146 RVA: 0x000CAC24 File Offset: 0x000C8E24
	public static string nod(string a)
	{
		string text2;
		try
		{
			if (!File.Exists(a))
			{
				throw new Exception(a.krh() + a);
			}
			if (fs.djk(a))
			{
				string text = fs.dji(File.ReadAllBytes(a));
				Debug.Log(a.kri() + Path.GetFileName(a));
				text2 = text;
			}
			else
			{
				string text3 = File.ReadAllText(a);
				Debug.Log(a.krj() + Path.GetFileName(a));
				text2 = text3;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.krk() + Path.GetFileName(a) + a.krl() + ex.Message);
			throw new Exception(a.krm() + Path.GetFileName(a), ex);
		}
		return text2;
	}

	// Token: 0x06001803 RID: 6147 RVA: 0x000CACDC File Offset: 0x000C8EDC
	public static ea dgo(string a, string b)
	{
		VersionInfo versionInfo;
		VersionInfo versionInfo2;
		if (!SaveMigrationManager.csc(a, out versionInfo) || !SaveMigrationManager.csc(b, out versionInfo2))
		{
			return new ea
			{
				kij = false,
				kim = a.krn()
			};
		}
		if (versionInfo.Major != versionInfo2.Major)
		{
			return new ea
			{
				kij = false,
				kim = a.kro()
			};
		}
		if (a == b)
		{
			return new ea
			{
				kij = true,
				kik = false,
				kim = a.krp()
			};
		}
		List<string> list = SaveMigrationManager.crw(a, b);
		if (list == null || list.Count == 0)
		{
			return new ea
			{
				kij = false,
				kim = a.krq() + a + a.krr() + b
			};
		}
		return new ea
		{
			kij = true,
			kik = true,
			kil = list,
			kim = a.krs()
		};
	}

	// Token: 0x06001804 RID: 6148 RVA: 0x000CADC0 File Offset: 0x000C8FC0
	public static ea bmo(string a, string b)
	{
		VersionInfo versionInfo;
		VersionInfo versionInfo2;
		if (!SaveMigrationManager.csc(a, out versionInfo) || !SaveMigrationManager.csc(b, out versionInfo2))
		{
			return new ea
			{
				kij = false,
				kim = a.krt()
			};
		}
		if (versionInfo.Major != versionInfo2.Major)
		{
			return new ea
			{
				kij = false,
				kim = a.kru()
			};
		}
		if (a == b)
		{
			return new ea
			{
				kij = true,
				kik = false,
				kim = a.krv()
			};
		}
		List<string> list = SaveMigrationManager.crw(a, b);
		if (list == null || list.Count == 0)
		{
			return new ea
			{
				kij = false,
				kim = a.krw() + a + a.krx() + b
			};
		}
		return new ea
		{
			kij = true,
			kik = true,
			kil = list,
			kim = a.kry()
		};
	}

	// Token: 0x06001805 RID: 6149 RVA: 0x000CAEA4 File Offset: 0x000C90A4
	private static string kby(string a)
	{
		string text;
		try
		{
			text = Convert.ToBase64String(fs.djh(a));
		}
		catch (Exception ex)
		{
			Debug.LogError(a.krz() + ex.Message);
			throw new Exception(a.ksa(), ex);
		}
		return text;
	}

	// Token: 0x06001806 RID: 6150 RVA: 0x000CAEF4 File Offset: 0x000C90F4
	public static string mzz(byte[] a)
	{
		string text;
		try
		{
			if (!fs.djj(a))
			{
				string @string = Encoding.UTF8.GetString(a);
				try
				{
					JObject.Parse(@string);
					Debug.Log(a.ksb());
					return @string;
				}
				catch
				{
					throw new Exception(a.ksc());
				}
			}
			text = fs.dji(a);
		}
		catch (Exception ex)
		{
			Debug.LogError(a.ksd() + ex.Message);
			throw new Exception(a.kse(), ex);
		}
		return text;
	}

	// Token: 0x06001807 RID: 6151 RVA: 0x000CAF80 File Offset: 0x000C9180
	public static ea cru(string a, string b)
	{
		VersionInfo versionInfo;
		VersionInfo versionInfo2;
		if (!SaveMigrationManager.csc(a, out versionInfo) || !SaveMigrationManager.csc(b, out versionInfo2))
		{
			return new ea
			{
				kij = false,
				kim = a.ksf()
			};
		}
		if (versionInfo.Major != versionInfo2.Major)
		{
			return new ea
			{
				kij = false,
				kim = a.ksg()
			};
		}
		if (a == b)
		{
			return new ea
			{
				kij = true,
				kik = false,
				kim = a.s()
			};
		}
		List<string> list = SaveMigrationManager.crw(a, b);
		if (list == null || list.Count == 0)
		{
			return new ea
			{
				kij = false,
				kim = a.ksh() + a + a.ksi() + b
			};
		}
		return new ea
		{
			kij = true,
			kik = true,
			kil = list,
			kim = a.s()
		};
	}

	// Token: 0x06001808 RID: 6152 RVA: 0x000CB064 File Offset: 0x000C9264
	public static string crz(string a)
	{
		string text2;
		try
		{
			if (!File.Exists(a))
			{
				throw new Exception(a.ksj() + a);
			}
			if (fs.djk(a))
			{
				string text = fs.dji(File.ReadAllBytes(a));
				Debug.Log(a.ksk() + Path.GetFileName(a));
				text2 = text;
			}
			else
			{
				string text3 = File.ReadAllText(a);
				Debug.Log(a.ksl() + Path.GetFileName(a));
				text2 = text3;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.ksm() + Path.GetFileName(a) + a.kcz() + ex.Message);
			throw new Exception(a.ksn() + Path.GetFileName(a), ex);
		}
		return text2;
	}

	// Token: 0x06001809 RID: 6153 RVA: 0x000CB11C File Offset: 0x000C931C
	private static bool crx(JObject a, string b, string c)
	{
		string text = b + a.kso() + c;
		if (text == a.ksp())
		{
			return SaveMigrationManager.cry(a);
		}
		Debug.LogWarning(a.ksq() + text);
		return false;
	}

	// Token: 0x0600180A RID: 6154 RVA: 0x000CB15C File Offset: 0x000C935C
	private static bool ceb(JObject a, string b, string c)
	{
		string text = b + a.ksr() + c;
		if (text == a.kss())
		{
			return SaveMigrationManager.cry(a);
		}
		Debug.LogWarning(a.kst() + text);
		return false;
	}

	// Token: 0x0600180B RID: 6155 RVA: 0x000CB19C File Offset: 0x000C939C
	private static bool ede(string a, out VersionInfo b)
	{
		b = default(VersionInfo);
		if (string.IsNullOrEmpty(a))
		{
			return false;
		}
		string[] array = a.Split('%', StringSplitOptions.None);
		return array.Length == 3 && int.TryParse(array[0], out b.Major) && int.TryParse(array[1], out b.Minor) && int.TryParse(array[2], out b.Patch);
	}

	// Token: 0x0400072F RID: 1839
	private static Dictionary<string, string> kii;
}
