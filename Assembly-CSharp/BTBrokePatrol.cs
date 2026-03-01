using System;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;

// Token: 0x0200003C RID: 60
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTBrokePatrol : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x0600043E RID: 1086 RVA: 0x000225CD File Offset: 0x000207CD
	public virtual TaskStatus lua()
	{
		this.jfj.Value = this.jfk.Value;
		return TaskStatus.Success;
	}

	// Token: 0x06000440 RID: 1088 RVA: 0x000225CD File Offset: 0x000207CD
	public virtual TaskStatus dqu()
	{
		this.jfj.Value = this.jfk.Value;
		return TaskStatus.Success;
	}

	// Token: 0x06000441 RID: 1089 RVA: 0x000225CD File Offset: 0x000207CD
	public virtual TaskStatus huw()
	{
		this.jfj.Value = this.jfk.Value;
		return TaskStatus.Success;
	}

	// Token: 0x06000442 RID: 1090 RVA: 0x000225CD File Offset: 0x000207CD
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		this.jfj.Value = this.jfk.Value;
		return TaskStatus.Success;
	}

	// Token: 0x0400011C RID: 284
	public SharedBool jfj;

	// Token: 0x0400011D RID: 285
	public SharedBool jfk;
}
