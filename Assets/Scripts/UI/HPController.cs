using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HPController : MonoBehaviour
{
    [SerializeField] Image fillAmount;
    public void SetData(float hp)
    {
        fillAmount.fillAmount = hp;
    }
}
