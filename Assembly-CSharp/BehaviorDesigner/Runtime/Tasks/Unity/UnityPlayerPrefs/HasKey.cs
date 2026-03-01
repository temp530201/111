using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityPlayerPrefs
{
	// Token: 0x0200039F RID: 927
	[TaskCategory("Unity/PlayerPrefs")]
	[TaskDescription("Retruns success if the specified key exists.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class HasKey : Conditional
	{
		// Token: 0x06003FB3 RID: 16307 RVA: 0x001AE561 File Offset: 0x001AC761
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!PlayerPrefs.HasKey(this.key.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003FB4 RID: 16308 RVA: 0x001AE578 File Offset: 0x001AC778
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.key = a.s();
		}

		// Token: 0x06003FB6 RID: 16310 RVA: 0x001AE561 File Offset: 0x001AC761
		public virtual TaskStatus jrh()
		{
			if (!PlayerPrefs.HasKey(this.key.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003FB7 RID: 16311 RVA: 0x001AE561 File Offset: 0x001AC761
		public virtual TaskStatus dfi()
		{
			if (!PlayerPrefs.HasKey(this.key.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003FB8 RID: 16312 RVA: 0x001AE58A File Offset: 0x001AC78A
		public virtual void jfg()
		{
			this.key = a.xym();
		}

		// Token: 0x06003FB9 RID: 16313 RVA: 0x001AE59C File Offset: 0x001AC79C
		public virtual void cle()
		{
			this.key = a.xyn();
		}

		// Token: 0x06003FBA RID: 16314 RVA: 0x001AE5AE File Offset: 0x001AC7AE
		public virtual void nzw()
		{
			this.key = a.xyo();
		}

		// Token: 0x040012F6 RID: 4854
		[Tooltip("The key to check")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString key;
	}
}
