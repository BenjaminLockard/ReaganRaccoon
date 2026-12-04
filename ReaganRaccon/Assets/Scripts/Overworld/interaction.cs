using UnityEngine;
using System.Collections;
using UnityEngine.Audio;
using UnityEngine.InputSystem;

public class interaction : MonoBehaviour

{
    public ReaganControls playerControls;
    public LoadNext loadNext;
    private bool canInteract = false;
    private bool isCollidingWithObject;
    public string SceneName;
    public string type;
    public GameObject removed;
    private float transitionTime = 0.86f; 
    public Animator transition;
    public Animator stopMoving;
    private bool hasInteracted = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public AudioClip minigameSound;
    public AudioSource audioSource;
    
    void Start()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
        loadNext = GetComponent<LoadNext>();
    }

    void OnTriggerStay2D(Collider2D other){
            if(other.gameObject.CompareTag("Reagan")){
                canInteract = true;
                //Debug.Log("Can Interact");
            }
            else{
                canInteract = false;
            }
    }
    
    void OnTriggerExit2D(Collider2D other){
        if(other.gameObject.CompareTag("Reagan")){
            canInteract = false;
            //Debug.Log("Can't Interact");
        }
    }
    
    
    void OnInteract(InputValue value){
        if(canInteract && !hasInteracted){
            //pause
            //Debug.Log("Loading Game");
            //IFRAME BUGFIX
            Debug.Log("IM INTERACTING I'M INTERACTING");
            hasInteracted = true;
            audioSource.PlayOneShot(minigameSound, 0.8f);
            transition.SetTrigger("tvSwitchScenes");
            playerControls.resetIFrame();
            StartCoroutine(buffer());
            
           
            
        }
    }

    private IEnumerator buffer()
    {
        yield return new WaitForSeconds(2f);
        loadNext.switchScene(type, SceneName);
         yield return new WaitForSeconds(0.5f);
         transition.SetTrigger("tvSwitchScenes");
         
    }


}
