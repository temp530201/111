using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityPlayerPrefs
{
	// Token: 0x020003A2 RID: 930
	[TaskCategory("Unity/PlayerPrefs")]
	[TaskDescription("Sets the value with the specified key from the PlayerPrefs.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetInt : Action
	{
		// Token: 0x06003FC3 RID: 16323 RVA: 0x001AE64C File Offset: 0x001AC84C
		public virtual void juk()
		{
			this.key = a.xyr();
			this.value = 0;
		}

		// Token: 0x06003FC4 RID: 16324 RVA: 0x001AE66A File Offset: 0x001AC86A
		public virtual void dwk()
		{
			this.key = a.xys();
			this.value = 0;
		}

		// Token: 0x06003FC5 RID: 16325 RVA: 0x001AE688 File Offset: 0x001AC888
		public virtual TaskStatus ile()
		{
			PlayerPrefs.SetInt(this.key.Value, this.value.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003FC6 RID: 16326 RVA: 0x001AE688 File Offset: 0x001AC888
		public virtual TaskStatus iqw()
		{
			PlayerPrefs.SetInt(this.key.Value, this.value.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003FC7 RID: 16327 RVA: 0x001AE6A6 File Offset: 0x001AC8A6
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.key = a.s();
			this.value = 0;
		}

		// Token: 0x06003FC9 RID: 16329 RVA: 0x001AE6C4 File Offset: 0x001AC8C4
		public virtual void ht()
		{
			this.key = a.xyt();
			this.value = 0;
		}

		// Token: 0x06003FCA RID: 16330 RVA: 0x001AE688 File Offset: 0x001AC888
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			PlayerPrefs.SetInt(this.key.Value, this.value.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003FCB RID: 16331 RVA: 0x001AE6E2 File Offset: 0x001AC8E2
		public virtual void dpb()
		{
			this.key = a.xyu();
			this.value = 0;
		}

		// Token: 0x040012F9 RID: 4857
		[Tooltip("The key to store")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString key;

		// Token: 0x040012FA RID: 4858
		[Tooltip("The value to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt value;
	}
}
