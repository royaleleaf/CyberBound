using UnityEngine;

public class SimpleDialogue : MonoBehaviour
{
    private bool completed = false;

    public void Interact()
    {
        if (completed)
        {
            Debug.Log("🧙 Python Wizard: You have already mastered this trial.");
            return;
        }

        Debug.Log("==================================");
        Debug.Log("🧙 PYTHON WIZARD CHALLENGE");
        Debug.Log("==================================");

        Debug.Log("Q1:");
        Debug.Log("x = 5");
        Debug.Log("print(x)");
        Debug.Log("A) 5   B) x   C) Error");

        Debug.Log("→ Answer: A (5)");

        Debug.Log("----------------------------------");

        Debug.Log("Q2:");
        Debug.Log("name = 'Cyber'");
        Debug.Log("print(name)");
        Debug.Log("A) Cyber   B) name   C) Error");

        Debug.Log("→ Answer: A (Cyber)");

        Debug.Log("----------------------------------");

        Debug.Log("Q3:");
        Debug.Log("if 3 > 1:");
        Debug.Log("    print('Yes')");
        Debug.Log("A) Yes   B) No   C) Error");

        Debug.Log("→ Answer: A (Yes)");

        Debug.Log("==================================");
        Debug.Log("✔ CHALLENGE COMPLETE");
        Debug.Log("🔑 PYTHON ACCESS KEY ACQUIRED (GREEN)");
        Debug.Log("==================================");

        completed = true;
    }
}