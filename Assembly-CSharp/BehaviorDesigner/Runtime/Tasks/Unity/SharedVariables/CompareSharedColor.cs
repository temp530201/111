using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x0200032D RID: 813
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class CompareSharedColor : Conditional
	{
		// Token: 0x06003BD1 RID: 15313 RVA: 0x001A654C File Offset: 0x001A474C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!this.variable.Value.Equals(this.compareTo.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003BD2 RID: 15314 RVA: 0x001A657C File Offset: 0x001A477C
		public virtual TaskStatus bmd()
		{
			if (!this.variable.Value.Equals(this.compareTo.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003BD3 RID: 15315 RVA: 0x001A65AC File Offset: 0x001A47AC
		public virtual TaskStatus nwy()
		{
			if (!this.variable.Value.Equals(this.compareTo.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003BD4 RID: 15316 RVA: 0x001A65DC File Offset: 0x001A47DC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.variable = Color.black;
			this.compareTo = Color.black;
		}

		// Token: 0x06003BD5 RID: 15317 RVA: 0x001A6600 File Offset: 0x001A4800
		public virtual TaskStatus kdx()
		{
			if (!this.variable.Value.Equals(this.compareTo.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003BD6 RID: 15318 RVA: 0x001A6630 File Offset: 0x001A4830
		public virtual TaskStatus oth()
		{
			if (!this.variable.Value.Equals(this.compareTo.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003BD7 RID: 15319 RVA: 0x001A65DC File Offset: 0x001A47DC
		public virtual void jq()
		{
			this.variable = Color.black;
			this.compareTo = Color.black;
		}

		// Token: 0x04001188 RID: 4488
		[Tooltip("The first variable to compare")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedColor variable;

		// Token: 0x04001189 RID: 4489
		[Tooltip("The variable to compare to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedColor compareTo;
	}
}
