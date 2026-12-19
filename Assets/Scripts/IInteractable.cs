/// <summary>
/// Anything the player can use with the E key (crystals, the temple gate).
/// PlayerInteractor looks for components that implement this interface.
/// </summary>
public interface IInteractable
{
    string Prompt { get; }      // Text shown at the bottom of the screen
    bool CanInteract { get; }   // False once the object is used up
    void Interact();            // Called when the player presses E
}
