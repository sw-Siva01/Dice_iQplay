using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Poker
{
    public class ServerConnectionLoading : MonoBehaviour
    {
        public Transform loadingImage;
        public Transform loadingImaage1;
        public Transform loadingImaage2;
        public float speed;
        public TMPro.TMP_Text MessageTxt;
        private Tween MessageTween;
        private string Message;

        private void FixedUpdate()
        {
            loadingImage.transform.Rotate(-Vector3.forward * Time.deltaTime * speed);
            loadingImaage1.transform.Rotate(-Vector3.back * Time.deltaTime * speed);
            loadingImaage2.transform.Rotate(-Vector3.forward * Time.deltaTime * speed);

        }

        private void OnEnable()
        {
            MessageTxt.text = MessageTxt.text.Replace(".", "");
            Message = MessageTxt.text;
            string dots = ".";
            MessageTween?.Kill();
            MessageTween = DOTween.To(() => dots, x => dots = x, "...", 3).OnUpdate(() => MessageTxt.text = Message + $"<color=#ffffff>{dots}</color>").SetLoops(-1, LoopType.Restart);
        }

        private void OnDisable()
        {
            MessageTween?.Kill();
        }


    }
}

