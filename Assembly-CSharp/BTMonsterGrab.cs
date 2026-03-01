using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000053 RID: 83
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTMonsterGrab : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x06000515 RID: 1301 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
	}

	// Token: 0x06000517 RID: 1303 RVA: 0x00030934 File Offset: 0x0002EB34
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (!base.GetComponent<MonsterManager>().isGrab && base.GetComponent<MonsterManager>().isGround)
		{
			if (base.GetComponent<MonsterManager>().monsterType != fi.theif)
			{
				base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
			}
			else if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
			{
				base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.chz());
				base.GetComponent<CapsuleCollider>().excludeLayers = 768;
				this.jip += Time.deltaTime;
				if (this.jip >= 15f)
				{
					FXController.ntt.cha(FXController.ntt.fx_monster_born, this.gameObject.transform, 15f);
					base.GetComponent<MonsterManager>().DestroySelf();
					return TaskStatus.Success;
				}
				return TaskStatus.Running;
			}
			else
			{
				base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
			}
			return TaskStatus.Success;
		}
		return TaskStatus.Running;
	}

	// Token: 0x04000172 RID: 370
	private float jip;

	// Token: 0x04000173 RID: 371
	private const float jiq = 15f;
}
