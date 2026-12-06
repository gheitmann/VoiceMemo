using System;
using System.Collections.Generic;
using System.IO;
using System.Media;
using MediaPortal.Dialogs;
using MediaPortal.GUI.Library;

namespace VoiceMemo
{
    public class VoiceMemoWindow : GUIWindow, ISetupForm
    {
        private const int WindowId = 3363;
        private readonly WaveRecorder recorder = new WaveRecorder();
        private string folder;
        private List<string> files;
        private SoundPlayer player;

        [SkinControl(3)] protected GUIListControl recordingList = null;
        [SkinControl(4)] protected GUILabelControl headerLabel = null;
        [SkinControl(5)] protected GUILabelControl statusLabel = null;

        public VoiceMemoWindow()
        {
            GetID = WindowId;
        }

        public override int GetID
        {
            get { return WindowId; }
            set { }
        }

        public override bool Init()
        {
            return Load(GUIGraphicsContext.Skin + @"\VoiceMemo.xml");
        }

        protected override void OnPageLoad()
        {
            base.OnPageLoad();
            folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyMusic), "Voice Memos");
            Directory.CreateDirectory(folder);
            headerLabel.Label = "Voice Memo";
            RefreshList();
            GUIPropertyManager.SetProperty("#VoiceMemo.Count", files.Count.ToString());
            GUIPropertyManager.SetProperty("#VoiceMemo.Recording", "false");
            statusLabel.Label = "REC: record/stop   OK: play   DELETE: delete   BACK: exit";
        }

        protected override void OnPageDestroy(int newWindowId)
        {
            if (recorder.IsRecording)
            {
                recorder.Close();
            }
            if (player != null)
            {
                player.Dispose();
                player = null;
            }
            base.OnPageDestroy(newWindowId);
        }

        private void RefreshList()
        {
            files = new List<string>(Directory.GetFiles(folder, "*.wav"));
            files.Sort(delegate(string left, string right)
            {
                return File.GetLastWriteTime(right).CompareTo(File.GetLastWriteTime(left));
            });

            recordingList.Clear();
            for (int i = 0; i < files.Count; i++)
            {
                FileInfo info = new FileInfo(files[i]);
                GUIListItem item = new GUIListItem(Path.GetFileNameWithoutExtension(files[i]));
                item.ItemId = i;
                item.Label2 = info.LastWriteTime.ToString("dd.MM.yyyy HH:mm");
                item.Label3 = (info.Length / 1024) + " KB";
                recordingList.Add(item);
            }
        }

        public override void OnAction(MediaPortal.GUI.Library.Action action)
        {
            base.OnAction(action);

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_PREVIOUS_MENU)
            {
                GUIWindowManager.ShowPreviousWindow();
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_RECORD)
            {
                ToggleRecording();
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_PLAY ||
                action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_SELECT_ITEM)
            {
                PlaySelected();
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_DELETE_ITEM ||
                action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_DELETE_SELECTED_ITEM)
            {
                DeleteSelected();
            }
        }

        private void ToggleRecording()
        {
            if (recorder.IsRecording)
            {
                string name = "Memo_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".wav";
                string file = Path.Combine(folder, name);
                string error;
                if (recorder.Stop(file, out error))
                {
                    statusLabel.Label = "Saved: " + name;
                    RefreshList();
                }
                else
                {
                    statusLabel.Label = "Could not save recording: " + error;
                }
                return;
            }

            string startError;
            if (recorder.Start(out startError))
            {
                statusLabel.Label = "Recording... press REC again to stop.";
            }
            else
            {
                statusLabel.Label = "Could not start recording: " + startError;
            }
        }

        private void PlaySelected()
        {
            if (files == null || files.Count == 0)
            {
                return;
            }
            GUIListItem item = recordingList.SelectedListItem;
            if (item == null || item.ItemId < 0 || item.ItemId >= files.Count)
            {
                return;
            }

            if (player != null)
            {
                player.Dispose();
            }
            player = new SoundPlayer(files[item.ItemId]);
            try
            {
                player.Play();
                statusLabel.Label = "Playing: " + Path.GetFileName(files[item.ItemId]);
            }
            catch (Exception error)
            {
                statusLabel.Label = "Could not play: " + error.Message;
            }
        }

        private void DeleteSelected()
        {
            if (files == null || files.Count == 0)
            {
                return;
            }
            GUIListItem item = recordingList.SelectedListItem;
            if (item == null || item.ItemId < 0 || item.ItemId >= files.Count)
            {
                return;
            }

            string file = files[item.ItemId];
            GUIDialogYesNo dialog = (GUIDialogYesNo)GUIWindowManager.GetWindow(
                (int)GUIWindow.Window.WINDOW_DIALOG_YES_NO);
            if (dialog == null)
            {
                return;
            }
            dialog.SetHeading("Voice Memo");
            dialog.SetLine(1, "Delete " + Path.GetFileName(file) + "?");
            dialog.SetYesLabel("Delete");
            dialog.SetNoLabel("Cancel");
            dialog.DoModal(GetID);
            if (!dialog.IsConfirmed)
            {
                return;
            }

            try
            {
                File.Delete(file);
                RefreshList();
                statusLabel.Label = "Deleted.";
            }
            catch (Exception error)
            {
                statusLabel.Label = "Could not delete: " + error.Message;
            }
        }

        #region ISetupForm

        public string PluginName()
        {
            return "Voice Memo";
        }

        public string Description()
        {
            return "Record, play and manage WAV voice memos.";
        }

        public string Author()
        {
            return "Backdrop project";
        }

        public void ShowPlugin()
        {
            System.Windows.Forms.MessageBox.Show("Recordings are stored in Music\\Voice Memos.");
        }

        public bool CanEnable()
        {
            return true;
        }

        public int GetWindowId()
        {
            return WindowId;
        }

        public bool DefaultEnabled()
        {
            return true;
        }

        public bool HasSetup()
        {
            return false;
        }

        public bool GetHome(out string strButtonText, out string strButtonImage,
            out string strButtonImageFocus, out string strPictureImage)
        {
            strButtonText = PluginName();
            strButtonImage = string.Empty;
            strButtonImageFocus = string.Empty;
            strPictureImage = string.Empty;
            return true;
        }

        #endregion
    }
}
