using UnityEngine;
using Unity.VisualScripting;

public class HeroNiqab : MonoBehaviour
{
    [SerializeField] private Collider2D thiefTrigger;
    [SerializeField] private GameObject woman;
    [SerializeField] private GameObject scoreGraph;

    public bool HasNiqab { get; private set; }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Trigger touched: " + other.name);

        if (other == thiefTrigger && !HasNiqab)
        {
            HasNiqab = true;

            CustomEvent.Trigger(woman, "NiqabRecovered");
            CustomEvent.Trigger(scoreGraph, "NiqabRecovered");

            Debug.Log("Niqab recovered!");
        }
    }
}