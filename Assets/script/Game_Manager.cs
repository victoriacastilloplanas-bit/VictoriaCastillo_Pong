using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.Net.Security;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;


public class Game_Manager : MonoBehaviour
{
    public int puntosjugador1 = 0;
    public int puntosjugador2 = 0;
    public string marcador;
    public AudioClip pointScoredSound;
    public AudioClip victorysound;
    public TextMeshProUGUI textomarcador;
    public AudioSource _AudioSource;


    public GameObject victorypanel;
   
    

    // Start is called before the first frame update
    void Start()
    {
        
        Debug.Log(puntosjugador1 + "/" + puntosjugador2);
       

    }

    // Update is called once per frame
    void Update()
    {
      
        textomarcador.text = marcador;
        marcador = puntosjugador1 + "/" + puntosjugador2;
        if (puntosjugador1 == 5 || puntosjugador2 == 5)

        {
            
           
            victorypanel.SetActive(true);
            Time.timeScale = 0f;
        }
        
    }


    public void UpdatePointsText()
  {
    marcador = puntosjugador1 + "/" + puntosjugador2;
    textomarcador.text = marcador;
    if (puntosjugador1 >= 5 || puntosjugador2 >= 5)
        {
            _AudioSource.clip = victorysound;

        }
    else
        {
            _AudioSource.clip = pointScoredSound;
        }
        _AudioSource.Play();
    }
    private void update()
    {
        Time.timeScale = 1f;
        _AudioSource = GetComponent<AudioSource>();
       
    }
}

