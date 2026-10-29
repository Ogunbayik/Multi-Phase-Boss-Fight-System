using UnityEngine;

namespace CharacterKit.Boss
{
    // Boss'un kararlarını ekranda canlı gösterir. Sadece geliştirme ve demo için.
    [RequireComponent(typeof(BossBase))]
    public class BossDebugOverlay : MonoBehaviour
    {
        [SerializeField] private Vector2 _position = new Vector2(20f, 20f);

        private BossBase _boss;
        private BossPhaseController _phases;

        private void Awake()
        {
            _boss = GetComponent<BossBase>();
            _phases = GetComponent<BossPhaseController>();
        }

        private void OnGUI()
        {
            if (_boss.Brain == null) return;

            var evaluations = _boss.Brain.Evaluations;
            const float width = 400f;
            const float rowHeight = 22f;
            float height = 36f + evaluations.Count * rowHeight;

            GUI.color = new Color(0f, 0f, 0f, 0.6f);
            GUI.DrawTexture(new Rect(_position.x, _position.y, width, height), Texture2D.whiteTexture);
            GUI.color = Color.white;

            string state = _boss.StateMachine.CurrentState != null ? _boss.StateMachine.CurrentState.GetType().Name : "-";
            GUI.Label(new Rect(_position.x + 8f, _position.y + 4f, width - 16f, 20f),
                $"{state}   distance: {_boss.DistanceToTarget:0.0}");

            string phase = _phases != null ? (_phases.PhaseIndex + 1).ToString() : "-";
            GUI.Label(new Rect(_position.x + 8f, _position.y + 4f, width - 16f, 20f),
                $"{state}   distance: {_boss.DistanceToTarget:0.0}   phase: {phase}");

            for (int i = 0; i < evaluations.Count; i++)
            {
                AttackEvaluation evaluation = evaluations[i];
                float y = _position.y + 30f + i * rowHeight;
                string marker = evaluation.Name == _boss.Brain.LastChosenName ? ">" : " ";

                GUI.Label(new Rect(_position.x + 8f, y, 90f, 20f), $"{marker} {evaluation.Name}");

                GUI.color = new Color(1f, 1f, 1f, 0.2f);
                GUI.DrawTexture(new Rect(_position.x + 100f, y + 5f, 130f, 10f), Texture2D.whiteTexture);

                GUI.color = evaluation.IsUsable ? Color.green : Color.gray;
                GUI.DrawTexture(new Rect(_position.x + 100f, y + 5f, 130f * Mathf.Clamp01(evaluation.Score), 10f), Texture2D.whiteTexture);
                GUI.color = Color.white;

                string suffix = evaluation.IsUsable ? string.Empty : " cooldown";
                GUI.Label(new Rect(_position.x + 238f, y, 90f, 20f), $"{evaluation.Score:0.00}{suffix}");
            }
        }
    }
}