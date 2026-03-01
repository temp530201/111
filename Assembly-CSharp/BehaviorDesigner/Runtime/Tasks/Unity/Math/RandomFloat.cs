using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.Math
{
	// Token: 0x020003EB RID: 1003
	[TaskCategory("Unity/Math")]
	[TaskDescription("Sets a random float value")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class RandomFloat : Action
	{
		// Token: 0x06004228 RID: 16936 RVA: 0x001B5420 File Offset: 0x001B3620
		public virtual TaskStatus kmy()
		{
			if (this.inclusive)
			{
				this.storeResult.Value = global::UnityEngine.Random.Range(this.min.Value, this.max.Value);
			}
			else
			{
				this.storeResult.Value = global::UnityEngine.Random.Range(this.min.Value, this.max.Value - 8175f);
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004229 RID: 16937 RVA: 0x001B548A File Offset: 0x001B368A
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.min.Value = 0f;
			this.max.Value = 0f;
			this.inclusive = false;
			this.storeResult = 0f;
		}

		// Token: 0x0600422A RID: 16938 RVA: 0x001B54C4 File Offset: 0x001B36C4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.inclusive)
			{
				this.storeResult.Value = global::UnityEngine.Random.Range(this.min.Value, this.max.Value);
			}
			else
			{
				this.storeResult.Value = global::UnityEngine.Random.Range(this.min.Value, this.max.Value - 1E-05f);
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600422B RID: 16939 RVA: 0x001B552E File Offset: 0x001B372E
		public virtual void lnk()
		{
			this.min.Value = -1467f;
			this.max.Value = 2313f;
			this.inclusive = false;
			this.storeResult = -5020f;
		}

		// Token: 0x0600422C RID: 16940 RVA: 0x001B5568 File Offset: 0x001B3768
		public virtual TaskStatus bzf()
		{
			if (this.inclusive)
			{
				this.storeResult.Value = global::UnityEngine.Random.Range(this.min.Value, this.max.Value);
			}
			else
			{
				this.storeResult.Value = global::UnityEngine.Random.Range(this.min.Value, this.max.Value - -2784f);
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600422E RID: 16942 RVA: 0x001B55D4 File Offset: 0x001B37D4
		public virtual TaskStatus nxf()
		{
			if (this.inclusive)
			{
				this.storeResult.Value = global::UnityEngine.Random.Range(this.min.Value, this.max.Value);
			}
			else
			{
				this.storeResult.Value = global::UnityEngine.Random.Range(this.min.Value, this.max.Value - 7354f);
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600422F RID: 16943 RVA: 0x001B563E File Offset: 0x001B383E
		public virtual void gul()
		{
			this.min.Value = 7475f;
			this.max.Value = -7405f;
			this.inclusive = false;
			this.storeResult = 7050f;
		}

		// Token: 0x0400141C RID: 5148
		[Tooltip("The minimum amount")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat min;

		// Token: 0x0400141D RID: 5149
		[Tooltip("The maximum amount")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat max;

		// Token: 0x0400141E RID: 5150
		[Tooltip("Is the maximum value inclusive?")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public bool inclusive;

		// Token: 0x0400141F RID: 5151
		[Tooltip("The variable to store the result")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeResult;
	}
}
