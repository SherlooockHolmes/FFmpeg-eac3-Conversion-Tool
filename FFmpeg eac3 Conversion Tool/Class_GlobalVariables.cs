using System.ComponentModel;

namespace FFmpeg_eac3_Conversion_Tool
{
    public class Class_GlobalVariables : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
       
        private string _eac3FileName;
        public string eac3FileName
        {
            get
            {
                return _eac3FileName;
            }
            set
            {
                if (_eac3FileName != value)
                {
                    _eac3FileName = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(eac3FileName)));
                }
            }
        }

        private string _FinalCode;
        public string FinalCode
        {
            get
            {
                return _FinalCode;
            }
            set
            {
                if (_FinalCode != value)
                {
                    _FinalCode = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(FinalCode)));
                }
            }
        }

    }
}
