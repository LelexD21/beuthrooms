using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TutorialControls : MonoBehaviour
{
    public TextMeshProUGUI textComponet;
    public TextMeshProUGUI speaker;
    public string[] lines;
    public string[] speakerNames;
    public float textSpeed;

    private int lineIndex;
    private int speakerIndex;

    // Start is called before the first frame update
    void Start()
    {
        textComponet.text = string.Empty;
        speaker.text = string.Empty;
        StartTutorialText();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            if (textComponet.text == lines[lineIndex])
            {
                NextLine();
            }
            else
            {
                StopAllCoroutines();
                textComponet.text = lines[lineIndex];
            }
        }
    }

    void StartTutorialText() 
    {
        lineIndex = 0;
        speakerIndex = 0;
        StartCoroutine(TypeLine());
        StartCoroutine(TypeSpeaker());
    }

    IEnumerator TypeLine()
    {
        foreach (char c in lines[lineIndex].ToCharArray())
        {
            textComponet.text +=c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    string TypeSpeaker()
    {
        return speaker.text += speakerNames[speakerIndex];
    }

    void NextLine()
    {
        if (lineIndex < lines.Length - 1)
        {
            lineIndex++;
            textComponet.text = string.Empty;
            StartCoroutine(TypeLine());
            if (lineIndex == 2)
            {
                speakerIndex++;
                speaker.text = string.Empty;
                StartCoroutine(TypeSpeaker());
            }
            else if (lineIndex > 2)
            {
                speaker.text = string.Empty;
                StartCoroutine(TypeSpeaker());
            }
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
