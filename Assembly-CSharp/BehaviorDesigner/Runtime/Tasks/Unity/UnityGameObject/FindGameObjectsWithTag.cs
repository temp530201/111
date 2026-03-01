using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject
{
	// Token: 0x02000418 RID: 1048
	[TaskCategory("Unity/GameObject")]
	[TaskDescription("Finds a GameObject by tag. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class FindGameObjectsWithTag : Action
	{
		// Token: 0x0600439E RID: 17310 RVA: 0x001B7D58 File Offset: 0x001B5F58
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeValue.Value.Clear();
			GameObject[] array = GameObject.FindGameObjectsWithTag(this.tag.Value);
			for (int i = 0; i < array.Length; i++)
			{
				this.storeValue.Value.Add(array[i]);
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600439F RID: 17311 RVA: 0x001B7DA8 File Offset: 0x001B5FA8
		public virtual void gds()
		{
			this.tag.Value = null;
			this.storeValue.Value = null;
		}

		// Token: 0x060043A0 RID: 17312 RVA: 0x001B7DA8 File Offset: 0x001B5FA8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.tag.Value = null;
			this.storeValue.Value = null;
		}

		// Token: 0x060043A1 RID: 17313 RVA: 0x001B7DA8 File Offset: 0x001B5FA8
		public virtual void lfs()
		{
			this.tag.Value = null;
			this.storeValue.Value = null;
		}

		// Token: 0x060043A3 RID: 17315 RVA: 0x001B7DA8 File Offset: 0x001B5FA8
		public virtual void nvg()
		{
			this.tag.Value = null;
			this.storeValue.Value = null;
		}

		// Token: 0x04001495 RID: 5269
		[Tooltip("The tag of the GameObject to find")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString tag;

		// Token: 0x04001496 RID: 5270
		[Tooltip("The objects found by name")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObjectList storeValue;
	}
}
