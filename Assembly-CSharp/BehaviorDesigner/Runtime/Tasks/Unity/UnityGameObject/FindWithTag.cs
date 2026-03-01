using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject
{
	// Token: 0x02000419 RID: 1049
	[TaskCategory("Unity/GameObject")]
	[TaskDescription("Finds a GameObject by tag. Returns success if an object is found.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class FindWithTag : Action
	{
		// Token: 0x060043A4 RID: 17316 RVA: 0x001B7DC2 File Offset: 0x001B5FC2
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.tag.Value = null;
			this.storeValue.Value = null;
		}

		// Token: 0x060043A5 RID: 17317 RVA: 0x001B7DDC File Offset: 0x001B5FDC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.random.Value)
			{
				GameObject[] array = GameObject.FindGameObjectsWithTag(this.tag.Value);
				if (array == null || array.Length == 0)
				{
					return TaskStatus.Failure;
				}
				this.storeValue.Value = array[global::UnityEngine.Random.Range(0, array.Length)];
			}
			else
			{
				this.storeValue.Value = GameObject.FindWithTag(this.tag.Value);
			}
			if (!(this.storeValue.Value != null))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060043A7 RID: 17319 RVA: 0x001B7DC2 File Offset: 0x001B5FC2
		public virtual void ilf()
		{
			this.tag.Value = null;
			this.storeValue.Value = null;
		}

		// Token: 0x04001497 RID: 5271
		[Tooltip("The tag of the GameObject to find")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString tag;

		// Token: 0x04001498 RID: 5272
		[Tooltip("Should a random GameObject be found?")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool random;

		// Token: 0x04001499 RID: 5273
		[Tooltip("The object found by name")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject storeValue;
	}
}
