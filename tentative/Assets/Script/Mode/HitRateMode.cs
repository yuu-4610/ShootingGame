using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitRateMode : MonoBehaviour, ModeManagerInterface
{  
    private List<int> numbers;
    private GameObject prefab;
    private GameModeManager gameModeManager;
    GameObject gameObject;
    // Start is called before the first frame update
    public HitRateMode(){
        //gameObject = GameObject.Find("ModeManager");
        //Debug.Log("これ：" + gameObject.name);
        //gameModeManager = gameObject.GetComponent<GameModeManager>();
    }
    void Start()
    {
    }
    public void modeSettingFunction(GameObject[] gameObjects)
    {
        numbers = new List<int>();
        for (int i = 0; i < 9; ++i)
        {
            numbers.Add(i);
        }
        //Debug.Log("問題のやつ：" + gameModeManager);
        StartCoroutine(timeCount(gameObjects));
        Debug.Log("HitRate成功");
    }
    Vector3 targetTransform()
    {
        float xPosition = Random.Range(9, 48);
        float yPosition = Random.Range(21, 43);
        float zPosition = Random.Range(-7, -15);

        return new Vector3(xPosition, yPosition, zPosition);
    }
    IEnumerator timeCount(GameObject[] gameObjects)
    {
        for (int i = 0; i < 10; ++i)
        {
            //if(oneCount) Destroy(prefab);
            //0～n-1
            int randIndex = Random.Range(0, numbers.Count - 1);
            //Debug.Log("ランダムに出力：" + randIndex);
            //第一引数にゲームオブジェクト、第二引数に配置、第三引数に回転率（回転なし）
            prefab = Instantiate(gameObjects[Random.Range(0, gameObjects.Length)], targetTransform(), Quaternion.identity);
            yield return new WaitForSeconds(1f);
            Destroy(prefab);
        }
    }
}
