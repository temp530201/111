using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;

// Token: 0x0200004E RID: 78
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTIsCurrentState : Conditional
{
	// Token: 0x060004D4 RID: 1236 RVA: 0x0002DE95 File Offset: 0x0002C095
	public virtual TaskStatus cvf()
	{
		if (this.jia == null || string.IsNullOrEmpty(this.jia.Value))
		{
			return TaskStatus.Failure;
		}
		if (!this.jia.Value.Equals(this.jhz.Value))
		{
			return TaskStatus.Failure;
		}
		return TaskStatus.Success;
	}

	// Token: 0x060004D5 RID: 1237 RVA: 0x0002DED4 File Offset: 0x0002C0D4
	public virtual void jmx()
	{
		if (this.jia == null || string.IsNullOrEmpty(this.jia.Value))
		{
			BehaviorTree component = base.GetComponent<BehaviorTree>();
			if (component != null)
			{
				List<SharedVariable> allVariables = component.GetAllVariables();
				if (allVariables != null)
				{
					foreach (SharedVariable sharedVariable in allVariables)
					{
						if (sharedVariable.Name == a.cgh())
						{
							this.jia = sharedVariable as SharedString;
							break;
						}
					}
				}
			}
		}
	}

	// Token: 0x060004D6 RID: 1238 RVA: 0x0002DF70 File Offset: 0x0002C170
	public virtual void dre()
	{
		this.jhz = a.cgi();
		this.jia = null;
	}

	// Token: 0x060004D7 RID: 1239 RVA: 0x0002DF89 File Offset: 0x0002C189
	public virtual void ore()
	{
		this.jhz = a.cgj();
		this.jia = null;
	}

	// Token: 0x060004D8 RID: 1240 RVA: 0x0002DFA4 File Offset: 0x0002C1A4
	public virtual void kye()
	{
		if (this.jia == null || string.IsNullOrEmpty(this.jia.Value))
		{
			BehaviorTree component = base.GetComponent<BehaviorTree>();
			if (component != null)
			{
				List<SharedVariable> allVariables = component.GetAllVariables();
				if (allVariables != null)
				{
					foreach (SharedVariable sharedVariable in allVariables)
					{
						if (sharedVariable.Name == a.cgk())
						{
							this.jia = sharedVariable as SharedString;
							break;
						}
					}
				}
			}
		}
	}

	// Token: 0x060004D9 RID: 1241 RVA: 0x0002DE95 File Offset: 0x0002C095
	public virtual TaskStatus gjb()
	{
		if (this.jia == null || string.IsNullOrEmpty(this.jia.Value))
		{
			return TaskStatus.Failure;
		}
		if (!this.jia.Value.Equals(this.jhz.Value))
		{
			return TaskStatus.Failure;
		}
		return TaskStatus.Success;
	}

	// Token: 0x060004DA RID: 1242 RVA: 0x0002DE95 File Offset: 0x0002C095
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (this.jia == null || string.IsNullOrEmpty(this.jia.Value))
		{
			return TaskStatus.Failure;
		}
		if (!this.jia.Value.Equals(this.jhz.Value))
		{
			return TaskStatus.Failure;
		}
		return TaskStatus.Success;
	}

	// Token: 0x060004DB RID: 1243 RVA: 0x0002E040 File Offset: 0x0002C240
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		if (this.jia == null || string.IsNullOrEmpty(this.jia.Value))
		{
			BehaviorTree component = base.GetComponent<BehaviorTree>();
			if (component != null)
			{
				List<SharedVariable> allVariables = component.GetAllVariables();
				if (allVariables != null)
				{
					foreach (SharedVariable sharedVariable in allVariables)
					{
						if (sharedVariable.Name == a.cgl())
						{
							this.jia = sharedVariable as SharedString;
							break;
						}
					}
				}
			}
		}
	}

	// Token: 0x060004DD RID: 1245 RVA: 0x0002DE95 File Offset: 0x0002C095
	public virtual TaskStatus dzg()
	{
		if (this.jia == null || string.IsNullOrEmpty(this.jia.Value))
		{
			return TaskStatus.Failure;
		}
		if (!this.jia.Value.Equals(this.jhz.Value))
		{
			return TaskStatus.Failure;
		}
		return TaskStatus.Success;
	}

	// Token: 0x060004DE RID: 1246 RVA: 0x0002E0F4 File Offset: 0x0002C2F4
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnReset()
	{
		this.jhz = a.cgm();
		this.jia = null;
	}

	// Token: 0x060004DF RID: 1247 RVA: 0x0002E110 File Offset: 0x0002C310
	public virtual void chc()
	{
		if (this.jia == null || string.IsNullOrEmpty(this.jia.Value))
		{
			BehaviorTree component = base.GetComponent<BehaviorTree>();
			if (component != null)
			{
				List<SharedVariable> allVariables = component.GetAllVariables();
				if (allVariables != null)
				{
					foreach (SharedVariable sharedVariable in allVariables)
					{
						if (sharedVariable.Name == a.cgn())
						{
							this.jia = sharedVariable as SharedString;
							break;
						}
					}
				}
			}
		}
	}

	// Token: 0x04000162 RID: 354
	[Tooltip("要检查的状态名称（如：patrol, fight, follow, grab, sleep, heal等）")]
	public SharedString jhz = a.cgm();

	// Token: 0x04000163 RID: 355
	[Tooltip("当前状态变量（通常为CurrentState）")]
	public SharedString jia;
}
