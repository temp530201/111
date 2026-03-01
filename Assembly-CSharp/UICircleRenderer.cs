using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000251 RID: 593
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class UICircleRenderer : MaskableGraphic
{
	// Token: 0x060031DF RID: 12767 RVA: 0x0018763D File Offset: 0x0018583D
	public int cpk()
	{
		return this.segments;
	}

	// Token: 0x060031E0 RID: 12768 RVA: 0x00187645 File Offset: 0x00185845
	public bool gao()
	{
		return this.filled;
	}

	// Token: 0x060031E1 RID: 12769 RVA: 0x0018764D File Offset: 0x0018584D
	public float iwi()
	{
		return this.thickness;
	}

	// Token: 0x060031E2 RID: 12770 RVA: 0x00187655 File Offset: 0x00185855
	public float kux()
	{
		return this.radius;
	}

	// Token: 0x060031E3 RID: 12771 RVA: 0x0018765D File Offset: 0x0018585D
	public void fcx(Color a)
	{
		this.color = a;
	}

	// Token: 0x060031E4 RID: 12772 RVA: 0x00187666 File Offset: 0x00185866
	public void byh(float a)
	{
		this.radius = a;
		this.SetVerticesDirty();
	}

	// Token: 0x17000146 RID: 326
	// (get) Token: 0x060031EF RID: 12783 RVA: 0x00187645 File Offset: 0x00185845
	// (set) Token: 0x060031E5 RID: 12773 RVA: 0x00187675 File Offset: 0x00185875
	public bool oab
	{
		get
		{
			return this.filled;
		}
		set
		{
			this.filled = value;
			this.SetVerticesDirty();
		}
	}

	// Token: 0x060031E6 RID: 12774 RVA: 0x00187655 File Offset: 0x00185855
	public float ibf()
	{
		return this.radius;
	}

	// Token: 0x17000143 RID: 323
	// (get) Token: 0x06003201 RID: 12801 RVA: 0x00187655 File Offset: 0x00185855
	// (set) Token: 0x060031E7 RID: 12775 RVA: 0x00187666 File Offset: 0x00185866
	public float nzy
	{
		get
		{
			return this.radius;
		}
		set
		{
			this.radius = value;
			this.SetVerticesDirty();
		}
	}

	// Token: 0x060031E8 RID: 12776 RVA: 0x00187684 File Offset: 0x00185884
	public void cey(float a)
	{
		this.nzy = a;
	}

	// Token: 0x060031E9 RID: 12777 RVA: 0x00187690 File Offset: 0x00185890
	private void fcv(VertexHelper a)
	{
		float num = this.radius - this.thickness * 0.5f;
		float num2 = this.radius + this.thickness * 0.5f;
		for (int i = 0; i <= this.segments; i++)
		{
			float num3 = (float)i / (float)this.segments * 2f * 3.1415927f;
			float num4 = Mathf.Cos(num3);
			float num5 = Mathf.Sin(num3);
			UIVertex simpleVert = UIVertex.simpleVert;
			simpleVert.position = new Vector3(num4 * num, num5 * num, 0f);
			simpleVert.color = this.color;
			a.AddVert(simpleVert);
			UIVertex simpleVert2 = UIVertex.simpleVert;
			simpleVert2.position = new Vector3(num4 * num2, num5 * num2, 0f);
			simpleVert2.color = this.color;
			a.AddVert(simpleVert2);
			if (i > 0)
			{
				int num6 = (i - 1) * 2;
				int num7 = num6 + 1;
				int num8 = i * 2;
				int num9 = num8 + 1;
				a.AddTriangle(num6, num8, num7);
				a.AddTriangle(num8, num9, num7);
			}
		}
	}

	// Token: 0x060031EA RID: 12778 RVA: 0x0018763D File Offset: 0x0018583D
	public int kmo()
	{
		return this.segments;
	}

	// Token: 0x060031EB RID: 12779 RVA: 0x00187655 File Offset: 0x00185855
	public float fdz()
	{
		return this.radius;
	}

	// Token: 0x060031ED RID: 12781 RVA: 0x00187666 File Offset: 0x00185866
	public void mcx(float a)
	{
		this.radius = a;
		this.SetVerticesDirty();
	}

	// Token: 0x17000144 RID: 324
	// (get) Token: 0x060031EE RID: 12782 RVA: 0x0018763D File Offset: 0x0018583D
	// (set) Token: 0x060031FA RID: 12794 RVA: 0x001877FA File Offset: 0x001859FA
	public int nzz
	{
		get
		{
			return this.segments;
		}
		set
		{
			this.segments = Mathf.Max(3, value);
			this.SetVerticesDirty();
		}
	}

	// Token: 0x060031F0 RID: 12784 RVA: 0x001877CC File Offset: 0x001859CC
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	protected override void OnPopulateMesh(VertexHelper vh)
	{
		vh.Clear();
		if (this.filled)
		{
			this.fcu(vh);
			return;
		}
		this.fcv(vh);
	}

	// Token: 0x060031F1 RID: 12785 RVA: 0x00187684 File Offset: 0x00185884
	public void fcw(float a)
	{
		this.nzy = a;
	}

	// Token: 0x060031F2 RID: 12786 RVA: 0x00187666 File Offset: 0x00185866
	public void nlc(float a)
	{
		this.radius = a;
		this.SetVerticesDirty();
	}

	// Token: 0x17000145 RID: 325
	// (get) Token: 0x060031F3 RID: 12787 RVA: 0x0018764D File Offset: 0x0018584D
	// (set) Token: 0x060031F9 RID: 12793 RVA: 0x001877EB File Offset: 0x001859EB
	public float oaa
	{
		get
		{
			return this.thickness;
		}
		set
		{
			this.thickness = value;
			this.SetVerticesDirty();
		}
	}

	// Token: 0x060031F4 RID: 12788 RVA: 0x00187645 File Offset: 0x00185845
	public bool kho()
	{
		return this.filled;
	}

	// Token: 0x060031F5 RID: 12789 RVA: 0x00187655 File Offset: 0x00185855
	public float jre()
	{
		return this.radius;
	}

	// Token: 0x060031F6 RID: 12790 RVA: 0x0018763D File Offset: 0x0018583D
	public int exb()
	{
		return this.segments;
	}

	// Token: 0x060031F7 RID: 12791 RVA: 0x001877CC File Offset: 0x001859CC
	protected virtual void osv(VertexHelper vh)
	{
		vh.Clear();
		if (this.filled)
		{
			this.fcu(vh);
			return;
		}
		this.fcv(vh);
	}

	// Token: 0x060031F8 RID: 12792 RVA: 0x00187684 File Offset: 0x00185884
	public void lxa(float a)
	{
		this.nzy = a;
	}

	// Token: 0x060031FB RID: 12795 RVA: 0x00187645 File Offset: 0x00185845
	public bool ktf()
	{
		return this.filled;
	}

	// Token: 0x060031FC RID: 12796 RVA: 0x001877CC File Offset: 0x001859CC
	protected virtual void hsa(VertexHelper vh)
	{
		vh.Clear();
		if (this.filled)
		{
			this.fcu(vh);
			return;
		}
		this.fcv(vh);
	}

	// Token: 0x060031FD RID: 12797 RVA: 0x00187810 File Offset: 0x00185A10
	private void lcy(VertexHelper a)
	{
		float num = this.radius - this.thickness * -1714f;
		float num2 = this.radius + this.thickness * 7997f;
		for (int i = 0; i <= this.segments; i++)
		{
			float num3 = (float)i / (float)this.segments * 9582f * 9914f;
			float num4 = Mathf.Cos(num3);
			float num5 = Mathf.Sin(num3);
			UIVertex simpleVert = UIVertex.simpleVert;
			simpleVert.position = new Vector3(num4 * num, num5 * num, -7184f);
			simpleVert.color = this.color;
			a.AddVert(simpleVert);
			UIVertex simpleVert2 = UIVertex.simpleVert;
			simpleVert2.position = new Vector3(num4 * num2, num5 * num2, -8124f);
			simpleVert2.color = this.color;
			a.AddVert(simpleVert2);
			if (i > 0)
			{
				int num6 = (i - 1) * 2;
				int num7 = num6 + 1;
				int num8 = i * 2;
				int num9 = num8 + 1;
				a.AddTriangle(num6, num8, num7);
				a.AddTriangle(num8, num9, num7);
			}
		}
	}

	// Token: 0x060031FE RID: 12798 RVA: 0x00187928 File Offset: 0x00185B28
	private void fcu(VertexHelper a)
	{
		UIVertex simpleVert = UIVertex.simpleVert;
		simpleVert.position = Vector3.zero;
		simpleVert.color = this.color;
		a.AddVert(simpleVert);
		for (int i = 0; i <= this.segments; i++)
		{
			float num = (float)i / (float)this.segments * 2f * 3.1415927f;
			float num2 = Mathf.Cos(num) * this.radius;
			float num3 = Mathf.Sin(num) * this.radius;
			UIVertex simpleVert2 = UIVertex.simpleVert;
			simpleVert2.position = new Vector3(num2, num3, 0f);
			simpleVert2.color = this.color;
			a.AddVert(simpleVert2);
			if (i > 0)
			{
				a.AddTriangle(0, i, i + 1);
			}
		}
	}

	// Token: 0x060031FF RID: 12799 RVA: 0x0018765D File Offset: 0x0018585D
	public void hrd(Color a)
	{
		this.color = a;
	}

	// Token: 0x06003200 RID: 12800 RVA: 0x0018765D File Offset: 0x0018585D
	public void ckw(Color a)
	{
		this.color = a;
	}

	// Token: 0x04000E62 RID: 3682
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float radius = 50f;

	// Token: 0x04000E63 RID: 3683
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int segments = 64;

	// Token: 0x04000E64 RID: 3684
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float thickness = 2f;

	// Token: 0x04000E65 RID: 3685
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool filled;
}
