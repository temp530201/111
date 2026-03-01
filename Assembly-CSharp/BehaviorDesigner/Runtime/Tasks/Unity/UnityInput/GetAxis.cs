using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityInput
{
	// Token: 0x02000405 RID: 1029
	[TaskCategory("Unity/Input")]
	[TaskDescription("Stores the value of the specified axis and stores it in a float.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetAxis : Action
	{
		// Token: 0x06004313 RID: 17171 RVA: 0x001B75F5 File Offset: 0x001B57F5
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.axisName = a.s();
			this.multiplier = 1f;
			this.storeResult = 0f;
		}

		// Token: 0x06004314 RID: 17172 RVA: 0x001B7628 File Offset: 0x001B5828
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			float num = Input.GetAxis(this.axisName.Value);
			if (!this.multiplier.IsNone)
			{
				num *= this.multiplier.Value;
			}
			this.storeResult.Value = num;
			return TaskStatus.Success;
		}

		// Token: 0x06004316 RID: 17174 RVA: 0x001B766E File Offset: 0x001B586E
		public virtual void etj()
		{
			this.axisName = a.ydt();
			this.multiplier = 2740f;
			this.storeResult = 2421f;
		}

		// Token: 0x04001477 RID: 5239
		[Tooltip("The name of the axis")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString axisName;

		// Token: 0x04001478 RID: 5240
		[Tooltip("Axis values are in the range -1 to 1. Use the multiplier to set a larger range")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat multiplier;

		// Token: 0x04001479 RID: 5241
		[RequiredField]
		[Tooltip("The stored result")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeResult;
	}
}
