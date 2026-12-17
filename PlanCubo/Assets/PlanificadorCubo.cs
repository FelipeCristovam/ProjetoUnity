using UnityEngine;
using System.Collections.Generic;

public class PlanificadorCubo : MonoBehaviour
{
    [System.Serializable]
    public struct Dobradica
    {
        public string nome;
        public Transform pivo;
        public Vector3 rotacaoPlanificada; // Ângulo final aberto
    }

    [Header("Configuração das Dobradiças")]
    public List<Dobradica> dobradicas;

    [Header("Controle de Animação")]
    [Range(0f, 1f)]
    public float fatorPlanificacao = 0f; // 0 = Cubo fechado, 1 = Totalmente aberto

    void Update()
    {
        // Atualiza a planificação continuamente baseada no slider ou por código
        AtualizarPlanificacao(fatorPlanificacao);
    }

    public void AtualizarPlanificacao(float progresso)
    {
        foreach (var item in dobradicas)
        {
            if (item.pivo == null) continue;

            // Rotação inicial (fechado) é sempre zero no espaço local do pivô
            Quaternion rotacaoFechada = Quaternion.identity;

            // Converte o Vector3 configurado para Quaternion
            Quaternion rotacaoAberta = Quaternion.Euler(item.rotacaoPlanificada);

            // Interpola suavemente entre fechado e aberto usando rotação local
            item.pivo.localRotation = Quaternion.Slerp(rotacaoFechada, rotacaoAberta, progresso);
        }
    }
}