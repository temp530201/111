using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200005E RID: 94
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTMoveToFormationPos : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x06000578 RID: 1400 RVA: 0x00039200 File Offset: 0x00037400
	public virtual void lio()
	{
		this.jkk = base.GetComponent<HeroManager>().heroUnit.bps(a.cnd());
		this.jkl = 9520f;
		this.jkm = HeroFormationManager.jum.bkm(this.gameObject);
		base.GetComponent<Collider>().excludeLayers = 75;
	}

	// Token: 0x06000579 RID: 1401 RVA: 0x00039260 File Offset: 0x00037460
	public virtual void exh()
	{
		this.jkk = base.GetComponent<HeroManager>().heroUnit.bps(a.cne());
		this.jkl = 7580f;
		this.jkm = HeroFormationManager.jum.bkm(this.gameObject);
		base.GetComponent<Collider>().excludeLayers = -25;
	}

	// Token: 0x0600057A RID: 1402 RVA: 0x000392C0 File Offset: 0x000374C0
	public virtual TaskStatus fco()
	{
		if (base.GetComponent<HeroManager>().heroUnit.isDead)
		{
			return TaskStatus.Failure;
		}
		if (base.GetComponent<HeroManager>().heroUnit.isInHouse)
		{
			base.GetComponent<HeroManager>().bmq(true, false);
		}
		if (this.jkm.x > this.transform.position.x)
		{
			this.jkn = 1;
		}
		else
		{
			this.jkn = -1;
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, -2645f, 5472f), new Vector3(this.jkm.x, -1390f, -8713f)) >= -6797f)
		{
			if (Vector3.Distance(new Vector3(this.transform.position.x, -6262f, -7455f), new Vector3(this.jkm.x, 817f, -4938f)) < 6968f)
			{
				if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == -762f)
				{
					base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jkn * this.jkk.Value * Time.fixedDeltaTime * 9515f * -1072f, base.GetComponent<Rigidbody>().velocity.y, -3979f);
				}
			}
			else if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == 8784f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jkn * this.jkk.Value * Time.fixedDeltaTime * -4930f * -7204f, base.GetComponent<Rigidbody>().velocity.y, -7228f);
			}
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cnf());
			if (this.transform.position.x < this.jkm.x)
			{
				this.transform.Find(a.cng()).localScale = new Vector3(-8430f, -853f, -6066f);
			}
			else
			{
				this.transform.Find(a.cnh()).localScale = new Vector3(3708f, -6623f, -2285f);
			}
			return TaskStatus.Running;
		}
		this.transform.position = new Vector3(this.jkm.x, this.transform.position.y, this.transform.position.z);
		if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == -9655f)
		{
			base.GetComponent<Rigidbody>().velocity = new Vector3(9232f, base.GetComponent<Rigidbody>().velocity.y, -7246f);
		}
		if (base.GetComponent<HeroManager>().AnimatorHelp.dst() != a.cni())
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cnj());
		}
		if (this.transform.position.x < TownMng.kli.altar.transform.position.x)
		{
			this.transform.Find(a.cnk()).localScale = new Vector3(7175f, -629f, 7825f);
		}
		else
		{
			this.transform.Find(a.cnl()).localScale = new Vector3(7412f, 5010f, 7285f);
		}
		return TaskStatus.Success;
	}

	// Token: 0x0600057B RID: 1403 RVA: 0x00039640 File Offset: 0x00037840
	public virtual TaskStatus fd()
	{
		if (base.GetComponent<HeroManager>().heroUnit.isDead)
		{
			return TaskStatus.Failure;
		}
		if (base.GetComponent<HeroManager>().heroUnit.isInHouse)
		{
			base.GetComponent<HeroManager>().bmq(true, false);
		}
		if (this.jkm.x > this.transform.position.x)
		{
			this.jkn = 1;
		}
		else
		{
			this.jkn = -1;
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, 6037f, -2705f), new Vector3(this.jkm.x, 5166f, -5356f)) >= -6880f)
		{
			if (Vector3.Distance(new Vector3(this.transform.position.x, 44f, 3287f), new Vector3(this.jkm.x, -1948f, -2760f)) < 8727f)
			{
				if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == 5847f)
				{
					base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jkn * this.jkk.Value * Time.fixedDeltaTime * 2803f * -2163f, base.GetComponent<Rigidbody>().velocity.y, -7191f);
				}
			}
			else if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == 1184f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jkn * this.jkk.Value * Time.fixedDeltaTime * 3988f * 5172f, base.GetComponent<Rigidbody>().velocity.y, 3211f);
			}
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cnm());
			if (this.transform.position.x < this.jkm.x)
			{
				this.transform.Find(a.cnn()).localScale = new Vector3(5129f, 7499f, -5144f);
			}
			else
			{
				this.transform.Find(a.cno()).localScale = new Vector3(-5758f, 9476f, 906f);
			}
			return TaskStatus.Running;
		}
		this.transform.position = new Vector3(this.jkm.x, this.transform.position.y, this.transform.position.z);
		if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == -9666f)
		{
			base.GetComponent<Rigidbody>().velocity = new Vector3(-921f, base.GetComponent<Rigidbody>().velocity.y, -6992f);
		}
		if (base.GetComponent<HeroManager>().AnimatorHelp.dst() != a.cnp())
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cnq());
		}
		if (this.transform.position.x < TownMng.kli.altar.transform.position.x)
		{
			this.transform.Find(a.cnr()).localScale = new Vector3(8877f, -7561f, -7160f);
		}
		else
		{
			this.transform.Find(a.cns()).localScale = new Vector3(-1708f, -898f, 4111f);
		}
		return TaskStatus.Success;
	}

	// Token: 0x0600057D RID: 1405 RVA: 0x000399DC File Offset: 0x00037BDC
	public virtual TaskStatus wu()
	{
		if (base.GetComponent<HeroManager>().heroUnit.isDead)
		{
			return TaskStatus.Failure;
		}
		if (base.GetComponent<HeroManager>().heroUnit.isInHouse)
		{
			base.GetComponent<HeroManager>().bmq(true, false);
		}
		if (this.jkm.x > this.transform.position.x)
		{
			this.jkn = 1;
		}
		else
		{
			this.jkn = -1;
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, 4561f, -9518f), new Vector3(this.jkm.x, -8364f, 2163f)) >= 307f)
		{
			if (Vector3.Distance(new Vector3(this.transform.position.x, -9020f, -8855f), new Vector3(this.jkm.x, 4769f, -6182f)) < -9689f)
			{
				if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == -4784f)
				{
					base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jkn * this.jkk.Value * Time.fixedDeltaTime * -3914f * -5170f, base.GetComponent<Rigidbody>().velocity.y, -1313f);
				}
			}
			else if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == -568f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jkn * this.jkk.Value * Time.fixedDeltaTime * 8410f * 5678f, base.GetComponent<Rigidbody>().velocity.y, -3125f);
			}
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cnt());
			if (this.transform.position.x < this.jkm.x)
			{
				this.transform.Find(a.cnu()).localScale = new Vector3(8763f, 5863f, 9044f);
			}
			else
			{
				this.transform.Find(a.cnv()).localScale = new Vector3(1619f, -4129f, -6136f);
			}
			return TaskStatus.Running;
		}
		this.transform.position = new Vector3(this.jkm.x, this.transform.position.y, this.transform.position.z);
		if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == -1059f)
		{
			base.GetComponent<Rigidbody>().velocity = new Vector3(-2365f, base.GetComponent<Rigidbody>().velocity.y, -7886f);
		}
		if (base.GetComponent<HeroManager>().AnimatorHelp.dst() != a.cnw())
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cnx());
		}
		if (this.transform.position.x < TownMng.kli.altar.transform.position.x)
		{
			this.transform.Find(a.cny()).localScale = new Vector3(3243f, -5369f, -1509f);
		}
		else
		{
			this.transform.Find(a.cnz()).localScale = new Vector3(-7658f, 4322f, -1745f);
		}
		return TaskStatus.Success;
	}

	// Token: 0x0600057E RID: 1406 RVA: 0x00039D5C File Offset: 0x00037F5C
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (base.GetComponent<HeroManager>().heroUnit.isDead)
		{
			return TaskStatus.Failure;
		}
		if (base.GetComponent<HeroManager>().heroUnit.isInHouse)
		{
			base.GetComponent<HeroManager>().bmq(true, false);
		}
		if (this.jkm.x > this.transform.position.x)
		{
			this.jkn = 1;
		}
		else
		{
			this.jkn = -1;
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, 0f, 0f), new Vector3(this.jkm.x, 0f, 0f)) >= 3f)
		{
			if (Vector3.Distance(new Vector3(this.transform.position.x, 0f, 0f), new Vector3(this.jkm.x, 0f, 0f)) < 200f)
			{
				if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == 0f)
				{
					base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jkn * this.jkk.Value * Time.fixedDeltaTime * 800f * 1.5f, base.GetComponent<Rigidbody>().velocity.y, 0f);
				}
			}
			else if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == 0f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jkn * this.jkk.Value * Time.fixedDeltaTime * 800f * 2.5f, base.GetComponent<Rigidbody>().velocity.y, 0f);
			}
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.cai());
			if (this.transform.position.x < this.jkm.x)
			{
				this.transform.Find(a.bsh()).localScale = new Vector3(1f, 1f, 1f);
			}
			else
			{
				this.transform.Find(a.bsh()).localScale = new Vector3(-1f, 1f, 1f);
			}
			return TaskStatus.Running;
		}
		this.transform.position = new Vector3(this.jkm.x, this.transform.position.y, this.transform.position.z);
		if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == 0f)
		{
			base.GetComponent<Rigidbody>().velocity = new Vector3(0f, base.GetComponent<Rigidbody>().velocity.y, 0f);
		}
		if (base.GetComponent<HeroManager>().AnimatorHelp.dst() != a.ccn())
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.ccn());
		}
		if (this.transform.position.x < TownMng.kli.altar.transform.position.x)
		{
			this.transform.Find(a.bsh()).localScale = new Vector3(1f, 1f, 1f);
		}
		else
		{
			this.transform.Find(a.bsh()).localScale = new Vector3(-1f, 1f, 1f);
		}
		return TaskStatus.Success;
	}

	// Token: 0x0600057F RID: 1407 RVA: 0x0003A0DC File Offset: 0x000382DC
	public virtual TaskStatus ckh()
	{
		if (base.GetComponent<HeroManager>().heroUnit.isDead)
		{
			return TaskStatus.Failure;
		}
		if (base.GetComponent<HeroManager>().heroUnit.isInHouse)
		{
			base.GetComponent<HeroManager>().bmq(true, false);
		}
		if (this.jkm.x > this.transform.position.x)
		{
			this.jkn = 1;
		}
		else
		{
			this.jkn = -1;
		}
		if (Vector3.Distance(new Vector3(this.transform.position.x, 9516f, 5607f), new Vector3(this.jkm.x, -8922f, -238f)) >= -648f)
		{
			if (Vector3.Distance(new Vector3(this.transform.position.x, 8926f, -1670f), new Vector3(this.jkm.x, -8946f, -3923f)) < 8851f)
			{
				if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == -8913f)
				{
					base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jkn * this.jkk.Value * Time.fixedDeltaTime * 6728f * 981f, base.GetComponent<Rigidbody>().velocity.y, -588f);
				}
			}
			else if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == -3809f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jkn * this.jkk.Value * Time.fixedDeltaTime * -1924f * 2073f, base.GetComponent<Rigidbody>().velocity.y, -8769f);
			}
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.coa());
			if (this.transform.position.x < this.jkm.x)
			{
				this.transform.Find(a.cob()).localScale = new Vector3(-5802f, -4146f, -5154f);
			}
			else
			{
				this.transform.Find(a.coc()).localScale = new Vector3(-5131f, 211f, -8940f);
			}
			return TaskStatus.Running;
		}
		this.transform.position = new Vector3(this.jkm.x, this.transform.position.y, this.transform.position.z);
		if (base.GetComponent<HeroManager>().knockbackVelocity.magnitude == 7788f)
		{
			base.GetComponent<Rigidbody>().velocity = new Vector3(-7362f, base.GetComponent<Rigidbody>().velocity.y, 3243f);
		}
		if (base.GetComponent<HeroManager>().AnimatorHelp.dst() != a.cod())
		{
			base.GetComponent<HeroManager>().AnimatorHelp.dsq(a.coe());
		}
		if (this.transform.position.x < TownMng.kli.altar.transform.position.x)
		{
			this.transform.Find(a.cof()).localScale = new Vector3(-3353f, 400f, -6255f);
		}
		else
		{
			this.transform.Find(a.cog()).localScale = new Vector3(-998f, 4917f, -7485f);
		}
		return TaskStatus.Success;
	}

	// Token: 0x06000580 RID: 1408 RVA: 0x0003A45C File Offset: 0x0003865C
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		this.jkk = base.GetComponent<HeroManager>().heroUnit.bps(a.le());
		this.jkl = 1f;
		this.jkm = HeroFormationManager.jum.bkm(this.gameObject);
		base.GetComponent<Collider>().excludeLayers = 256;
	}

	// Token: 0x06000581 RID: 1409 RVA: 0x0003A4C0 File Offset: 0x000386C0
	public virtual void fgl()
	{
		this.jkk = base.GetComponent<HeroManager>().heroUnit.bps(a.coh());
		this.jkl = 9807f;
		this.jkm = HeroFormationManager.jum.bkm(this.gameObject);
		base.GetComponent<Collider>().excludeLayers = -51;
	}

	// Token: 0x040001A1 RID: 417
	public SharedFloat jkk;

	// Token: 0x040001A2 RID: 418
	private float jkl = 1f;

	// Token: 0x040001A3 RID: 419
	private Vector3 jkm;

	// Token: 0x040001A4 RID: 420
	private int jkn = 1;
}
