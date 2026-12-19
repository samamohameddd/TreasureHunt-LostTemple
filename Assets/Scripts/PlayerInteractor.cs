using UnityEngine;

/// <summary>
/// Finds the closest IInteractable near the player, shows its prompt, and calls Interact() on E.
/// ATTACH TO: Player.
/// </summary>
public class PlayerInteractor : MonoBehaviour
{
    public float interactRadius = 3.5f;
    private IInteractable current;

    void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
        {
            SetPrompt("");
            return;
        }

        Collider[] hits = Physics.OverlapSphere(transform.position + Vector3.up, interactRadius, ~0, QueryTriggerInteraction.Collide);
        IInteractable best = null;
        float bestDistance = float.MaxValue;
        for (int i = 0; i < hits.Length; i++)
        {
            IInteractable candidate = hits[i].GetComponentInParent<IInteractable>();
            if (candidate == null || !candidate.CanInteract) continue;
            float d = (hits[i].transform.position - transform.position).sqrMagnitude;
            if (d < bestDistance) { bestDistance = d; best = candidate; }
        }

        current = best;
        SetPrompt(current != null ? current.Prompt : "");

        if (current != null && Input.GetKeyDown(KeyCode.E))
            current.Interact();
    }

    private void SetPrompt(string text)
    {
        if (UIManager.Instance != null) UIManager.Instance.SetPrompt(text);
    }
}
