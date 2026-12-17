using UnityEngine;
using UnityEngine.UI;
using Vuforia;

public class GerenciadorInterfaceAR : MonoBehaviour
{
    [Header("Painéis da Interface")]
    public GameObject painelInicio;
    public GameObject painelScanner;

    [Header("Controles de Planificação")]
    public Slider barraPlanificacao;
    [Range(0.05f, 0.5f)]
    public float passoDoBotao = 0.2f; // Quanto abre a cada clique

    [Header("Referências da Cena AR")]
    public VuforiaBehaviour arCameraVuforia;
    public PlanificadorUniversal[] todosOsSolidos; // Arraste o Cubo_Raiz aqui

    private float progressoAtual = 0f;

    void Start()
    {
        // Começa na tela inicial com a câmera desligada
        painelInicio.SetActive(true);
        painelScanner.SetActive(false);

        if (arCameraVuforia != null)
            arCameraVuforia.enabled = false;

        if (barraPlanificacao != null)
        {
            barraPlanificacao.minValue = 0f;
            barraPlanificacao.maxValue = 1f;
            barraPlanificacao.value = 0f;
            barraPlanificacao.onValueChanged.AddListener(AoMoverBarra);
        }
    }

    // Chamado pelo Botão START
    public void IniciarScanner()
    {
        painelInicio.SetActive(false);
        painelScanner.SetActive(true);

        if (arCameraVuforia != null)
            arCameraVuforia.enabled = true;
    }

    // Chamado pelo Botão de planificar aos poucos
    public void PlanificarAosPoucos()
    {
        progressoAtual = Mathf.Clamp01(progressoAtual + passoDoBotao);
        
        if (barraPlanificacao != null)
            barraPlanificacao.value = progressoAtual;
        else
            AplicarNosSolidos(progressoAtual);
    }

    // Chamado quando o usuário mexe na barra (Slider)
    public void AoMoverBarra(float valor)
    {
        progressoAtual = valor;
        AplicarNosSolidos(progressoAtual);
    }

    private void AplicarNosSolidos(float valor)
    {
        foreach (var solido in todosOsSolidos)
        {
            if (solido != null)
            {
                solido.fatorPlanificacao = valor;
                solido.AtualizarPlanificacao(valor);
            }
        }
    }
}