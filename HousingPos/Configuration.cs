using System;
using System.Collections.Generic;
using Dalamud.Configuration;
using Dalamud.IoC;
using Dalamud.Plugin;
using HousingPos.Objects;

namespace HousingPos
{
    [Serializable]
    public class Configuration : IPluginConfiguration
    {
        public int Version { get; set; } = 0;

        public HousingPosLanguage HousingPosLanguage = HousingPosLanguage.Client;
        public bool ShowTooltips = true;
        public bool Previewing = false;
        public bool DrawScreen = false;
        public float DrawDistance = 0;
        public List<int> HiddenScreenItemHistory = [];
        public List<int> GroupingList = [];
        public bool Grouping = false;
        public string UILanguage = "en";
        public List<HousingItem> HousingItemList = [];
        public List<string> Tags = [];
        public int selectedLanguage = 0;
        public bool MakePlaceFormatting = true;
        public string SaveLocation = "";
        
        public bool BDTH = false;
        public bool SingleExport = false;
        public int SelectedItemIndex = -1;
        public bool FromToFile = false;
        public List<bool> TagsSelectList = new List<bool>();
        public int LocationId = 0;
        public string UploadName = "";
        public string Uploader = "";
        public List<HousingItem> UploadItems = new List<HousingItem>();
        public bool Anonymous = true;
        public List<CloudMap> CloudMap = new List<CloudMap>();
        public string DefaultCloudUri = "https://api.4c43.work/ffxiv";
        public string Md5Salt = "CSKM153q";
        // public string API_BASE_URL = "https://OHAlmaVE.api.lncldglobal.com/1.1";
        // public string CLASS_NAME = "/classes/housing";
        // public string SessionToken = "";
        public float PlaceX = 0;
        public float PlaceY = 0;
        public float PlaceZ = 0;
        public float PlaceRotate = 0;
        public DateTime lastPosPackageTime = DateTime.Now;
        #region Init and Save

        public void Save()
        {
            HousingPos.Interface.SavePluginConfig(this);
        }

        public void ResetRecord()
        {
            PlaceX = 0;
            PlaceY = 0;
            PlaceZ = 0;
            PlaceRotate = 0;
            SelectedItemIndex = -1;
            HiddenScreenItemHistory.Clear();
            GroupingList.Clear();
            Save();
        }

        #endregion
    }
}