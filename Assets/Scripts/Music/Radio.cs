using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Radio : MonoBehaviour
{
    [SerializeField] private List<Song> songs;
    [SerializeField] private List<Song> idleSongs;//монтажка 
    private int wasPlayedPreviously;
    private AudioSource audioSource;
    [SerializeField] private RadioTooltipController rtc;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
       
        
            if (ChangeScenes.instance.gameMode == GameMode.Montage && !audioSource.isPlaying)
            {
                PlayIdleSong();
            }


            if (ChangeScenes.instance.gameMode == GameMode.Action && !audioSource.isPlaying)
            {


                PlayActionSong();
            }
        


      
    }
    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        wasPlayedPreviously = -1;
    }

    public void PlayActionSong()
    {
        int playNow = Random.Range(0, songs.Count);

        while (playNow == wasPlayedPreviously)
        {
            playNow = Random.Range(0, songs.Count);
        }

        var song = songs[playNow];
        wasPlayedPreviously = playNow;
        audioSource.clip = song.music;
        audioSource.Play();
        rtc.NewSongPlaying(song.authorName, song.musicName);
    }

    public void PlayIdleSong()
    {

        int playNow = Random.Range(0, idleSongs.Count);

        while (playNow == wasPlayedPreviously && idleSongs.Count>1)
        {
            playNow = Random.Range(0, songs.Count);
        }

        var song = idleSongs[playNow];
        wasPlayedPreviously = playNow;
        audioSource.clip = song.music;
        audioSource.Play();
        rtc.NewSongPlaying(song.authorName, song.musicName);
    }
}
