using System;
using System.IO;
using System.Text.RegularExpressions;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using Newtonsoft.Json.Linq;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000133 RID: 307
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class SaveMigrationExample : MonoBehaviour
{
	// Token: 0x060017D4 RID: 6100 RVA: 0x000C8FF8 File Offset: 0x000C71F8
	public bool cri(string a)
	{
		bool flag;
		try
		{
			File.ReadAllText(a);
			string text = this.crk(a);
			string version = Application.version;
			Debug.Log(a.kiq() + text + a.kir() + version);
			ea ea = SaveMigrationManager.cru(text, version);
			if (!ea.kij)
			{
				this.cro(ea.kim);
				flag = false;
			}
			else if (ea.kik)
			{
				Debug.Log(a.kis());
				this.crp(a.kit());
				if (!SaveMigrationManager.crv(a, text, version))
				{
					this.cro(a.kiu());
					flag = false;
				}
				else
				{
					Debug.Log(a.kiv());
					this.crq(a.kiw());
					this.crn(a);
					flag = true;
				}
			}
			else
			{
				Debug.Log(a.kix());
				this.crn(a);
				flag = false;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.kiy() + ex.Message);
			this.cro(a.kiz());
			flag = false;
		}
		return flag;
	}

	// Token: 0x060017D5 RID: 6101 RVA: 0x000C90F8 File Offset: 0x000C72F8
	private string kyj(string a)
	{
		string text3;
		try
		{
			Debug.Log(a.kja() + Path.GetFileName(a));
			string text = SaveMigrationManager.crz(a);
			if (!string.IsNullOrEmpty(text))
			{
				JToken jtoken = JObject.Parse(text)[a.kjb()];
				string text2 = ((jtoken != null) ? jtoken.ToString() : null);
				if (!string.IsNullOrEmpty(text2))
				{
					Debug.Log(a.kjc() + text2);
					return text2;
				}
				Debug.LogWarning(a.kjd());
			}
			Debug.LogWarning(a.kje());
			text3 = a.kjf();
		}
		catch (Exception ex)
		{
			Debug.LogError(a.kjg() + ex.Message);
			text3 = a.kjh();
		}
		return text3;
	}

	// Token: 0x060017D6 RID: 6102 RVA: 0x000C91B0 File Offset: 0x000C73B0
	private void ieh(string a)
	{
		try
		{
			string text = a + a.kji() + DateTime.Now.ToString(a.kjj()) + a.kjk();
			File.Copy(a, text);
			Debug.Log(a.kjl() + text);
		}
		catch (Exception ex)
		{
			Debug.LogWarning(a.kjm() + ex.Message);
		}
	}

	// Token: 0x060017D7 RID: 6103 RVA: 0x000C9224 File Offset: 0x000C7424
	public bool byr(string a)
	{
		bool flag;
		try
		{
			File.ReadAllText(a);
			string text = this.crk(a);
			string version = Application.version;
			Debug.Log(a.kjn() + text + a.kjo() + version);
			ea ea = SaveMigrationManager.cru(text, version);
			if (!ea.kij)
			{
				this.cro(ea.kim);
				flag = false;
			}
			else if (ea.kik)
			{
				Debug.Log(a.kjp());
				this.crp(a.kjq());
				if (!SaveMigrationManager.crv(a, text, version))
				{
					this.cro(a.kjr());
					flag = false;
				}
				else
				{
					Debug.Log(a.kjs());
					this.crq(a.kjt());
					this.crn(a);
					flag = true;
				}
			}
			else
			{
				Debug.Log(a.kju());
				this.crn(a);
				flag = false;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.kjv() + ex.Message);
			this.cro(a.kjw());
			flag = false;
		}
		return flag;
	}

	// Token: 0x060017D9 RID: 6105 RVA: 0x000C9324 File Offset: 0x000C7524
	private void crq(string a)
	{
		Debug.Log(a.kjx() + a);
	}

	// Token: 0x060017DA RID: 6106 RVA: 0x000C9338 File Offset: 0x000C7538
	private string crk(string a)
	{
		string text3;
		try
		{
			Debug.Log(a.kjy() + Path.GetFileName(a));
			string text = SaveMigrationManager.crz(a);
			if (!string.IsNullOrEmpty(text))
			{
				JToken jtoken = JObject.Parse(text)[a.kes()];
				string text2 = ((jtoken != null) ? jtoken.ToString() : null);
				if (!string.IsNullOrEmpty(text2))
				{
					Debug.Log(a.kjz() + text2);
					return text2;
				}
				Debug.LogWarning(a.kka());
			}
			Debug.LogWarning(a.kkb());
			text3 = a.kkc();
		}
		catch (Exception ex)
		{
			Debug.LogError(a.kkd() + ex.Message);
			text3 = a.kkc();
		}
		return text3;
	}

	// Token: 0x060017DB RID: 6107 RVA: 0x000C93F0 File Offset: 0x000C75F0
	[ContextMenu("调试版本检测")]
	public void hdr()
	{
		string text = Path.Combine(Application.persistentDataPath, a.kke());
		Debug.Log(a.kkf() + text);
		if (Directory.Exists(text))
		{
			string[] files = Directory.GetFiles(text, a.kkg());
			Debug.Log(string.Format(a.kkh(), files.Length));
			foreach (string text2 in files)
			{
				string fileName = Path.GetFileName(text2);
				Debug.Log(a.kki() + fileName);
				string text3 = this.crj(text2);
				Debug.Log(a.kkj() + text3);
			}
			return;
		}
		Debug.LogError(a.kkk() + text);
	}

	// Token: 0x060017DC RID: 6108 RVA: 0x000C94A4 File Offset: 0x000C76A4
	private string hca(string a)
	{
		string text3;
		try
		{
			try
			{
				JToken jtoken = JObject.Parse(a)[a.kkl()];
				string text = ((jtoken != null) ? jtoken.ToString() : null);
				if (!string.IsNullOrEmpty(text))
				{
					Debug.Log(a.kkm() + text);
					return text;
				}
			}
			catch
			{
			}
			try
			{
				byte[] array = Convert.FromBase64String(a);
				if (fs.djj(array))
				{
					JToken jtoken2 = JObject.Parse(fs.dji(array))[a.kkn()];
					string text2 = ((jtoken2 != null) ? jtoken2.ToString() : null);
					if (!string.IsNullOrEmpty(text2))
					{
						Debug.Log(a.kko() + text2);
						return text2;
					}
				}
			}
			catch (FormatException)
			{
				Debug.LogWarning(a.kkp());
			}
			catch (Exception ex)
			{
				Debug.LogWarning(a.kkq() + ex.Message);
			}
			Debug.LogWarning(a.kkr());
			text3 = a.kks();
		}
		catch (Exception ex2)
		{
			Debug.LogError(a.kkt() + ex2.Message);
			text3 = a.kku();
		}
		return text3;
	}

	// Token: 0x060017DD RID: 6109 RVA: 0x000C95D0 File Offset: 0x000C77D0
	[ContextMenu("调试版本检测")]
	public void crs()
	{
		string text = Path.Combine(Application.persistentDataPath, a.keo());
		Debug.Log(a.kkv() + text);
		if (Directory.Exists(text))
		{
			string[] files = Directory.GetFiles(text, a.kkw());
			Debug.Log(string.Format(a.kkx(), files.Length));
			foreach (string text2 in files)
			{
				string fileName = Path.GetFileName(text2);
				Debug.Log(a.kky() + fileName);
				string text3 = this.crj(text2);
				Debug.Log(a.kkz() + text3);
			}
			return;
		}
		Debug.LogError(a.kla() + text);
	}

	// Token: 0x060017DE RID: 6110 RVA: 0x000C9684 File Offset: 0x000C7884
	[ContextMenu("调试版本检测")]
	public void mzc()
	{
		string text = Path.Combine(Application.persistentDataPath, a.klb());
		Debug.Log(a.klc() + text);
		if (Directory.Exists(text))
		{
			string[] files = Directory.GetFiles(text, a.kld());
			Debug.Log(string.Format(a.kle(), files.Length));
			foreach (string text2 in files)
			{
				string fileName = Path.GetFileName(text2);
				Debug.Log(a.klf() + fileName);
				string text3 = this.crj(text2);
				Debug.Log(a.klg() + text3);
			}
			return;
		}
		Debug.LogError(a.klh() + text);
	}

	// Token: 0x060017DF RID: 6111 RVA: 0x000C9737 File Offset: 0x000C7937
	private void crp(string a)
	{
		Debug.Log(a.kli() + a);
	}

	// Token: 0x060017E0 RID: 6112 RVA: 0x000C974C File Offset: 0x000C794C
	private void bfi(string a, string b)
	{
		ea ea = SaveMigrationManager.cru(a, b);
		Debug.Log(string.Concat(new string[]
		{
			a.klj(),
			a,
			a.klk(),
			b,
			a.kll(),
			string.Format(a.klm(), ea.kij, ea.kik),
			a.kln(),
			ea.kim
		}));
		if (ea.kil != null && ea.kil.Count > 0)
		{
			Debug.Log(a.klo() + string.Join(a.klp(), ea.kil));
		}
	}

	// Token: 0x060017E1 RID: 6113 RVA: 0x000C97FC File Offset: 0x000C79FC
	public bool ffu(string a)
	{
		bool flag;
		try
		{
			File.ReadAllText(a);
			string text = this.crk(a);
			string version = Application.version;
			Debug.Log(a.klq() + text + a.klr() + version);
			ea ea = SaveMigrationManager.cru(text, version);
			if (!ea.kij)
			{
				this.cro(ea.kim);
				flag = false;
			}
			else if (ea.kik)
			{
				Debug.Log(a.kls());
				this.crp(a.klt());
				if (!SaveMigrationManager.crv(a, text, version))
				{
					this.cro(a.klu());
					flag = false;
				}
				else
				{
					Debug.Log(a.klv());
					this.crq(a.klw());
					this.crn(a);
					flag = true;
				}
			}
			else
			{
				Debug.Log(a.klx());
				this.crn(a);
				flag = false;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.kly() + ex.Message);
			this.cro(a.klz());
			flag = false;
		}
		return flag;
	}

	// Token: 0x060017E2 RID: 6114 RVA: 0x000C98FC File Offset: 0x000C7AFC
	private void gxz(string a)
	{
		Debug.Log(a.kma() + Path.GetFileName(a));
	}

	// Token: 0x060017E3 RID: 6115 RVA: 0x000C9914 File Offset: 0x000C7B14
	private void kkb(string a, string b)
	{
		ea ea = SaveMigrationManager.cru(a, b);
		Debug.Log(string.Concat(new string[]
		{
			a.kmb(),
			a,
			a.kmc(),
			b,
			a.kmd(),
			string.Format(a.kme(), ea.kij, ea.kik),
			a.kmf(),
			ea.kim
		}));
		if (ea.kil != null && ea.kil.Count > 0)
		{
			Debug.Log(a.kmg() + string.Join(a.kmh(), ea.kil));
		}
	}

	// Token: 0x060017E4 RID: 6116 RVA: 0x000C99C4 File Offset: 0x000C7BC4
	[ContextMenu("测试存档迁移")]
	public void crr()
	{
		this.crt(a.kev(), a.kew());
		this.crt(a.kmi(), a.kew());
		this.crt(a.kew(), a.kew());
		this.crt(a.kev(), a.kmj());
	}

	// Token: 0x060017E5 RID: 6117 RVA: 0x000C9A14 File Offset: 0x000C7C14
	[ContextMenu("测试存档迁移")]
	public void mcw()
	{
		this.crt(a.kmk(), a.kml());
		this.crt(a.kmm(), a.kmn());
		this.crt(a.kmo(), a.kmp());
		this.crt(a.kmq(), a.kmr());
	}

	// Token: 0x060017E6 RID: 6118 RVA: 0x000C9A64 File Offset: 0x000C7C64
	private string fqy(string a)
	{
		string text3;
		try
		{
			try
			{
				JToken jtoken = JObject.Parse(a)[a.kms()];
				string text = ((jtoken != null) ? jtoken.ToString() : null);
				if (!string.IsNullOrEmpty(text))
				{
					Debug.Log(a.kmt() + text);
					return text;
				}
			}
			catch
			{
			}
			try
			{
				byte[] array = Convert.FromBase64String(a);
				if (fs.djj(array))
				{
					JToken jtoken2 = JObject.Parse(fs.dji(array))[a.kmu()];
					string text2 = ((jtoken2 != null) ? jtoken2.ToString() : null);
					if (!string.IsNullOrEmpty(text2))
					{
						Debug.Log(a.kmv() + text2);
						return text2;
					}
				}
			}
			catch (FormatException)
			{
				Debug.LogWarning(a.kmw());
			}
			catch (Exception ex)
			{
				Debug.LogWarning(a.kmx() + ex.Message);
			}
			Debug.LogWarning(a.kmy());
			text3 = a.kmz();
		}
		catch (Exception ex2)
		{
			Debug.LogError(a.kna() + ex2.Message);
			text3 = a.knb();
		}
		return text3;
	}

	// Token: 0x060017E7 RID: 6119 RVA: 0x000C9B90 File Offset: 0x000C7D90
	private void crt(string a, string b)
	{
		ea ea = SaveMigrationManager.cru(a, b);
		Debug.Log(string.Concat(new string[]
		{
			a.knc(),
			a,
			a.btz(),
			b,
			a.kcz(),
			string.Format(a.knd(), ea.kij, ea.kik),
			a.kne(),
			ea.kim
		}));
		if (ea.kil != null && ea.kil.Count > 0)
		{
			Debug.Log(a.kfb() + string.Join(a.btz(), ea.kil));
		}
	}

	// Token: 0x060017E8 RID: 6120 RVA: 0x000C9C40 File Offset: 0x000C7E40
	private string iuc(string a)
	{
		string text3;
		try
		{
			try
			{
				JToken jtoken = JObject.Parse(a)[a.knf()];
				string text = ((jtoken != null) ? jtoken.ToString() : null);
				if (!string.IsNullOrEmpty(text))
				{
					Debug.Log(a.kng() + text);
					return text;
				}
			}
			catch
			{
			}
			try
			{
				byte[] array = Convert.FromBase64String(a);
				if (fs.djj(array))
				{
					JToken jtoken2 = JObject.Parse(fs.dji(array))[a.knh()];
					string text2 = ((jtoken2 != null) ? jtoken2.ToString() : null);
					if (!string.IsNullOrEmpty(text2))
					{
						Debug.Log(a.kni() + text2);
						return text2;
					}
				}
			}
			catch (FormatException)
			{
				Debug.LogWarning(a.knj());
			}
			catch (Exception ex)
			{
				Debug.LogWarning(a.knk() + ex.Message);
			}
			Debug.LogWarning(a.knl());
			text3 = a.knm();
		}
		catch (Exception ex2)
		{
			Debug.LogError(a.knn() + ex2.Message);
			text3 = a.kno();
		}
		return text3;
	}

	// Token: 0x060017E9 RID: 6121 RVA: 0x000C9D6C File Offset: 0x000C7F6C
	[ContextMenu("测试存档迁移")]
	public void ehz()
	{
		this.crt(a.knp(), a.knq());
		this.crt(a.knr(), a.kns());
		this.crt(a.knt(), a.knu());
		this.crt(a.knv(), a.knw());
	}

	// Token: 0x060017EA RID: 6122 RVA: 0x000C9DB9 File Offset: 0x000C7FB9
	private void muu(string a)
	{
		Debug.Log(a.knx() + Path.GetFileName(a));
	}

	// Token: 0x060017EB RID: 6123 RVA: 0x000C9DD0 File Offset: 0x000C7FD0
	[ContextMenu("调试版本检测")]
	public void csl()
	{
		string text = Path.Combine(Application.persistentDataPath, a.kny());
		Debug.Log(a.knz() + text);
		if (Directory.Exists(text))
		{
			string[] files = Directory.GetFiles(text, a.koa());
			Debug.Log(string.Format(a.kob(), files.Length));
			foreach (string text2 in files)
			{
				string fileName = Path.GetFileName(text2);
				Debug.Log(a.koc() + fileName);
				string text3 = this.crj(text2);
				Debug.Log(a.kod() + text3);
			}
			return;
		}
		Debug.LogError(a.koe() + text);
	}

	// Token: 0x060017EC RID: 6124 RVA: 0x000C9E84 File Offset: 0x000C8084
	private void crm(string a)
	{
		try
		{
			string text = a + a.kof() + DateTime.Now.ToString(a.kog()) + a.koh();
			File.Copy(a, text);
			Debug.Log(a.koi() + text);
		}
		catch (Exception ex)
		{
			Debug.LogWarning(a.koj() + ex.Message);
		}
	}

	// Token: 0x060017ED RID: 6125 RVA: 0x000C9EF8 File Offset: 0x000C80F8
	public string crj(string a)
	{
		string text;
		try
		{
			string fileName = Path.GetFileName(a);
			Debug.Log(a.kok() + fileName);
			Match match = new Regex(a.kol()).Match(fileName);
			if (match.Success)
			{
				string value = match.Groups[1].Value;
				Debug.Log(a.kom() + fileName + a.kon() + value);
				text = value;
			}
			else
			{
				Debug.LogWarning(a.koo() + fileName + a.kop());
				Debug.Log(a.koq());
				text = this.crk(a);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.kor() + ex.Message);
			text = a.kkc();
		}
		return text;
	}

	// Token: 0x060017EE RID: 6126 RVA: 0x000C9FBC File Offset: 0x000C81BC
	private void crn(string a)
	{
		Debug.Log(a.kos() + Path.GetFileName(a));
	}

	// Token: 0x060017EF RID: 6127 RVA: 0x000C9FD4 File Offset: 0x000C81D4
	private string crl(string a)
	{
		string text3;
		try
		{
			try
			{
				JToken jtoken = JObject.Parse(a)[a.kes()];
				string text = ((jtoken != null) ? jtoken.ToString() : null);
				if (!string.IsNullOrEmpty(text))
				{
					Debug.Log(a.kot() + text);
					return text;
				}
			}
			catch
			{
			}
			try
			{
				byte[] array = Convert.FromBase64String(a);
				if (fs.djj(array))
				{
					JToken jtoken2 = JObject.Parse(fs.dji(array))[a.kes()];
					string text2 = ((jtoken2 != null) ? jtoken2.ToString() : null);
					if (!string.IsNullOrEmpty(text2))
					{
						Debug.Log(a.kou() + text2);
						return text2;
					}
				}
			}
			catch (FormatException)
			{
				Debug.LogWarning(a.kov());
			}
			catch (Exception ex)
			{
				Debug.LogWarning(a.kow() + ex.Message);
			}
			Debug.LogWarning(a.kox());
			text3 = a.kkc();
		}
		catch (Exception ex2)
		{
			Debug.LogError(a.koy() + ex2.Message);
			text3 = a.kkc();
		}
		return text3;
	}

	// Token: 0x060017F0 RID: 6128 RVA: 0x000CA100 File Offset: 0x000C8300
	private void cro(string a)
	{
		Debug.LogError(a.koz() + a);
	}
}
