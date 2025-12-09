using UnityEngine;

public class SubmitScoreButton : MonoBehaviour
{
    public void OnSubmitScoreButtonClick()
    {
        ScoreManager.Instance.SubmitScore();
    }
}
