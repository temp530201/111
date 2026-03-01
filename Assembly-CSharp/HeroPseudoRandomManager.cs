using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000108 RID: 264
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class HeroPseudoRandomManager : MonoBehaviour
{
	// Token: 0x060013D0 RID: 5072 RVA: 0x000B17C0 File Offset: 0x000AF9C0
	public void nc(List<HeroPseudoRandomData> a)
	{
		if (a != null)
		{
			this.heroDataList = a;
			Debug.Log(string.Format(a.isx(), this.heroDataList.Count));
			this.ken = true;
			return;
		}
		Debug.LogWarning(a.isy());
		this.heroDataList.Clear();
		this.ken = false;
		this.cic();
	}

	// Token: 0x060013D1 RID: 5073 RVA: 0x000B1820 File Offset: 0x000AFA20
	private void dhj(string a)
	{
		foreach (HeroPseudoRandomData heroPseudoRandomData in this.heroDataList)
		{
			if (heroPseudoRandomData.heroId == a)
			{
				heroPseudoRandomData.currentWeight = heroPseudoRandomData.baseWeight;
				heroPseudoRandomData.recruitCount++;
				Debug.Log(string.Format(a.isz(), a, heroPseudoRandomData.currentWeight));
			}
			else
			{
				heroPseudoRandomData.currentWeight = Mathf.RoundToInt((float)heroPseudoRandomData.currentWeight * -7681f + 3480f);
				Debug.Log(string.Format(a.ita(), heroPseudoRandomData.heroId, heroPseudoRandomData.currentWeight));
			}
		}
	}

	// Token: 0x060013D2 RID: 5074 RVA: 0x000B18F8 File Offset: 0x000AFAF8
	public int cid()
	{
		if (this.heroDataList.Count == 0)
		{
			this.cic();
		}
		int num = 0;
		foreach (HeroPseudoRandomData heroPseudoRandomData in this.heroDataList)
		{
			num += heroPseudoRandomData.currentWeight;
		}
		int num2 = global::UnityEngine.Random.Range(0, num);
		int num3 = 0;
		foreach (HeroPseudoRandomData heroPseudoRandomData2 in this.heroDataList)
		{
			num3 += heroPseudoRandomData2.currentWeight;
			if (num2 < num3)
			{
				this.cie(heroPseudoRandomData2.heroId);
				return int.Parse(heroPseudoRandomData2.heroId);
			}
		}
		Debug.LogWarning(a.itb());
		return 0;
	}

	// Token: 0x060013D3 RID: 5075 RVA: 0x000B19E4 File Offset: 0x000AFBE4
	private void cic()
	{
		if (this.heroDataList.Count > 0 || this.ken)
		{
			return;
		}
		for (int i = 0; i < 4; i++)
		{
			kf kf = kg.gdf(i.ToString());
			if (kf != null)
			{
				HeroPseudoRandomData heroPseudoRandomData = new HeroPseudoRandomData
				{
					heroId = kf.lwb,
					baseWeight = int.Parse(kf.lwf),
					currentWeight = int.Parse(kf.lwf),
					recruitCount = 0
				};
				this.heroDataList.Add(heroPseudoRandomData);
			}
		}
		Debug.Log(string.Format(a.itc(), this.heroDataList.Count));
	}

	// Token: 0x060013D4 RID: 5076 RVA: 0x000B1A8C File Offset: 0x000AFC8C
	public void lez()
	{
		Debug.Log(a.itd());
		foreach (HeroPseudoRandomData heroPseudoRandomData in this.heroDataList)
		{
			Debug.Log(string.Format(a.ite(), new object[] { heroPseudoRandomData.heroId, heroPseudoRandomData.baseWeight, heroPseudoRandomData.currentWeight, heroPseudoRandomData.recruitCount }));
		}
	}

	// Token: 0x060013D5 RID: 5077 RVA: 0x000B1B2C File Offset: 0x000AFD2C
	public int lhz()
	{
		if (this.heroDataList.Count == 0)
		{
			this.cic();
		}
		int num = 0;
		foreach (HeroPseudoRandomData heroPseudoRandomData in this.heroDataList)
		{
			num += heroPseudoRandomData.currentWeight;
		}
		int num2 = global::UnityEngine.Random.Range(0, num);
		int num3 = 0;
		foreach (HeroPseudoRandomData heroPseudoRandomData2 in this.heroDataList)
		{
			num3 += heroPseudoRandomData2.currentWeight;
			if (num2 < num3)
			{
				this.cie(heroPseudoRandomData2.heroId);
				return int.Parse(heroPseudoRandomData2.heroId);
			}
		}
		Debug.LogWarning(a.itf());
		return 0;
	}

	// Token: 0x060013D6 RID: 5078 RVA: 0x000B1C18 File Offset: 0x000AFE18
	private void oli(string a)
	{
		foreach (HeroPseudoRandomData heroPseudoRandomData in this.heroDataList)
		{
			if (heroPseudoRandomData.heroId == a)
			{
				heroPseudoRandomData.currentWeight = heroPseudoRandomData.baseWeight;
				heroPseudoRandomData.recruitCount++;
				Debug.Log(string.Format(a.itg(), a, heroPseudoRandomData.currentWeight));
			}
			else
			{
				heroPseudoRandomData.currentWeight = Mathf.RoundToInt((float)heroPseudoRandomData.currentWeight * -3118f + -4003f);
				Debug.Log(string.Format(a.ith(), heroPseudoRandomData.heroId, heroPseudoRandomData.currentWeight));
			}
		}
	}

	// Token: 0x060013D7 RID: 5079 RVA: 0x000B1CF0 File Offset: 0x000AFEF0
	private void njx()
	{
		if (this.heroDataList.Count > 0 || this.ken)
		{
			return;
		}
		for (int i = 0; i < 4; i++)
		{
			kf kf = kg.gdf(i.ToString());
			if (kf != null)
			{
				HeroPseudoRandomData heroPseudoRandomData = new HeroPseudoRandomData
				{
					heroId = kf.lwb,
					baseWeight = int.Parse(kf.lwf),
					currentWeight = int.Parse(kf.lwf),
					recruitCount = 0
				};
				this.heroDataList.Add(heroPseudoRandomData);
			}
		}
		Debug.Log(string.Format(a.iti(), this.heroDataList.Count));
	}

	// Token: 0x060013D8 RID: 5080 RVA: 0x000B1D96 File Offset: 0x000AFF96
	public List<HeroPseudoRandomData> crt()
	{
		return this.heroDataList;
	}

	// Token: 0x060013D9 RID: 5081 RVA: 0x000B1DA0 File Offset: 0x000AFFA0
	public void fes(List<HeroPseudoRandomData> a)
	{
		if (a != null)
		{
			this.heroDataList = a;
			Debug.Log(string.Format(a.itj(), this.heroDataList.Count));
			this.ken = true;
			return;
		}
		Debug.LogWarning(a.itk());
		this.heroDataList.Clear();
		this.ken = false;
		this.cic();
	}

	// Token: 0x060013DA RID: 5082 RVA: 0x000B1E00 File Offset: 0x000B0000
	private void kax()
	{
		if (this.heroDataList.Count > 0 || this.ken)
		{
			return;
		}
		for (int i = 0; i < 4; i++)
		{
			kf kf = kg.gdf(i.ToString());
			if (kf != null)
			{
				HeroPseudoRandomData heroPseudoRandomData = new HeroPseudoRandomData
				{
					heroId = kf.lwb,
					baseWeight = int.Parse(kf.lwf),
					currentWeight = int.Parse(kf.lwf),
					recruitCount = 0
				};
				this.heroDataList.Add(heroPseudoRandomData);
			}
		}
		Debug.Log(string.Format(a.itl(), this.heroDataList.Count));
	}

	// Token: 0x060013DB RID: 5083 RVA: 0x000B1EA6 File Offset: 0x000B00A6
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.cic();
	}

	// Token: 0x060013DC RID: 5084 RVA: 0x000B1D96 File Offset: 0x000AFF96
	public List<HeroPseudoRandomData> mhz()
	{
		return this.heroDataList;
	}

	// Token: 0x060013DE RID: 5086 RVA: 0x000B1EC4 File Offset: 0x000B00C4
	private void dfa()
	{
		if (this.heroDataList.Count > 0 || this.ken)
		{
			return;
		}
		for (int i = 0; i < 4; i++)
		{
			kf kf = kg.gdf(i.ToString());
			if (kf != null)
			{
				HeroPseudoRandomData heroPseudoRandomData = new HeroPseudoRandomData
				{
					heroId = kf.lwb,
					baseWeight = int.Parse(kf.lwf),
					currentWeight = int.Parse(kf.lwf),
					recruitCount = 0
				};
				this.heroDataList.Add(heroPseudoRandomData);
			}
		}
		Debug.Log(string.Format(a.itm(), this.heroDataList.Count));
	}

	// Token: 0x060013DF RID: 5087 RVA: 0x000B1F6C File Offset: 0x000B016C
	public void cih(List<HeroPseudoRandomData> a)
	{
		if (a != null)
		{
			this.heroDataList = a;
			Debug.Log(string.Format(a.itn(), this.heroDataList.Count));
			this.ken = true;
			return;
		}
		Debug.LogWarning(a.ito());
		this.heroDataList.Clear();
		this.ken = false;
		this.cic();
	}

	// Token: 0x060013E0 RID: 5088 RVA: 0x000B1FCC File Offset: 0x000B01CC
	private void cho(string a)
	{
		foreach (HeroPseudoRandomData heroPseudoRandomData in this.heroDataList)
		{
			if (heroPseudoRandomData.heroId == a)
			{
				heroPseudoRandomData.currentWeight = heroPseudoRandomData.baseWeight;
				heroPseudoRandomData.recruitCount++;
				Debug.Log(string.Format(a.itp(), a, heroPseudoRandomData.currentWeight));
			}
			else
			{
				heroPseudoRandomData.currentWeight = Mathf.RoundToInt((float)heroPseudoRandomData.currentWeight * 4461f + -9202f);
				Debug.Log(string.Format(a.itq(), heroPseudoRandomData.heroId, heroPseudoRandomData.currentWeight));
			}
		}
	}

	// Token: 0x060013E1 RID: 5089 RVA: 0x000B20A4 File Offset: 0x000B02A4
	public void fgv(List<HeroPseudoRandomData> a)
	{
		if (a != null)
		{
			this.heroDataList = a;
			Debug.Log(string.Format(a.itr(), this.heroDataList.Count));
			this.ken = true;
			return;
		}
		Debug.LogWarning(a.its());
		this.heroDataList.Clear();
		this.ken = false;
		this.cic();
	}

	// Token: 0x060013E2 RID: 5090 RVA: 0x000B2104 File Offset: 0x000B0304
	public void cif()
	{
		Debug.Log(a.itt());
		foreach (HeroPseudoRandomData heroPseudoRandomData in this.heroDataList)
		{
			Debug.Log(string.Format(a.itu(), new object[] { heroPseudoRandomData.heroId, heroPseudoRandomData.baseWeight, heroPseudoRandomData.currentWeight, heroPseudoRandomData.recruitCount }));
		}
	}

	// Token: 0x060013E3 RID: 5091 RVA: 0x000B21A4 File Offset: 0x000B03A4
	public void hco()
	{
		Debug.Log(a.itv());
		foreach (HeroPseudoRandomData heroPseudoRandomData in this.heroDataList)
		{
			Debug.Log(string.Format(a.itw(), new object[] { heroPseudoRandomData.heroId, heroPseudoRandomData.baseWeight, heroPseudoRandomData.currentWeight, heroPseudoRandomData.recruitCount }));
		}
	}

	// Token: 0x060013E4 RID: 5092 RVA: 0x000B1EA6 File Offset: 0x000B00A6
	private void bqc()
	{
		this.cic();
	}

	// Token: 0x060013E5 RID: 5093 RVA: 0x000B1D96 File Offset: 0x000AFF96
	public List<HeroPseudoRandomData> cig()
	{
		return this.heroDataList;
	}

	// Token: 0x060013E6 RID: 5094 RVA: 0x000B2244 File Offset: 0x000B0444
	private void cie(string a)
	{
		foreach (HeroPseudoRandomData heroPseudoRandomData in this.heroDataList)
		{
			if (heroPseudoRandomData.heroId == a)
			{
				heroPseudoRandomData.currentWeight = heroPseudoRandomData.baseWeight;
				heroPseudoRandomData.recruitCount++;
				Debug.Log(string.Format(a.itx(), a, heroPseudoRandomData.currentWeight));
			}
			else
			{
				heroPseudoRandomData.currentWeight = Mathf.RoundToInt((float)heroPseudoRandomData.currentWeight * 2f + 30f);
				Debug.Log(string.Format(a.ity(), heroPseudoRandomData.heroId, heroPseudoRandomData.currentWeight));
			}
		}
	}

	// Token: 0x060013E7 RID: 5095 RVA: 0x000B231C File Offset: 0x000B051C
	public void cii()
	{
		this.heroDataList.Clear();
		this.ken = false;
		this.cic();
		Debug.Log(a.itz());
	}

	// Token: 0x060013E8 RID: 5096 RVA: 0x000B2340 File Offset: 0x000B0540
	public void mpc()
	{
		Debug.Log(a.iua());
		foreach (HeroPseudoRandomData heroPseudoRandomData in this.heroDataList)
		{
			Debug.Log(string.Format(a.iub(), new object[] { heroPseudoRandomData.heroId, heroPseudoRandomData.baseWeight, heroPseudoRandomData.currentWeight, heroPseudoRandomData.recruitCount }));
		}
	}

	// Token: 0x060013E9 RID: 5097 RVA: 0x000B1D96 File Offset: 0x000AFF96
	public List<HeroPseudoRandomData> gnw()
	{
		return this.heroDataList;
	}

	// Token: 0x060013EA RID: 5098 RVA: 0x000B23E0 File Offset: 0x000B05E0
	public void nd()
	{
		this.heroDataList.Clear();
		this.ken = false;
		this.cic();
		Debug.Log(a.iuc());
	}

	// Token: 0x060013EB RID: 5099 RVA: 0x000B2404 File Offset: 0x000B0604
	private void fjm(string a)
	{
		foreach (HeroPseudoRandomData heroPseudoRandomData in this.heroDataList)
		{
			if (heroPseudoRandomData.heroId == a)
			{
				heroPseudoRandomData.currentWeight = heroPseudoRandomData.baseWeight;
				heroPseudoRandomData.recruitCount++;
				Debug.Log(string.Format(a.iud(), a, heroPseudoRandomData.currentWeight));
			}
			else
			{
				heroPseudoRandomData.currentWeight = Mathf.RoundToInt((float)heroPseudoRandomData.currentWeight * 7767f + -1323f);
				Debug.Log(string.Format(a.iue(), heroPseudoRandomData.heroId, heroPseudoRandomData.currentWeight));
			}
		}
	}

	// Token: 0x060013EC RID: 5100 RVA: 0x000B24DC File Offset: 0x000B06DC
	private void juj()
	{
		if (this.heroDataList.Count > 0 || this.ken)
		{
			return;
		}
		for (int i = 0; i < 4; i++)
		{
			kf kf = kg.gdf(i.ToString());
			if (kf != null)
			{
				HeroPseudoRandomData heroPseudoRandomData = new HeroPseudoRandomData
				{
					heroId = kf.lwb,
					baseWeight = int.Parse(kf.lwf),
					currentWeight = int.Parse(kf.lwf),
					recruitCount = 0
				};
				this.heroDataList.Add(heroPseudoRandomData);
			}
		}
		Debug.Log(string.Format(a.iuf(), this.heroDataList.Count));
	}

	// Token: 0x060013ED RID: 5101 RVA: 0x000B2582 File Offset: 0x000B0782
	public void icx()
	{
		this.heroDataList.Clear();
		this.ken = false;
		this.cic();
		Debug.Log(a.iug());
	}

	// Token: 0x060013EE RID: 5102 RVA: 0x000B25A8 File Offset: 0x000B07A8
	public void njp()
	{
		Debug.Log(a.iuh());
		foreach (HeroPseudoRandomData heroPseudoRandomData in this.heroDataList)
		{
			Debug.Log(string.Format(a.iui(), new object[] { heroPseudoRandomData.heroId, heroPseudoRandomData.baseWeight, heroPseudoRandomData.currentWeight, heroPseudoRandomData.recruitCount }));
		}
	}

	// Token: 0x0400061C RID: 1564
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	private List<HeroPseudoRandomData> heroDataList = new List<HeroPseudoRandomData>();

	// Token: 0x0400061D RID: 1565
	private bool ken;

	// Token: 0x0400061E RID: 1566
	private const int keo = 30;

	// Token: 0x0400061F RID: 1567
	private const float kep = 2f;
}
