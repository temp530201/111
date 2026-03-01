using System;
using System.Collections.Generic;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x0200034C RID: 844
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Sets the SharedGameObjectList values from the GameObjects. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SharedGameObjectsToGameObjectList : Action
	{
		// Token: 0x06003C9F RID: 15519 RVA: 0x001A7824 File Offset: 0x001A5A24
		public virtual TaskStatus bm()
		{
			if (this.gameObjects == null || this.gameObjects.Length == 0)
			{
				return TaskStatus.Failure;
			}
			this.storedGameObjectList.Value.Clear();
			for (int i = 0; i < this.gameObjects.Length; i++)
			{
				this.storedGameObjectList.Value.Add(this.gameObjects[i].Value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003CA0 RID: 15520 RVA: 0x001A7888 File Offset: 0x001A5A88
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.gameObjects == null || this.gameObjects.Length == 0)
			{
				return TaskStatus.Failure;
			}
			this.storedGameObjectList.Value.Clear();
			for (int i = 0; i < this.gameObjects.Length; i++)
			{
				this.storedGameObjectList.Value.Add(this.gameObjects[i].Value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003CA1 RID: 15521 RVA: 0x001A78E9 File Offset: 0x001A5AE9
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.gameObjects = null;
			this.storedGameObjectList = null;
		}

		// Token: 0x06003CA2 RID: 15522 RVA: 0x001A78E9 File Offset: 0x001A5AE9
		public virtual void jsa()
		{
			this.gameObjects = null;
			this.storedGameObjectList = null;
		}

		// Token: 0x06003CA3 RID: 15523 RVA: 0x001A78F9 File Offset: 0x001A5AF9
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnAwake()
		{
			this.storedGameObjectList.Value = new List<GameObject>();
		}

		// Token: 0x06003CA4 RID: 15524 RVA: 0x001A78E9 File Offset: 0x001A5AE9
		public virtual void mgd()
		{
			this.gameObjects = null;
			this.storedGameObjectList = null;
		}

		// Token: 0x040011C7 RID: 4551
		[Tooltip("The GameObjects value")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject[] gameObjects;

		// Token: 0x040011C8 RID: 4552
		[RequiredField]
		[Tooltip("The SharedTransformList to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObjectList storedGameObjectList;
	}
}
