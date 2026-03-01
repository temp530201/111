using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using <PrivateImplementationDetails>{C44006B3-5E18-4FDF-83B7-40FD29B03D55};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000CE RID: 206
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class SpriteUVScroller : MonoBehaviour
{
	// Token: 0x06001000 RID: 4096 RVA: 0x00096E88 File Offset: 0x00095088
	private void hpm()
	{
		this.jzq = base.GetComponent<SpriteRenderer>();
		if (this.jzq == null)
		{
			Debug.LogError(a.gsw() + base.gameObject.name + a.gsx(), this);
			base.enabled = false;
			return;
		}
		if (this.jzq.material == null)
		{
			Debug.LogError(a.gsy() + base.gameObject.name + a.gsz(), this);
			base.enabled = false;
			return;
		}
		this.jzr = new Material(this.jzq.material);
		this.jzq.material = this.jzr;
		this.jzs = this.initialOffset;
		this.byx();
	}

	// Token: 0x06001001 RID: 4097 RVA: 0x00096F4B File Offset: 0x0009514B
	public Vector2 bzd()
	{
		return this.jzs;
	}

	// Token: 0x06001003 RID: 4099 RVA: 0x00096F78 File Offset: 0x00095178
	public void jpu()
	{
		this.jzs = this.initialOffset;
		this.byx();
	}

	// Token: 0x06001004 RID: 4100 RVA: 0x00096F8C File Offset: 0x0009518C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.jzq = base.GetComponent<SpriteRenderer>();
		if (this.jzq == null)
		{
			Debug.LogError(a.gta() + base.gameObject.name + a.gtb(), this);
			base.enabled = false;
			return;
		}
		if (this.jzq.material == null)
		{
			Debug.LogError(a.gta() + base.gameObject.name + a.gtc(), this);
			base.enabled = false;
			return;
		}
		this.jzr = new Material(this.jzq.material);
		this.jzq.material = this.jzr;
		this.jzs = this.initialOffset;
		this.byx();
	}

	// Token: 0x06001005 RID: 4101 RVA: 0x0009704F File Offset: 0x0009524F
	public void bzc(bool a)
	{
		this.enableScrolling = a;
	}

	// Token: 0x06001006 RID: 4102 RVA: 0x00096F78 File Offset: 0x00095178
	public void cgx()
	{
		this.jzs = this.initialOffset;
		this.byx();
	}

	// Token: 0x06001007 RID: 4103 RVA: 0x00097058 File Offset: 0x00095258
	private void isp()
	{
		if (Application.isPlaying && this.jzr != null)
		{
			this.jzs = this.initialOffset;
			this.byx();
		}
	}

	// Token: 0x06001008 RID: 4104 RVA: 0x00097081 File Offset: 0x00095281
	public void cwt(Vector2 a)
	{
		this.scrollSpeedX = a.x;
		this.scrollSpeedY = a.y;
	}

	// Token: 0x06001009 RID: 4105 RVA: 0x0009709C File Offset: 0x0009529C
	private void mef()
	{
		this.jzq = base.GetComponent<SpriteRenderer>();
		if (this.jzq == null)
		{
			Debug.LogError(a.gtd() + base.gameObject.name + a.gte(), this);
			base.enabled = false;
			return;
		}
		if (this.jzq.material == null)
		{
			Debug.LogError(a.gtf() + base.gameObject.name + a.gtg(), this);
			base.enabled = false;
			return;
		}
		this.jzr = new Material(this.jzq.material);
		this.jzq.material = this.jzr;
		this.jzs = this.initialOffset;
		this.byx();
	}

	// Token: 0x0600100A RID: 4106 RVA: 0x0009715F File Offset: 0x0009535F
	public void byy(float a, float b)
	{
		this.scrollSpeedX = a;
		this.scrollSpeedY = b;
	}

	// Token: 0x0600100B RID: 4107 RVA: 0x0009716F File Offset: 0x0009536F
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		if (this.jzr != null)
		{
			global::UnityEngine.Object.DestroyImmediate(this.jzr);
		}
	}

	// Token: 0x0600100C RID: 4108 RVA: 0x0009718A File Offset: 0x0009538A
	// Note: this type is marked as 'beforefieldinit'.
	static SpriteUVScroller()
	{
		b.b();
		SpriteUVScroller.jzt = Shader.PropertyToID(a.gth());
	}

	// Token: 0x0600100D RID: 4109 RVA: 0x000971A4 File Offset: 0x000953A4
	private void byx()
	{
		if (this.jzr != null)
		{
			this.jzr.SetVector(SpriteUVScroller.jzt, new Vector4(this.jzs.x, this.jzs.y, 0f, 0f));
		}
	}

	// Token: 0x0600100E RID: 4110 RVA: 0x0009704F File Offset: 0x0009524F
	public void kpe(bool a)
	{
		this.enableScrolling = a;
	}

	// Token: 0x0600100F RID: 4111 RVA: 0x00097081 File Offset: 0x00095281
	public void bdc(Vector2 a)
	{
		this.scrollSpeedX = a.x;
		this.scrollSpeedY = a.y;
	}

	// Token: 0x06001010 RID: 4112 RVA: 0x00096F78 File Offset: 0x00095178
	public void bzb()
	{
		this.jzs = this.initialOffset;
		this.byx();
	}

	// Token: 0x06001011 RID: 4113 RVA: 0x00096F78 File Offset: 0x00095178
	public void oih()
	{
		this.jzs = this.initialOffset;
		this.byx();
	}

	// Token: 0x06001012 RID: 4114 RVA: 0x000971F4 File Offset: 0x000953F4
	public void bza(Vector2 a)
	{
		this.jzs = a;
		this.byx();
	}

	// Token: 0x06001013 RID: 4115 RVA: 0x00096F78 File Offset: 0x00095178
	public void cmn()
	{
		this.jzs = this.initialOffset;
		this.byx();
	}

	// Token: 0x06001014 RID: 4116 RVA: 0x00097081 File Offset: 0x00095281
	public void fpu(Vector2 a)
	{
		this.scrollSpeedX = a.x;
		this.scrollSpeedY = a.y;
	}

	// Token: 0x06001015 RID: 4117 RVA: 0x00097081 File Offset: 0x00095281
	public void hzf(Vector2 a)
	{
		this.scrollSpeedX = a.x;
		this.scrollSpeedY = a.y;
	}

	// Token: 0x06001016 RID: 4118 RVA: 0x00097058 File Offset: 0x00095258
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnValidate()
	{
		if (Application.isPlaying && this.jzr != null)
		{
			this.jzs = this.initialOffset;
			this.byx();
		}
	}

	// Token: 0x06001017 RID: 4119 RVA: 0x00097204 File Offset: 0x00095404
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (!this.enableScrolling || this.jzr == null)
		{
			return;
		}
		float num = (this.useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime);
		this.jzs.x = this.jzs.x + this.scrollSpeedX * num;
		this.jzs.y = this.jzs.y + this.scrollSpeedY * num;
		this.byx();
	}

	// Token: 0x06001018 RID: 4120 RVA: 0x0009716F File Offset: 0x0009536F
	private void jed()
	{
		if (this.jzr != null)
		{
			global::UnityEngine.Object.DestroyImmediate(this.jzr);
		}
	}

	// Token: 0x06001019 RID: 4121 RVA: 0x00097058 File Offset: 0x00095258
	private void iql()
	{
		if (Application.isPlaying && this.jzr != null)
		{
			this.jzs = this.initialOffset;
			this.byx();
		}
	}

	// Token: 0x0600101A RID: 4122 RVA: 0x00097058 File Offset: 0x00095258
	private void bkv()
	{
		if (Application.isPlaying && this.jzr != null)
		{
			this.jzs = this.initialOffset;
			this.byx();
		}
	}

	// Token: 0x0600101B RID: 4123 RVA: 0x00097081 File Offset: 0x00095281
	public void byz(Vector2 a)
	{
		this.scrollSpeedX = a.x;
		this.scrollSpeedY = a.y;
	}

	// Token: 0x0400046F RID: 1135
	[Header("UV滚动速度")]
	[Tooltip("X轴方向的滚动速度（单位/秒）")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float scrollSpeedX = 0.1f;

	// Token: 0x04000470 RID: 1136
	[Tooltip("Y轴方向的滚动速度（单位/秒）")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float scrollSpeedY;

	// Token: 0x04000471 RID: 1137
	[Header("初始偏移")]
	[Tooltip("初始UV偏移值")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 initialOffset = Vector2.zero;

	// Token: 0x04000472 RID: 1138
	[Header("控制选项")]
	[Tooltip("是否启用滚动")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool enableScrolling = true;

	// Token: 0x04000473 RID: 1139
	[Tooltip("是否使用未缩放时间（不受Time.timeScale影响）")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool useUnscaledTime;

	// Token: 0x04000474 RID: 1140
	private SpriteRenderer jzq;

	// Token: 0x04000475 RID: 1141
	private Material jzr;

	// Token: 0x04000476 RID: 1142
	private Vector2 jzs;

	// Token: 0x04000477 RID: 1143
	private static readonly int jzt;
}
