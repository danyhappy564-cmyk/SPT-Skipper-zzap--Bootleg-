using System;
using EFT.Quests;
using EFT.UI;
using HarmonyLib;
using UnityEngine;

namespace Terkoiz.Skipper
{
    using Object = UnityEngine.Object;

    // SPT 5.0: Harmony patches must go through ModulePatch (mods that patch with [HarmonyPatch]/PatchAll get disabled, SPT0014)
    internal class QuestObjectiveViewPatch : ModulePatch
    {
        internal static GameObject LastSeenObjectivesBlock;

        protected override System.Reflection.MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(QuestObjectiveView), nameof(QuestObjectiveView.Show));

        [PatchPostfix]
        private static void Postfix(QuestController questController, Condition condition, Quest quest, QuestObjectiveView __instance)
        {
            try
            {
                AddButton(questController, condition, quest, __instance);
            }
            catch (Exception error)
            {
                SkipperPlugin.Logger.LogError($"Could not add the SKIP button: {error}");
            }
        }

        private static void AddButton(QuestController questController, Condition condition, Quest quest, QuestObjectiveView view)
        {
            if (!SkipperPlugin.ModEnabled.Value)
                return;

            // The handover button is usually only missing in the non-trader task view screens, where we don't want to allow skipping either way
            var handoverButton = view._handoverButton;
            if (handoverButton == null)
                return;

            LastSeenObjectivesBlock = view.transform.parent.gameObject;

            // A view shown again keeps its children, so drop the button made for the objective it showed before.
            var parent = handoverButton.transform.parent;
            for (var i = parent.childCount - 1; i >= 0; i--)
            {
                var old = parent.GetChild(i).gameObject;
                if (old.name != SkipperPlugin.SkipButtonName) continue;

                old.SetActive(false);
                Object.Destroy(old);
            }

            var skipButton = Object.Instantiate(handoverButton, parent);

            skipButton.SetRawText("SKIP", 22);
            skipButton.gameObject.name = SkipperPlugin.SkipButtonName;
            skipButton.gameObject.GetComponent<UnityEngine.UI.LayoutElement>().minWidth = 100f;
            skipButton.gameObject.SetActive(SkipperPlugin.AlwaysDisplay.Value && !quest.IsConditionDone(condition));

            skipButton.OnClick.RemoveAllListeners();
            skipButton.OnClick.AddListener((Action)(() => BeginSkip(skipButton, questController, quest, condition)));
        }


        /// <summary>
        /// Asks the server what this skip costs, then puts that number in front of the
        /// player before anything is taken.
        ///
        /// The quote is a separate round trip from the charge on purpose: the
        /// confirmation window has to name a price, and pricing it locally would mean
        /// duplicating the reward maths the server already does - and being wrong about
        /// it the moment the two drift apart.
        /// </summary>
        private static void BeginSkip(DefaultUIButton skipButton, QuestController questController, Quest quest, Condition condition)
        {
            if (SkipperPlugin.FreeSkip.Value)
            {
                Confirm(
                    "이 퀘스트 목표를 즉시 완료 처리할까요?",
                    () => DoSkip(skipButton, questController, quest, condition));

                return;
            }

            var quote = SkipperApi.Quote(quest.Id);

            if (quote == null)
            {
                // Failing open would make every skip silently free, which is worse than
                // saying what is wrong.
                Notify(
                    "Skipper가 서버 모드에 연결하지 못해 비용을 청구할 수 없습니다.\n\n"
                    + "terkoiz-skipper-server.dll을 SPT_Runtime\\user\\mods\\Terkoiz.Skipper 에 넣거나, "
                    + "F12에서 '무료로 스킵'을 켜세요.");

                return;
            }

            if (!quote.Ok)
            {
                Notify(quote.Message);

                return;
            }

            Confirm(
                "이 퀘스트 목표를 즉시 완료 처리할까요?\n\n"
                + $"비용 {quote.Charged:N0} {quote.Symbol}  ·  보유 {quote.Balance:N0} {quote.Symbol}",
                () =>
                {
                    // Nothing left to skip (handed in while the window sat open): do not charge for it.
                    if (quest.IsConditionDone(condition))
                    {
                        if (skipButton != null) skipButton.gameObject.SetActive(false);

                        return;
                    }

                    // Priced again at the moment of payment rather than trusting the
                    // quote: the player may have spent the money in another window
                    // while the confirmation sat open.
                    var charge = SkipperApi.Charge(quest.Id);

                    if (charge == null)
                    {
                        Notify(
                            "Skipper가 서버 모드와의 연결을 잃었습니다. 비용도 청구되지 않았고 스킵도 되지 않았습니다.");

                        return;
                    }

                    if (!charge.Ok)
                    {
                        Notify(charge.Message);

                        return;
                    }

                    SkipperPlugin.Logger.LogInfo($"Skip charged: {charge.Message}");

                    // The money has moved in the profile; this is what makes the
                    // running game notice.
                    ProfileSync.Request();

                    DoSkip(skipButton, questController, quest, condition);
                });
        }


        /// <summary>A one-button message.</summary>
        private static void Notify(string description) => Show(description, () => { }, "Skipper");

        private static void Confirm(string description, Action onAccept) => Show(description, onAccept, "확인");

        private static void Show(string description, Action onAccept, string caption) =>
            ItemUiContext.Instance.ShowMessageWindow(
                description,
                acceptAction: (Action)(() =>
                {
                    // An exception must not escape into the game's button handler.
                    try { onAccept(); }
                    catch (Exception error) { SkipperPlugin.Logger.LogError($"Skip failed: {error}"); }
                }),
                cancelAction: (Action)(() => { }),
                caption: caption);

        /// <summary>
        /// The original skip, unchanged. Kept separate so the paid and free paths run
        /// exactly the same completion code.
        /// </summary>
        private static void DoSkip(DefaultUIButton skipButton, QuestController questController, Quest quest, Condition condition)
        {
            if (!quest.IsConditionDone(condition))
            {
                var goal = (double)condition.value;

                SkipperPlugin.Logger.LogDebug($"Setting condition {condition.id} value to {goal}");

                // This line will force any condition checker to pass, as the 'condition.value' field contains the "goal" of any quest condition
                quest.ProgressCheckers[condition].SetCurrentValueGetter((Func<ConditionProgressChecker, double>)(_ => goal));

                questController.ConditionsConnectorsManager.SetConditionCurrentValue(questController.Profile, quest, condition, goal, true);
            }

            // Completing the objective can rebuild the list, and the button with it.
            if (skipButton != null) skipButton.gameObject.SetActive(false);
        }
    }
}
