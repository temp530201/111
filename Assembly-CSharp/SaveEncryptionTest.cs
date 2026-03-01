using System;
using System.Text;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000190 RID: 400
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class SaveEncryptionTest : MonoBehaviour
{
	// Token: 0x06001F2F RID: 7983 RVA: 0x000FE4F0 File Offset: 0x000FC6F0
	[ContextMenu("测试SaveManager集成")]
	public void chr()
	{
		Debug.Log(a.npv());
		SaveManager saveManager = global::UnityEngine.Object.FindObjectOfType<SaveManager>();
		if (saveManager == null)
		{
			Debug.LogWarning(a.npw());
			return;
		}
		bool[] array = saveManager.dly();
		Debug.Log(a.npx() + string.Join<bool>(a.npy(), array) + a.npz());
		Debug.Log(a.nqa());
	}

	// Token: 0x06001F30 RID: 7984 RVA: 0x000FE554 File Offset: 0x000FC754
	[ContextMenu("升级现有存档到加密格式")]
	public void jz()
	{
		SaveManager saveManager = global::UnityEngine.Object.FindObjectOfType<SaveManager>();
		if (saveManager == null)
		{
			Debug.LogError(a.nqb());
			return;
		}
		Debug.Log(a.nqc());
		int num = saveManager.dlw();
		Debug.Log(string.Format(a.nqd(), num));
	}

	// Token: 0x06001F31 RID: 7985 RVA: 0x000FE5A4 File Offset: 0x000FC7A4
	[ContextMenu("测试性能")]
	public void djt()
	{
		Debug.Log(a.nqe());
		string text = this.djv();
		DateTime dateTime = DateTime.Now;
		byte[] array = fs.djh(text);
		TimeSpan timeSpan = DateTime.Now - dateTime;
		dateTime = DateTime.Now;
		fs.dji(array);
		TimeSpan timeSpan2 = DateTime.Now - dateTime;
		Debug.Log(string.Format(a.nqf(), text.Length));
		Debug.Log(string.Format(a.nqg(), timeSpan.TotalMilliseconds));
		Debug.Log(string.Format(a.nqh(), timeSpan2.TotalMilliseconds));
		Debug.Log(string.Format(a.nqi(), (float)array.Length / (float)text.Length));
		if (timeSpan.TotalMilliseconds > 100.0 || timeSpan2.TotalMilliseconds > 100.0)
		{
			Debug.LogWarning(a.nqj());
			return;
		}
		Debug.Log(a.nqk());
	}

	// Token: 0x06001F32 RID: 7986 RVA: 0x000FE6A0 File Offset: 0x000FC8A0
	[ContextMenu("测试基本加密解密")]
	public void ixg()
	{
		Debug.Log(a.nql());
		string text = a.nqm();
		byte[] array = fs.djh(text);
		Debug.Log(string.Format(a.nqn(), text.Length));
		Debug.Log(string.Format(a.nqo(), array.Length));
		string text2 = fs.dji(array);
		if (text == text2)
		{
			Debug.Log(a.nqp());
			return;
		}
		throw new Exception(a.nqq());
	}

	// Token: 0x06001F33 RID: 7987 RVA: 0x000FE71C File Offset: 0x000FC91C
	[ContextMenu("测试文件格式检测")]
	public void djr()
	{
		Debug.Log(a.nqr());
		string text = a.nqs();
		byte[] array = fs.djh(text);
		byte[] bytes = Encoding.UTF8.GetBytes(text);
		if (!fs.djj(array))
		{
			throw new Exception(a.nqu());
		}
		Debug.Log(a.nqt());
		if (!fs.djj(bytes))
		{
			Debug.Log(a.nqv());
			return;
		}
		throw new Exception(a.nqw());
	}

	// Token: 0x06001F34 RID: 7988 RVA: 0x000FE788 File Offset: 0x000FC988
	[ContextMenu("测试基本加密解密")]
	public void djq()
	{
		Debug.Log(a.nqx());
		string text = a.nqy();
		byte[] array = fs.djh(text);
		Debug.Log(string.Format(a.nqz(), text.Length));
		Debug.Log(string.Format(a.nra(), array.Length));
		string text2 = fs.dji(array);
		if (text == text2)
		{
			Debug.Log(a.nrb());
			return;
		}
		throw new Exception(a.nrc());
	}

	// Token: 0x06001F35 RID: 7989 RVA: 0x000FE804 File Offset: 0x000FCA04
	private string djv()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(a.nrd());
		stringBuilder.AppendLine(a.nre());
		stringBuilder.AppendLine(a.nrf());
		stringBuilder.AppendLine(a.nrg());
		stringBuilder.AppendLine(a.nrh());
		stringBuilder.AppendLine(a.nri());
		stringBuilder.AppendLine(a.nrj());
		for (int i = 0; i < 50; i++)
		{
			stringBuilder.AppendLine(a.nrk());
			stringBuilder.AppendLine(string.Format(a.nrl(), i));
			stringBuilder.AppendLine(string.Format(a.nrm(), global::UnityEngine.Random.Range(1, 10)));
			stringBuilder.AppendLine(string.Format(a.nrn(), global::UnityEngine.Random.Range(-10, 10), global::UnityEngine.Random.Range(-10, 10)));
			stringBuilder.AppendLine((i < 49) ? a.nrp() : a.nro());
		}
		stringBuilder.AppendLine(a.nrq());
		stringBuilder.AppendLine(a.nrr());
		stringBuilder.AppendLine(a.nrs());
		stringBuilder.AppendLine(a.nrt());
		return stringBuilder.ToString();
	}

	// Token: 0x06001F36 RID: 7990 RVA: 0x000FE93A File Offset: 0x000FCB3A
	private void mcg()
	{
		if (this.autoRunTests)
		{
			this.djp();
		}
	}

	// Token: 0x06001F37 RID: 7991 RVA: 0x000FE94C File Offset: 0x000FCB4C
	[ContextMenu("测试文件格式检测")]
	public void kiv()
	{
		Debug.Log(a.nru());
		string text = a.nrv();
		byte[] array = fs.djh(text);
		byte[] bytes = Encoding.UTF8.GetBytes(text);
		if (!fs.djj(array))
		{
			throw new Exception(a.nrx());
		}
		Debug.Log(a.nrw());
		if (!fs.djj(bytes))
		{
			Debug.Log(a.nry());
			return;
		}
		throw new Exception(a.nrz());
	}

	// Token: 0x06001F38 RID: 7992 RVA: 0x000FE9B8 File Offset: 0x000FCBB8
	[ContextMenu("测试基本加密解密")]
	public void kaa()
	{
		Debug.Log(a.nsa());
		string text = a.nsb();
		byte[] array = fs.djh(text);
		Debug.Log(string.Format(a.nsc(), text.Length));
		Debug.Log(string.Format(a.nsd(), array.Length));
		string text2 = fs.dji(array);
		if (text == text2)
		{
			Debug.Log(a.nse());
			return;
		}
		throw new Exception(a.nsf());
	}

	// Token: 0x06001F39 RID: 7993 RVA: 0x000FEA34 File Offset: 0x000FCC34
	[ContextMenu("测试SaveManager集成")]
	public void cmk()
	{
		Debug.Log(a.nsg());
		SaveManager saveManager = global::UnityEngine.Object.FindObjectOfType<SaveManager>();
		if (saveManager == null)
		{
			Debug.LogWarning(a.nsh());
			return;
		}
		bool[] array = saveManager.dly();
		Debug.Log(a.nsi() + string.Join<bool>(a.nsj(), array) + a.nsk());
		Debug.Log(a.nsl());
	}

	// Token: 0x06001F3A RID: 7994 RVA: 0x000FEA98 File Offset: 0x000FCC98
	[ContextMenu("升级现有存档到加密格式")]
	public void ndh()
	{
		SaveManager saveManager = global::UnityEngine.Object.FindObjectOfType<SaveManager>();
		if (saveManager == null)
		{
			Debug.LogError(a.nsm());
			return;
		}
		Debug.Log(a.nsn());
		int num = saveManager.dlw();
		Debug.Log(string.Format(a.nso(), num));
	}

	// Token: 0x06001F3B RID: 7995 RVA: 0x000FEAE8 File Offset: 0x000FCCE8
	[ContextMenu("运行所有测试")]
	public void djp()
	{
		Debug.Log(a.nsp());
		try
		{
			this.djq();
			this.djr();
			this.djs();
			this.djt();
			this.dju();
			Debug.Log(a.nsq());
		}
		catch (Exception ex)
		{
			Debug.LogError(a.nsr() + ex.Message + a.nss());
			Debug.LogError(ex.StackTrace);
		}
	}

	// Token: 0x06001F3C RID: 7996 RVA: 0x000FE93A File Offset: 0x000FCB3A
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		if (this.autoRunTests)
		{
			this.djp();
		}
	}

	// Token: 0x06001F3D RID: 7997 RVA: 0x000FEB64 File Offset: 0x000FCD64
	[ContextMenu("测试性能")]
	public void fjc()
	{
		Debug.Log(a.nst());
		string text = this.djv();
		DateTime dateTime = DateTime.Now;
		byte[] array = fs.djh(text);
		TimeSpan timeSpan = DateTime.Now - dateTime;
		dateTime = DateTime.Now;
		fs.dji(array);
		TimeSpan timeSpan2 = DateTime.Now - dateTime;
		Debug.Log(string.Format(a.nsu(), text.Length));
		Debug.Log(string.Format(a.nsv(), timeSpan.TotalMilliseconds));
		Debug.Log(string.Format(a.nsw(), timeSpan2.TotalMilliseconds));
		Debug.Log(string.Format(a.nsx(), (float)array.Length / (float)text.Length));
		if (timeSpan.TotalMilliseconds > 2722.0 || timeSpan2.TotalMilliseconds > 3500.0)
		{
			Debug.LogWarning(a.nsy());
			return;
		}
		Debug.Log(a.nsz());
	}

	// Token: 0x06001F3E RID: 7998 RVA: 0x000FEC60 File Offset: 0x000FCE60
	[ContextMenu("测试文件格式检测")]
	public void dtw()
	{
		Debug.Log(a.nta());
		string text = a.ntb();
		byte[] array = fs.djh(text);
		byte[] bytes = Encoding.UTF8.GetBytes(text);
		if (!fs.djj(array))
		{
			throw new Exception(a.ntd());
		}
		Debug.Log(a.ntc());
		if (!fs.djj(bytes))
		{
			Debug.Log(a.nte());
			return;
		}
		throw new Exception(a.ntf());
	}

	// Token: 0x06001F3F RID: 7999 RVA: 0x000FECCC File Offset: 0x000FCECC
	[ContextMenu("升级现有存档到加密格式")]
	public void fel()
	{
		SaveManager saveManager = global::UnityEngine.Object.FindObjectOfType<SaveManager>();
		if (saveManager == null)
		{
			Debug.LogError(a.ntg());
			return;
		}
		Debug.Log(a.nth());
		int num = saveManager.dlw();
		Debug.Log(string.Format(a.nti(), num));
	}

	// Token: 0x06001F40 RID: 8000 RVA: 0x000FED1C File Offset: 0x000FCF1C
	[ContextMenu("测试文件格式检测")]
	public void ngv()
	{
		Debug.Log(a.ntj());
		string text = a.ntk();
		byte[] array = fs.djh(text);
		byte[] bytes = Encoding.UTF8.GetBytes(text);
		if (!fs.djj(array))
		{
			throw new Exception(a.ntm());
		}
		Debug.Log(a.ntl());
		if (!fs.djj(bytes))
		{
			Debug.Log(a.ntn());
			return;
		}
		throw new Exception(a.nto());
	}

	// Token: 0x06001F41 RID: 8001 RVA: 0x000FED88 File Offset: 0x000FCF88
	[ContextMenu("测试文件格式检测")]
	public void gyc()
	{
		Debug.Log(a.ntp());
		string text = a.ntq();
		byte[] array = fs.djh(text);
		byte[] bytes = Encoding.UTF8.GetBytes(text);
		if (!fs.djj(array))
		{
			throw new Exception(a.nts());
		}
		Debug.Log(a.ntr());
		if (!fs.djj(bytes))
		{
			Debug.Log(a.ntt());
			return;
		}
		throw new Exception(a.ntu());
	}

	// Token: 0x06001F42 RID: 8002 RVA: 0x000FEDF4 File Offset: 0x000FCFF4
	[ContextMenu("测试数据完整性")]
	public void djs()
	{
		Debug.Log(a.ntv());
		byte[] array = fs.djh(a.ntw());
		byte[] array2 = new byte[array.Length];
		Array.Copy(array, array2, array.Length);
		byte[] array3 = array2;
		int num = array2.Length - 1;
		array3[num] ^= byte.MaxValue;
		try
		{
			fs.dji(array2);
			throw new Exception(a.ntx());
		}
		catch (Exception ex)
		{
			if (!ex.Message.Contains(a.nty()))
			{
				throw new Exception(a.nua() + ex.Message);
			}
			Debug.Log(a.ntz());
		}
	}

	// Token: 0x06001F43 RID: 8003 RVA: 0x000FEE98 File Offset: 0x000FD098
	[ContextMenu("测试性能")]
	public void onf()
	{
		Debug.Log(a.nub());
		string text = this.djv();
		DateTime dateTime = DateTime.Now;
		byte[] array = fs.djh(text);
		TimeSpan timeSpan = DateTime.Now - dateTime;
		dateTime = DateTime.Now;
		fs.dji(array);
		TimeSpan timeSpan2 = DateTime.Now - dateTime;
		Debug.Log(string.Format(a.nuc(), text.Length));
		Debug.Log(string.Format(a.nud(), timeSpan.TotalMilliseconds));
		Debug.Log(string.Format(a.nue(), timeSpan2.TotalMilliseconds));
		Debug.Log(string.Format(a.nuf(), (float)array.Length / (float)text.Length));
		if (timeSpan.TotalMilliseconds > -4234.0 || timeSpan2.TotalMilliseconds > 5902.0)
		{
			Debug.LogWarning(a.nug());
			return;
		}
		Debug.Log(a.nuh());
	}

	// Token: 0x06001F44 RID: 8004 RVA: 0x000FEF94 File Offset: 0x000FD194
	[ContextMenu("测试性能")]
	public void bav()
	{
		Debug.Log(a.nui());
		string text = this.djv();
		DateTime dateTime = DateTime.Now;
		byte[] array = fs.djh(text);
		TimeSpan timeSpan = DateTime.Now - dateTime;
		dateTime = DateTime.Now;
		fs.dji(array);
		TimeSpan timeSpan2 = DateTime.Now - dateTime;
		Debug.Log(string.Format(a.nuj(), text.Length));
		Debug.Log(string.Format(a.nuk(), timeSpan.TotalMilliseconds));
		Debug.Log(string.Format(a.nul(), timeSpan2.TotalMilliseconds));
		Debug.Log(string.Format(a.num(), (float)array.Length / (float)text.Length));
		if (timeSpan.TotalMilliseconds > 6708.0 || timeSpan2.TotalMilliseconds > -549.0)
		{
			Debug.LogWarning(a.nun());
			return;
		}
		Debug.Log(a.nuo());
	}

	// Token: 0x06001F45 RID: 8005 RVA: 0x000FF090 File Offset: 0x000FD290
	[ContextMenu("升级现有存档到加密格式")]
	public void djw()
	{
		SaveManager saveManager = global::UnityEngine.Object.FindObjectOfType<SaveManager>();
		if (saveManager == null)
		{
			Debug.LogError(a.nup());
			return;
		}
		Debug.Log(a.nuq());
		int num = saveManager.dlw();
		Debug.Log(string.Format(a.nur(), num));
	}

	// Token: 0x06001F46 RID: 8006 RVA: 0x000FE93A File Offset: 0x000FCB3A
	private void mlp()
	{
		if (this.autoRunTests)
		{
			this.djp();
		}
	}

	// Token: 0x06001F47 RID: 8007 RVA: 0x000FF0E0 File Offset: 0x000FD2E0
	[ContextMenu("测试SaveManager集成")]
	public void kqc()
	{
		Debug.Log(a.nus());
		SaveManager saveManager = global::UnityEngine.Object.FindObjectOfType<SaveManager>();
		if (saveManager == null)
		{
			Debug.LogWarning(a.nut());
			return;
		}
		bool[] array = saveManager.dly();
		Debug.Log(a.nuu() + string.Join<bool>(a.nuv(), array) + a.nuw());
		Debug.Log(a.nux());
	}

	// Token: 0x06001F48 RID: 8008 RVA: 0x000FF144 File Offset: 0x000FD344
	[ContextMenu("测试SaveManager集成")]
	public void dju()
	{
		Debug.Log(a.nuy());
		SaveManager saveManager = global::UnityEngine.Object.FindObjectOfType<SaveManager>();
		if (saveManager == null)
		{
			Debug.LogWarning(a.nuz());
			return;
		}
		bool[] array = saveManager.dly();
		Debug.Log(a.nva() + string.Join<bool>(a.nvb(), array) + a.nvc());
		Debug.Log(a.nvd());
	}

	// Token: 0x06001F49 RID: 8009 RVA: 0x000FF1A8 File Offset: 0x000FD3A8
	[ContextMenu("升级现有存档到加密格式")]
	public void mic()
	{
		SaveManager saveManager = global::UnityEngine.Object.FindObjectOfType<SaveManager>();
		if (saveManager == null)
		{
			Debug.LogError(a.nve());
			return;
		}
		Debug.Log(a.nvf());
		int num = saveManager.dlw();
		Debug.Log(string.Format(a.nvg(), num));
	}

	// Token: 0x06001F4B RID: 8011 RVA: 0x000FF204 File Offset: 0x000FD404
	[ContextMenu("测试性能")]
	public void max()
	{
		Debug.Log(a.nvh());
		string text = this.djv();
		DateTime dateTime = DateTime.Now;
		byte[] array = fs.djh(text);
		TimeSpan timeSpan = DateTime.Now - dateTime;
		dateTime = DateTime.Now;
		fs.dji(array);
		TimeSpan timeSpan2 = DateTime.Now - dateTime;
		Debug.Log(string.Format(a.nvi(), text.Length));
		Debug.Log(string.Format(a.nvj(), timeSpan.TotalMilliseconds));
		Debug.Log(string.Format(a.nvk(), timeSpan2.TotalMilliseconds));
		Debug.Log(string.Format(a.nvl(), (float)array.Length / (float)text.Length));
		if (timeSpan.TotalMilliseconds > -1121.0 || timeSpan2.TotalMilliseconds > -3009.0)
		{
			Debug.LogWarning(a.nvm());
			return;
		}
		Debug.Log(a.nvn());
	}

	// Token: 0x04000956 RID: 2390
	[Header("测试设置")]
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	private bool autoRunTests;

	// Token: 0x04000957 RID: 2391
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	private bool detailedLogs = true;
}
