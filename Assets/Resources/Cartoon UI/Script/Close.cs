using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CartoonUI
{
    public class Close : MonoBehaviour
    {
        public GameObject gameObject;
        public GameObject gameTitle;
        public GameObject buttonMenu;
        public void close()
        {
            gameObject.SetActive(false);
            EnableUI();
        }

        void EnableUI()
    {
        gameTitle.SetActive(true);
        buttonMenu.SetActive(true);
    }
    }
}
