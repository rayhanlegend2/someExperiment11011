using UnityEngine;

public class BulletBillNew : MonoBehaviour
{
	public GameObject p;

	public Rigidbody2D rb;

	public GameObject enemy;

	private Animator anim;

	public SoundBank sfx;

	public float ImmuneTime;

	public float FlightSpeed;

	public float FlightTimeMax;

	public float FlightTimeCurrent;

	public float TopDistance = 1f;

	private void Start()
	{
	}

	private void FixedUpdate()
	{
		ImmuneTime -= Time.deltaTime;
		FlightTimeCurrent += Time.deltaTime;
		if (FlightTimeCurrent > FlightTimeMax)
		{
			Object.Destroy(gameObject);
		}
		transform.position = new Vector3(transform.position.x + FlightSpeed * Time.deltaTime * Mathf.Sign(transform.localScale.x), transform.position.y, transform.position.z);
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.name.Contains("player"))
		{
			if (collision.GetComponent<PScript>().down && collision.transform.position.y - transform.position.y > TopDistance)
			{
				collision.GetComponent<PScript>().playerJumped = true;
				collision.GetComponent<PScript>().playerJumping = true;
				Object.Destroy(gameObject);
			}
			else if (ImmuneTime < 0f)
			{
				collision.GetComponent<PScript>().Die();
				ImmuneTime = 1f;
			}
		}
	}
}
