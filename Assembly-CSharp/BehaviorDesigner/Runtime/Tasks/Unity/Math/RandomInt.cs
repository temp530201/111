using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.Math
{
	// Token: 0x020003EC RID: 1004
	[TaskCategory("Unity/Math")]
	[TaskDescription("Sets a random int value")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class RandomInt : Action
	{
		// Token: 0x06004230 RID: 16944 RVA: 0x001B5677 File Offset: 0x001B3877
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.min.Value = 0;
			this.max.Value = 0;
			this.inclusive = false;
			this.storeResult = 0;
		}

		// Token: 0x06004231 RID: 16945 RVA: 0x001B56A4 File Offset: 0x001B38A4
		public virtual TaskStatus net()
		{
			if (this.inclusive)
			{
				this.storeResult.Value = global::UnityEngine.Random.Range(this.min.Value, this.max.Value + 1);
			}
			else
			{
				this.storeResult.Value = global::UnityEngine.Random.Range(this.min.Value, this.max.Value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004232 RID: 16946 RVA: 0x001B570C File Offset: 0x001B390C
		public virtual TaskStatus kri()
		{
			if (this.inclusive)
			{
				this.storeResult.Value = global::UnityEngine.Random.Range(this.min.Value, this.max.Value + 1);
			}
			else
			{
				this.storeResult.Value = global::UnityEngine.Random.Range(this.min.Value, this.max.Value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004233 RID: 16947 RVA: 0x001B5774 File Offset: 0x001B3974
		public virtual TaskStatus dsx()
		{
			if (this.inclusive)
			{
				this.storeResult.Value = global::UnityEngine.Random.Range(this.min.Value, this.max.Value + 1);
			}
			else
			{
				this.storeResult.Value = global::UnityEngine.Random.Range(this.min.Value, this.max.Value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004235 RID: 16949 RVA: 0x001B5677 File Offset: 0x001B3877
		public virtual void jzr()
		{
			this.min.Value = 0;
			this.max.Value = 0;
			this.inclusive = false;
			this.storeResult = 0;
		}

		// Token: 0x06004236 RID: 16950 RVA: 0x001B57DC File Offset: 0x001B39DC
		public virtual TaskStatus eal()
		{
			if (this.inclusive)
			{
				this.storeResult.Value = global::UnityEngine.Random.Range(this.min.Value, this.max.Value + 1);
			}
			else
			{
				this.storeResult.Value = global::UnityEngine.Random.Range(this.min.Value, this.max.Value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004237 RID: 16951 RVA: 0x001B5677 File Offset: 0x001B3877
		public virtual void gnz()
		{
			this.min.Value = 0;
			this.max.Value = 0;
			this.inclusive = false;
			this.storeResult = 0;
		}

		// Token: 0x06004238 RID: 16952 RVA: 0x001B5844 File Offset: 0x001B3A44
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.inclusive)
			{
				this.storeResult.Value = global::UnityEngine.Random.Range(this.min.Value, this.max.Value + 1);
			}
			else
			{
				this.storeResult.Value = global::UnityEngine.Random.Range(this.min.Value, this.max.Value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x04001420 RID: 5152
		[Tooltip("The minimum amount")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt min;

		// Token: 0x04001421 RID: 5153
		[Tooltip("The maximum amount")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt max;

		// Token: 0x04001422 RID: 5154
		[Tooltip("Is the maximum value inclusive?")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public bool inclusive;

		// Token: 0x04001423 RID: 5155
		[Tooltip("The variable to store the result")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt storeResult;
	}
}
