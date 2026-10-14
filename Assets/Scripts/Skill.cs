using UnityEngine;

public class Skill : MonoBehaviour
{
    public GameObject[] Connections;
    public string skillName;
    public string skillDescription;
    public SkillTreeInteractions tree;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TurnOnNeighbours()
    {
        foreach(GameObject obj in Connections)
        {
            obj.gameObject.SetActive(true);
        }
    }
}
