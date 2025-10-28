using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StackController : MonoBehaviour
{
    public GameObject blockPrefab;
    public Transform spawnPoint;
    public float moveSpeed = 3f;

    private GameObject currentBlock;
    private Vector3 moveDir = Vector3.right;
    private int score = 0;
    private bool isPlaying = false;

    private MiniGameController gameController;

    void Start()
    {
        gameController = FindObjectOfType<MiniGameController>();
    }

    public void StartStackGame()
    {
        isPlaying = true;
        score = 0;
        spawnPoint.position = new Vector3(0, 0, 0);
        SpawnBlock();
    }

    void Update()
    {
        if (!isPlaying || currentBlock == null)
            return;

        // 블록 이동
        currentBlock.transform.position += moveDir * moveSpeed * Time.deltaTime;

        // 화면 경계 반전
        if (Mathf.Abs(currentBlock.transform.position.x) > 3.5f)
            moveDir = -Vector3.left;
        else if (currentBlock.transform.position.x < -3.5f)
            moveDir = Vector3.right;

        // 스페이스바 또는 마우스 클릭 시 블록 고정
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            PlaceBlock();
        }
    }

    void SpawnBlock()
    {
        currentBlock = Instantiate(blockPrefab, spawnPoint.position, Quaternion.identity);
        moveDir = (score % 2 == 0) ? Vector3.right : Vector3.left;
    }

    void PlaceBlock()
    {
        // 현재 블록 고정
        currentBlock = null;
        score++;

        // 다음 블록 생성 위치 위로 이동
        spawnPoint.position += new Vector3(0, 0.5f, 0);

        // 게임 종료 조건
        if (score >= 10)
        {
            isPlaying = false;
            gameController.EndGame();
        }
        else
        {
            SpawnBlock();
        }
        moveSpeed += 0.1f;
        score++;

        Vector3 spawnPos = new Vector3(spawnPoint.position.x, spawnPoint.position.y + score * 0.3f, spawnPoint.position.z);
        currentBlock = Instantiate(blockPrefab, spawnPos, Quaternion.identity);
    }
}
