using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.Math
{
	// Token: 0x020003E2 RID: 994
	[TaskCategory("Unity/Math")]
	[TaskDescription("Performs comparison between two integers: less than, less than or equal to, equal to, not equal to, greater than or equal to, or greater than.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class IntComparison : Conditional
	{
		// Token: 0x060041FE RID: 16894 RVA: 0x001B4B1E File Offset: 0x001B2D1E
		public virtual void dph()
		{
			this.operation = IntComparison.Operation.LessThan;
			this.integer1.Value = 0;
			this.integer2.Value = 0;
		}

		// Token: 0x06004200 RID: 16896 RVA: 0x001B4B40 File Offset: 0x001B2D40
		public virtual TaskStatus ifn()
		{
			switch (this.operation)
			{
			case IntComparison.Operation.LessThan:
				if (this.integer1.Value >= this.integer2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case IntComparison.Operation.LessThanOrEqualTo:
				if (this.integer1.Value > this.integer2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case IntComparison.Operation.EqualTo:
				if (this.integer1.Value != this.integer2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case IntComparison.Operation.NotEqualTo:
				if (this.integer1.Value == this.integer2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case IntComparison.Operation.GreaterThanOrEqualTo:
				if (this.integer1.Value < this.integer2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case IntComparison.Operation.GreaterThan:
				if (this.integer1.Value <= this.integer2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			default:
				return TaskStatus.Failure;
			}
		}

		// Token: 0x06004201 RID: 16897 RVA: 0x001B4C20 File Offset: 0x001B2E20
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			switch (this.operation)
			{
			case IntComparison.Operation.LessThan:
				if (this.integer1.Value >= this.integer2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case IntComparison.Operation.LessThanOrEqualTo:
				if (this.integer1.Value > this.integer2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case IntComparison.Operation.EqualTo:
				if (this.integer1.Value != this.integer2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case IntComparison.Operation.NotEqualTo:
				if (this.integer1.Value == this.integer2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case IntComparison.Operation.GreaterThanOrEqualTo:
				if (this.integer1.Value < this.integer2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case IntComparison.Operation.GreaterThan:
				if (this.integer1.Value <= this.integer2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			default:
				return TaskStatus.Failure;
			}
		}

		// Token: 0x06004202 RID: 16898 RVA: 0x001B4B1E File Offset: 0x001B2D1E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.operation = IntComparison.Operation.LessThan;
			this.integer1.Value = 0;
			this.integer2.Value = 0;
		}

		// Token: 0x06004203 RID: 16899 RVA: 0x001B4D00 File Offset: 0x001B2F00
		public virtual TaskStatus bgw()
		{
			switch (this.operation)
			{
			case IntComparison.Operation.LessThan:
				if (this.integer1.Value >= this.integer2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case IntComparison.Operation.LessThanOrEqualTo:
				if (this.integer1.Value > this.integer2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case IntComparison.Operation.EqualTo:
				if (this.integer1.Value != this.integer2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case IntComparison.Operation.NotEqualTo:
				if (this.integer1.Value == this.integer2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case IntComparison.Operation.GreaterThanOrEqualTo:
				if (this.integer1.Value < this.integer2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case IntComparison.Operation.GreaterThan:
				if (this.integer1.Value <= this.integer2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			default:
				return TaskStatus.Failure;
			}
		}

		// Token: 0x06004204 RID: 16900 RVA: 0x001B4DE0 File Offset: 0x001B2FE0
		public virtual TaskStatus mmr()
		{
			switch (this.operation)
			{
			case IntComparison.Operation.LessThan:
				if (this.integer1.Value >= this.integer2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case IntComparison.Operation.LessThanOrEqualTo:
				if (this.integer1.Value > this.integer2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case IntComparison.Operation.EqualTo:
				if (this.integer1.Value != this.integer2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case IntComparison.Operation.NotEqualTo:
				if (this.integer1.Value == this.integer2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case IntComparison.Operation.GreaterThanOrEqualTo:
				if (this.integer1.Value < this.integer2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case IntComparison.Operation.GreaterThan:
				if (this.integer1.Value <= this.integer2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			default:
				return TaskStatus.Failure;
			}
		}

		// Token: 0x040013FB RID: 5115
		[Tooltip("The operation to perform")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public IntComparison.Operation operation;

		// Token: 0x040013FC RID: 5116
		[Tooltip("The first integer")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt integer1;

		// Token: 0x040013FD RID: 5117
		[Tooltip("The second integer")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt integer2;

		// Token: 0x020003E3 RID: 995
		[NotObfuscatedCause("Class: Because of some type skipping settings.")]
		[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
		[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		public enum Operation
		{
			// Token: 0x040013FF RID: 5119
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			LessThan,
			// Token: 0x04001400 RID: 5120
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			LessThanOrEqualTo,
			// Token: 0x04001401 RID: 5121
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			EqualTo,
			// Token: 0x04001402 RID: 5122
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			NotEqualTo,
			// Token: 0x04001403 RID: 5123
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			GreaterThanOrEqualTo,
			// Token: 0x04001404 RID: 5124
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			GreaterThan
		}
	}
}
