using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityDebug
{
	// Token: 0x02000423 RID: 1059
	[TaskCategory("Unity/Debug")]
	[TaskDescription("Log a variable value.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class LogValue : Action
	{
		// Token: 0x060043EC RID: 17388 RVA: 0x001B8881 File Offset: 0x001B6A81
		public virtual void of()
		{
			this.variable = null;
		}

		// Token: 0x060043EE RID: 17390 RVA: 0x001B888A File Offset: 0x001B6A8A
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			Debug.Log(this.variable.Value.value.GetValue());
			return TaskStatus.Success;
		}

		// Token: 0x060043EF RID: 17391 RVA: 0x001B8881 File Offset: 0x001B6A81
		public virtual void hjs()
		{
			this.variable = null;
		}

		// Token: 0x060043F0 RID: 17392 RVA: 0x001B888A File Offset: 0x001B6A8A
		public virtual TaskStatus lka()
		{
			Debug.Log(this.variable.Value.value.GetValue());
			return TaskStatus.Success;
		}

		// Token: 0x060043F1 RID: 17393 RVA: 0x001B8881 File Offset: 0x001B6A81
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.variable = null;
		}

		// Token: 0x060043F2 RID: 17394 RVA: 0x001B8881 File Offset: 0x001B6A81
		public virtual void hrq()
		{
			this.variable = null;
		}

		// Token: 0x060043F3 RID: 17395 RVA: 0x001B8881 File Offset: 0x001B6A81
		public virtual void eqd()
		{
			this.variable = null;
		}

		// Token: 0x040014B8 RID: 5304
		[Tooltip("The variable to output")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGenericVariable variable;
	}
}
