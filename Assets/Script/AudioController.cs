using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using IQPlay.GameClient;

public class AudioController : MonoBehaviour
{
    public AudioSource bgmSound, clickSound, sliderSound, autoSliderSound, winSound, looseSound, endScrollSound, toggleSound;
    public AudioSource[] audios;
    public AudioSource[] sounds, musics;
    public Toggle soundToggle, musicToggle;
    public Toggle WPSoundToggle, WPMusicToggle;
    public static AudioController instance;

    private void Awake()
    {
        instance = this;
    }
    
    public void OnClickConfirmBtn()
    {
        PlayBgmSound();
    }

    public void setToggle(bool sound, bool music)
    {
        soundToggle.isOn = sound;
        musicToggle.isOn = music;
    }
    public void MuteSound()
    {
        foreach (var item in audios)
        {
            item.mute = true;
        }
    }

    public void UnMuteSound()
    {
        if (soundToggle.isOn)
        {
            foreach (var item in sounds)
            {
                item.mute = false;
            }
        }
        if (musicToggle.isOn)
        {
            foreach (var item in musics)
            {
                item.mute = false;
            }
        }
    }

    public void MusicToggleControl(bool toggle)
    {
        DebugHelper.Log("music toggle check");
        if (!toggle)
        {
            foreach (var item in musics)
            {
                item.mute = true;
            }
            musicToggle.isOn = toggle;
            //WPMusicToggle.isOn = toggle;
        }
        else
        {
            foreach (var item in musics)
            {
                item.mute = false;
            }
            musicToggle.isOn = toggle;
            //WPMusicToggle.isOn = toggle;
        } 

        CancelInvoke(nameof(UpdateMusic));
        Invoke(nameof(UpdateMusic),0.5f);
    }

    public void SoundToggleControl(bool toggle)
    {

        DebugHelper.Log("sound toggle check");

        if (!toggle)
        {
            foreach (var item in sounds)
            {
                item.mute = true;
            }
            soundToggle.isOn = toggle;
            //WPSoundToggle.isOn = toggle;
        }
        else
        {
            foreach (var item in sounds)
            {
                item.mute = false;
            }
            soundToggle.isOn = toggle;
            //WPSoundToggle.isOn = toggle;  
        }
        CancelInvoke(nameof(UpdateMusic));
        Invoke(nameof(UpdateMusic), 0.5f); 
    }

    public void PlayBgmSound()
    {
        bgmSound.Stop();
        bgmSound.Play();
    }
    public void PlayButtonSound()
    {
        clickSound.Stop();
        clickSound.Play();
    }

    public void PlaySliderSound()
    {
        sliderSound.Stop();
        sliderSound.Play();
        //if (!AudioController.instance.sliderSound.isPlaying)
        //{
        //    AudioController.instance.PlaySliderSound();
        //}
    }
    public void PlayAutoSlidingSound()
    {
        autoSliderSound.Stop();
        autoSliderSound.Play();
       
    }
    public void WinningSound()
    {
        winSound.Stop();
        winSound.Play();
    }
    public void LoosingSound()
    {
        looseSound.Stop();
        looseSound.Play();
    }
    public void endScrollerSound()
    {
        endScrollSound.Stop();
        endScrollSound.Play();
    }
    public void ToggleControl()
    {
        toggleSound.Stop();
        toggleSound.Play();
    }

    public void UpdateMusic()
    {
        SessionState.sound = soundToggle.isOn;
        SessionState.music = musicToggle.isOn;
        LocalStorage.Save("Lootrix_sound", SessionState.sound ? "true" : "false");
        LocalStorage.Save("Lootrix_music", SessionState.music ? "true" : "false");
    }
}
