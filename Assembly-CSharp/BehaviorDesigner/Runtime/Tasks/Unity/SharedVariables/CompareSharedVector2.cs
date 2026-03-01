using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x02000339 RID: 825
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class CompareSharedVector2 : Conditional
	{
		// Token: 0x06003C20 RID: 15392 RVA: 0x001A7264 File Offset: 0x001A5464
		public virtual void mmw()
		{
			this.variable = Vector2.zero;
			this.compareTo = Vector2.zero;
		}

		// Token: 0x06003C21 RID: 15393 RVA: 0x001A7264 File Offset: 0x001A5464
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.variable = Vector2.zero;
			this.compareTo = Vector2.zero;
		}

		// Token: 0x06003C22 RID: 15394 RVA: 0x001A7264 File Offset: 0x001A5464
		public virtual void edm()
		{
			this.variable = Vector2.zero;
			this.compareTo = Vector2.zero;
		}

		// Token: 0x06003C23 RID: 15395 RVA: 0x001A7288 File Offset: 0x001A5488
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!this.variable.Value.Equals(this.compareTo.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003C24 RID: 15396 RVA: 0x001A7264 File Offset: 0x001A5464
		public virtual void frk()
		{
			this.variable = Vector2.zero;
			this.compareTo = Vector2.zero;
		}

		// Token: 0x06003C25 RID: 15397 RVA: 0x001A7264 File Offset: 0x001A5464
		public virtual void ftg()
		{
			this.variable = Vector2.zero;
			this.compareTo = Vector2.zero;
		}

		// Token: 0x06003C27 RID: 15399 RVA: 0x001A72B8 File Offset: 0x001A54B8
		public virtual TaskStatus fip()
		{
			if (!this.variable.Value.Equals(this.compareTo.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x040011A0 RID: 4512
		[Tooltip("The first variable to compare")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 variable;

		// Token: 0x040011A1 RID: 4513
		[Tooltip("The variable to compare to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 compareTo;
	}
}
