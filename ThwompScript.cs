using System.Collections.Generic;
using UnityEngine;

public class ThwompScript : MonoBehaviour
{
	public enum ThwompMode
	{
		rise,
		fall,
		ground,
		idle,
		warn
	}

	public GameObject p;

	public Rigidbody2D rb;

	public GameObject enemy;

	private Animator anim;

	public SoundBank sfx;

	public float PlayerDistanceWarn;

	public float PlayerDistanceTrigger;

	public float DelayTime = 1f;

	public ThwompMode CurrentMode = ThwompMode.idle;

	public float FallSpeed;

	public float RiseSpeed;

	public float OriginalYPosition;

	public float GroundTime;

	public float GroundTimeMax;

	public bool HitGround;

	public LayerMask TerrainMask;

	public List<GameObject> DownRayHolders;

	public float ImmuneTime;

	public RaycastHit2D DownRayHit;

	private void Start()
	{
		rb = gameObject.GetComponent<Rigidbody2D>();
		anim = GetComponent<Animator>();
		sfx = GameObject.Find("Audio SFX").GetComponent<SoundBank>();
		p = GameObject.Find("playeranim");
		OriginalYPosition = transform.position.y;
	}

	private void FixedUpdate()
	{
		ImmuneTime -= Time.deltaTime;
		switch (CurrentMode)
		{
		case ThwompMode.idle:
			DelayTime -= Time.deltaTime;
			if (Mathf.Abs(p.transform.position.x - transform.position.x) < PlayerDistanceWarn)
			{
				CurrentMode = ThwompMode.warn;
			}
			break;
		case ThwompMode.warn:
			DelayTime -= Time.deltaTime;
			if (Mathf.Abs(p.transform.position.x - transform.position.x) < PlayerDistanceTrigger && DelayTime < 0f)
			{
				DelayTime = 1f;
				CurrentMode = ThwompMode.fall;
			}
			if (Mathf.Abs(p.transform.position.x - transform.position.x) > PlayerDistanceWarn)
			{
				CurrentMode = ThwompMode.idle;
			}
			break;
		case ThwompMode.fall:
			transform.position = new Vector3(transform.position.x, transform.position.y + FallSpeed * Time.deltaTime, transform.position.z);
			foreach (GameObject downRayHolder in DownRayHolders)
			{
				DownRayHit = Physics2D.Raycast(downRayHolder.transform.position, -Vector2.up, 1f, TerrainMask);
				Debug.DrawRay(transform.position, -Vector2.up, Color.red);
				if (DownRayHit.distance < (0f - FallSpeed) * Time.deltaTime + 0.1f && (bool)DownRayHit.collider)
				{
					HitGround = true;
				}
			}
			if (HitGround)
			{
				GroundTime = 0f;
				CurrentMode = ThwompMode.ground;
			}
			break;
		case ThwompMode.ground:
			GroundTime += Time.deltaTime;
			if (GroundTime > GroundTimeMax)
			{
				CurrentMode = ThwompMode.rise;
			}
			break;
		case ThwompMode.rise:
			transform.position = new Vector3(transform.position.x, transform.position.y + RiseSpeed * Time.deltaTime, transform.position.z);
			if (transform.position.y > OriginalYPosition)
			{
				HitGround = false;
				transform.position = new Vector3(transform.position.x, OriginalYPosition, transform.position.z);
				CurrentMode = ThwompMode.idle;
			}
			break;
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.name.Contains("player") && ImmuneTime < 0f)
		{
			collision.GetComponent<PScript>().Die();
			ImmuneTime = 2.5f;
		}
	}
}
