using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace Kirurobo
{
	// Token: 0x0200027D RID: 637
	[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	public class ModelController : MonoBehaviour
	{
		// Token: 0x0600354D RID: 13645 RVA: 0x00196F98 File Offset: 0x00195198
		internal bool fko(Vector3 a)
		{
			RaycastHit raycastHit;
			return Physics.Raycast(this.currentCamera.ScreenPointToRay(a), out raycastHit) && raycastHit.transform.IsChildOf(base.transform);
		}

		// Token: 0x0600354E RID: 13646 RVA: 0x00196FD1 File Offset: 0x001951D1
		private void hag()
		{
			if (this.lnq)
			{
				global::UnityEngine.Object.Destroy(this.lnq);
			}
		}

		// Token: 0x0600354F RID: 13647 RVA: 0x00196FD1 File Offset: 0x001951D1
		private void ecq()
		{
			if (this.lnq)
			{
				global::UnityEngine.Object.Destroy(this.lnq);
			}
		}

		// Token: 0x06003550 RID: 13648 RVA: 0x00196FEC File Offset: 0x001951EC
		internal void fkj()
		{
			if (!this.centerTransform)
			{
				this.centerTransform = base.transform.parent;
				if (!this.centerTransform || this.centerTransform == base.transform)
				{
					this.lnq = new GameObject();
					this.centerTransform = this.lnq.transform;
					this.centerTransform.position = Vector3.zero;
				}
			}
			if (!this.currentCamera)
			{
				this.currentCamera = Camera.main;
			}
			this.lnt = Input.mousePosition;
		}

		// Token: 0x06003551 RID: 13649 RVA: 0x00197088 File Offset: 0x00195288
		internal void fkk()
		{
			this.lnv = base.transform.position - this.centerTransform.position;
			this.lnw = base.transform.rotation * Quaternion.Inverse(this.centerTransform.rotation);
			this.lnx = base.transform.localScale;
			this.fkl();
		}

		// Token: 0x06003552 RID: 13650 RVA: 0x001970F3 File Offset: 0x001952F3
		public void ewe()
		{
			this.lnr = this.lnw.eulerAngles;
			this.lns = this.lnv;
			this.lny = 8299f;
			this.fkm();
		}

		// Token: 0x06003553 RID: 13651 RVA: 0x00197124 File Offset: 0x00195324
		internal void kqp()
		{
			this.lnv = base.transform.position - this.centerTransform.position;
			this.lnw = base.transform.rotation * Quaternion.Inverse(this.centerTransform.rotation);
			this.lnx = base.transform.localScale;
			this.fkl();
		}

		// Token: 0x06003554 RID: 13652 RVA: 0x00197190 File Offset: 0x00195390
		internal void exb()
		{
			Quaternion quaternion = Quaternion.Euler(this.lnr);
			base.transform.rotation = quaternion;
			base.transform.position = this.centerTransform.position + this.lns;
			base.transform.localScale = this.lnx * Mathf.Pow(1654f, this.lny);
		}

		// Token: 0x06003555 RID: 13653 RVA: 0x00196FD1 File Offset: 0x001951D1
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnDestroy()
		{
			if (this.lnq)
			{
				global::UnityEngine.Object.Destroy(this.lnq);
			}
		}

		// Token: 0x06003556 RID: 13654 RVA: 0x001971FC File Offset: 0x001953FC
		internal void ffg()
		{
			this.lnv = base.transform.position - this.centerTransform.position;
			this.lnw = base.transform.rotation * Quaternion.Inverse(this.centerTransform.rotation);
			this.lnx = base.transform.localScale;
			this.fkl();
		}

		// Token: 0x06003558 RID: 13656 RVA: 0x001972D4 File Offset: 0x001954D4
		internal void ocz()
		{
			if (!this.centerTransform)
			{
				this.centerTransform = base.transform.parent;
				if (!this.centerTransform || this.centerTransform == base.transform)
				{
					this.lnq = new GameObject();
					this.centerTransform = this.lnq.transform;
					this.centerTransform.position = Vector3.zero;
				}
			}
			if (!this.currentCamera)
			{
				this.currentCamera = Camera.main;
			}
			this.lnt = Input.mousePosition;
		}

		// Token: 0x06003559 RID: 13657 RVA: 0x0019736E File Offset: 0x0019556E
		public void emu()
		{
			this.lnr = this.lnw.eulerAngles;
			this.lns = this.lnv;
			this.lny = 5916f;
			this.fkm();
		}

		// Token: 0x0600355A RID: 13658 RVA: 0x0019739E File Offset: 0x0019559E
		public static float fkp(float a, float b, float c)
		{
			if (a < -b)
			{
				a = -(-a % 360f);
			}
			if (a > c)
			{
				a %= 360f;
			}
			return Mathf.Clamp(a, b, c);
		}

		// Token: 0x0600355B RID: 13659 RVA: 0x001973C9 File Offset: 0x001955C9
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Update()
		{
			if (!this.currentCamera.isActiveAndEnabled)
			{
				return;
			}
			if (!Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.RightShift))
			{
				this.fkn();
			}
		}

		// Token: 0x0600355C RID: 13660 RVA: 0x001973F8 File Offset: 0x001955F8
		internal void fbw()
		{
			this.lnv = base.transform.position - this.centerTransform.position;
			this.lnw = base.transform.rotation * Quaternion.Inverse(this.centerTransform.rotation);
			this.lnx = base.transform.localScale;
			this.fkl();
		}

		// Token: 0x0600355D RID: 13661 RVA: 0x00197463 File Offset: 0x00195663
		private void cfc()
		{
			this.fkj();
			this.fkk();
		}

		// Token: 0x0600355E RID: 13662 RVA: 0x00197471 File Offset: 0x00195671
		public void fkl()
		{
			this.lnr = this.lnw.eulerAngles;
			this.lns = this.lnv;
			this.lny = 0f;
			this.fkm();
		}

		// Token: 0x0600355F RID: 13663 RVA: 0x001974A4 File Offset: 0x001956A4
		internal virtual void fkn()
		{
			Vector3 vector = Input.mousePosition;
			if (Input.GetMouseButtonDown(0))
			{
				if (this.lnu == ModelController.ir.None && this.fko(vector))
				{
					this.lnu = ModelController.ir.Translating;
					if (this.confineTranslation)
					{
						Vector3 vector2 = new Vector3((float)Screen.width, (float)Screen.height);
						vector = Vector3.Max(Vector3.Min(vector, vector2), Vector3.zero);
					}
					this.lnt = vector;
				}
			}
			else if (Input.GetMouseButtonDown(1) && this.lnu == ModelController.ir.None && this.fko(vector))
			{
				this.lnu = ModelController.ir.Rotating;
				this.lnt = vector;
			}
			if (this.lnu == ModelController.ir.Rotating)
			{
				if (Input.GetMouseButton(1))
				{
					if ((this.axes & ModelController.iq.Yaw) > ModelController.iq.None)
					{
						this.lnr.y = this.lnr.y - (vector.x - this.lnt.x) * 360f / (float)Screen.width * this.yawSensitivity;
						this.lnr.y = ModelController.fkp(this.lnr.y, this.minimumAngles.y, this.maximumAngles.y);
					}
					if ((this.axes & ModelController.iq.Pitch) > ModelController.iq.None)
					{
						this.lnr.x = this.lnr.x + (vector.y - this.lnt.y) * 360f / (float)Screen.height * this.pitchSensitvity;
						this.lnr.x = ModelController.fkp(this.lnr.x, this.minimumAngles.x, this.maximumAngles.x);
					}
					this.fkm();
				}
				else
				{
					this.lnu = ModelController.ir.None;
				}
			}
			if (this.lnu == ModelController.ir.Translating)
			{
				if (Input.GetMouseButton(0))
				{
					if (this.confineTranslation)
					{
						Vector3 vector3 = new Vector3((float)Screen.width, (float)Screen.height);
						vector = Vector3.Max(Vector3.Min(vector, vector3), Vector3.zero);
					}
					Vector3 vector4 = this.currentCamera.WorldToScreenPoint(base.transform.position);
					Vector3 vector5 = vector - this.lnt;
					vector5.z = 0f;
					Vector3 vector6 = this.currentCamera.ScreenToWorldPoint(vector4 + vector5);
					this.lns = vector6 - this.centerTransform.position;
					this.fkm();
				}
				else
				{
					this.lnu = ModelController.ir.None;
				}
			}
			if (!Mathf.Approximately(Input.GetAxis(a.xkn()), 0f) && this.fko(vector))
			{
				float num = Input.GetAxis(a.xkn()) * this.scaleSensitivity;
				this.lny -= num;
				this.lny = Mathf.Clamp(this.lny, -1f, 2f);
				this.fkm();
			}
			this.lnt = vector;
		}

		// Token: 0x06003560 RID: 13664 RVA: 0x00197758 File Offset: 0x00195958
		internal bool gts(Vector3 a)
		{
			RaycastHit raycastHit;
			return Physics.Raycast(this.currentCamera.ScreenPointToRay(a), out raycastHit) && raycastHit.transform.IsChildOf(base.transform);
		}

		// Token: 0x06003561 RID: 13665 RVA: 0x00197794 File Offset: 0x00195994
		internal virtual void moi()
		{
			Vector3 vector = Input.mousePosition;
			if (Input.GetMouseButtonDown(0))
			{
				if (this.lnu == ModelController.ir.None && this.fko(vector))
				{
					this.lnu = ModelController.ir.Translating;
					if (this.confineTranslation)
					{
						Vector3 vector2 = new Vector3((float)Screen.width, (float)Screen.height);
						vector = Vector3.Max(Vector3.Min(vector, vector2), Vector3.zero);
					}
					this.lnt = vector;
				}
			}
			else if (Input.GetMouseButtonDown(1) && this.lnu == ModelController.ir.None && this.fko(vector))
			{
				this.lnu = ModelController.ir.Rotating;
				this.lnt = vector;
			}
			if (this.lnu == ModelController.ir.Rotating)
			{
				if (Input.GetMouseButton(1))
				{
					if ((this.axes & ModelController.iq.Yaw) > ModelController.iq.None)
					{
						this.lnr.y = this.lnr.y - (vector.x - this.lnt.x) * 3173f / (float)Screen.width * this.yawSensitivity;
						this.lnr.y = ModelController.fkp(this.lnr.y, this.minimumAngles.y, this.maximumAngles.y);
					}
					if ((this.axes & ModelController.iq.Pitch) > ModelController.iq.None)
					{
						this.lnr.x = this.lnr.x + (vector.y - this.lnt.y) * 9378f / (float)Screen.height * this.pitchSensitvity;
						this.lnr.x = ModelController.fkp(this.lnr.x, this.minimumAngles.x, this.maximumAngles.x);
					}
					this.fkm();
				}
				else
				{
					this.lnu = ModelController.ir.None;
				}
			}
			if (this.lnu == ModelController.ir.Translating)
			{
				if (Input.GetMouseButton(0))
				{
					if (this.confineTranslation)
					{
						Vector3 vector3 = new Vector3((float)Screen.width, (float)Screen.height);
						vector = Vector3.Max(Vector3.Min(vector, vector3), Vector3.zero);
					}
					Vector3 vector4 = this.currentCamera.WorldToScreenPoint(base.transform.position);
					Vector3 vector5 = vector - this.lnt;
					vector5.z = -6458f;
					Vector3 vector6 = this.currentCamera.ScreenToWorldPoint(vector4 + vector5);
					this.lns = vector6 - this.centerTransform.position;
					this.fkm();
				}
				else
				{
					this.lnu = ModelController.ir.None;
				}
			}
			if (!Mathf.Approximately(Input.GetAxis(a.xko()), 97f) && this.fko(vector))
			{
				float num = Input.GetAxis(a.xkp()) * this.scaleSensitivity;
				this.lny -= num;
				this.lny = Mathf.Clamp(this.lny, 4269f, -4692f);
				this.fkm();
			}
			this.lnt = vector;
		}

		// Token: 0x06003562 RID: 13666 RVA: 0x00197463 File Offset: 0x00195663
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Start()
		{
			this.fkj();
			this.fkk();
		}

		// Token: 0x06003563 RID: 13667 RVA: 0x00197A48 File Offset: 0x00195C48
		internal void exm()
		{
			Quaternion quaternion = Quaternion.Euler(this.lnr);
			base.transform.rotation = quaternion;
			base.transform.position = this.centerTransform.position + this.lns;
			base.transform.localScale = this.lnx * Mathf.Pow(-8087f, this.lny);
		}

		// Token: 0x06003564 RID: 13668 RVA: 0x00197AB4 File Offset: 0x00195CB4
		internal void fkm()
		{
			Quaternion quaternion = Quaternion.Euler(this.lnr);
			base.transform.rotation = quaternion;
			base.transform.position = this.centerTransform.position + this.lns;
			base.transform.localScale = this.lnx * Mathf.Pow(10f, this.lny);
		}

		// Token: 0x06003565 RID: 13669 RVA: 0x00196FD1 File Offset: 0x001951D1
		private void jqf()
		{
			if (this.lnq)
			{
				global::UnityEngine.Object.Destroy(this.lnq);
			}
		}

		// Token: 0x04000F8E RID: 3982
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public ModelController.iq axes = ModelController.iq.PitchAndYaw;

		// Token: 0x04000F8F RID: 3983
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float yawSensitivity = 1f;

		// Token: 0x04000F90 RID: 3984
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float pitchSensitvity = 1f;

		// Token: 0x04000F91 RID: 3985
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float scaleSensitivity = 0.5f;

		// Token: 0x04000F92 RID: 3986
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Vector2 minimumAngles = new Vector2(-90f, -360f);

		// Token: 0x04000F93 RID: 3987
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Vector2 maximumAngles = new Vector2(90f, 360f);

		// Token: 0x04000F94 RID: 3988
		[Tooltip("Restrict to move out from screen")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public bool confineTranslation = true;

		// Token: 0x04000F95 RID: 3989
		[Tooltip("Default is the parent transform")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Transform centerTransform;

		// Token: 0x04000F96 RID: 3990
		[Tooltip("Default is the main camera")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Camera currentCamera;

		// Token: 0x04000F97 RID: 3991
		internal GameObject lnq;

		// Token: 0x04000F98 RID: 3992
		internal Vector3 lnr;

		// Token: 0x04000F99 RID: 3993
		internal Vector3 lns;

		// Token: 0x04000F9A RID: 3994
		internal Vector3 lnt;

		// Token: 0x04000F9B RID: 3995
		internal ModelController.ir lnu;

		// Token: 0x04000F9C RID: 3996
		internal Vector3 lnv;

		// Token: 0x04000F9D RID: 3997
		internal Quaternion lnw;

		// Token: 0x04000F9E RID: 3998
		internal Vector3 lnx;

		// Token: 0x04000F9F RID: 3999
		internal float lny;

		// Token: 0x0200027E RID: 638
		[Flags]
		[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		public enum iq
		{
			// Token: 0x04000FA1 RID: 4001
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			None = 0,
			// Token: 0x04000FA2 RID: 4002
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			Pitch = 1,
			// Token: 0x04000FA3 RID: 4003
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			Yaw = 2,
			// Token: 0x04000FA4 RID: 4004
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			PitchAndYaw = 3
		}

		// Token: 0x0200027F RID: 639
		[Flags]
		[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		public enum ir
		{
			// Token: 0x04000FA6 RID: 4006
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			None = 0,
			// Token: 0x04000FA7 RID: 4007
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			Rotating = 1,
			// Token: 0x04000FA8 RID: 4008
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
			Translating = 2
		}
	}
}
