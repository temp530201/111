using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x02000335 RID: 821
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class CompareSharedRect : Conditional
	{
		// Token: 0x06003C02 RID: 15362 RVA: 0x001A6CF4 File Offset: 0x001A4EF4
		public virtual void iku()
		{
			this.variable = default(Rect);
			this.compareTo = default(Rect);
		}

		// Token: 0x06003C03 RID: 15363 RVA: 0x001A6D2C File Offset: 0x001A4F2C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!this.variable.Value.Equals(this.compareTo.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003C05 RID: 15365 RVA: 0x001A6D5C File Offset: 0x001A4F5C
		public virtual void eok()
		{
			this.variable = default(Rect);
			this.compareTo = default(Rect);
		}

		// Token: 0x06003C06 RID: 15366 RVA: 0x001A6D94 File Offset: 0x001A4F94
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.variable = default(Rect);
			this.compareTo = default(Rect);
		}

		// Token: 0x04001198 RID: 4504
		[Tooltip("The first variable to compare")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedRect variable;

		// Token: 0x04001199 RID: 4505
		[Tooltip("The variable to compare to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedRect compareTo;
	}
}
