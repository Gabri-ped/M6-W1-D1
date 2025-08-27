using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Newtonsoft.Json;

public class SaveSystem : MonoBehaviour
{
    private PlayerSave _playerSave;
    private string _data;
    private string _path;
    [SerializeField] private Transform _player;

    private void Awake()
    {
        _playerSave = new PlayerSave();
        _path = Application.dataPath + "/savefile.txt";
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Y))
        {
            SaveGame();
        }
        else if (Input.GetKeyDown(KeyCode.L))
        {
            LoadGame();
        }
    }

    private bool SaveGame()
    {
        float [] position = new float[3];
        position[0] = _player.position.x;
        position[1] = _player.position.y;
        position[2] = _player.position.z;


        float [] rotation = new float[4];
        rotation[0] = _player.rotation.x;
        rotation[1] = _player.rotation.y;
        rotation[2] = _player.rotation.z;
        rotation[3] = _player.rotation.w;

        _playerSave =  new PlayerSave(position,rotation);
        _data = JsonConvert.SerializeObject(_playerSave,Formatting.Indented);
        try
        {
            File.WriteAllText(_path, _data);
            return true;
        }

        catch
        {
            return false;
        }
    }

    private bool LoadGame()
    {
        try
        {
            if(File.Exists(_path))
            {
                _data = File.ReadAllText(_path);
                _playerSave = JsonConvert.DeserializeObject<PlayerSave>(_data);
                _player.transform.position = new Vector3(_playerSave.position[0], _playerSave.position[1], _playerSave.position[2]);
                _player.transform.rotation = new Quaternion(_playerSave.rotation[0], _playerSave.rotation[1], _playerSave.rotation[2], _playerSave.rotation[3]);
            }
            return true;
        }

        catch
        {
            return false;

        }
    }
}
