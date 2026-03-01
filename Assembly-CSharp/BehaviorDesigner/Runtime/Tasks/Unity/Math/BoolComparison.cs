using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.Math
{
	// Token: 0x020003D6 RID: 982
	[TaskCategory("Unity/Math")]
	[TaskDescription("Performs a comparison between two bools.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class BoolComparison : Conditional
	{
		// Token: 0x060041BF RID: 16831 RVA: 0x001B3E89 File Offset: 0x001B2089
		public virtual void dxg()
		{
			this.bool1 = false;
			this.bool2 = false;
		}

		// Token: 0x060041C0 RID: 16832 RVA: 0x001B3EA3 File Offset: 0x001B20A3
		public virtual TaskStatus iud()
		{
			if (this.bool1.Value != this.bool2.Value)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060041C1 RID: 16833 RVA: 0x001B3E89 File Offset: 0x001B2089
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.bool1 = false;
			this.bool2 = false;
		}

		// Token: 0x060041C2 RID: 16834 RVA: 0x001B3EA3 File Offset: 0x001B20A3
		public virtual TaskStatus njk()
		{
			if (this.bool1.Value != this.bool2.Value)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060041C3 RID: 16835 RVA: 0x001B3EA3 File Offset: 0x001B20A3
		public virtual TaskStatus dnk()
		{
			if (this.bool1.Value != this.bool2.Value)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060041C4 RID: 16836 RVA: 0x001B3EA3 File Offset: 0x001B20A3
		public virtual TaskStatus hem()
		{
			if (this.bool1.Value != this.bool2.Value)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060041C5 RID: 16837 RVA: 0x001B3EA3 File Offset: 0x001B20A3
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.bool1.Value != this.bool2.Value)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060041C7 RID: 16839 RVA: 0x001B3E89 File Offset: 0x001B2089
		public virtual void mzk()
		{
			this.bool1 = false;
			this.bool2 = false;
		}

		// Token: 0x040013D1 RID: 5073
		[Tooltip("The first bool")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool bool1;

		// Token: 0x040013D2 RID: 5074
		[Tooltip("The second bool")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool bool2;
	}
}
