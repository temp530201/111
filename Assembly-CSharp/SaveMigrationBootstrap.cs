using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using Newtonsoft.Json.Linq;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000130 RID: 304
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class SaveMigrationBootstrap : MonoBehaviour
{
	// Token: 0x060017A6 RID: 6054 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
	}

	// Token: 0x060017A7 RID: 6055 RVA: 0x000C7454 File Offset: 0x000C5654
	private bool cra(string a)
	{
		bool flag;
		try
		{
			string fileName = Path.GetFileName(a);
			if (Path.GetExtension(fileName).ToLower() != a.kdr())
			{
				if (this.enableVerboseLogging)
				{
					Debug.Log(a.kds() + fileName);
				}
				flag = false;
			}
			else if (!fileName.StartsWith(a.kdt()) || !Regex.IsMatch(fileName, a.kdu()))
			{
				if (this.enableVerboseLogging)
				{
					Debug.Log(a.kdv() + fileName);
				}
				flag = false;
			}
			else
			{
				string text = this.crg(a);
				if (string.IsNullOrEmpty(text))
				{
					Debug.LogWarning(a.kdw() + fileName + a.kdx());
					flag = true;
				}
				else
				{
					string version = Application.version;
					ea ea = SaveMigrationManager.cru(text, version);
					flag = ea.kij && ea.kik;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.kdy() + ex.Message);
			flag = false;
		}
		return flag;
	}

	// Token: 0x060017A8 RID: 6056 RVA: 0x000C7554 File Offset: 0x000C5754
	private void qz()
	{
		try
		{
			string[] files = Directory.GetFiles(Path.Combine(Application.persistentDataPath, this.saveDirectoryPath), a.kdz());
			if (files.Length == 0)
			{
				Debug.Log(a.kea());
			}
			else
			{
				string text = null;
				DateTime dateTime = DateTime.MinValue;
				foreach (string text2 in files)
				{
					if (!(Path.GetExtension(text2).ToLower() != a.keb()))
					{
						DateTime lastWriteTime = File.GetLastWriteTime(text2);
						if (lastWriteTime > dateTime)
						{
							dateTime = lastWriteTime;
							text = text2;
						}
					}
				}
				if (text != null)
				{
					string fileName = Path.GetFileName(text);
					Match match = Regex.Match(fileName, a.kec());
					int num = (match.Success ? int.Parse(match.Groups[1].Value) : 0);
					Debug.Log(string.Format(a.ked(), fileName, num));
					SaveManager saveManager = global::UnityEngine.Object.FindObjectOfType<SaveManager>();
					if (saveManager != null)
					{
						saveManager.dkr(num);
					}
					else
					{
						Debug.LogWarning(a.kee());
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.kef() + ex.Message);
		}
	}

	// Token: 0x060017A9 RID: 6057 RVA: 0x000C769C File Offset: 0x000C589C
	private void crb(int a, int b)
	{
		if (a > 0)
		{
			Debug.Log(string.Format(a.keg(), a));
			this.crc();
		}
		else
		{
			Debug.Log(a.keh());
		}
		if (b > 0)
		{
			Debug.LogWarning(string.Format(a.kei(), b));
		}
	}

	// Token: 0x060017AA RID: 6058 RVA: 0x000C76F0 File Offset: 0x000C58F0
	private void crc()
	{
		try
		{
			string[] files = Directory.GetFiles(Path.Combine(Application.persistentDataPath, this.saveDirectoryPath), a.kej());
			if (files.Length == 0)
			{
				Debug.Log(a.kek());
			}
			else
			{
				string text = null;
				DateTime dateTime = DateTime.MinValue;
				foreach (string text2 in files)
				{
					if (!(Path.GetExtension(text2).ToLower() != a.kdr()))
					{
						DateTime lastWriteTime = File.GetLastWriteTime(text2);
						if (lastWriteTime > dateTime)
						{
							dateTime = lastWriteTime;
							text = text2;
						}
					}
				}
				if (text != null)
				{
					string fileName = Path.GetFileName(text);
					Match match = Regex.Match(fileName, a.kct());
					int num = (match.Success ? int.Parse(match.Groups[1].Value) : 0);
					Debug.Log(string.Format(a.kel(), fileName, num));
					SaveManager saveManager = global::UnityEngine.Object.FindObjectOfType<SaveManager>();
					if (saveManager != null)
					{
						saveManager.dkr(num);
					}
					else
					{
						Debug.LogWarning(a.kem());
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.ken() + ex.Message);
		}
	}

	// Token: 0x060017AC RID: 6060 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void jum()
	{
	}

	// Token: 0x060017AD RID: 6061 RVA: 0x000C7870 File Offset: 0x000C5A70
	private void jim(int a, int b)
	{
		if (a > 0)
		{
			Debug.Log(string.Format(a.kep(), a));
			this.crc();
		}
		else
		{
			Debug.Log(a.keq());
		}
		if (b > 0)
		{
			Debug.LogWarning(string.Format(a.ker(), b));
		}
	}

	// Token: 0x060017AE RID: 6062 RVA: 0x000C78C4 File Offset: 0x000C5AC4
	private string crg(string a)
	{
		string text2;
		try
		{
			string text;
			if (fs.djk(a))
			{
				text = fs.dji(File.ReadAllBytes(a));
			}
			else
			{
				text = File.ReadAllText(a);
			}
			JToken jtoken = JObject.Parse(text)[a.kes()];
			text2 = ((jtoken != null) ? jtoken.ToString() : null);
		}
		catch (Exception ex)
		{
			Debug.LogWarning(a.ket() + Path.GetFileName(a) + a.kcz() + ex.Message);
			text2 = null;
		}
		return text2;
	}

	// Token: 0x060017AF RID: 6063 RVA: 0x000C7944 File Offset: 0x000C5B44
	[ContextMenu("测试存档迁移")]
	public void crh()
	{
		Debug.Log(a.keu());
		string text = a.kev();
		string text2 = a.kew();
		ea ea = SaveMigrationManager.cru(text, text2);
		Debug.Log(a.kex() + text + a.btz() + text2);
		Debug.Log(string.Format(a.key(), ea.kij));
		Debug.Log(string.Format(a.kez(), ea.kik));
		Debug.Log(a.kfa() + ea.kim);
		if (ea.kil != null && ea.kil.Count > 0)
		{
			Debug.Log(a.kfb() + string.Join(a.btz(), ea.kil));
		}
	}

	// Token: 0x060017B0 RID: 6064 RVA: 0x000C7A04 File Offset: 0x000C5C04
	private void crf(string a)
	{
		try
		{
			Debug.Log(a.kfc());
			bool flag = false;
			for (int i = 0; i < 3; i++)
			{
				if (File.Exists(Path.Combine(a, string.Format(a.kfd(), i))))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				Debug.Log(a.kfe());
			}
			else
			{
				int num = 0;
				string[] array = new string[]
				{
					a.kff(),
					a.kfg(),
					a.kfh()
				};
				for (int j = 0; j < array.Length; j++)
				{
					string text = Path.Combine(a, array[j]);
					string text2 = Path.Combine(a, string.Format(a.kfd(), j));
					if (File.Exists(text))
					{
						try
						{
							File.Move(text, text2);
							num++;
							Debug.Log(string.Format(a.kfi(), array[j], j));
						}
						catch (Exception ex)
						{
							Debug.LogError(a.kfj() + array[j] + a.kcz() + ex.Message);
						}
					}
				}
				if (num > 0)
				{
					Debug.Log(string.Format(a.kfk(), num));
				}
				else
				{
					Debug.Log(a.kfl());
				}
			}
		}
		catch (Exception ex2)
		{
			Debug.LogError(a.kfm() + ex2.Message);
		}
	}

	// Token: 0x060017B1 RID: 6065 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void jjg()
	{
	}

	// Token: 0x060017B2 RID: 6066 RVA: 0x000C7B84 File Offset: 0x000C5D84
	private void fbu(int a, int b)
	{
		if (a > 0)
		{
			Debug.Log(string.Format(a.kfn(), a));
			this.crc();
		}
		else
		{
			Debug.Log(a.kfo());
		}
		if (b > 0)
		{
			Debug.LogWarning(string.Format(a.kfp(), b));
		}
	}

	// Token: 0x060017B3 RID: 6067 RVA: 0x000C7BD5 File Offset: 0x000C5DD5
	private IEnumerator cqz()
	{
		yield return null;
		Debug.Log(a.kcn());
		string text = Path.Combine(Application.persistentDataPath, this.saveDirectoryPath);
		if (!Directory.Exists(text))
		{
			Debug.Log(a.kco() + text);
			yield break;
		}
		this.crf(text);
		string[] files = Directory.GetFiles(text, this.saveFilePattern);
		if (files.Length == 0)
		{
			Debug.Log(a.kcp());
			yield break;
		}
		Debug.Log(string.Format(a.kcq(), files.Length));
		int num = 0;
		int num2 = 0;
		foreach (string text2 in files)
		{
			try
			{
				if (this.enableVerboseLogging)
				{
					Debug.Log(a.kcr() + Path.GetFileName(text2));
				}
				Debug.Log(a.kcs() + text2);
				if (this.cra(text2))
				{
					string text3 = this.crg(text2);
					Match match = Regex.Match(Path.GetFileName(text2), a.kct());
					int num3 = (match.Success ? int.Parse(match.Groups[1].Value) : 0);
					if (SaveMigrationManager.crv(text2, text3, Application.version))
					{
						int num4 = num;
						num = num4 + 1;
						this.kih.Add(new SaveMigrationBootstrap.MigratedSaveInfo
						{
							originalPath = text2,
							slotIndex = num3,
							originalVersion = text3,
							targetVersion = Application.version,
							migrationTime = DateTime.Now
						});
						if (this.enableVerboseLogging)
						{
							Debug.Log(string.Concat(new string[]
							{
								a.kcu(),
								Path.GetFileName(text2),
								a.kcv(),
								text3,
								a.btz(),
								Application.version,
								a.dii()
							}));
						}
					}
					else if (this.enableVerboseLogging)
					{
						Debug.Log(a.kcw() + Path.GetFileName(text2));
					}
				}
				else if (this.enableVerboseLogging)
				{
					Debug.Log(a.kcx() + Path.GetFileName(text2));
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(a.kcy() + Path.GetFileName(text2) + a.kcz() + ex.Message);
				int num4 = num2;
				num2 = num4 + 1;
			}
			yield return null;
		}
		string[] array = null;
		Debug.Log(string.Format(a.kda(), files.Length, num, num2));
		this.crb(num, num2);
		yield break;
	}

	// Token: 0x060017B4 RID: 6068 RVA: 0x000C7BE4 File Offset: 0x000C5DE4
	public void eyj(string a)
	{
		try
		{
			string text = this.crg(a);
			if (string.IsNullOrEmpty(text))
			{
				text = a.kfq();
			}
			if (SaveMigrationManager.crv(a, text, Application.version))
			{
				Debug.Log(a.kfr() + Path.GetFileName(a));
			}
			else
			{
				Debug.LogError(a.kfs() + Path.GetFileName(a));
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.kft() + Path.GetFileName(a) + a.kfu() + ex.Message);
		}
	}

	// Token: 0x060017B5 RID: 6069 RVA: 0x000C7BD5 File Offset: 0x000C5DD5
	private IEnumerator hjy()
	{
		yield return null;
		Debug.Log(a.kcn());
		string text = Path.Combine(Application.persistentDataPath, this.saveDirectoryPath);
		if (!Directory.Exists(text))
		{
			Debug.Log(a.kco() + text);
			yield break;
		}
		this.crf(text);
		files = Directory.GetFiles(text, this.saveFilePattern);
		if (files.Length == 0)
		{
			Debug.Log(a.kcp());
			yield break;
		}
		Debug.Log(string.Format(a.kcq(), files.Length));
		num = 0;
		num2 = 0;
		array = files;
		for (i = 0; i < array.Length; i++)
		{
			string text2 = array[i];
			try
			{
				if (this.enableVerboseLogging)
				{
					Debug.Log(a.kcr() + Path.GetFileName(text2));
				}
				Debug.Log(a.kcs() + text2);
				if (this.cra(text2))
				{
					string text3 = this.crg(text2);
					Match match = Regex.Match(Path.GetFileName(text2), a.kct());
					int num3 = (match.Success ? int.Parse(match.Groups[1].Value) : 0);
					if (SaveMigrationManager.crv(text2, text3, Application.version))
					{
						int num4 = num;
						num = num4 + 1;
						this.kih.Add(new SaveMigrationBootstrap.MigratedSaveInfo
						{
							originalPath = text2,
							slotIndex = num3,
							originalVersion = text3,
							targetVersion = Application.version,
							migrationTime = DateTime.Now
						});
						if (this.enableVerboseLogging)
						{
							Debug.Log(string.Concat(new string[]
							{
								a.kcu(),
								Path.GetFileName(text2),
								a.kcv(),
								text3,
								a.btz(),
								Application.version,
								a.dii()
							}));
						}
					}
					else if (this.enableVerboseLogging)
					{
						Debug.Log(a.kcw() + Path.GetFileName(text2));
					}
				}
				else if (this.enableVerboseLogging)
				{
					Debug.Log(a.kcx() + Path.GetFileName(text2));
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(a.kcy() + Path.GetFileName(text2) + a.kcz() + ex.Message);
				int num4 = num2;
				num2 = num4 + 1;
			}
			yield return null;
		}
		array = null;
		Debug.Log(string.Format(a.kda(), files.Length, num, num2));
		this.crb(num, num2);
		yield break;
	}

	// Token: 0x060017B6 RID: 6070 RVA: 0x000C7C78 File Offset: 0x000C5E78
	private void ghl(int a, int b)
	{
		if (a > 0)
		{
			Debug.Log(string.Format(a.kfv(), a));
			this.crc();
		}
		else
		{
			Debug.Log(a.kfw());
		}
		if (b > 0)
		{
			Debug.LogWarning(string.Format(a.kfx(), b));
		}
	}

	// Token: 0x060017B7 RID: 6071 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void djg()
	{
	}

	// Token: 0x060017B8 RID: 6072 RVA: 0x000C7CCC File Offset: 0x000C5ECC
	private void gve()
	{
		try
		{
			string[] files = Directory.GetFiles(Path.Combine(Application.persistentDataPath, this.saveDirectoryPath), a.kfy());
			if (files.Length == 0)
			{
				Debug.Log(a.kfz());
			}
			else
			{
				string text = null;
				DateTime dateTime = DateTime.MinValue;
				foreach (string text2 in files)
				{
					if (!(Path.GetExtension(text2).ToLower() != a.kga()))
					{
						DateTime lastWriteTime = File.GetLastWriteTime(text2);
						if (lastWriteTime > dateTime)
						{
							dateTime = lastWriteTime;
							text = text2;
						}
					}
				}
				if (text != null)
				{
					string fileName = Path.GetFileName(text);
					Match match = Regex.Match(fileName, a.kgb());
					int num = (match.Success ? int.Parse(match.Groups[1].Value) : 0);
					Debug.Log(string.Format(a.kgc(), fileName, num));
					SaveManager saveManager = global::UnityEngine.Object.FindObjectOfType<SaveManager>();
					if (saveManager != null)
					{
						saveManager.dkr(num);
					}
					else
					{
						Debug.LogWarning(a.kgd());
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.kge() + ex.Message);
		}
	}

	// Token: 0x060017B9 RID: 6073 RVA: 0x000C7E14 File Offset: 0x000C6014
	private void dsj(string a)
	{
		try
		{
			Debug.Log(a.kgf());
			bool flag = false;
			for (int i = 0; i < 3; i++)
			{
				if (File.Exists(Path.Combine(a, string.Format(a.kgg(), i))))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				Debug.Log(a.kgh());
			}
			else
			{
				int num = 0;
				string[] array = new string[]
				{
					a.kgi(),
					a.kgj(),
					a.kgk()
				};
				for (int j = 0; j < array.Length; j++)
				{
					string text = Path.Combine(a, array[j]);
					string text2 = Path.Combine(a, string.Format(a.kgl(), j));
					if (File.Exists(text))
					{
						try
						{
							File.Move(text, text2);
							num++;
							Debug.Log(string.Format(a.kgm(), array[j], j));
						}
						catch (Exception ex)
						{
							Debug.LogError(a.kgn() + array[j] + a.kgo() + ex.Message);
						}
					}
				}
				if (num > 0)
				{
					Debug.Log(string.Format(a.kgp(), num));
				}
				else
				{
					Debug.Log(a.kgq());
				}
			}
		}
		catch (Exception ex2)
		{
			Debug.LogError(a.kgr() + ex2.Message);
		}
	}

	// Token: 0x060017BA RID: 6074 RVA: 0x000C7F94 File Offset: 0x000C6194
	private void idr(string a)
	{
		try
		{
			Debug.Log(a.kgs());
			bool flag = false;
			for (int i = 0; i < 3; i++)
			{
				if (File.Exists(Path.Combine(a, string.Format(a.kgt(), i))))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				Debug.Log(a.kgu());
			}
			else
			{
				int num = 0;
				string[] array = new string[]
				{
					a.kgv(),
					a.kgw(),
					a.kgx()
				};
				for (int j = 0; j < array.Length; j++)
				{
					string text = Path.Combine(a, array[j]);
					string text2 = Path.Combine(a, string.Format(a.kgy(), j));
					if (File.Exists(text))
					{
						try
						{
							File.Move(text, text2);
							num++;
							Debug.Log(string.Format(a.kgz(), array[j], j));
						}
						catch (Exception ex)
						{
							Debug.LogError(a.kha() + array[j] + a.khb() + ex.Message);
						}
					}
				}
				if (num > 0)
				{
					Debug.Log(string.Format(a.khc(), num));
				}
				else
				{
					Debug.Log(a.khd());
				}
			}
		}
		catch (Exception ex2)
		{
			Debug.LogError(a.khe() + ex2.Message);
		}
	}

	// Token: 0x060017BB RID: 6075 RVA: 0x000C8114 File Offset: 0x000C6314
	private void lqb()
	{
		try
		{
			string[] files = Directory.GetFiles(Path.Combine(Application.persistentDataPath, this.saveDirectoryPath), a.khf());
			if (files.Length == 0)
			{
				Debug.Log(a.khg());
			}
			else
			{
				string text = null;
				DateTime dateTime = DateTime.MinValue;
				foreach (string text2 in files)
				{
					if (!(Path.GetExtension(text2).ToLower() != a.khh()))
					{
						DateTime lastWriteTime = File.GetLastWriteTime(text2);
						if (lastWriteTime > dateTime)
						{
							dateTime = lastWriteTime;
							text = text2;
						}
					}
				}
				if (text != null)
				{
					string fileName = Path.GetFileName(text);
					Match match = Regex.Match(fileName, a.khi());
					int num = (match.Success ? int.Parse(match.Groups[1].Value) : 0);
					Debug.Log(string.Format(a.khj(), fileName, num));
					SaveManager saveManager = global::UnityEngine.Object.FindObjectOfType<SaveManager>();
					if (saveManager != null)
					{
						saveManager.dkr(num);
					}
					else
					{
						Debug.LogWarning(a.khk());
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.khl() + ex.Message);
		}
	}

	// Token: 0x060017BC RID: 6076 RVA: 0x000C825C File Offset: 0x000C645C
	public void crd()
	{
		if (!base.gameObject.activeInHierarchy)
		{
			Debug.LogError(a.khm());
			return;
		}
		base.StartCoroutine(this.cqz());
	}

	// Token: 0x060017BD RID: 6077 RVA: 0x000C8284 File Offset: 0x000C6484
	public void jqd(string a)
	{
		try
		{
			string text = this.crg(a);
			if (string.IsNullOrEmpty(text))
			{
				text = a.khn();
			}
			if (SaveMigrationManager.crv(a, text, Application.version))
			{
				Debug.Log(a.kho() + Path.GetFileName(a));
			}
			else
			{
				Debug.LogError(a.khp() + Path.GetFileName(a));
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.khq() + Path.GetFileName(a) + a.khr() + ex.Message);
		}
	}

	// Token: 0x060017BE RID: 6078 RVA: 0x000C8318 File Offset: 0x000C6518
	private void jzb(int a, int b)
	{
		if (a > 0)
		{
			Debug.Log(string.Format(a.khs(), a));
			this.crc();
		}
		else
		{
			Debug.Log(a.kht());
		}
		if (b > 0)
		{
			Debug.LogWarning(string.Format(a.khu(), b));
		}
	}

	// Token: 0x060017BF RID: 6079 RVA: 0x000C836C File Offset: 0x000C656C
	private void iyl(string a)
	{
		try
		{
			Debug.Log(a.khv());
			bool flag = false;
			for (int i = 0; i < 3; i++)
			{
				if (File.Exists(Path.Combine(a, string.Format(a.khw(), i))))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				Debug.Log(a.khx());
			}
			else
			{
				int num = 0;
				string[] array = new string[]
				{
					a.khy(),
					a.khz(),
					a.kia()
				};
				for (int j = 0; j < array.Length; j++)
				{
					string text = Path.Combine(a, array[j]);
					string text2 = Path.Combine(a, string.Format(a.kib(), j));
					if (File.Exists(text))
					{
						try
						{
							File.Move(text, text2);
							num++;
							Debug.Log(string.Format(a.kic(), array[j], j));
						}
						catch (Exception ex)
						{
							Debug.LogError(a.kid() + array[j] + a.kie() + ex.Message);
						}
					}
				}
				if (num > 0)
				{
					Debug.Log(string.Format(a.kif(), num));
				}
				else
				{
					Debug.Log(a.kig());
				}
			}
		}
		catch (Exception ex2)
		{
			Debug.LogError(a.kih() + ex2.Message);
		}
	}

	// Token: 0x060017C0 RID: 6080 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void fzv()
	{
	}

	// Token: 0x060017C1 RID: 6081 RVA: 0x000C84EC File Offset: 0x000C66EC
	public void cre(string a)
	{
		try
		{
			string text = this.crg(a);
			if (string.IsNullOrEmpty(text))
			{
				text = a.kev();
			}
			if (SaveMigrationManager.crv(a, text, Application.version))
			{
				Debug.Log(a.kii() + Path.GetFileName(a));
			}
			else
			{
				Debug.LogError(a.kij() + Path.GetFileName(a));
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.kik() + Path.GetFileName(a) + a.kcz() + ex.Message);
		}
	}

	// Token: 0x060017C2 RID: 6082 RVA: 0x000C8580 File Offset: 0x000C6780
	public void kor(string a)
	{
		try
		{
			string text = this.crg(a);
			if (string.IsNullOrEmpty(text))
			{
				text = a.kil();
			}
			if (SaveMigrationManager.crv(a, text, Application.version))
			{
				Debug.Log(a.kim() + Path.GetFileName(a));
			}
			else
			{
				Debug.LogError(a.kin() + Path.GetFileName(a));
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.kio() + Path.GetFileName(a) + a.kip() + ex.Message);
		}
	}

	// Token: 0x0400071D RID: 1821
	[Header("迁移设置")]
	[Tooltip("是否在启动时自动执行迁移")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool autoMigrateOnStart = true;

	// Token: 0x0400071E RID: 1822
	[Tooltip("存档文件目录路径（相对于persistentDataPath）")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string saveDirectoryPath = a.keo();

	// Token: 0x0400071F RID: 1823
	[Tooltip("存档文件搜索模式")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string saveFilePattern = a.kej();

	// Token: 0x04000720 RID: 1824
	[Header("调试选项")]
	[Tooltip("是否显示详细日志")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool enableVerboseLogging = true;

	// Token: 0x04000721 RID: 1825
	private List<SaveMigrationBootstrap.MigratedSaveInfo> kih = new List<SaveMigrationBootstrap.MigratedSaveInfo>();

	// Token: 0x02000131 RID: 305
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	[Serializable]
	public class MigratedSaveInfo
	{
		// Token: 0x04000722 RID: 1826
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string originalPath;

		// Token: 0x04000723 RID: 1827
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int slotIndex;

		// Token: 0x04000724 RID: 1828
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string originalVersion;

		// Token: 0x04000725 RID: 1829
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string targetVersion;

		// Token: 0x04000726 RID: 1830
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public DateTime migrationTime;
	}
}
