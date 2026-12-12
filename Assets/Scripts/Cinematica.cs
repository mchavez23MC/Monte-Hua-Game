using System.IO;
using UnityEngine;
using UnityEngine.Video;

namespace MonteHua
{
    // El patio congela su propio reloj. El vídeo usa el reloj real del reproductor.
    internal sealed class Cinematica
    {
        readonly VideoPlayer player;
        bool mirrored, playing, done;
        float deadline;
        public bool Busy { get; private set; }

        public Cinematica(GameObject owner)
        {
            player = owner.AddComponent<VideoPlayer>();
            player.playOnAwake = false;
            player.source = VideoSource.Url;
            player.renderMode = VideoRenderMode.APIOnly;
            player.audioOutputMode = VideoAudioOutputMode.None;
            player.isLooping = false;
            player.waitForFirstFrame = true;
            player.skipOnDrop = true;
            player.errorReceived += (sender, message) =>
            {
                Debug.LogWarning("Monte Hua · No se pudo reproducir el especial. " + message);
                done = true;
            };
            player.loopPointReached += sender => done = true;
        }

        public void Begin(bool vendaval, bool left)
        {
            if (Busy) return;
            string path = Path.Combine(Application.streamingAssetsPath, "MonteHua",
                vendaval ? "Vendaval.webm" : "Empalizada.webm");
            if (!File.Exists(path))
            {
                Debug.LogWarning("Monte Hua · Falta " + path);
                return;
            }
            mirrored = left;
            done = playing = false;
            Busy = true;
            deadline = Time.realtimeSinceStartup + 4f;
            player.url = new System.Uri(path).AbsoluteUri;
            player.Prepare();
        }

        public void Update(bool skip)
        {
            if (skip || done || Time.realtimeSinceStartup >= deadline)
            {
                if (!skip && !done) Debug.LogWarning("Monte Hua · Se agotó el tiempo de reproducción.");
                Busy = false;
                player.Stop();
                return;
            }
            if (!playing && player.isPrepared)
            {
                playing = true;
                float duration = (float)player.length;
                if (!(duration > 0f && duration < 300f)) duration = 12f;
                deadline = Time.realtimeSinceStartup + duration + 4f;
                player.Play();
            }
        }

        public void Draw()
        {
            var area = new Rect(0, 0, Screen.width, Screen.height);
            Color previous = GUI.color;
            var matrix = GUI.matrix;
            GUI.color = Color.black;
            GUI.DrawTexture(area, Texture2D.whiteTexture);
            GUI.color = Color.white;
            if (playing && player.texture != null)
            {
                if (mirrored) GUIUtility.ScaleAroundPivot(new Vector2(-1f, 1f), area.center);
                GUI.DrawTexture(area, player.texture, ScaleMode.ScaleToFit, false);
            }
            GUI.matrix = matrix;
            GUI.color = previous;
        }
    }
}
