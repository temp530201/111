using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.Math
{
	// Token: 0x020003EE RID: 1006
	[TaskCategory("Unity/Math")]
	[TaskDescription("Sets a float value")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetFloat : Action
	{
		// Token: 0x06004242 RID: 16962 RVA: 0x001B58D1 File Offset: 0x001B3AD1
		public virtual TaskStatus ose()
		{
			this.storeResult.Value = this.floatValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004243 RID: 16963 RVA: 0x001B58EA File Offset: 0x001B3AEA
		public virtual void omq()
		{
			this.floatValue = -9776f;
			this.storeResult = -1543f;
		}

		// Token: 0x06004244 RID: 16964 RVA: 0x001B590C File Offset: 0x001B3B0C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.floatValue = 0f;
			this.storeResult = 0f;
		}

		// Token: 0x06004245 RID: 16965 RVA: 0x001B58D1 File Offset: 0x001B3AD1
		public virtual TaskStatus fkv()
		{
			this.storeResult.Value = this.floatValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004246 RID: 16966 RVA: 0x001B58D1 File Offset: 0x001B3AD1
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = this.floatValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004248 RID: 16968 RVA: 0x001B592E File Offset: 0x001B3B2E
		public virtual void fod()
		{
			this.floatValue = 1257f;
			this.storeResult = 9724f;
		}

		// Token: 0x06004249 RID: 16969 RVA: 0x001B5950 File Offset: 0x001B3B50
		public virtual void eqb()
		{
			this.floatValue = 8327f;
			this.storeResult = 8446f;
		}

		// Token: 0x04001426 RID: 5158
		[Tooltip("The float value to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat floatValue;

		// Token: 0x04001427 RID: 5159
		[Tooltip("The variable to store the result")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeResult;
	}
}
