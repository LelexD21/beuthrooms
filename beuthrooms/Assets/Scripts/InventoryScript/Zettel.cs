using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Zettel : MonoBehaviour
{
    public GameObject panel; 
    public GameObject text; 
    private QuestManager QuestManager;

    void Start()
    {
        QuestManager = FindObjectOfType<QuestManager>();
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
                        if( 2 == QuestManager.getlastZettelId())
                        {
                            textMeshPro.text = "Das scheint der letzte Zettel zu sein, ein Schlüssel ist beigelegt. Nutze ihn und flieh!";
                        }
                        else
                        {
                            textMeshPro.text = "Hier passieren schreckliche Dinge! Wer das liest, muss sich in Acht nehmen. Hier lauert ein Monster. Es ist schlimm, sehr schlimm… ich weiß nicht, wie das alles passieren konnte, auf einmal ist alles aus der Kontrolle geraten. Wer auch immer diesen Zettel liest, ich werde nicht mehr da sein, aber damit dir nicht das gleiche passiert, hier sind überall Zettel verteilt. Suche sie... sie könnten dir neue Wege öffnen.";
                        }
                        panel.SetActive(true);
                        break;
                    case 3: //Zettel2
                      if(3 == QuestManager.getlastZettelId())
                        {
                            textMeshPro.text = " Das scheint der letzte Zettel zu sein, ein Schlüssel ist beigelegt. Nutze ihn und flieh! ";;
                        }
                        else
                        {
                            textMeshPro.text = "Ich hoffe ich vergesse mich nicht, dennoch schreibe ich, falls was passiert diese Notiz. Falls wer anders diesen Zettel findet, bitte…du musst noch die anderen Zettel finden. ALLE Zettel sind wichtige Siegel, die eine Tür öffnen werden. Es scheint, als sei es das Treppenhaus, aber welches der beiden führt raus?";;
                        }
                        panel.SetActive(true);
                        break;
                    case 4: //Zettel3
                        if(4 == QuestManager.getlastZettelId())
                        {
                            textMeshPro.text = " Das scheint der letzte Zettel zu sein, ein Schlüssel ist beigelegt. Nutze ihn und flieh! ";;
                        }
                        else
                        {
                            textMeshPro.text = "Irgendwas stimmt mit diesem Monster nicht. Ist das ein Professor? Scheint wie ein alter Mathe-Professor auszusehen..mhhh. Ich hab übrigens gemerkt, dass ich R und Q als Shortcut nutzen kann :)";
                        }
                        panel.SetActive(true);
                        break;
                    case 5: //Zettel4
                        if(5 == QuestManager.getlastZettelId())
                        {
                            textMeshPro.text = " Das scheint der letzte Zettel zu sein, ein Schlüssel ist beigelegt. Nutze ihn und flieh!";;
                        }
                        else
                        {
                            textMeshPro.text = "Aufgrund der Notizen weiß ich, dass andere vor mir hier waren und die Zettel gesammelt haben, aber warum hängen sie dann wieder an den Wänden? Wer oder was hat sie wieder aufgehängt?";
                        }
                        panel.SetActive(true);
                        break; 
                    case 6: //Zettel5
                      if(6 == QuestManager.getlastZettelId())
                        {
                            textMeshPro.text = " Das scheint der letzte Zettel zu sein, ein Schlüssel ist beigelegt. Nutze ihn und flieh! ";;
                        }
                        else
                        {
                            textMeshPro.text = "Dieser Ort hat mehrere Ebenen. Wie viele, keine Ahnung. Aber irgendwie muss immer ein Siegel gebrochen werden. Was kommt denn als nächstes? Totems? Was ein Schwachsinn. Niemand wird hier jemals wieder lebend rauskommen. Niemand! Weder du noch die anderen. Alle sind verlorene Seelen. Alle...verloren...";
                        }
                        panel.SetActive(true);
                        break;
                    case 7: //Zettel6
                      if(7 == QuestManager.getlastZettelId())
                        {
                            textMeshPro.text = " Das scheint der letzte Zettel zu sein, ein Schlüssel ist beigelegt. Nutze ihn und flieh!";;
                        }
                        else
                        {
                            textMeshPro.text = "Kann ich auf diese Zettel drauf schreiben? Anscheinend schon :o Joa hallo der mir unbekannte Typ, der jetzt die Zettel einsammeln muss. Viel Spaß oder so, ich habs wohl nicht geschafft, wenn du das lesen solltest. Ehrlich gesagt, ich habe keine Ahnung, was ich sonst draufschreiben soll. Wenn das hier wirklich meine letzte Nachricht sein soll dann hier: WHY ARE YOU RUNNING? WHY ARE YOU RUNNING??? xD";
                        }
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