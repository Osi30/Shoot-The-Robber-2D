using UnityEngine;

public class UIController : MonoBehaviour
{
    
    public void Play(int sceneId)
    {
        Time.timeScale = 1f;
        AudioManager.Instance.PlaySFX("ButtonPress");
        SceneController.Instance.LoadSceneWithAnimation(sceneId);
        AudioManager.Instance.PlayMusic("Scene" + sceneId);
    }


    public void Home(int sceneId)
    {
        AudioManager.Instance.PlaySFX("ButtonPress");
        SceneController.Instance.LoadSceneWithNoAnimation(sceneId);
        Time.timeScale = 1.0f;
    }

    public void Revive()
    {
        AdsManager.Instance.rewardedAds.ShowRewardedAd();
    }

}
