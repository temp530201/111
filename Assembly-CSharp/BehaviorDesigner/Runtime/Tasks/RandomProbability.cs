using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002C0 RID: 704
	[TaskDescription("The random probability task will return success when the random probability is below the succeed probability. It will otherwise return failure.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class RandomProbability : Conditional
	{
		// Token: 0x060037E9 RID: 14313 RVA: 0x0019D6E3 File Offset: 0x0019B8E3
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.successProbability = 0.5f;
			this.seed = 0;
			this.useSeed = false;
		}

		// Token: 0x060037EA RID: 14314 RVA: 0x0019D70D File Offset: 0x0019B90D
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (global::UnityEngine.Random.value < this.successProbability.Value)
			{
				return TaskStatus.Success;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x060037EB RID: 14315 RVA: 0x0019D724 File Offset: 0x0019B924
		public virtual void bqw()
		{
			this.successProbability = 4776f;
			this.seed = 0;
			this.useSeed = false;
		}

		// Token: 0x060037EC RID: 14316 RVA: 0x0019D74E File Offset: 0x0019B94E
		public virtual void oam()
		{
			if (this.useSeed.Value)
			{
				global::UnityEngine.Random.InitState(this.seed.Value);
			}
		}

		// Token: 0x060037ED RID: 14317 RVA: 0x0019D74E File Offset: 0x0019B94E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnAwake()
		{
			if (this.useSeed.Value)
			{
				global::UnityEngine.Random.InitState(this.seed.Value);
			}
		}

		// Token: 0x060037EF RID: 14319 RVA: 0x0019D785 File Offset: 0x0019B985
		public virtual void nqd()
		{
			this.successProbability = 2590f;
			this.seed = 0;
			this.useSeed = false;
		}

		// Token: 0x04001029 RID: 4137
		[Tooltip("The chance that the task will return success")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat successProbability = 0.5f;

		// Token: 0x0400102A RID: 4138
		[Tooltip("Seed the random number generator to make things easier to debug")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt seed;

		// Token: 0x0400102B RID: 4139
		[Tooltip("Do we want to use the seed?")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool useSeed;
	}
}
