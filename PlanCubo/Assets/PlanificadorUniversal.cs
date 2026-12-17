using UnityEngine;
using System.Collections.Generic;

public class PlanificadorUniversal : MonoBehaviour
{
    [System.Serializable]
    public struct DobradicaConfig
    {
        public string nomeFace;
        public Transform pivo;
        public Vector3 rotacaoAberta; // Dinâmico: serve para cubo, pirâmide, prisma, etc.
    }

    [Header("Configuração das Dobradiças")]
    public List<DobradicaConfig> dobradicas;

    [Header("Controle de Abertura (0 = Fechado, 1 = Aberto)")]
    [Range(0f, 1f)]
    public float fatorPlanificacao = 0f;

    // Nota: O Update() pode ser removido se a barra de UI chamar AtualizarPlanificacao() diretamente,
    // o que economiza bateria e processamento no celular.
    void Update()
    {
        AtualizarPlanificacao(fatorPlanificacao);
    }

    public void AtualizarPlanificacao(float progresso)
    {
        foreach (var item in dobradicas)
        {
            if (item.pivo == null) continue;

            Quaternion rotacaoFechada = Quaternion.identity;
            Quaternion rotacaoAberta = Quaternion.Euler(item.rotacaoAberta);

            item.pivo.localRotation = Quaternion.Slerp(rotacaoFechada, rotacaoAberta, progresso);
        }
    }
}