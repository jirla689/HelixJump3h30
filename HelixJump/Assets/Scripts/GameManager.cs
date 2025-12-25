using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] List<GameObject> _prefabPlateform;
    [SerializeField] Transform _tower;
    [SerializeField] BounceBall _ball;
    [SerializeField] int _score;
    [SerializeField] TMP_Text _scoreText;
    [SerializeField] bool GamePause;
    [SerializeField] GameObject _menu;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GamePause = true;
        _ball.pause= GamePause;
        _tower.GetComponent<MoveTower>().pause= GamePause;
        _scoreText.text = "0";
        _score = 0;
        _ball.EndLevel += GMNewGame;
        CreateTower();
    }

    // Update is called once per frame
    void Update()
    {
        if (GamePause && Input.GetKeyDown(KeyCode.Space))
        {
            GamePause = false;
            _menu.SetActive(false);
            _ball.pause = GamePause;
            _tower.GetComponent<MoveTower>().pause = GamePause;
        }
    }

    void CreateTower()
    {
        GameObject plateform = Instantiate(_prefabPlateform[0]);
        plateform.transform.parent = _tower;
        plateform.transform.transform.localPosition = new Vector3(0, 90, 0);
        plateform.transform.transform.localRotation = Quaternion.Euler(0, Random.Range(180, 360), 0);
        plateform.GetComponent<PlateformScript>()._ballTransform = _ball.transform;
        plateform.GetComponent<PlateformScript>().LevelReach += AddScore;
        plateform.GetComponent<PlateformScript>().LevelReach += _ball.ReachLevel;
        for (int i = 1; i < 13; i++)
        {
            plateform = Instantiate(_prefabPlateform[Random.Range(0, _prefabPlateform.Count)]);
            plateform.transform.parent = _tower;
            plateform.transform.transform.localPosition = new Vector3(0, 90 - (i * 15f), 0);
            plateform.transform.transform.localRotation = Quaternion.Euler(0, Random.Range(0, 360), 0);
            plateform.GetComponent<PlateformScript>()._ballTransform = _ball.transform;
            plateform.GetComponent<PlateformScript>().LevelReach += AddScore;
            plateform.GetComponent<PlateformScript>().LevelReach += _ball.ReachLevel;
        }
    }

    public void GMNewGame()
    {
        CreateTower();
        GamePause = true;
        _menu.SetActive(true);
        _ball.pause = GamePause;
        _tower.GetComponent<MoveTower>().pause = GamePause;
    }

    void AddScore()
    {
        _score += 1 + _ball.GetCombo();
        _scoreText.text = _score.ToString();
    }
}
