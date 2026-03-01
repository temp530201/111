using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000A4 RID: 164
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class MinionAction : MonoBehaviour
{
	// Token: 0x06000B61 RID: 2913 RVA: 0x0007F218 File Offset: 0x0007D418
	[NotObfuscatedCause("Because the method might be a animation method.")]
	public void JumpToMonster()
	{
		if (base.GetComponent<MinionManager>().target != null)
		{
			if (base.transform.position.x > base.GetComponent<MinionManager>().target.transform.position.x)
			{
				this.bqt(0.2f, base.GetComponent<MinionManager>().target.transform.position + new Vector3(30f, 0f, 0f));
				return;
			}
			this.bqt(0.2f, base.GetComponent<MinionManager>().target.transform.position - new Vector3(30f, 0f, 0f));
		}
	}

	// Token: 0x06000B63 RID: 2915 RVA: 0x0007F2DC File Offset: 0x0007D4DC
	public void bqt(float a, Vector3 b)
	{
		base.transform.DOMove(new Vector3(b.x, base.transform.position.y, base.transform.position.z), a, false).SetEase(Ease.InOutSine);
	}

	// Token: 0x06000B64 RID: 2916 RVA: 0x0007F328 File Offset: 0x0007D528
	public void ken()
	{
		if (base.GetComponent<MinionManager>().target != null)
		{
			if (base.transform.position.x > base.GetComponent<MinionManager>().target.transform.position.x)
			{
				this.bqt(7443f, base.GetComponent<MinionManager>().target.transform.position + new Vector3(-3783f, 6038f, 1458f));
				return;
			}
			this.bqt(-1253f, base.GetComponent<MinionManager>().target.transform.position - new Vector3(8720f, 6453f, -8014f));
		}
	}

	// Token: 0x06000B65 RID: 2917 RVA: 0x0007F3EC File Offset: 0x0007D5EC
	public void lc(float a, Vector3 b)
	{
		base.transform.DOMove(new Vector3(b.x, base.transform.position.y, base.transform.position.z), a, false).SetEase(Ease.InOutSine);
	}

	// Token: 0x06000B66 RID: 2918 RVA: 0x0007F438 File Offset: 0x0007D638
	public void ffm()
	{
		if (base.GetComponent<MinionManager>().target != null)
		{
			if (base.transform.position.x > base.GetComponent<MinionManager>().target.transform.position.x)
			{
				this.bqt(-1365f, base.GetComponent<MinionManager>().target.transform.position + new Vector3(-5847f, 1015f, 3015f));
				return;
			}
			this.bqt(-7953f, base.GetComponent<MinionManager>().target.transform.position - new Vector3(-929f, 6484f, -3796f));
		}
	}

	// Token: 0x06000B67 RID: 2919 RVA: 0x0007F4FC File Offset: 0x0007D6FC
	public void lxk()
	{
		if (base.GetComponent<MinionManager>().target != null)
		{
			if (base.transform.position.x > base.GetComponent<MinionManager>().target.transform.position.x)
			{
				this.bqt(-501f, base.GetComponent<MinionManager>().target.transform.position + new Vector3(7738f, -81f, 2516f));
				return;
			}
			this.bqt(6342f, base.GetComponent<MinionManager>().target.transform.position - new Vector3(-1999f, -3286f, -1517f));
		}
	}

	// Token: 0x06000B68 RID: 2920 RVA: 0x0007F5C0 File Offset: 0x0007D7C0
	public void ntj()
	{
		if (base.GetComponent<MinionManager>().target != null)
		{
			if (base.transform.position.x > base.GetComponent<MinionManager>().target.transform.position.x)
			{
				this.bqt(-8332f, base.GetComponent<MinionManager>().target.transform.position + new Vector3(-6621f, -7218f, -5619f));
				return;
			}
			this.bqt(2894f, base.GetComponent<MinionManager>().target.transform.position - new Vector3(-4831f, -1786f, -5166f));
		}
	}
}
