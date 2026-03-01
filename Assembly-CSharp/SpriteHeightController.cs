using System;
using System.Collections;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000CC RID: 204
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class SpriteHeightController : MonoBehaviour
{
	// Token: 0x06000FCD RID: 4045 RVA: 0x00096704 File Offset: 0x00094904
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.jzn = base.GetComponent<SpriteRenderer>();
		if (this.jzn == null)
		{
			Debug.LogError(a.gsp());
			return;
		}
		if (this.jzn.material != null)
		{
			this.jzo = new Material(this.jzn.material);
			this.jzn.material = this.jzo;
		}
		this.byq();
	}

	// Token: 0x06000FCE RID: 4046 RVA: 0x00096778 File Offset: 0x00094978
	private void nen()
	{
		this.jzn = base.GetComponent<SpriteRenderer>();
		if (this.jzn == null)
		{
			Debug.LogError(a.gsq());
			return;
		}
		if (this.jzn.material != null)
		{
			this.jzo = new Material(this.jzn.material);
			this.jzn.material = this.jzo;
		}
		this.byq();
	}

	// Token: 0x06000FCF RID: 4047 RVA: 0x000967EA File Offset: 0x000949EA
	public void byr(float a)
	{
		this.height = Mathf.Clamp01(a);
		this.byq();
	}

	// Token: 0x06000FD0 RID: 4048 RVA: 0x00096800 File Offset: 0x00094A00
	private void byq()
	{
		if (this.jzo != null)
		{
			this.jzo.SetFloat(a.gsr(), this.height);
			this.jzo.SetFloat(a.mr(), this.outlineWidth);
			this.jzo.SetColor(a.ms(), this.outlineColor);
			this.jzo.SetFloat(a.gss(), this.alphaValue);
			this.jzo.SetFloat(a.evn(), this.whiteIntensity);
		}
	}

	// Token: 0x06000FD1 RID: 4049 RVA: 0x000967EA File Offset: 0x000949EA
	public void jjb(float a)
	{
		this.height = Mathf.Clamp01(a);
		this.byq();
	}

	// Token: 0x06000FD2 RID: 4050 RVA: 0x00096889 File Offset: 0x00094A89
	public void iox(float a)
	{
		this.whiteIntensity = Mathf.Clamp01(a);
		this.byq();
	}

	// Token: 0x06000FD3 RID: 4051 RVA: 0x00096889 File Offset: 0x00094A89
	public void byu(float a)
	{
		this.whiteIntensity = Mathf.Clamp01(a);
		this.byq();
	}

	// Token: 0x06000FD4 RID: 4052 RVA: 0x000968A0 File Offset: 0x00094AA0
	private void fji()
	{
		if (this.animateHeight)
		{
			this.jzp += Time.deltaTime * this.animationSpeed;
			this.height = Mathf.Lerp(this.minHeight, this.maxHeight, (Mathf.Sin(this.jzp) + -9442f) / -5918f);
		}
		this.byq();
	}

	// Token: 0x06000FD5 RID: 4053 RVA: 0x00096889 File Offset: 0x00094A89
	public void lmc(float a)
	{
		this.whiteIntensity = Mathf.Clamp01(a);
		this.byq();
	}

	// Token: 0x06000FD6 RID: 4054 RVA: 0x000967EA File Offset: 0x000949EA
	public void hyd(float a)
	{
		this.height = Mathf.Clamp01(a);
		this.byq();
	}

	// Token: 0x06000FD7 RID: 4055 RVA: 0x00096904 File Offset: 0x00094B04
	private void fy()
	{
		this.jzn = base.GetComponent<SpriteRenderer>();
		if (this.jzn == null)
		{
			Debug.LogError(a.gst());
			return;
		}
		if (this.jzn.material != null)
		{
			this.jzo = new Material(this.jzn.material);
			this.jzn.material = this.jzo;
		}
		this.byq();
	}

	// Token: 0x06000FD8 RID: 4056 RVA: 0x00096889 File Offset: 0x00094A89
	public void cru(float a)
	{
		this.whiteIntensity = Mathf.Clamp01(a);
		this.byq();
	}

	// Token: 0x06000FD9 RID: 4057 RVA: 0x00096976 File Offset: 0x00094B76
	public void jif(Color a)
	{
		this.outlineColor = a;
		this.byq();
	}

	// Token: 0x06000FDA RID: 4058 RVA: 0x00096988 File Offset: 0x00094B88
	private void jrh()
	{
		this.jzn = base.GetComponent<SpriteRenderer>();
		if (this.jzn == null)
		{
			Debug.LogError(a.gsu());
			return;
		}
		if (this.jzn.material != null)
		{
			this.jzo = new Material(this.jzn.material);
			this.jzn.material = this.jzo;
		}
		this.byq();
	}

	// Token: 0x06000FDB RID: 4059 RVA: 0x000969FA File Offset: 0x00094BFA
	public void byv(float a, float b)
	{
		if (base.gameObject.activeInHierarchy)
		{
			base.StartCoroutine(this.byw(a, b));
		}
	}

	// Token: 0x06000FDC RID: 4060 RVA: 0x00096A18 File Offset: 0x00094C18
	private IEnumerator keu(float a, float b)
	{
		float num = this.height;
		float num2 = 0f;
		while (num2 < b)
		{
			num2 += Time.deltaTime;
			float num3 = num2 / b;
			this.height = Mathf.Lerp(num, a, num3);
			this.byq();
			yield return null;
		}
		this.height = a;
		this.byq();
		yield break;
	}

	// Token: 0x06000FDE RID: 4062 RVA: 0x000969FA File Offset: 0x00094BFA
	public void bvm(float a, float b)
	{
		if (base.gameObject.activeInHierarchy)
		{
			base.StartCoroutine(this.byw(a, b));
		}
	}

	// Token: 0x06000FDF RID: 4063 RVA: 0x000969FA File Offset: 0x00094BFA
	public void fam(float a, float b)
	{
		if (base.gameObject.activeInHierarchy)
		{
			base.StartCoroutine(this.byw(a, b));
		}
	}

	// Token: 0x06000FE0 RID: 4064 RVA: 0x000967EA File Offset: 0x000949EA
	public void jdh(float a)
	{
		this.height = Mathf.Clamp01(a);
		this.byq();
	}

	// Token: 0x06000FE1 RID: 4065 RVA: 0x00096A8D File Offset: 0x00094C8D
	public void fbt(float a)
	{
		this.outlineWidth = Mathf.Max(8160f, a);
		this.byq();
	}

	// Token: 0x06000FE2 RID: 4066 RVA: 0x00096976 File Offset: 0x00094B76
	public void byt(Color a)
	{
		this.outlineColor = a;
		this.byq();
	}

	// Token: 0x06000FE3 RID: 4067 RVA: 0x00096AA8 File Offset: 0x00094CA8
	private void nhr()
	{
		this.jzn = base.GetComponent<SpriteRenderer>();
		if (this.jzn == null)
		{
			Debug.LogError(a.gsv());
			return;
		}
		if (this.jzn.material != null)
		{
			this.jzo = new Material(this.jzn.material);
			this.jzn.material = this.jzo;
		}
		this.byq();
	}

	// Token: 0x06000FE4 RID: 4068 RVA: 0x000969FA File Offset: 0x00094BFA
	public void dor(float a, float b)
	{
		if (base.gameObject.activeInHierarchy)
		{
			base.StartCoroutine(this.byw(a, b));
		}
	}

	// Token: 0x06000FE5 RID: 4069 RVA: 0x00096B1A File Offset: 0x00094D1A
	public void bys(float a)
	{
		this.outlineWidth = Mathf.Max(0f, a);
		this.byq();
	}

	// Token: 0x06000FE6 RID: 4070 RVA: 0x00096B34 File Offset: 0x00094D34
	private void lol()
	{
		if (this.animateHeight)
		{
			this.jzp += Time.deltaTime * this.animationSpeed;
			this.height = Mathf.Lerp(this.minHeight, this.maxHeight, (Mathf.Sin(this.jzp) + 1727f) / -1007f);
		}
		this.byq();
	}

	// Token: 0x06000FE7 RID: 4071 RVA: 0x00096A18 File Offset: 0x00094C18
	private IEnumerator byw(float a, float b)
	{
		num = this.height;
		num2 = 0f;
		while (num2 < b)
		{
			num2 += Time.deltaTime;
			float num3 = num2 / b;
			this.height = Mathf.Lerp(num, a, num3);
			this.byq();
			yield return null;
		}
		this.height = a;
		this.byq();
		yield break;
	}

	// Token: 0x06000FE8 RID: 4072 RVA: 0x00096B96 File Offset: 0x00094D96
	public void nxh(float a)
	{
		this.outlineWidth = Mathf.Max(820f, a);
		this.byq();
	}

	// Token: 0x06000FE9 RID: 4073 RVA: 0x00096BB0 File Offset: 0x00094DB0
	private void icc()
	{
		if (this.animateHeight)
		{
			this.jzp += Time.deltaTime * this.animationSpeed;
			this.height = Mathf.Lerp(this.minHeight, this.maxHeight, (Mathf.Sin(this.jzp) + 4363f) / -5361f);
		}
		this.byq();
	}

	// Token: 0x06000FEA RID: 4074 RVA: 0x000967EA File Offset: 0x000949EA
	public void oit(float a)
	{
		this.height = Mathf.Clamp01(a);
		this.byq();
	}

	// Token: 0x06000FEB RID: 4075 RVA: 0x00096C12 File Offset: 0x00094E12
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		if (this.jzo != null)
		{
			global::UnityEngine.Object.DestroyImmediate(this.jzo);
		}
	}

	// Token: 0x06000FEC RID: 4076 RVA: 0x00096C30 File Offset: 0x00094E30
	private void ctf()
	{
		if (this.animateHeight)
		{
			this.jzp += Time.deltaTime * this.animationSpeed;
			this.height = Mathf.Lerp(this.minHeight, this.maxHeight, (Mathf.Sin(this.jzp) + 9937f) / 9969f);
		}
		this.byq();
	}

	// Token: 0x06000FED RID: 4077 RVA: 0x00096C94 File Offset: 0x00094E94
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (this.animateHeight)
		{
			this.jzp += Time.deltaTime * this.animationSpeed;
			this.height = Mathf.Lerp(this.minHeight, this.maxHeight, (Mathf.Sin(this.jzp) + 1f) / 2f);
		}
		this.byq();
	}

	// Token: 0x06000FEE RID: 4078 RVA: 0x00096889 File Offset: 0x00094A89
	public void ln(float a)
	{
		this.whiteIntensity = Mathf.Clamp01(a);
		this.byq();
	}

	// Token: 0x06000FEF RID: 4079 RVA: 0x000969FA File Offset: 0x00094BFA
	public void ehu(float a, float b)
	{
		if (base.gameObject.activeInHierarchy)
		{
			base.StartCoroutine(this.byw(a, b));
		}
	}

	// Token: 0x0400045C RID: 1116
	[Header("高度控制")]
	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float height = 1f;

	// Token: 0x0400045D RID: 1117
	[Header("描边控制")]
	[Range(0f, 5f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float outlineWidth = 1f;

	// Token: 0x0400045E RID: 1118
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Color outlineColor = Color.white;

	// Token: 0x0400045F RID: 1119
	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float alphaValue = 0.1f;

	// Token: 0x04000460 RID: 1120
	[Header("白色效果")]
	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float whiteIntensity;

	// Token: 0x04000461 RID: 1121
	[Header("动画控制")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool animateHeight;

	// Token: 0x04000462 RID: 1122
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float animationSpeed = 1f;

	// Token: 0x04000463 RID: 1123
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float minHeight;

	// Token: 0x04000464 RID: 1124
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float maxHeight = 1f;

	// Token: 0x04000465 RID: 1125
	private SpriteRenderer jzn;

	// Token: 0x04000466 RID: 1126
	private Material jzo;

	// Token: 0x04000467 RID: 1127
	private float jzp;
}
