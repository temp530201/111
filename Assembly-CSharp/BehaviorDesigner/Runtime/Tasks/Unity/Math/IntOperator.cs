using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.Math
{
	// Token: 0x020003E4 RID: 996
	[TaskCategory("Unity/Math")]
	[TaskDescription("Performs a math operation on two integers: Add, Subtract, Multiply, Divide, Min, or Max.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class IntOperator : Action
	{
		// Token: 0x06004205 RID: 16901 RVA: 0x001B4EC0 File Offset: 0x001B30C0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.operation = IntOperator.Operation.Add;
			this.integer1 = 0;
			this.integer2 = 0;
			this.storeResult = 0;
		}

		// Token: 0x06004206 RID: 16902 RVA: 0x001B4EC0 File Offset: 0x001B30C0
		public virtual void hhr()
		{
			this.operation = IntOperator.Operation.Add;
			this.integer1 = 0;
			this.integer2 = 0;
			this.storeResult = 0;
		}

		// Token: 0x06004207 RID: 16903 RVA: 0x001B4EF0 File Offset: 0x001B30F0
		public virtual TaskStatus bwg()
		{
			switch (this.operation)
			{
			case IntOperator.Operation.Add:
				this.storeResult.Value = this.integer1.Value + this.integer2.Value;
				break;
			case IntOperator.Operation.Subtract:
				this.storeResult.Value = this.integer1.Value - this.integer2.Value;
				break;
			case IntOperator.Operation.Multiply:
				this.storeResult.Value = this.integer1.Value * this.integer2.Value;
				break;
			case IntOperator.Operation.Divide:
				this.storeResult.Value = this.integer1.Value / this.integer2.Value;
				break;
			case IntOperator.Operation.Min:
				this.storeResult.Value = Mathf.Min(this.integer1.Value, this.integer2.Value);
				break;
			case IntOperator.Operation.Max:
				this.storeResult.Value = Mathf.Max(this.integer1.Value, this.integer2.Value);
				break;
			case IntOperator.Operation.Modulo:
				this.storeResult.Value = this.integer1.Value % this.integer2.Value;
				break;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004208 RID: 16904 RVA: 0x001B5038 File Offset: 0x001B3238
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			switch (this.operation)
			{
			case IntOperator.Operation.Add:
				this.storeResult.Value = this.integer1.Value + this.integer2.Value;
				break;
			case IntOperator.Operation.Subtract:
				this.storeResult.Value = this.integer1.Value - this.integer2.Value;
				break;
			case IntOperator.Operation.Multiply:
				this.storeResult.Value = this.integer1.Value * this.integer2.Value;
				break;
			case IntOperator.Operation.Divide:
				this.storeResult.Value = this.integer1.Value / this.integer2.Value;
				break;
			case IntOperator.Operation.Min:
				this.storeResult.Value = Mathf.Min(this.integer1.Value, this.integer2.Value);
				break;
			case IntOperator.Operation.Max:
				this.storeResult.Value = Mathf.Max(this.integer1.Value, this.integer2.Value);
				break;
			case IntOperator.Operation.Modulo:
				this.storeResult.Value = this.integer1.Value % this.integer2.Value;
				break;
			}
			return TaskStatus.Success;
		}

		// Token: 0x04001405 RID: 5125
		[Tooltip("The operation to perform")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public IntOperator.Operation operation;

		// Token: 0x04001406 RID: 5126
		[Tooltip("The first integer")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt integer1;

		// Token: 0x04001407 RID: 5127
		[Tooltip("The second integer")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt integer2;

		// Token: 0x04001408 RID: 5128
		[RequiredField]
		[Tooltip("The variable to store the result")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt storeResult;

		// Token: 0x020003E5 RID: 997
		[NotObfuscatedCause("Class: Because of some type skipping settings.")]
		[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
		[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		public enum Operation
		{
			// Token: 0x0400140A RID: 5130
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			Add,
			// Token: 0x0400140B RID: 5131
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			Subtract,
			// Token: 0x0400140C RID: 5132
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			Multiply,
			// Token: 0x0400140D RID: 5133
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			Divide,
			// Token: 0x0400140E RID: 5134
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			Min,
			// Token: 0x0400140F RID: 5135
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			Max,
			// Token: 0x04001410 RID: 5136
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			Modulo
		}
	}
}
