using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Card
{
    public class CardInventoryUI : MonoBehaviour
    {
        public int selectedIndex = 0;

        [Header("References")]
        [SerializeField] private CardView cardView;
        [SerializeField] private Canvas canvas;

        [Header("Settings")]
        [SerializeField] private float interval = 250f;

        private readonly List<GameObject> cardListCache = new();

        private const float SelectedScale = 1.5f;
        [SerializeField]private float AnimationSpeed = 0.3f;
        private const float RotationFactor = 0.05f;
        private const float ScrollThreshold = 1f;

        private void Update()
        {
            UpdateCardPositions();
            HandleScrollInput();
        }

        public void UpdateUI(List<CardData> cardList)
        {
            ClearCards();

            selectedIndex = 0;

            for (int i = 0; i < cardList.Count; i++)
            {
                CardView view = Instantiate(cardView, canvas.transform);
                view.SetView(cardList[i]);

                cardListCache.Add(view.gameObject);
            }

            UpdateCardPositions();
        }

        private void ClearCards()
        {
            foreach (GameObject card in cardListCache)
            {
                Destroy(card);
            }

            cardListCache.Clear();
        }

        private void UpdateCardPositions()
        {
            for (int i = 0; i < cardListCache.Count; i++)
            {
                RectTransform rect = cardListCache[i].GetComponent<RectTransform>();

                float targetX = (i - selectedIndex) * (interval * (i - selectedIndex * 0.1f));

                // Position
                float newX = Mathf.Lerp(
                    rect.anchoredPosition.x,
                    targetX,
                    AnimationSpeed
                );

                rect.anchoredPosition = new Vector2(
                    newX,
                    -(interval * 1.25f)
                );

                // Rotation
                rect.rotation = Quaternion.Euler(
                    0f,
                    0f,
                    -newX * RotationFactor
                );

                // Scale
                float targetScale = selectedIndex == i ? SelectedScale : 1f;

                float scale = Mathf.Lerp(
                    rect.localScale.x,
                    targetScale,
                    AnimationSpeed
                );

                rect.localScale = Vector3.one * scale;
            }
        }

        private void HandleScrollInput()
        {
            if (Mouse.current == null || cardListCache.Count == 0)
                return;

            float scrollValue = Mouse.current.scroll.ReadValue().y;

            if (Mathf.Abs(scrollValue) < ScrollThreshold)
                return;

            if (scrollValue > 0f)
            {
                selectedIndex = Mathf.Min(
                    selectedIndex + 1,
                    cardListCache.Count - 1
                );
            }
            else
            {
                selectedIndex = Mathf.Max(
                    selectedIndex - 1,
                    0
                );
            }

            Debug.Log(selectedIndex);
        }
    }
}
