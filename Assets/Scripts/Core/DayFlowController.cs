using System;
using System.Collections;
using UnityEngine;
using ThePrince.Cameras;
using ThePrince.Decisions;
using ThePrince.Dialogue;
using ThePrince.Endings;
using ThePrince.Events;
using ThePrince.Interaction;
using ThePrince.Kingdom;
using ThePrince.NPC;
using ThePrince.Player;
using ThePrince.UI;

namespace ThePrince.Core
{
    /// <summary>
    /// Orquestra a campanha: dias → audiências (NPC entra, jogador interage,
    /// diálogo, escolha, consequência, NPC sai) → dormir → resumo do dia →
    /// próximo dia ou final (derrota/campanha).
    /// </summary>
    public class DayFlowController : MonoBehaviour
    {
        public enum FlowState
        {
            CinematicEntering,
            CinematicAwaitClick,
            NpcEntering,
            AwaitApproach,
            Audience,
            Exploration,
            Summary,
            Ending
        }

        [Header("Systems")]
        public KingdomStateManager kingdomState;
        public DialogueManager dialogueManager;
        public DecisionManager decisionManager;
        public CameraDirector cameraDirector;
        public DayLedger dayLedger;
        public NpcSpawner npcSpawner;

        [Header("Player")]
        public PlayerController player;

        [Header("Interactables")]
        public BedInteractable bed;
        public PlanningBoardInteractable planningBoard;

        [Header("UI")]
        public NotificationUI notificationUI;
        public ConsequenceUI consequenceUI;
        public DayBannerUI dayBanner;
        public DaySummaryUI daySummary;
        public EndingUI endingUI;
        public CrosshairUI crosshair;
        public ScreenFaderUI screenFader;
        public KingdomStatusButtonUI statusButton;

        [Header("Data")]
        public CampaignDefinitionSO campaign;

        [Header("Spawn Points")]
        public Transform day1PlayerSpawn;
        public Transform throneWakeSpawn;

        [Header("Cinematics")]
        public float introDollyDuration = 6f;
        public float wakeFadeInDuration = 1.4f;
        public float wakeHoldDuration = 1.6f;

        public FlowState State { get; private set; }

        /// <summary>Disparado quando o jogador confirma a tela de final (vai para os créditos).</summary>
        public event Action CampaignEnded;

        private int _dayIndex;
        private int _audienceIndex;
        private AudienceNpc _currentNpc;
        private Interactable _currentNpcInteractable;
        private EventDefinitionSO _currentEvent;
        private bool _controlsTutorialShown;

        private const string CinematicClickPrompt = "Clique no mensageiro para conversar";
        private const string ControlsTutorial = "Use WASD para andar e o mouse para olhar. Mire e pressione E para interagir.";
        private const string DayOverPrompt = "O dia terminou. Vá ao seu quarto e descanse.";

        private void Start()
        {
            bed.SleepAllowed = false;
            bed.SleepRequested += OnSleepRequested;
            bed.SleepBlocked += message => notificationUI.Show(message, 4f);
        }

        /// <summary>Inicia a campanha do zero. Chamado pelo GameFlowManager ao sair do menu.</summary>
        public void BeginCampaign()
        {
            StartDay(0);
        }

        private void OnDestroy()
        {
            if (bed != null)
            {
                bed.SleepRequested -= OnSleepRequested;
            }
        }

