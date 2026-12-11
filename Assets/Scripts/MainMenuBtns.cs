using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Image), typeof(AudioSource))]
public class MainMenuBtns : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [SerializeField] private string levelToLoad;
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite hoverSprite;
    [SerializeField] private AudioClip beep;
    [SerializeField] private bool quitButton;

    private Image image;

    void Awake()
    {
        image = GetComponent<Image>();
    }

    public void OnPointerEnter(PointerEventData eventData) => image.sprite = hoverSprite;

    public void OnPointerExit(PointerEventData eventData) => image.sprite = normalSprite;

    public void OnPointerClick(PointerEventData eventData)
    {
        GetComponent<AudioSource>().PlayOneShot(beep);
        if (quitButton)
        {
            QuitGame.Quit();
        } else if (!string.IsNullOrEmpty(levelToLoad))
        {
            SceneManager.LoadScene(levelToLoad);
        }
    }
}
