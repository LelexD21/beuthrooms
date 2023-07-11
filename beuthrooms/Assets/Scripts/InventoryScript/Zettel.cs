using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Zettel : MonoBehaviour
{
    public GameObject panel; 
    public GameObject text; 

    void Start()
    {
        
    }
    void Update()
    {
    }
    public void ShowPanel(int itemID)
    {
        TextMeshProUGUI textMeshPro = text.GetComponent<TextMeshProUGUI>();
        switch(itemID)
                {
                    case 2: //Zettel1
                        textMeshPro.text = "Hallo ich bin Zettel EINS";
                        panel.SetActive(true);
                        break;
                    case 3: //Zettel2
                        textMeshPro.text = "Ich hoffe ich vergesse mich nicht, dennoch schreibe ich, falls was passiert diese Notiz. Falls wer anders diesen Zettel findet, bitte…du musst noch die anderen Zettel finden."
                                            + "ALLE Zettel sind wichtige Siegel, die alle zu einem Hauptsiegel gehören. Du musst es zerstören, um zu entkommen. Vielleicht hast du das Hauptsiegel schon gefunden, vielleicht aber auch nicht."
                                            +  "Wie viele Zettel dir noch fehlen wirst du sehen, wenn ein Licht ausgeht.";
                        panel.SetActive(true);
                        break;
                    case 4: //Zettel3
                        textMeshPro.text = "Irgendwas stimmt mit diesem Monster nicht. Es scheint diese Zettel zu verteidigen. Und es wird immer aggressiver, je mehr ich davon sammele…";
                        panel.SetActive(true);
                        break;
                    case 5: //Zettel4
                        textMeshPro.text = " Aufgrund der Notizen weiß ich, dass andere vor mir hier waren und die Zettel gesammelt haben, aber warum hängen sie dann wieder an den Wänden? Wer oder was hat sie wieder aufgehängt?";
                        panel.SetActive(true);
                        break; 
                    case 6: //Zettel5
                        textMeshPro.text = " Dieser Ort hat mehrere Ebenen. Wie viele, keine Ahnung. Aber irgendwie muss immer ein Siegel gebrochen werden. Was kommt denn als nächstes? Totems? Was ein Schwachsinn. Niemand wird hier jemals wieder lebend rauskommen. Niemand! Weder du noch die anderen. Alle sind verlorene Seelen. Alle...verloren...";
                        panel.SetActive(true);
                        break;
                    case 7: //Zettel6
                        textMeshPro.text = "Kann ich auf diese Zettel drauf schreiben? Anscheinend schon :o Joa hallo der mir unbekannte Typ, der jetzt die Zettel einsammeln muss. Viel Spaß oder so, ich habs wohl nicht geschafft, wenn du das lesen solltest. Ehrlich gesagt, ich habe keine Ahnung, was ich sonst draufschreiben soll. Wenn das hier wirklich meine letzte Nachricht sein soll dann hier: WHY ARE YOU RUNNING? WHY ARE YOU RUNNING??? xD";
                        panel.SetActive(true);
                        break;    
                    default:
                            break;
                }
    }
    public void HidePanel()
    {
        panel.SetActive(false);
    }
}