        private void Update()
        {
            // Clique no mensageiro durante a intro cinematográfica do dia 1.
            if (State == FlowState.CinematicAwaitClick && Input.GetMouseButtonDown(0))
            {
                Ray ray = cameraDirector.gameCamera.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit, 100f) &&
                    hit.collider.GetComponentInParent<AudienceNpc>() == _currentNpc)
                {
                    BeginAudience();
                }
            }
        }

        // ------------------------------------------------------------------
        // Dias
        // ------------------------------------------------------------------

        private void StartDay(int dayIndex)
        {
            _dayIndex = dayIndex;
            _audienceIndex = 0;
            dayLedger.ResetDay();
            bed.SleepAllowed = false;
            planningBoard.SetOpen(false);

            DayDefinitionSO day = campaign.days[dayIndex];
            dayBanner.ShowBanner($"Dia {day.dayNumber} — {day.dayTitle}");
            if (!string.IsNullOrEmpty(day.introNotification))
            {
                notificationUI.Show(day.introNotification, 6f);
            }

            bool cinematic = dayIndex == 0;
            if (cinematic)
            {
                // Intro do jogo: dolly lento da porta principal até um plano frontal
                // e imponente do trono; a mensageira entra durante o movimento.
                player.TeleportTo(day1PlayerSpawn.position, day1PlayerSpawn.eulerAngles.y);
                SetExplorationEnabled(false);
                cameraDirector.PlayDolly(cameraDirector.introDollyStartAnchor,
                    cameraDirector.introDollyEndAnchor, introDollyDuration,
                    () => cameraDirector.TransitionToAnchor(cameraDirector.wideIntroAnchor, null));
                SpawnNextAudience(true);
            }
            else
            {
                // O príncipe descansou e retorna ao salão: acorda de frente para o
                // trono, com a mesma composição frontal da abertura.
                StartCoroutine(WakeRoutine());
            }
        }

        private IEnumerator WakeRoutine()
        {
            screenFader.SetBlack(true);
            SetExplorationEnabled(false);
            player.TeleportTo(throneWakeSpawn.position, throneWakeSpawn.eulerAngles.y);
            cameraDirector.SnapTo(cameraDirector.introDollyEndAnchor);

            bool fadeDone = false;
            screenFader.FadeIn(wakeFadeInDuration, () => fadeDone = true);
            while (!fadeDone)
            {
                yield return null;
            }

            yield return new WaitForSeconds(wakeHoldDuration);

            bool transitionDone = false;
            cameraDirector.TransitionToPlayer(() => transitionDone = true);
            while (!transitionDone)
            {
                yield return null;
            }

            SetExplorationEnabled(true);
            SpawnNextAudience(false);
        }

        // ------------------------------------------------------------------
        // Audiências
        // ------------------------------------------------------------------

        private void SpawnNextAudience(bool cinematic)
        {
            DayDefinitionSO day = campaign.days[_dayIndex];
            if (_audienceIndex >= day.audiences.Length)
            {
                OnDayAudiencesComplete();
                return;
            }

            _currentEvent = day.audiences[_audienceIndex].Resolve(kingdomState);
            if (_currentEvent == null)
            {
                _audienceIndex++;
                SpawnNextAudience(cinematic);
                return;
            }

            _currentNpc = npcSpawner.Spawn(_currentEvent.speaker);
            _currentNpcInteractable = _currentNpc.GetComponent<Interactable>();
            _currentNpcInteractable.Interacted += OnNpcInteracted;
            _currentNpc.Arrived += () => OnNpcArrived(cinematic);
            _currentNpc.Enter(npcSpawner.GetEntryPath(), npcSpawner.faceTarget);

            State = cinematic ? FlowState.CinematicEntering : FlowState.NpcEntering;
        }

        private void OnNpcArrived(bool cinematic)
        {
            if (cinematic)
            {
                State = FlowState.CinematicAwaitClick;
                notificationUI.Show(CinematicClickPrompt);
            }
            else
            {
                State = FlowState.AwaitApproach;
                _currentNpcInteractable.CanInteract = true;
                string speakerName = _currentEvent.speaker != null ? _currentEvent.speaker.displayName : "Alguém";
                notificationUI.Show($"{speakerName} aguarda sua audiência no salão do trono.", 6f);
            }
        }

        private void OnNpcInteracted(Interactable interactable)
        {
            if (State != FlowState.AwaitApproach)
            {
                return;
            }

            BeginAudience();
        }

        private void BeginAudience()
        {
            State = FlowState.Audience;
            notificationUI.Hide();
            _currentNpcInteractable.CanInteract = false;
            SetExplorationEnabled(false);
            planningBoard.SetOpen(false);

            cameraDirector.TransitionToAnchor(cameraDirector.messengerFrontAnchor, () => RunEvent(_currentEvent));
        }

        private void RunEvent(EventDefinitionSO eventDefinition)
        {
            _currentEvent = eventDefinition;
            dialogueManager.PlaySequence(eventDefinition.introLines, () =>
                decisionManager.Present(eventDefinition, OnChoiceResolved));
        }

        private void OnChoiceResolved(ChoiceResult result)
        {
            if (result == null)
            {
                EndAudience();
                return;
            }

            consequenceUI.Show(result.Choice.consequenceText, result.Choice.effects, () =>
            {
                EndingDefinitionSO immediateDefeat =
                    EndingEvaluator.CheckImmediateDefeat(kingdomState, campaign.endings);
                if (immediateDefeat != null)
                {
                    ShowEnding(immediateDefeat);
                    return;
                }

                if (result.NextEvent != null)
                {
                    RunEvent(result.NextEvent);
                    return;
                }

                EndAudience();
            });
        }

        private void EndAudience()
        {
            _audienceIndex++;

            if (_currentNpcInteractable != null)
            {
                _currentNpcInteractable.CanInteract = false;
                _currentNpcInteractable.Interacted -= OnNpcInteracted;
            }

            if (_currentNpc != null)
            {
                _currentNpc.Leave(npcSpawner.GetExitPath());
            }

            cameraDirector.TransitionToPlayer(() =>
            {
                SetExplorationEnabled(true);
                State = FlowState.Exploration;

                if (!_controlsTutorialShown)
                {
                    _controlsTutorialShown = true;
                    notificationUI.Show(ControlsTutorial, 8f);
                }

                SpawnNextAudience(false);
            });
        }

        private void OnDayAudiencesComplete()
        {
            State = FlowState.Exploration;
            bed.SleepAllowed = true;
            notificationUI.Show(DayOverPrompt, 8f);
        }

        // ------------------------------------------------------------------
        // Sono, resumo e finais
        // ------------------------------------------------------------------

        private void OnSleepRequested()
        {
            if (State != FlowState.Exploration)
            {
                return;
            }

            State = FlowState.Summary;
            bed.SleepAllowed = false;
            SetExplorationEnabled(false);
            planningBoard.SetOpen(false);
            notificationUI.Hide();

            // A noite cai: a tela escurece e o resumo do dia surge sobre o preto.
            DayDefinitionSO day = campaign.days[_dayIndex];
            screenFader.FadeOut(1.2f, () =>
            {
                daySummary.Show(day.dayNumber, day.dayTitle, dayLedger.Consequences, dayLedger.NetDeltas, OnSummaryContinue);
                screenFader.FadeIn(0.5f);
            });
        }

        private void OnSummaryContinue()
        {
            EndingDefinitionSO defeat = EndingEvaluator.CheckCheckpointDefeat(kingdomState, campaign.endings);
            if (defeat != null)
            {
                ShowEnding(defeat);
                return;
            }

            if (_dayIndex + 1 >= campaign.days.Length)
            {
                ShowEnding(EndingEvaluator.EvaluateCampaignEnding(kingdomState, campaign.endings));
                return;
            }

            StartDay(_dayIndex + 1);
        }

        private void ShowEnding(EndingDefinitionSO ending)
        {
            State = FlowState.Ending;
            SetExplorationEnabled(false);
            planningBoard.SetOpen(false);
            notificationUI.Hide();
            endingUI.Show(ending, kingdomState, () => CampaignEnded?.Invoke());
        }

        // ------------------------------------------------------------------

        private void SetExplorationEnabled(bool enabled)
        {
            player.SetControlEnabled(enabled);
            crosshair.SetVisible(enabled);
            if (statusButton != null)
            {
                statusButton.SetVisible(enabled);
            }
        }
    }
}
