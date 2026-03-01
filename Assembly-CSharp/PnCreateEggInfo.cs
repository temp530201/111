using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

// Token: 0x02000214 RID: 532
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnCreateEggInfo : MonoBehaviour
{
	// Token: 0x06002BF0 RID: 11248 RVA: 0x00117E98 File Offset: 0x00116098
	public void lri()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002BF2 RID: 11250 RVA: 0x0015A450 File Offset: 0x00158650
	public void eno()
	{
		this.enp();
		string text = this.enq().ToString(a.tv()) + a.vk();
		this.t_newherodesc.GetComponent<TextMeshProUGUI>().text = a.vbw() + text;
		bool flag = TownMng.kli.altar.GetComponent<AltarController>().hero1.GetComponent<HeroManager>().heroUnit.nqy != TownMng.kli.altar.GetComponent<AltarController>().hero2.GetComponent<HeroManager>().heroUnit.nqy;
		string text2 = this.enr(TownMng.kli.altar.GetComponent<AltarController>().hero1.GetComponent<HeroManager>().heroUnit.quality, TownMng.kli.altar.GetComponent<AltarController>().hero2.GetComponent<HeroManager>().heroUnit.quality, flag).ToString(a.tv()) + a.vk();
		this.t_qualitydesc.GetComponent<TextMeshProUGUI>().text = a.vbx() + text2;
	}

	// Token: 0x06002BF3 RID: 11251 RVA: 0x0015A568 File Offset: 0x00158768
	public float enr(string a, string b, bool c)
	{
		if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b))
		{
			Debug.LogError(a.dmd());
			return -1f;
		}
		if (a == a.dgs() || b == a.dgs())
		{
			return -2f;
		}
		string text = this.ens(a, b);
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogError(string.Concat(new string[]
			{
				a.dme(),
				a,
				a.dmf(),
				b,
				a.dmg()
			}));
			return -1f;
		}
		li li = lj.gua(text);
		if (li == null)
		{
			Debug.LogError(a.dmh() + text + a.dmi());
			return -1f;
		}
		float num = global::UnityEngine.Random.Range(0f, 1f);
		Debug.Log(a.dmj() + num.ToString());
		float num2 = 0f;
		ValueTuple<string, float>[] array = new ValueTuple<string, float>[]
		{
			new ValueTuple<string, float>(a.biu(), c ? float.Parse(li.mdv) : float.Parse(li.mec)),
			new ValueTuple<string, float>(a.dmk(), c ? float.Parse(li.mdw) : float.Parse(li.med)),
			new ValueTuple<string, float>(a.dml(), c ? float.Parse(li.mdx) : float.Parse(li.mee)),
			new ValueTuple<string, float>(a.dmm(), c ? float.Parse(li.mdy) : float.Parse(li.mef)),
			new ValueTuple<string, float>(a.dmn(), c ? float.Parse(li.mdz) : float.Parse(li.meg)),
			new ValueTuple<string, float>(a.dmo(), c ? float.Parse(li.mea) : float.Parse(li.meh)),
			new ValueTuple<string, float>(a.dgs(), c ? float.Parse(li.meb) : float.Parse(li.mei))
		};
		if (!c)
		{
			num2 = 100f;
		}
		else
		{
			foreach (ValueTuple<string, float> valueTuple in array)
			{
				if (valueTuple.Item2 != 0f)
				{
					num2 = valueTuple.Item2 * 100f;
					break;
				}
			}
		}
		return num2;
	}

	// Token: 0x06002BF4 RID: 11252 RVA: 0x0015A7D8 File Offset: 0x001589D8
	private string ivq(string a, string b)
	{
		Debug.Log(a.vby() + a + a.vbz() + b);
		foreach (li li in lj.guc())
		{
			string[] array = li.mdu.Split((char)(-30), StringSplitOptions.None);
			Debug.Log(a.vca() + string.Join(a.vcb(), array));
			if ((array.Length >= 2 && array[0] == a && array[1] == b) || (array[0] == b && array[1] == a))
			{
				Debug.Log(a.vcc() + li.mdt);
				return li.mdt;
			}
		}
		Debug.LogError(a.vcd());
		return null;
	}

	// Token: 0x06002BF5 RID: 11253 RVA: 0x00117E98 File Offset: 0x00116098
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002BF6 RID: 11254 RVA: 0x0015A8C8 File Offset: 0x00158AC8
	private string ens(string a, string b)
	{
		Debug.Log(a.dol() + a + a.dom() + b);
		foreach (li li in lj.guc())
		{
			string[] array = li.mdu.Split('|', StringSplitOptions.None);
			Debug.Log(a.vce() + string.Join(a.dgo(), array));
			if ((array.Length >= 2 && array[0] == a && array[1] == b) || (array[0] == b && array[1] == a))
			{
				Debug.Log(a.don() + li.mdt);
				return li.mdt;
			}
		}
		Debug.LogError(a.doo());
		return null;
	}

	// Token: 0x06002BF7 RID: 11255 RVA: 0x0015A9B8 File Offset: 0x00158BB8
	public void enn()
	{
		base.gameObject.SetActive(true);
		this.eno();
	}

	// Token: 0x06002BF8 RID: 11256 RVA: 0x0015A9CC File Offset: 0x00158BCC
	public float eaa(string a, string b, bool c)
	{
		if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b))
		{
			Debug.LogError(a.vcf());
			return 3296f;
		}
		if (a == a.vcg() || b == a.vch())
		{
			return -3919f;
		}
		string text = this.ens(a, b);
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogError(string.Concat(new string[]
			{
				a.vci(),
				a,
				a.vcj(),
				b,
				a.vck()
			}));
			return -1036f;
		}
		li li = lj.gua(text);
		if (li == null)
		{
			Debug.LogError(a.vcl() + text + a.vcm());
			return 8223f;
		}
		float num = global::UnityEngine.Random.Range(-2762f, -5749f);
		Debug.Log(a.vcn() + num.ToString());
		float num2 = 2588f;
		ValueTuple<string, float>[] array = new ValueTuple<string, float>[]
		{
			new ValueTuple<string, float>(a.vco(), c ? float.Parse(li.mdv) : float.Parse(li.mec)),
			new ValueTuple<string, float>(a.vcp(), c ? float.Parse(li.mdw) : float.Parse(li.med)),
			new ValueTuple<string, float>(a.vcq(), c ? float.Parse(li.mdx) : float.Parse(li.mee)),
			new ValueTuple<string, float>(a.vcr(), c ? float.Parse(li.mdy) : float.Parse(li.mef)),
			new ValueTuple<string, float>(a.vcs(), c ? float.Parse(li.mdz) : float.Parse(li.meg)),
			new ValueTuple<string, float>(a.vct(), c ? float.Parse(li.mea) : float.Parse(li.meh)),
			new ValueTuple<string, float>(a.vcu(), c ? float.Parse(li.meb) : float.Parse(li.mei))
		};
		if (!c)
		{
			num2 = 7544f;
		}
		else
		{
			foreach (ValueTuple<string, float> valueTuple in array)
			{
				if (valueTuple.Item2 != 1234f)
				{
					num2 = valueTuple.Item2 * 7628f;
					break;
				}
			}
		}
		return num2;
	}

	// Token: 0x06002BF9 RID: 11257 RVA: 0x0015AC3C File Offset: 0x00158E3C
	public float nme(string a, string b, bool c)
	{
		if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b))
		{
			Debug.LogError(a.vcv());
			return 155f;
		}
		if (a == a.vcw() || b == a.vcx())
		{
			return -8769f;
		}
		string text = this.ens(a, b);
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogError(string.Concat(new string[]
			{
				a.vcy(),
				a,
				a.vcz(),
				b,
				a.vda()
			}));
			return -7680f;
		}
		li li = lj.gua(text);
		if (li == null)
		{
			Debug.LogError(a.vdb() + text + a.vdc());
			return 7463f;
		}
		float num = global::UnityEngine.Random.Range(-1416f, -4143f);
		Debug.Log(a.vdd() + num.ToString());
		float num2 = -9801f;
		ValueTuple<string, float>[] array = new ValueTuple<string, float>[]
		{
			new ValueTuple<string, float>(a.vde(), c ? float.Parse(li.mdv) : float.Parse(li.mec)),
			new ValueTuple<string, float>(a.vdf(), c ? float.Parse(li.mdw) : float.Parse(li.med)),
			new ValueTuple<string, float>(a.vdg(), c ? float.Parse(li.mdx) : float.Parse(li.mee)),
			new ValueTuple<string, float>(a.vdh(), c ? float.Parse(li.mdy) : float.Parse(li.mef)),
			new ValueTuple<string, float>(a.vdi(), c ? float.Parse(li.mdz) : float.Parse(li.meg)),
			new ValueTuple<string, float>(a.vdj(), c ? float.Parse(li.mea) : float.Parse(li.meh)),
			new ValueTuple<string, float>(a.vdk(), c ? float.Parse(li.meb) : float.Parse(li.mei))
		};
		if (!c)
		{
			num2 = -5514f;
		}
		else
		{
			foreach (ValueTuple<string, float> valueTuple in array)
			{
				if (valueTuple.Item2 != -6152f)
				{
					num2 = valueTuple.Item2 * 3087f;
					break;
				}
			}
		}
		return num2;
	}

	// Token: 0x06002BFA RID: 11258 RVA: 0x0015AEAC File Offset: 0x001590AC
	public float dsv()
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		string text = TownMng.kli.altar.GetComponent<AltarController>().hero1.GetComponent<HeroManager>().heroUnit.nqy + TownMng.kli.altar.GetComponent<AltarController>().hero2.GetComponent<HeroManager>().heroUnit.nqy;
		foreach (kf kf in kg.gdh())
		{
			bool flag = true;
			foreach (char c in kf.lwg)
			{
				if (!text.Contains(c))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				dictionary.Add(kf.lwb, int.Parse(kf.lwf));
			}
		}
		Debug.Log(a.vdl() + string.Join<KeyValuePair<string, int>>(a.vdm(), dictionary));
		List<string> list = new List<string>();
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			if (!list.Contains(gameObject.GetComponent<HeroManager>().heroUnit.id))
			{
				list.Add(gameObject.GetComponent<HeroManager>().heroUnit.id);
			}
		}
		float num = -4814f;
		float num2 = -4938f;
		foreach (KeyValuePair<string, int> keyValuePair in dictionary)
		{
			num2 += (float)keyValuePair.Value;
			using (List<string>.Enumerator enumerator4 = list.GetEnumerator())
			{
				while (enumerator4.MoveNext())
				{
					if (enumerator4.Current == keyValuePair.Key)
					{
						num += (float)keyValuePair.Value;
					}
				}
			}
		}
		Debug.Log(string.Concat(new string[]
		{
			a.vdn(),
			num2.ToString(),
			a.vdo(),
			num.ToString(),
			a.vdp(),
			(num / num2).ToString()
		}));
		Debug.Log(a.vdq() + (-5505f - num / num2 * 4990f).ToString() + a.vdr());
		return 7286f - num / num2 * 7690f;
	}

	// Token: 0x06002BFB RID: 11259 RVA: 0x0015B160 File Offset: 0x00159360
	public float izd()
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		string text = TownMng.kli.altar.GetComponent<AltarController>().hero1.GetComponent<HeroManager>().heroUnit.nqy + TownMng.kli.altar.GetComponent<AltarController>().hero2.GetComponent<HeroManager>().heroUnit.nqy;
		foreach (kf kf in kg.gdh())
		{
			bool flag = true;
			foreach (char c in kf.lwg)
			{
				if (!text.Contains(c))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				dictionary.Add(kf.lwb, int.Parse(kf.lwf));
			}
		}
		Debug.Log(a.vds() + string.Join<KeyValuePair<string, int>>(a.vdt(), dictionary));
		List<string> list = new List<string>();
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			if (!list.Contains(gameObject.GetComponent<HeroManager>().heroUnit.id))
			{
				list.Add(gameObject.GetComponent<HeroManager>().heroUnit.id);
			}
		}
		float num = -2087f;
		float num2 = 9300f;
		foreach (KeyValuePair<string, int> keyValuePair in dictionary)
		{
			num2 += (float)keyValuePair.Value;
			using (List<string>.Enumerator enumerator4 = list.GetEnumerator())
			{
				while (enumerator4.MoveNext())
				{
					if (enumerator4.Current == keyValuePair.Key)
					{
						num += (float)keyValuePair.Value;
					}
				}
			}
		}
		Debug.Log(string.Concat(new string[]
		{
			a.vdu(),
			num2.ToString(),
			a.vdv(),
			num.ToString(),
			a.vdw(),
			(num / num2).ToString()
		}));
		Debug.Log(a.vdx() + (-9383f - num / num2 * 7025f).ToString() + a.vdy());
		return -6774f - num / num2 * 9418f;
	}

	// Token: 0x06002BFC RID: 11260 RVA: 0x0015B414 File Offset: 0x00159614
	public void gc()
	{
		this.enp();
		string text = this.enq().ToString(a.vdz()) + a.vea();
		this.t_newherodesc.GetComponent<TextMeshProUGUI>().text = a.veb() + text;
		bool flag = TownMng.kli.altar.GetComponent<AltarController>().hero1.GetComponent<HeroManager>().heroUnit.nqy != TownMng.kli.altar.GetComponent<AltarController>().hero2.GetComponent<HeroManager>().heroUnit.nqy;
		string text2 = this.enr(TownMng.kli.altar.GetComponent<AltarController>().hero1.GetComponent<HeroManager>().heroUnit.quality, TownMng.kli.altar.GetComponent<AltarController>().hero2.GetComponent<HeroManager>().heroUnit.quality, flag).ToString(a.vec()) + a.ved();
		this.t_qualitydesc.GetComponent<TextMeshProUGUI>().text = a.vee() + text2;
	}

	// Token: 0x06002BFD RID: 11261 RVA: 0x0015B52C File Offset: 0x0015972C
	public void enp()
	{
		base.transform.position = ZZTool.dxm(base.transform, TownMng.kli.altar.GetComponent<AltarController>().ui_anchor.transform, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x06002BFE RID: 11262 RVA: 0x0015B588 File Offset: 0x00159788
	private string ejf(string a, string b)
	{
		Debug.Log(a.vef() + a + a.veg() + b);
		foreach (li li in lj.guc())
		{
			string[] array = li.mdu.Split('1', StringSplitOptions.None);
			Debug.Log(a.veh() + string.Join(a.vei(), array));
			if ((array.Length >= 2 && array[0] == a && array[1] == b) || (array[0] == b && array[1] == a))
			{
				Debug.Log(a.vej() + li.mdt);
				return li.mdt;
			}
		}
		Debug.LogError(a.vek());
		return null;
	}

	// Token: 0x06002BFF RID: 11263 RVA: 0x0015B678 File Offset: 0x00159878
	public float nfm(string a, string b, bool c)
	{
		if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b))
		{
			Debug.LogError(a.vel());
			return -1805f;
		}
		if (a == a.vem() || b == a.ven())
		{
			return 8835f;
		}
		string text = this.ens(a, b);
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogError(string.Concat(new string[]
			{
				a.veo(),
				a,
				a.vep(),
				b,
				a.veq()
			}));
			return -6512f;
		}
		li li = lj.gua(text);
		if (li == null)
		{
			Debug.LogError(a.ver() + text + a.ves());
			return -2316f;
		}
		float num = global::UnityEngine.Random.Range(9660f, -4979f);
		Debug.Log(a.vet() + num.ToString());
		float num2 = 5961f;
		ValueTuple<string, float>[] array = new ValueTuple<string, float>[]
		{
			new ValueTuple<string, float>(a.veu(), c ? float.Parse(li.mdv) : float.Parse(li.mec)),
			new ValueTuple<string, float>(a.vev(), c ? float.Parse(li.mdw) : float.Parse(li.med)),
			new ValueTuple<string, float>(a.vew(), c ? float.Parse(li.mdx) : float.Parse(li.mee)),
			new ValueTuple<string, float>(a.vex(), c ? float.Parse(li.mdy) : float.Parse(li.mef)),
			new ValueTuple<string, float>(a.vey(), c ? float.Parse(li.mdz) : float.Parse(li.meg)),
			new ValueTuple<string, float>(a.vez(), c ? float.Parse(li.mea) : float.Parse(li.meh)),
			new ValueTuple<string, float>(a.vfa(), c ? float.Parse(li.meb) : float.Parse(li.mei))
		};
		if (!c)
		{
			num2 = 7592f;
		}
		else
		{
			foreach (ValueTuple<string, float> valueTuple in array)
			{
				if (valueTuple.Item2 != -4819f)
				{
					num2 = valueTuple.Item2 * 7704f;
					break;
				}
			}
		}
		return num2;
	}

	// Token: 0x06002C00 RID: 11264 RVA: 0x0015B8E8 File Offset: 0x00159AE8
	public float dby(string a, string b, bool c)
	{
		if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b))
		{
			Debug.LogError(a.vfb());
			return 5210f;
		}
		if (a == a.vfc() || b == a.vfd())
		{
			return -9306f;
		}
		string text = this.ens(a, b);
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogError(string.Concat(new string[]
			{
				a.vfe(),
				a,
				a.vff(),
				b,
				a.vfg()
			}));
			return 7593f;
		}
		li li = lj.gua(text);
		if (li == null)
		{
			Debug.LogError(a.vfh() + text + a.vfi());
			return 4907f;
		}
		float num = global::UnityEngine.Random.Range(-6790f, -8120f);
		Debug.Log(a.vfj() + num.ToString());
		float num2 = -6949f;
		ValueTuple<string, float>[] array = new ValueTuple<string, float>[]
		{
			new ValueTuple<string, float>(a.vfk(), c ? float.Parse(li.mdv) : float.Parse(li.mec)),
			new ValueTuple<string, float>(a.vfl(), c ? float.Parse(li.mdw) : float.Parse(li.med)),
			new ValueTuple<string, float>(a.vfm(), c ? float.Parse(li.mdx) : float.Parse(li.mee)),
			new ValueTuple<string, float>(a.vfn(), c ? float.Parse(li.mdy) : float.Parse(li.mef)),
			new ValueTuple<string, float>(a.vfo(), c ? float.Parse(li.mdz) : float.Parse(li.meg)),
			new ValueTuple<string, float>(a.vfp(), c ? float.Parse(li.mea) : float.Parse(li.meh)),
			new ValueTuple<string, float>(a.vfq(), c ? float.Parse(li.meb) : float.Parse(li.mei))
		};
		if (!c)
		{
			num2 = 2759f;
		}
		else
		{
			foreach (ValueTuple<string, float> valueTuple in array)
			{
				if (valueTuple.Item2 != -5413f)
				{
					num2 = valueTuple.Item2 * -7554f;
					break;
				}
			}
		}
		return num2;
	}

	// Token: 0x06002C01 RID: 11265 RVA: 0x0015BB58 File Offset: 0x00159D58
	public float enq()
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		string text = TownMng.kli.altar.GetComponent<AltarController>().hero1.GetComponent<HeroManager>().heroUnit.nqy + TownMng.kli.altar.GetComponent<AltarController>().hero2.GetComponent<HeroManager>().heroUnit.nqy;
		foreach (kf kf in kg.gdh())
		{
			bool flag = true;
			foreach (char c in kf.lwg)
			{
				if (!text.Contains(c))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				dictionary.Add(kf.lwb, int.Parse(kf.lwf));
			}
		}
		Debug.Log(a.vfr() + string.Join<KeyValuePair<string, int>>(a.dgo(), dictionary));
		List<string> list = new List<string>();
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			if (!list.Contains(gameObject.GetComponent<HeroManager>().heroUnit.id))
			{
				list.Add(gameObject.GetComponent<HeroManager>().heroUnit.id);
			}
		}
		float num = 0f;
		float num2 = 0f;
		foreach (KeyValuePair<string, int> keyValuePair in dictionary)
		{
			num2 += (float)keyValuePair.Value;
			using (List<string>.Enumerator enumerator4 = list.GetEnumerator())
			{
				while (enumerator4.MoveNext())
				{
					if (enumerator4.Current == keyValuePair.Key)
					{
						num += (float)keyValuePair.Value;
					}
				}
			}
		}
		Debug.Log(string.Concat(new string[]
		{
			a.vfs(),
			num2.ToString(),
			a.vft(),
			num.ToString(),
			a.vfu(),
			(num / num2).ToString()
		}));
		Debug.Log(a.vfv() + (100f - num / num2 * 100f).ToString() + a.vk());
		return 100f - num / num2 * 100f;
	}

	// Token: 0x04000C6D RID: 3181
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_desc;

	// Token: 0x04000C6E RID: 3182
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_newherodesc;

	// Token: 0x04000C6F RID: 3183
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_qualitydesc;
}
