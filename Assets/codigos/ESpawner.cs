using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class ESpawner : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private GameObject[] EPrefab;

    [Header("Atributos")]
    [SerializeField] private int QEnimigos = 8;
    [SerializeField] private float EPorSegundo = 0.5f;
    [SerializeField] private float TEntreWaves = 5f;
    [SerializeField] private float escalaDeDificuldade = 0.75f;
    [SerializeField] private float EporSegundoMax = 10f;
    [SerializeField] private float wavemax = 10;
    [SerializeField] private int fase = 2;

    [Header("Eventos")]
    public static UnityEvent emEDestruido = new UnityEvent();

    public static int WaveAtual;
    private float TDeisDoUltimoSpawn;
    private int Evivos;
    private int EaSpawnar;
    private bool Spawnando = false;
    private float EPS;
    private bool w5; 

    private void Awake()
    {
        emEDestruido.AddListener(EDestruido);
    }

    private void Start()
    {
        WaveAtual = 0;
        StartCoroutine(comecarWave());
    }
    private void Update()
    {
        
        if (!Spawnando) return;
        TDeisDoUltimoSpawn += Time.deltaTime; 

        if(TDeisDoUltimoSpawn >= (1f/EPS) && EaSpawnar > 0)
        {
            SpawnarE();
            EaSpawnar--;
            Evivos++;
            TDeisDoUltimoSpawn = 0f;
        }

        if(Evivos == 0 && EaSpawnar == 0)
        {
            AcabarWave();  
        }
        float wc = WaveAtual / 5.0f;
        if (wc == Mathf.RoundToInt(wc) && w5)
        {
            manager.main.baus++;
            escalaDeDificuldade += 0.2f;
            w5 = false;
        }

    }

    private void EDestruido ()
    {
        Evivos--;
    }
    private void SpawnarE()
    {
        int index = Random.Range(0, EPrefab.Length);
        GameObject EPrefabaSpawnar = EPrefab[index];
        
        GameObject Espawnado = Instantiate(EPrefabaSpawnar, manager.main.SP.position, Quaternion.identity);
        Inimigo inimigo = Espawnado.GetComponent<Inimigo>();

        inimigo.SetHP(inimigo.GetHp() + (1 * Mathf.Pow(WaveAtual, escalaDeDificuldade)));
        inimigo.SetvaleQuanto(inimigo.GetvaleQuanto() + (5*(WaveAtual-1)));

        
    }
    private IEnumerator comecarWave()
    {
        yield return new WaitForSeconds(TEntreWaves);
        WaveAtual++;
        Spawnando = true;
        EaSpawnar = EporWave();
        EPS = EporSec();
        w5 = true;
        
    }
   private void AcabarWave()
    {
        Spawnando = false;
        TDeisDoUltimoSpawn = 0f;
        if (WaveAtual == wavemax)
        {
            fasesliberadas.Instance.completar();
            if(fase != 2)fasesliberadas.Instance.reseta();
            SceneManager.LoadScene(fase);
        }
        else
        {
            StartCoroutine(comecarWave());
        }
    }
    private int EporWave()
    {
        return Mathf.RoundToInt(QEnimigos * Mathf.Pow(WaveAtual, escalaDeDificuldade));
    }
    
    private float EporSec()
    {
        return Mathf.Clamp((EPorSegundo * Mathf.Pow(WaveAtual, escalaDeDificuldade)), 0, EporSegundoMax);
    }
    
    // Update is called once per frame

}
