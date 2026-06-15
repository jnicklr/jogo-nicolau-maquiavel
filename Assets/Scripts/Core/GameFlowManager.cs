using UnityEngine;
using UnityEngine.SceneManagement;
using ThePrince.Cameras;
using ThePrince.Player;
using ThePrince.UI;

namespace ThePrince.Core
{
    /// <summary>
    /// Meta-fluxo do jogo, acima do DayFlowController: tela inicial → campanha →
    /// final → créditos → recarrega a cena (que volta ao menu). O DayFlowController
    /// continua dono exclusivo do loop de dias.
    /// </summary>
    public class GameFlowManager : MonoBehaviour
    {
        public enum MetaState
        {
            MainMenu,
            Playing,
            Credits
        }

        [Header("Systems")]
        public DayFlowController dayFlow;
        public CameraDirector cameraDirector;
        public PlayerController player;

        [Header("UI")]
        public MainMenuUI mainMenu;
        public CreditsUI creditsUI;
        public ScreenFaderUI screenFader;

        public MetaState State { get; private set; }

        private void Start()
        {
            dayFlow.CampaignEnded += HandleCampaignEnded;
            ShowMainMenu();
        }

        private void OnDestroy()
        {
            if (dayFlow != null)
            {
                dayFlow.CampaignEnded -= HandleCampaignEnded;
            }
        }

        private void ShowMainMenu()
        {
            State = MetaState.MainMenu;
            player.SetControlEnabled(false);
            cameraDirector.SnapTo(cameraDirector.menuViewAnchor);
            screenFader.SetBlack(true);
            mainMenu.Show(StartGame);
            screenFader.FadeIn(1.0f);
        }

        public void StartGame()
        {
            if (State != MetaState.MainMenu)
            {
                return;
            }

            State = MetaState.Playing;
            screenFader.FadeOut(0.9f, () =>
            {
                mainMenu.Hide();
                dayFlow.BeginCampaign();
                screenFader.FadeIn(1.2f);
            });
        }

        private void HandleCampaignEnded()
        {
            State = MetaState.Credits;
            creditsUI.Show(ReturnToMenu);
        }

        private void ReturnToMenu()
        {
            // Recarregar a cena zera todo o estado; o menu é o estado inicial.
            screenFader.FadeOut(0.8f, () =>
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex));
        }
    }
}
