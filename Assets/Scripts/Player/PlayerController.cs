using UnityEngine; // Unityの基本機能
using UnityEngine.SceneManagement; // シーン管理
using System.Collections; // コルーチン、時間を少し待つ

public class PlayerController : MonoBehaviour
{
    [Header("移動")]
    [SerializeField] float moveSpeed = 8f;

    [Header("ジャンプ")]
    [SerializeField] float jumpForce = 12f;

    [Header("接地判定")]
    [SerializeField] Transform groundCheck;
    [SerializeField] float groundRadius = 0.4f;
    [SerializeField] LayerMask groundLayer;

    [Header("ホバリング")]
    [SerializeField] float hoverGravity = 0.3f;
    [SerializeField] float normalGravity = 1.2f;

    Rigidbody2D rb;
    Animator animator;
    bool isGrounded;
    float move;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }
    private void Start()
	{
	    if (PlayerPrefs.GetInt("GoNextArea", 0) == 1) // 新しいエリアへワープ
	    {
	        transform.position = new Vector3(23f, 183f);

	        PlayerPrefs.SetInt("GoNextArea", 0);
	        PlayerPrefs.Save();
	    }
	    else if (PlayerPrefs.HasKey("PlayerX")) // 元いた場所に戻る
	    {
	        float x = PlayerPrefs.GetFloat("PlayerX");
	        float y = PlayerPrefs.GetFloat("PlayerY");

	        transform.position = new Vector3(x, y, 0);
	    }
	}
    private void Update()
    {
        // 接地判定
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundRadius,
            groundLayer
        );
        
        move = 0f;
        
        // 左移動
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) // GetKey押してる間ずっと
        {
            move = -1f;
            animator.SetFloat("moveX", -1);
            animator.SetFloat("moveY", 0);
        }
        // 右移動
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            move = 1f;
            animator.SetFloat("moveX", 1);
            animator.SetFloat("moveY", 0);
        }

        // 歩きアニメーション
        animator.SetBool("isMoving", move != 0);
        
        // ジャンプ
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space)) // GetKeyDown押したとき
        {
            rb.velocity = new Vector2(
                rb.velocity.x,
                jumpForce
            );
        }

        // ホバリング
        if (!isGrounded && (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.Space)))
        {
            rb.gravityScale = hoverGravity;
            
        }
        else
        {
            rb.gravityScale = normalGravity;
        }
        
        // デバッグ用
        if (Input.GetKey(KeyCode.P))
		{
		    PlayerPrefs.DeleteAll();
		    Debug.Log("セーブデータをリセットしました");
		    SceneManager.LoadScene(
		        SceneManager.GetActiveScene().name
		    );
		}
		Debug.Log(rb.velocity.y);
    }
    void FixedUpdate()
	{
	    rb.velocity = new Vector2(
	        move * moveSpeed,
	        rb.velocity.y
	    );
	}

    // 敵と接触
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Debug.Log("モンスターに遭遇");
            
            // 現在位置を保存
			PlayerPrefs.SetFloat("PlayerX", transform.position.x);
			PlayerPrefs.SetFloat("PlayerY", transform.position.y);
			PlayerPrefs.Save();
			
            Enemy enemy = other.GetComponent<Enemy>();

            if(enemy != null)
            {
                BattleSystem.EnemyBase = enemy.pokemonBase;
                BattleSystem.EnemyLevel = enemy.level;
                BattleSystem.EnemyID = enemy.enemyID; // 倒した敵を保存するためのID

                SceneManager.LoadScene("Battle Scene");
            }
        }
    }

    // 接地判定の可視化
    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            groundCheck.position,
            groundRadius
        );
    }
}