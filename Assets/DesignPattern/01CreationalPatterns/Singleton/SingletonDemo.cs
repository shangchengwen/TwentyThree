using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SingletonDemo : MonoBehaviour
{
    public Button button;

    private void Awake()
    {

    }

    // Start is called before the first frame update
    void Start()
    {
        SingletonMonoLazyManager.Instance.score += 100;
        SingletonPureEagerManager.Instance.Print();
        SingletonPureLazyManager.Instance.Test();

        button.onClick.AddListener(() =>
        {
            // 点击时切换到下一个场景
            SceneManager.LoadScene(1);
        });
    }

    // Update is called once per frame
    void Update()
    {

    }
}
