using UnityEngine;

public class Barril : MonoBehaviour
{
    [Header("Configurações da Explosão")]
    public float radius = 5.0f;
    public float forcaExplosao = 500.0f;
    public int danoExplosao = 50;

    [Header("Efeitos Visuais")]
    public GameObject explosionPrefab;

    private bool jaExplodiu = false; // evita explodir duas vezes

    public void TakeDamage()
    {
        Explode();
    }

    private void Explode()
    {
        // Se já explodiu, ignora
        if (jaExplodiu) return;
        jaExplodiu = true;

        // 1. Efeito visual
        if (explosionPrefab != null)
        {
            GameObject efeito = Instantiate(explosionPrefab, transform.position, transform.rotation);
            Destroy(efeito, 0.333f);
        }

        // 2. Objetos na área
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, radius);

        foreach (Collider2D hit in colliders)
        {
            if (hit.gameObject == gameObject) continue;

            // --- FORÇA FÍSICA ---
            Rigidbody2D rb = hit.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 direcao = hit.transform.position - transform.position;
                float distancia = direcao.magnitude;
                float taxaForca = 1 - Mathf.Clamp01(distancia / radius);
                rb.AddForce(direcao.normalized * forcaExplosao * taxaForca, ForceMode2D.Impulse);
            }

            // --- DANO ---
            Inimigo inimigo = hit.GetComponent<Inimigo>();
            if (inimigo != null)
            {
                inimigo.ReceberDano(danoExplosao);
            }

            Jogador jogador = hit.GetComponent<Jogador>();
            if (jogador != null)
            {
                jogador.ReceberDano(danoExplosao);
            }

            // --- OUTROS BARRIS ---
            Barril outroBarril = hit.GetComponent<Barril>();
            if (outroBarril != null)
            {
                outroBarril.TakeDamage();
            }
        }

        // 3. Destrói o barril
        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.orange;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}