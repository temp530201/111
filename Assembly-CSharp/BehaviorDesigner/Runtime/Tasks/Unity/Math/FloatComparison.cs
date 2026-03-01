using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.Math
{
	// Token: 0x020003DC RID: 988
	[TaskCategory("Unity/Math")]
	[TaskDescription("Performs comparison between two floats: less than, less than or equal to, equal to, not equal to, greater than or equal to, or greater than.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class FloatComparison : Conditional
	{
		// Token: 0x060041E4 RID: 16868 RVA: 0x001B4108 File Offset: 0x001B2308
		public virtual TaskStatus juv()
		{
			switch (this.operation)
			{
			case FloatComparison.Operation.LessThan:
				if (this.float1.Value >= this.float2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case FloatComparison.Operation.LessThanOrEqualTo:
				if (this.float1.Value > this.float2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case FloatComparison.Operation.EqualTo:
				if (!Mathf.Approximately(this.float1.Value, this.float2.Value))
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case FloatComparison.Operation.NotEqualTo:
				if (Mathf.Approximately(this.float1.Value, this.float2.Value))
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case FloatComparison.Operation.GreaterThanOrEqualTo:
				if (this.float1.Value < this.float2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case FloatComparison.Operation.GreaterThan:
				if (this.float1.Value <= this.float2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			default:
				return TaskStatus.Failure;
			}
		}

		// Token: 0x060041E5 RID: 16869 RVA: 0x001B41F2 File Offset: 0x001B23F2
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.operation = FloatComparison.Operation.LessThan;
			this.float1.Value = 0f;
			this.float2.Value = 0f;
		}

		// Token: 0x060041E7 RID: 16871 RVA: 0x001B421C File Offset: 0x001B241C
		public virtual TaskStatus ddo()
		{
			switch (this.operation)
			{
			case FloatComparison.Operation.LessThan:
				if (this.float1.Value >= this.float2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case FloatComparison.Operation.LessThanOrEqualTo:
				if (this.float1.Value > this.float2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case FloatComparison.Operation.EqualTo:
				if (!Mathf.Approximately(this.float1.Value, this.float2.Value))
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case FloatComparison.Operation.NotEqualTo:
				if (Mathf.Approximately(this.float1.Value, this.float2.Value))
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case FloatComparison.Operation.GreaterThanOrEqualTo:
				if (this.float1.Value < this.float2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case FloatComparison.Operation.GreaterThan:
				if (this.float1.Value <= this.float2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			default:
				return TaskStatus.Failure;
			}
		}

		// Token: 0x060041E8 RID: 16872 RVA: 0x001B4306 File Offset: 0x001B2506
		public virtual void evw()
		{
			this.operation = FloatComparison.Operation.LessThan;
			this.float1.Value = -3062f;
			this.float2.Value = 7856f;
		}

		// Token: 0x060041E9 RID: 16873 RVA: 0x001B4330 File Offset: 0x001B2530
		public virtual TaskStatus jqm()
		{
			switch (this.operation)
			{
			case FloatComparison.Operation.LessThan:
				if (this.float1.Value >= this.float2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case FloatComparison.Operation.LessThanOrEqualTo:
				if (this.float1.Value > this.float2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case FloatComparison.Operation.EqualTo:
				if (!Mathf.Approximately(this.float1.Value, this.float2.Value))
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case FloatComparison.Operation.NotEqualTo:
				if (Mathf.Approximately(this.float1.Value, this.float2.Value))
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case FloatComparison.Operation.GreaterThanOrEqualTo:
				if (this.float1.Value < this.float2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case FloatComparison.Operation.GreaterThan:
				if (this.float1.Value <= this.float2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			default:
				return TaskStatus.Failure;
			}
		}

		// Token: 0x060041EA RID: 16874 RVA: 0x001B441C File Offset: 0x001B261C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			switch (this.operation)
			{
			case FloatComparison.Operation.LessThan:
				if (this.float1.Value >= this.float2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case FloatComparison.Operation.LessThanOrEqualTo:
				if (this.float1.Value > this.float2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case FloatComparison.Operation.EqualTo:
				if (!Mathf.Approximately(this.float1.Value, this.float2.Value))
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case FloatComparison.Operation.NotEqualTo:
				if (Mathf.Approximately(this.float1.Value, this.float2.Value))
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case FloatComparison.Operation.GreaterThanOrEqualTo:
				if (this.float1.Value < this.float2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			case FloatComparison.Operation.GreaterThan:
				if (this.float1.Value <= this.float2.Value)
				{
					return TaskStatus.Failure;
				}
				return TaskStatus.Success;
			default:
				return TaskStatus.Failure;
			}
		}

		// Token: 0x040013E1 RID: 5089
		[Tooltip("The operation to perform")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public FloatComparison.Operation operation;

		// Token: 0x040013E2 RID: 5090
		[Tooltip("The first float")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat float1;

		// Token: 0x040013E3 RID: 5091
		[Tooltip("The second float")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat float2;

		// Token: 0x020003DD RID: 989
		[NotObfuscatedCause("Class: Because of some type skipping settings.")]
		[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
		[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		public enum Operation
		{
			// Token: 0x040013E5 RID: 5093
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			LessThan,
			// Token: 0x040013E6 RID: 5094
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			LessThanOrEqualTo,
			// Token: 0x040013E7 RID: 5095
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			EqualTo,
			// Token: 0x040013E8 RID: 5096
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			NotEqualTo,
			// Token: 0x040013E9 RID: 5097
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			GreaterThanOrEqualTo,
			// Token: 0x040013EA RID: 5098
			[NotObfuscatedCause("Because of some type skipping settings.")]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			GreaterThan
		}
	}
}
