using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020001BA RID: 442
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PlaySpriteAnimAuto : MonoBehaviour
{
	// Token: 0x060023C9 RID: 9161 RVA: 0x0011EEDC File Offset: 0x0011D0DC
	public void fgf(Sprite[] a, float b = 10f)
	{
		this.ktm = a;
		this.frameRate = b;
		this.ktk = 0;
		string text = a.ser();
		Sprite[] array = this.ktm;
		Debug.Log(string.Format(text, (array != null) ? array.Length : 0, this.frameRate));
		if (this.ktm != null && this.ktm.Length != 0)
		{
			this.kti.sprite = this.ktm[0];
		}
		this.dwa();
	}

	// Token: 0x060023CA RID: 9162 RVA: 0x0011EF58 File Offset: 0x0011D158
	public void fca(Sprite[] a, float b = 10f)
	{
		this.ktm = a;
		this.frameRate = b;
		this.ktk = 0;
		string text = a.ses();
		Sprite[] array = this.ktm;
		Debug.Log(string.Format(text, (array != null) ? array.Length : 0, this.frameRate));
		if (this.ktm != null && this.ktm.Length != 0)
		{
			this.kti.sprite = this.ktm[0];
		}
		this.dwa();
	}

	// Token: 0x060023CC RID: 9164 RVA: 0x0011EFEC File Offset: 0x0011D1EC
	public void kpm()
	{
		this.ktl = false;
		Debug.Log(a.set());
	}

	// Token: 0x060023CD RID: 9165 RVA: 0x0011F000 File Offset: 0x0011D200
	public void mmg(string a)
	{
		Debug.Log(a.seu() + a);
		this.ktm = Resources.LoadAll<Sprite>(a);
		if (this.ktm == null || this.ktm.Length == 0)
		{
			Debug.LogError(a.sev() + a);
			return;
		}
		this.ktk = 0;
		if (this.kti != null && this.ktm.Length != 0)
		{
			this.kti.sprite = this.ktm[0];
		}
		this.dwa();
	}

	// Token: 0x060023CE RID: 9166 RVA: 0x0011F082 File Offset: 0x0011D282
	public void ldz()
	{
		this.ktl = false;
		Debug.Log(a.sew());
	}

	// Token: 0x060023CF RID: 9167 RVA: 0x0011F098 File Offset: 0x0011D298
	private void kho()
	{
		this.ktk = 0;
		this.ktj = Time.time + 5398f / this.frameRate;
		this.ktl = true;
		string text = a.sex();
		object obj = this.ktl;
		Sprite[] array = this.ktm;
		Debug.Log(string.Format(text, obj, (array != null) ? array.Length : 0));
	}

	// Token: 0x060023D0 RID: 9168 RVA: 0x0011F0F9 File Offset: 0x0011D2F9
	public void dwa()
	{
		this.ktl = true;
		this.ktj = Time.time + 1f / this.frameRate;
		Debug.Log(string.Format(a.sey(), this.ktl));
	}

	// Token: 0x060023D1 RID: 9169 RVA: 0x0011F134 File Offset: 0x0011D334
	public void dvy(string a)
	{
		Debug.Log(a.sez() + a);
		this.ktm = Resources.LoadAll<Sprite>(a);
		if (this.ktm == null || this.ktm.Length == 0)
		{
			Debug.LogError(a.sfa() + a);
			return;
		}
		this.ktk = 0;
		if (this.kti != null && this.ktm.Length != 0)
		{
			this.kti.sprite = this.ktm[0];
		}
		this.dwa();
	}

	// Token: 0x060023D2 RID: 9170 RVA: 0x0011F1B6 File Offset: 0x0011D3B6
	public void fwg()
	{
		this.ktl = true;
		this.ktj = Time.time + 2080f / this.frameRate;
		Debug.Log(string.Format(a.sfb(), this.ktl));
	}

	// Token: 0x060023D3 RID: 9171 RVA: 0x0011F1F4 File Offset: 0x0011D3F4
	private void bd()
	{
		this.kti = base.GetComponent<SpriteRenderer>();
		if (!string.IsNullOrEmpty(this.sourceTexturePath))
		{
			this.kti.enabled = false;
			this.kth = new GameObject(a.sfc());
			this.kth.transform.SetParent(base.transform, false);
			this.kth.transform.localPosition = Vector3.zero;
			this.kth.layer = base.gameObject.layer;
			this.kti = this.kth.AddComponent<SpriteRenderer>();
			this.dvy(this.sourceTexturePath);
			return;
		}
		if (this.kti != null)
		{
			this.kti.enabled = true;
		}
	}

	// Token: 0x060023D4 RID: 9172 RVA: 0x0011F2B0 File Offset: 0x0011D4B0
	private void eao()
	{
		this.ktk = 0;
		this.ktj = Time.time + 3295f / this.frameRate;
		this.ktl = true;
		string text = a.sfd();
		object obj = this.ktl;
		Sprite[] array = this.ktm;
		Debug.Log(string.Format(text, obj, (array != null) ? array.Length : 0));
	}

	// Token: 0x060023D5 RID: 9173 RVA: 0x0011F314 File Offset: 0x0011D514
	public void lhr(Sprite[] a, float b = 10f)
	{
		this.ktm = a;
		this.frameRate = b;
		this.ktk = 0;
		string text = a.sfe();
		Sprite[] array = this.ktm;
		Debug.Log(string.Format(text, (array != null) ? array.Length : 0, this.frameRate));
		if (this.ktm != null && this.ktm.Length != 0)
		{
			this.kti.sprite = this.ktm[0];
		}
		this.dwa();
	}

	// Token: 0x060023D6 RID: 9174 RVA: 0x0011F390 File Offset: 0x0011D590
	private void gvb()
	{
		this.kti = base.GetComponent<SpriteRenderer>();
		if (!string.IsNullOrEmpty(this.sourceTexturePath))
		{
			this.kti.enabled = false;
			this.kth = new GameObject(a.sff());
			this.kth.transform.SetParent(base.transform, false);
			this.kth.transform.localPosition = Vector3.zero;
			this.kth.layer = base.gameObject.layer;
			this.kti = this.kth.AddComponent<SpriteRenderer>();
			this.dvy(this.sourceTexturePath);
			return;
		}
		if (this.kti != null)
		{
			this.kti.enabled = true;
		}
	}

	// Token: 0x060023D7 RID: 9175 RVA: 0x0011F44C File Offset: 0x0011D64C
	public void kgc(string a)
	{
		Debug.Log(a.sfg() + a);
		this.ktm = Resources.LoadAll<Sprite>(a);
		if (this.ktm == null || this.ktm.Length == 0)
		{
			Debug.LogError(a.sfh() + a);
			return;
		}
		this.ktk = 0;
		if (this.kti != null && this.ktm.Length != 0)
		{
			this.kti.sprite = this.ktm[0];
		}
		this.dwa();
	}

	// Token: 0x060023D8 RID: 9176 RVA: 0x0011F4D0 File Offset: 0x0011D6D0
	public void fch(string a)
	{
		Debug.Log(a.sfi() + a);
		this.ktm = Resources.LoadAll<Sprite>(a);
		if (this.ktm == null || this.ktm.Length == 0)
		{
			Debug.LogError(a.sfj() + a);
			return;
		}
		this.ktk = 0;
		if (this.kti != null && this.ktm.Length != 0)
		{
			this.kti.sprite = this.ktm[0];
		}
		this.dwa();
	}

	// Token: 0x060023D9 RID: 9177 RVA: 0x0011F554 File Offset: 0x0011D754
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		this.kti = base.GetComponent<SpriteRenderer>();
		if (!string.IsNullOrEmpty(this.sourceTexturePath))
		{
			this.kti.enabled = false;
			this.kth = new GameObject(a.sfk());
			this.kth.transform.SetParent(base.transform, false);
			this.kth.transform.localPosition = Vector3.zero;
			this.kth.layer = base.gameObject.layer;
			this.kti = this.kth.AddComponent<SpriteRenderer>();
			this.dvy(this.sourceTexturePath);
			return;
		}
		if (this.kti != null)
		{
			this.kti.enabled = true;
		}
	}

	// Token: 0x060023DA RID: 9178 RVA: 0x0011F610 File Offset: 0x0011D810
	private void nkb()
	{
		if (!this.ktl || this.ktm == null || this.ktm.Length == 0)
		{
			return;
		}
		if (Time.time >= this.ktj)
		{
			this.ktk = (this.ktk + 1) % this.ktm.Length;
			if (this.kti != null && this.ktm[this.ktk] != null)
			{
				this.kti.sprite = this.ktm[this.ktk];
			}
			this.ktj = Time.time + 4428f / this.frameRate;
			if (!this.isLoop && this.ktk == this.ktm.Length - 1)
			{
				if (this.kth != null)
				{
					global::UnityEngine.Object.Destroy(this.kth);
					return;
				}
				base.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x060023DB RID: 9179 RVA: 0x0011F6F1 File Offset: 0x0011D8F1
	public void bas()
	{
		this.ktl = true;
		this.ktj = Time.time + 8310f / this.frameRate;
		Debug.Log(string.Format(a.sfl(), this.ktl));
	}

	// Token: 0x060023DC RID: 9180 RVA: 0x0011F72C File Offset: 0x0011D92C
	public void nfa()
	{
		this.ktl = false;
		Debug.Log(a.sfm());
	}

	// Token: 0x060023DD RID: 9181 RVA: 0x0011F740 File Offset: 0x0011D940
	private void err()
	{
		if (!this.ktl || this.ktm == null || this.ktm.Length == 0)
		{
			return;
		}
		if (Time.time >= this.ktj)
		{
			this.ktk = (this.ktk + 1) % this.ktm.Length;
			if (this.kti != null && this.ktm[this.ktk] != null)
			{
				this.kti.sprite = this.ktm[this.ktk];
			}
			this.ktj = Time.time + -204f / this.frameRate;
			if (!this.isLoop && this.ktk == this.ktm.Length - 1)
			{
				if (this.kth != null)
				{
					global::UnityEngine.Object.Destroy(this.kth);
					return;
				}
				base.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x060023DE RID: 9182 RVA: 0x0011F821 File Offset: 0x0011DA21
	public void hjd()
	{
		this.ktl = false;
		Debug.Log(a.sfn());
	}

	// Token: 0x060023DF RID: 9183 RVA: 0x0011F834 File Offset: 0x0011DA34
	public void dwc()
	{
		string[] array = new string[8];
		array[0] = a.sfo();
		array[1] = string.Format(a.sfp(), this.kti != null);
		int num = 2;
		string text = a.sfq();
		object obj = this.ktm != null;
		Sprite[] array2 = this.ktm;
		array[num] = string.Format(text, obj, (array2 != null) ? array2.Length : 0);
		array[3] = string.Format(a.sfr(), this.ktl);
		array[4] = string.Format(a.sfs(), this.ktk);
		array[5] = string.Format(a.sft(), this.frameRate);
		array[6] = string.Format(a.sfu(), this.ktj);
		array[7] = string.Format(a.sfv(), Time.time);
		Debug.Log(string.Concat(array));
	}

	// Token: 0x060023E0 RID: 9184 RVA: 0x0011F920 File Offset: 0x0011DB20
	private void mj()
	{
		this.ktk = 0;
		this.ktj = Time.time + 5046f / this.frameRate;
		this.ktl = true;
		string text = a.sfw();
		object obj = this.ktl;
		Sprite[] array = this.ktm;
		Debug.Log(string.Format(text, obj, (array != null) ? array.Length : 0));
	}

	// Token: 0x060023E1 RID: 9185 RVA: 0x0011F984 File Offset: 0x0011DB84
	public void fpm(Sprite[] a, float b = 10f)
	{
		this.ktm = a;
		this.frameRate = b;
		this.ktk = 0;
		string text = a.sfx();
		Sprite[] array = this.ktm;
		Debug.Log(string.Format(text, (array != null) ? array.Length : 0, this.frameRate));
		if (this.ktm != null && this.ktm.Length != 0)
		{
			this.kti.sprite = this.ktm[0];
		}
		this.dwa();
	}

	// Token: 0x060023E2 RID: 9186 RVA: 0x0011FA00 File Offset: 0x0011DC00
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnEnable()
	{
		this.ktk = 0;
		this.ktj = Time.time + 1f / this.frameRate;
		this.ktl = true;
		string text = a.sfy();
		object obj = this.ktl;
		Sprite[] array = this.ktm;
		Debug.Log(string.Format(text, obj, (array != null) ? array.Length : 0));
	}

	// Token: 0x060023E3 RID: 9187 RVA: 0x0011FA61 File Offset: 0x0011DC61
	public void hdl()
	{
		this.ktl = true;
		this.ktj = Time.time + 2681f / this.frameRate;
		Debug.Log(string.Format(a.sfz(), this.ktl));
	}

	// Token: 0x060023E4 RID: 9188 RVA: 0x0011FA9C File Offset: 0x0011DC9C
	public void dwb()
	{
		this.ktl = false;
		this.ktk = 0;
		if (this.ktm != null && this.ktm.Length != 0)
		{
			this.kti.sprite = this.ktm[0];
		}
		Debug.Log(a.sga());
	}

	// Token: 0x060023E5 RID: 9189 RVA: 0x0011FADA File Offset: 0x0011DCDA
	public void cv()
	{
		this.ktl = true;
		this.ktj = Time.time + 8966f / this.frameRate;
		Debug.Log(string.Format(a.sgb(), this.ktl));
	}

	// Token: 0x060023E6 RID: 9190 RVA: 0x0011FB15 File Offset: 0x0011DD15
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void Pause()
	{
		this.ktl = false;
		Debug.Log(a.sgc());
	}

	// Token: 0x060023E7 RID: 9191 RVA: 0x0011FB28 File Offset: 0x0011DD28
	public void ise(string a)
	{
		Debug.Log(a.sgd() + a);
		this.ktm = Resources.LoadAll<Sprite>(a);
		if (this.ktm == null || this.ktm.Length == 0)
		{
			Debug.LogError(a.sge() + a);
			return;
		}
		this.ktk = 0;
		if (this.kti != null && this.ktm.Length != 0)
		{
			this.kti.sprite = this.ktm[0];
		}
		this.dwa();
	}

	// Token: 0x060023E8 RID: 9192 RVA: 0x0011FBAC File Offset: 0x0011DDAC
	private void bey()
	{
		this.ktk = 0;
		this.ktj = Time.time + 5267f / this.frameRate;
		this.ktl = true;
		string text = a.sgf();
		object obj = this.ktl;
		Sprite[] array = this.ktm;
		Debug.Log(string.Format(text, obj, (array != null) ? array.Length : 0));
	}

	// Token: 0x060023E9 RID: 9193 RVA: 0x0011FC10 File Offset: 0x0011DE10
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
		if (!this.ktl || this.ktm == null || this.ktm.Length == 0)
		{
			return;
		}
		if (Time.time >= this.ktj)
		{
			this.ktk = (this.ktk + 1) % this.ktm.Length;
			if (this.kti != null && this.ktm[this.ktk] != null)
			{
				this.kti.sprite = this.ktm[this.ktk];
			}
			this.ktj = Time.time + 1f / this.frameRate;
			if (!this.isLoop && this.ktk == this.ktm.Length - 1)
			{
				if (this.kth != null)
				{
					global::UnityEngine.Object.Destroy(this.kth);
					return;
				}
				base.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x060023EA RID: 9194 RVA: 0x0011FCF4 File Offset: 0x0011DEF4
	public void dvz(Sprite[] a, float b = 10f)
	{
		this.ktm = a;
		this.frameRate = b;
		this.ktk = 0;
		string text = a.sgg();
		Sprite[] array = this.ktm;
		Debug.Log(string.Format(text, (array != null) ? array.Length : 0, this.frameRate));
		if (this.ktm != null && this.ktm.Length != 0)
		{
			this.kti.sprite = this.ktm[0];
		}
		this.dwa();
	}

	// Token: 0x040009F3 RID: 2547
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	private string sourceTexturePath;

	// Token: 0x040009F4 RID: 2548
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float frameRate = 10f;

	// Token: 0x040009F5 RID: 2549
	private GameObject kth;

	// Token: 0x040009F6 RID: 2550
	private SpriteRenderer kti;

	// Token: 0x040009F7 RID: 2551
	private float ktj;

	// Token: 0x040009F8 RID: 2552
	private int ktk;

	// Token: 0x040009F9 RID: 2553
	private bool ktl = true;

	// Token: 0x040009FA RID: 2554
	private Sprite[] ktm;

	// Token: 0x040009FB RID: 2555
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isLoop;
}
