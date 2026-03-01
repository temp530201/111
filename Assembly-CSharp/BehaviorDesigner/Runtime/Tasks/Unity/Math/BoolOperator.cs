using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.Math
{
	// Token: 0x020003D8 RID: 984
	[TaskCategory("Unity/Math")]
	[TaskDescription("Performs a math operation on two bools: AND, OR, NAND, or XOR.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class BoolOperator : Action
	{
		// Token: 0x060041CF RID: 16847 RVA: 0x001B3EEA File Offset: 0x001B20EA
		public virtual void cob()
		{
			this.operation = BoolOperator.Operation.AND;
			this.bool1 = false;
			this.bool2 = false;
		}

		// Token: 0x060041D0 RID: 16848 RVA: 0x001B3EEA File Offset: 0x001B20EA
		public virtual void fkh()
		{
			this.operation = BoolOperator.Operation.AND;
			this.bool1 = false;
			this.bool2 = false;
		}

		// Token: 0x060041D1 RID: 16849 RVA: 0x001B3F0C File Offset: 0x001B210C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			switch (this.operation)
			{
			case BoolOperator.Operation.AND:
				this.storeResult.Value = this.bool1.Value && this.bool2.Value;
				break;
			case BoolOperator.Operation.OR:
				this.storeResult.Value = this.bool1.Value || this.bool2.Value;
				break;
			case BoolOperator.Operation.NAND:
				this.storeResult.Value = !this.bool1.Value || !this.bool2.Value;
				break;
			case BoolOperator.Operation.XOR:
				this.storeResult.Value = this.bool1.Value ^ this.bool2.Value;
				break;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060041D2 RID: 16850 RVA: 0x001B3EEA File Offset: 0x001B20EA
		public virtual void neu()
		{
			this.operation = BoolOperator.Operation.AND;
			this.bool1 = false;
			this.bool2 = false;
		}

		// Token: 0x060041D3 RID: 16851 RVA: 0x001B3EEA File Offset: 0x001B20EA
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.operation = BoolOperator.Operation.AND;
			this.bool1 = false;
			this.bool2 = false;
		}

		// Token: 0x060041D4 RID: 16852 RVA: 0x001B3EEA File Offset: 0x001B20EA
		public virtual void ml()
		{
			this.operation = BoolOperator.Operation.AND;
			this.bool1 = false;
			this.bool2 = false;
		}

		// Token: 0x040013D4 RID: 5076
		[Tooltip("The operation to perform")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public BoolOperator.Operation operation;

		// Token: 0x040013D5 RID: 5077
		[Tooltip("The first bool")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool bool1;

		// Token: 0x040013D6 RID: 5078
		[Tooltip("The second bool")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool bool2;

		// Token: 0x040013D7 RID: 5079
		[Tooltip("The variable to store the result")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool storeResult;

		// Token: 0x020003D9 RID: 985
		[NotObfuscatedCause("Class: Because of some type skipping settings.")]
		[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
		[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		public enum Operation
		{
			// Token: 0x040013D9 RID: 5081
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			AND,
			// Token: 0x040013DA RID: 5082
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			OR,
			// Token: 0x040013DB RID: 5083
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			NAND,
			// Token: 0x040013DC RID: 5084
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			XOR
		}
	}
}
