using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Runtime.InteropServices;

public class WordsManager : MonoBehaviour {
    [Header("UI References")]
    public TextMeshProUGUI displayBatchText;

    [Header("Data Settings")]
    public List<string> wordsList = new List<string>();

    // iOS Native function ko import karna
#if UNITY_IOS && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void _SpeakInIOS(string text);
#endif

    private string currentWord;

    void Start() {
        ShowNextWord();
    }

    public void OnNextClick() {
        ShowNextWord();
    }

    void ShowNextWord() {
        if (wordsList.Count == 0)
            return;

        // Random word select karein
        currentWord = wordsList[Random.Range(0, wordsList.Count)];

        // UI Update karein
        if (displayBatchText != null)
            displayBatchText.text = currentWord;

        // iOS par bolne ke liye call karein
        Speak(currentWord);
    }

    public void Speak(string text) {
#if UNITY_IOS && !UNITY_EDITOR
            _SpeakInIOS(text);
#else
        Debug.Log("iOS Speak Simulator: " + text);
#endif
    }
}