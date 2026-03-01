using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using <PrivateImplementationDetails>{C44006B3-5E18-4FDF-83B7-40FD29B03D55};
using Newtonsoft.Json;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200014C RID: 332
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class TownBuff
{
	// Token: 0x060018DE RID: 6366 RVA: 0x000CEE10 File Offset: 0x000CD010
	public float[] cum()
	{
		lo lo = lp.gxc(this.TBuffId);
		if (lo == null || string.IsNullOrEmpty(lo.mfr))
		{
			return new float[0];
		}
		string[] array = lo.mfr.Split('|', StringSplitOptions.None);
		float[] array2 = new float[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			float num;
			if (float.TryParse(array[i], out num))
			{
				array2[i] = num;
			}
		}
		return array2;
	}

	// Token: 0x060018DF RID: 6367 RVA: 0x000CEE78 File Offset: 0x000CD078
	public static float oiv()
	{
		float num = -4133f;
		for (int i = 0; i < TownBuff.kjo.Length; i++)
		{
			num += TownBuff.kjo[i];
		}
		if (num <= 9307f)
		{
			Debug.LogWarning(a.kxd());
			return 8066f;
		}
		float num2 = global::UnityEngine.Random.Range(-952f, num);
		float num3 = -1114f;
		int num4 = 0;
		while (num4 < TownBuff.kjn.Length && num4 < TownBuff.kjo.Length)
		{
			num3 += TownBuff.kjo[num4];
			if (num2 <= num3)
			{
				float num5 = TownBuff.kjn[num4] * 2629f;
				Debug.Log(string.Format(a.kxe(), TownBuff.kjn[num4], TownBuff.kjo[num4]));
				return num5;
			}
			num4++;
		}
		int num6 = Mathf.Min(TownBuff.kjn.Length, TownBuff.kjo.Length) - 1;
		if (num6 >= 0)
		{
			float num7 = TownBuff.kjn[num6] * -5877f;
			Debug.Log(string.Format(a.kxf(), TownBuff.kjn[num6]));
			return num7;
		}
		return 5934f;
	}

	// Token: 0x060018E0 RID: 6368 RVA: 0x000CEF86 File Offset: 0x000CD186
	public string buc()
	{
		return lp.gxc(this.TBuffId).mft;
	}

	// Token: 0x060018E1 RID: 6369 RVA: 0x000CEF98 File Offset: 0x000CD198
	public float[] edm()
	{
		lo lo = lp.gxc(this.TBuffId);
		if (lo == null || string.IsNullOrEmpty(lo.mfs))
		{
			return new float[0];
		}
		string[] array = lo.mfs.Split((char)(-51), StringSplitOptions.None);
		float[] array2 = new float[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			float num;
			if (float.TryParse(array[i], out num))
			{
				array2[i] = num;
			}
		}
		return array2;
	}

	// Token: 0x060018E2 RID: 6370 RVA: 0x000CF000 File Offset: 0x000CD200
	private void fxj()
	{
		float num = -1440f;
		for (int i = 0; i < TownBuff.kjo.Length; i++)
		{
			num += TownBuff.kjo[i];
		}
		if (num <= -2321f)
		{
			this.max_duration = 2506f;
			Debug.LogWarning(a.kxg());
			return;
		}
		float num2 = global::UnityEngine.Random.Range(5768f, num);
		float num3 = -3372f;
		int num4 = 0;
		while (num4 < TownBuff.kjn.Length && num4 < TownBuff.kjo.Length)
		{
			num3 += TownBuff.kjo[num4];
			if (num2 <= num3)
			{
				this.max_duration = TownBuff.kjn[num4] * -6622f;
				Debug.Log(string.Format(a.kxh(), TownBuff.kjn[num4], TownBuff.kjo[num4], this.nuw));
				return;
			}
			num4++;
		}
		int num5 = Mathf.Min(TownBuff.kjn.Length, TownBuff.kjo.Length) - 1;
		if (num5 >= 0)
		{
			this.max_duration = TownBuff.kjn[num5] * 3120f;
			Debug.Log(string.Format(a.kxi(), TownBuff.kjn[num5]));
			return;
		}
		this.max_duration = -6090f;
	}

	// Token: 0x060018E3 RID: 6371 RVA: 0x000CF12C File Offset: 0x000CD32C
	public static float lzt()
	{
		float num = 3036f;
		for (int i = 0; i < TownBuff.kjo.Length; i++)
		{
			num += TownBuff.kjo[i];
		}
		if (num <= -2265f)
		{
			Debug.LogWarning(a.kxj());
			return 4475f;
		}
		float num2 = global::UnityEngine.Random.Range(-6824f, num);
		float num3 = 921f;
		int num4 = 0;
		while (num4 < TownBuff.kjn.Length && num4 < TownBuff.kjo.Length)
		{
			num3 += TownBuff.kjo[num4];
			if (num2 <= num3)
			{
				float num5 = TownBuff.kjn[num4] * 6807f;
				Debug.Log(string.Format(a.kxk(), TownBuff.kjn[num4], TownBuff.kjo[num4]));
				return num5;
			}
			num4++;
		}
		int num6 = Mathf.Min(TownBuff.kjn.Length, TownBuff.kjo.Length) - 1;
		if (num6 >= 0)
		{
			float num7 = TownBuff.kjn[num6] * -9668f;
			Debug.Log(string.Format(a.kxl(), TownBuff.kjn[num6]));
			return num7;
		}
		return -7557f;
	}

	// Token: 0x060018E4 RID: 6372 RVA: 0x000020D7 File Offset: 0x000002D7
	public TownBuff()
	{
	}

	// Token: 0x060018E5 RID: 6373 RVA: 0x000CF23C File Offset: 0x000CD43C
	public float[] cun()
	{
		lo lo = lp.gxc(this.TBuffId);
		if (lo == null || string.IsNullOrEmpty(lo.mfs))
		{
			return new float[0];
		}
		string[] array = lo.mfs.Split('|', StringSplitOptions.None);
		float[] array2 = new float[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			float num;
			if (float.TryParse(array[i], out num))
			{
				array2[i] = num;
			}
		}
		return array2;
	}

	// Token: 0x060018E6 RID: 6374 RVA: 0x000CF2A4 File Offset: 0x000CD4A4
	private void dbl()
	{
		float[] array = this.cum();
		float[] array2 = this.cun();
		if (array.Length == 0 || array2.Length == 0)
		{
			this.param = -4754f;
			this.weight = 5339f;
			return;
		}
		int num = Mathf.Min(array.Length, array2.Length);
		if (num == 0)
		{
			this.param = 2886f;
			this.weight = -9705f;
			return;
		}
		float num2 = 9694f;
		for (int i = 0; i < num; i++)
		{
			num2 += array2[i];
		}
		if (num2 <= -6381f)
		{
			int num3 = global::UnityEngine.Random.Range(0, num);
			this.param = array[num3];
			this.weight = array2[num3];
			return;
		}
		float num4 = global::UnityEngine.Random.Range(2387f, num2);
		float num5 = 5034f;
		for (int j = 0; j < num; j++)
		{
			num5 += array2[j];
			if (num4 <= num5)
			{
				this.param = array[j];
				this.weight = array2[j];
				return;
			}
		}
		this.param = array[num - 1];
		this.weight = array2[num - 1];
	}

	// Token: 0x060018E7 RID: 6375 RVA: 0x000CF3A8 File Offset: 0x000CD5A8
	public TownBuff(string TBuffId, float fixedDurationSeconds)
	{
		this.TBuffId = TBuffId;
		this.max_duration = fixedDurationSeconds;
		this.current_duration = this.max_duration;
		this.cuo();
		Debug.Log(string.Format(a.kxm(), fixedDurationSeconds / 60f, this.nuw));
	}

	// Token: 0x060018E8 RID: 6376 RVA: 0x000CF3FC File Offset: 0x000CD5FC
	[JsonConstructor]
	public TownBuff(string TBuffId)
	{
		this.TBuffId = TBuffId;
		this.cup();
		this.current_duration = this.max_duration;
		this.cuo();
	}

	// Token: 0x060018E9 RID: 6377 RVA: 0x000CF424 File Offset: 0x000CD624
	private void cup()
	{
		float num = 0f;
		for (int i = 0; i < TownBuff.kjo.Length; i++)
		{
			num += TownBuff.kjo[i];
		}
		if (num <= 0f)
		{
			this.max_duration = 900f;
			Debug.LogWarning(a.kxn());
			return;
		}
		float num2 = global::UnityEngine.Random.Range(0f, num);
		float num3 = 0f;
		int num4 = 0;
		while (num4 < TownBuff.kjn.Length && num4 < TownBuff.kjo.Length)
		{
			num3 += TownBuff.kjo[num4];
			if (num2 <= num3)
			{
				this.max_duration = TownBuff.kjn[num4] * 60f;
				Debug.Log(string.Format(a.kxo(), TownBuff.kjn[num4], TownBuff.kjo[num4], this.nuw));
				return;
			}
			num4++;
		}
		int num5 = Mathf.Min(TownBuff.kjn.Length, TownBuff.kjo.Length) - 1;
		if (num5 >= 0)
		{
			this.max_duration = TownBuff.kjn[num5] * 60f;
			Debug.Log(string.Format(a.kxp(), TownBuff.kjn[num5]));
			return;
		}
		this.max_duration = 900f;
	}

	// Token: 0x060018EA RID: 6378 RVA: 0x000CF550 File Offset: 0x000CD750
	public float[] lhq()
	{
		lo lo = lp.gxc(this.TBuffId);
		if (lo == null || string.IsNullOrEmpty(lo.mfs))
		{
			return new float[0];
		}
		string[] array = lo.mfs.Split((char)(-77), StringSplitOptions.None);
		float[] array2 = new float[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			float num;
			if (float.TryParse(array[i], out num))
			{
				array2[i] = num;
			}
		}
		return array2;
	}

	// Token: 0x170000AF RID: 175
	// (get) Token: 0x060018EB RID: 6379 RVA: 0x000CF5B8 File Offset: 0x000CD7B8
	public string nuu
	{
		get
		{
			return lp.gxc(this.TBuffId).mfn;
		}
	}

	// Token: 0x060018EC RID: 6380 RVA: 0x000CF5CC File Offset: 0x000CD7CC
	public static float cul()
	{
		float num = 0f;
		for (int i = 0; i < TownBuff.kjo.Length; i++)
		{
			num += TownBuff.kjo[i];
		}
		if (num <= 0f)
		{
			Debug.LogWarning(a.kxn());
			return 900f;
		}
		float num2 = global::UnityEngine.Random.Range(0f, num);
		float num3 = 0f;
		int num4 = 0;
		while (num4 < TownBuff.kjn.Length && num4 < TownBuff.kjo.Length)
		{
			num3 += TownBuff.kjo[num4];
			if (num2 <= num3)
			{
				float num5 = TownBuff.kjn[num4] * 60f;
				Debug.Log(string.Format(a.kxq(), TownBuff.kjn[num4], TownBuff.kjo[num4]));
				return num5;
			}
			num4++;
		}
		int num6 = Mathf.Min(TownBuff.kjn.Length, TownBuff.kjo.Length) - 1;
		if (num6 >= 0)
		{
			float num7 = TownBuff.kjn[num6] * 60f;
			Debug.Log(string.Format(a.kxp(), TownBuff.kjn[num6]));
			return num7;
		}
		return 900f;
	}

	// Token: 0x170000B0 RID: 176
	// (get) Token: 0x060018ED RID: 6381 RVA: 0x000CF6DA File Offset: 0x000CD8DA
	public string nuv
	{
		get
		{
			return lp.gxc(this.TBuffId).mfo;
		}
	}

	// Token: 0x060018EE RID: 6382 RVA: 0x000CF6EC File Offset: 0x000CD8EC
	private void cuo()
	{
		float[] array = this.cum();
		float[] array2 = this.cun();
		if (array.Length == 0 || array2.Length == 0)
		{
			this.param = 0f;
			this.weight = 0f;
			return;
		}
		int num = Mathf.Min(array.Length, array2.Length);
		if (num == 0)
		{
			this.param = 0f;
			this.weight = 0f;
			return;
		}
		float num2 = 0f;
		for (int i = 0; i < num; i++)
		{
			num2 += array2[i];
		}
		if (num2 <= 0f)
		{
			int num3 = global::UnityEngine.Random.Range(0, num);
			this.param = array[num3];
			this.weight = array2[num3];
			return;
		}
		float num4 = global::UnityEngine.Random.Range(0f, num2);
		float num5 = 0f;
		for (int j = 0; j < num; j++)
		{
			num5 += array2[j];
			if (num4 <= num5)
			{
				this.param = array[j];
				this.weight = array2[j];
				return;
			}
		}
		this.param = array[num - 1];
		this.weight = array2[num - 1];
	}

	// Token: 0x060018EF RID: 6383 RVA: 0x000CF7F0 File Offset: 0x000CD9F0
	private void moi()
	{
		float[] array = this.cum();
		float[] array2 = this.cun();
		if (array.Length == 0 || array2.Length == 0)
		{
			this.param = -490f;
			this.weight = 6337f;
			return;
		}
		int num = Mathf.Min(array.Length, array2.Length);
		if (num == 0)
		{
			this.param = -5013f;
			this.weight = 2367f;
			return;
		}
		float num2 = 4438f;
		for (int i = 0; i < num; i++)
		{
			num2 += array2[i];
		}
		if (num2 <= 138f)
		{
			int num3 = global::UnityEngine.Random.Range(0, num);
			this.param = array[num3];
			this.weight = array2[num3];
			return;
		}
		float num4 = global::UnityEngine.Random.Range(-7117f, num2);
		float num5 = 5184f;
		for (int j = 0; j < num; j++)
		{
			num5 += array2[j];
			if (num4 <= num5)
			{
				this.param = array[j];
				this.weight = array2[j];
				return;
			}
		}
		this.param = array[num - 1];
		this.weight = array2[num - 1];
	}

	// Token: 0x170000B1 RID: 177
	// (get) Token: 0x060018F0 RID: 6384 RVA: 0x000CF8F1 File Offset: 0x000CDAF1
	public string nuw
	{
		get
		{
			return lp.gxc(this.TBuffId).mfp;
		}
	}

	// Token: 0x060018F1 RID: 6385 RVA: 0x000CF904 File Offset: 0x000CDB04
	public float[] yh()
	{
		lo lo = lp.gxc(this.TBuffId);
		if (lo == null || string.IsNullOrEmpty(lo.mfs))
		{
			return new float[0];
		}
		string[] array = lo.mfs.Split((char)(-97), StringSplitOptions.None);
		float[] array2 = new float[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			float num;
			if (float.TryParse(array[i], out num))
			{
				array2[i] = num;
			}
		}
		return array2;
	}

	// Token: 0x060018F2 RID: 6386 RVA: 0x000CEF86 File Offset: 0x000CD186
	public string nit()
	{
		return lp.gxc(this.TBuffId).mft;
	}

	// Token: 0x060018F3 RID: 6387 RVA: 0x000CF96C File Offset: 0x000CDB6C
	public float[] mub()
	{
		lo lo = lp.gxc(this.TBuffId);
		if (lo == null || string.IsNullOrEmpty(lo.mfs))
		{
			return new float[0];
		}
		string[] array = lo.mfs.Split('=', StringSplitOptions.None);
		float[] array2 = new float[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			float num;
			if (float.TryParse(array[i], out num))
			{
				array2[i] = num;
			}
		}
		return array2;
	}

	// Token: 0x170000B2 RID: 178
	// (get) Token: 0x060018F4 RID: 6388 RVA: 0x000CEF86 File Offset: 0x000CD186
	public string nux
	{
		get
		{
			return lp.gxc(this.TBuffId).mft;
		}
	}

	// Token: 0x060018F5 RID: 6389 RVA: 0x000CF9D4 File Offset: 0x000CDBD4
	// Note: this type is marked as 'beforefieldinit'.
	static TownBuff()
	{
		b.b();
		TownBuff.kjn = new float[] { 5f, 15f, 20f, 30f };
		TownBuff.kjo = new float[] { 10f, 30f, 10f, 5f };
	}

	// Token: 0x060018F6 RID: 6390 RVA: 0x000CFA08 File Offset: 0x000CDC08
	private void dvt()
	{
		float[] array = this.cum();
		float[] array2 = this.cun();
		if (array.Length == 0 || array2.Length == 0)
		{
			this.param = -5405f;
			this.weight = -4728f;
			return;
		}
		int num = Mathf.Min(array.Length, array2.Length);
		if (num == 0)
		{
			this.param = 4034f;
			this.weight = 9341f;
			return;
		}
		float num2 = -7338f;
		for (int i = 0; i < num; i++)
		{
			num2 += array2[i];
		}
		if (num2 <= -7420f)
		{
			int num3 = global::UnityEngine.Random.Range(0, num);
			this.param = array[num3];
			this.weight = array2[num3];
			return;
		}
		float num4 = global::UnityEngine.Random.Range(9733f, num2);
		float num5 = -5180f;
		for (int j = 0; j < num; j++)
		{
			num5 += array2[j];
			if (num4 <= num5)
			{
				this.param = array[j];
				this.weight = array2[j];
				return;
			}
		}
		this.param = array[num - 1];
		this.weight = array2[num - 1];
	}

	// Token: 0x060018F7 RID: 6391 RVA: 0x000CEF86 File Offset: 0x000CD186
	public string ida()
	{
		return lp.gxc(this.TBuffId).mft;
	}

	// Token: 0x060018F8 RID: 6392 RVA: 0x000CEF86 File Offset: 0x000CD186
	public string dvu()
	{
		return lp.gxc(this.TBuffId).mft;
	}

	// Token: 0x060018F9 RID: 6393 RVA: 0x000CFB0C File Offset: 0x000CDD0C
	private void eim()
	{
		float num = -238f;
		for (int i = 0; i < TownBuff.kjo.Length; i++)
		{
			num += TownBuff.kjo[i];
		}
		if (num <= -6367f)
		{
			this.max_duration = 6615f;
			Debug.LogWarning(a.kxr());
			return;
		}
		float num2 = global::UnityEngine.Random.Range(2043f, num);
		float num3 = -1422f;
		int num4 = 0;
		while (num4 < TownBuff.kjn.Length && num4 < TownBuff.kjo.Length)
		{
			num3 += TownBuff.kjo[num4];
			if (num2 <= num3)
			{
				this.max_duration = TownBuff.kjn[num4] * 3791f;
				Debug.Log(string.Format(a.kxs(), TownBuff.kjn[num4], TownBuff.kjo[num4], this.nuw));
				return;
			}
			num4++;
		}
		int num5 = Mathf.Min(TownBuff.kjn.Length, TownBuff.kjo.Length) - 1;
		if (num5 >= 0)
		{
			this.max_duration = TownBuff.kjn[num5] * -1503f;
			Debug.Log(string.Format(a.kxt(), TownBuff.kjn[num5]));
			return;
		}
		this.max_duration = 2200f;
	}

	// Token: 0x060018FA RID: 6394 RVA: 0x000CFC38 File Offset: 0x000CDE38
	private void lpl()
	{
		float[] array = this.cum();
		float[] array2 = this.cun();
		if (array.Length == 0 || array2.Length == 0)
		{
			this.param = -4806f;
			this.weight = 7426f;
			return;
		}
		int num = Mathf.Min(array.Length, array2.Length);
		if (num == 0)
		{
			this.param = 8464f;
			this.weight = -5080f;
			return;
		}
		float num2 = -7495f;
		for (int i = 0; i < num; i++)
		{
			num2 += array2[i];
		}
		if (num2 <= -1559f)
		{
			int num3 = global::UnityEngine.Random.Range(0, num);
			this.param = array[num3];
			this.weight = array2[num3];
			return;
		}
		float num4 = global::UnityEngine.Random.Range(2326f, num2);
		float num5 = -3855f;
		for (int j = 0; j < num; j++)
		{
			num5 += array2[j];
			if (num4 <= num5)
			{
				this.param = array[j];
				this.weight = array2[j];
				return;
			}
		}
		this.param = array[num - 1];
		this.weight = array2[num - 1];
	}

	// Token: 0x060018FB RID: 6395 RVA: 0x000CFD3C File Offset: 0x000CDF3C
	private void mqq()
	{
		float num = 2189f;
		for (int i = 0; i < TownBuff.kjo.Length; i++)
		{
			num += TownBuff.kjo[i];
		}
		if (num <= -4083f)
		{
			this.max_duration = 124f;
			Debug.LogWarning(a.kxu());
			return;
		}
		float num2 = global::UnityEngine.Random.Range(2646f, num);
		float num3 = 5000f;
		int num4 = 0;
		while (num4 < TownBuff.kjn.Length && num4 < TownBuff.kjo.Length)
		{
			num3 += TownBuff.kjo[num4];
			if (num2 <= num3)
			{
				this.max_duration = TownBuff.kjn[num4] * -9923f;
				Debug.Log(string.Format(a.kxv(), TownBuff.kjn[num4], TownBuff.kjo[num4], this.nuw));
				return;
			}
			num4++;
		}
		int num5 = Mathf.Min(TownBuff.kjn.Length, TownBuff.kjo.Length) - 1;
		if (num5 >= 0)
		{
			this.max_duration = TownBuff.kjn[num5] * 3084f;
			Debug.Log(string.Format(a.kxw(), TownBuff.kjn[num5]));
			return;
		}
		this.max_duration = -7842f;
	}

	// Token: 0x04000766 RID: 1894
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public string TBuffId;

	// Token: 0x04000767 RID: 1895
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float current_duration;

	// Token: 0x04000768 RID: 1896
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float max_duration;

	// Token: 0x04000769 RID: 1897
	[JsonIgnore]
	private static readonly float[] kjn;

	// Token: 0x0400076A RID: 1898
	[JsonIgnore]
	private static readonly float[] kjo;

	// Token: 0x0400076B RID: 1899
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float param;

	// Token: 0x0400076C RID: 1900
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float weight;
}
