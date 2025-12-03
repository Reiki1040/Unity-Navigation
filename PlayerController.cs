using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class PlayerController : MonoBehaviour

{
    NavMeshAgent Player_Nav;
    GameObject Destination;
    // Start is called before the first frame update
    void Start()
    {
        Player_Nav = GetComponent<NavMeshAgent>(); //プレイヤーのNavMeshAgentを取得
        Destination = GameObject.Find("Destination"); //目的地オブジェクトを取得
    }

    // Update is called once per frame
    void Update()
    {
        Player_Nav.SetDestination(Destination.transform.position);//目的地の座標を設定。
    }
}
