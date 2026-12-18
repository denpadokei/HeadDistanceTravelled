using BeatSaberMarkupLanguage;
using BeatSaberMarkupLanguage.MenuButtons;
using HeadDistanceTravelled.Databases.Interfaces;
using HeadDistanceTravelled.Jsons;
using HeadDistanceTravelled.Views;
using HMUI;
using Zenject;

namespace HeadDistanceTravelled
{
    /// <summary>
    /// 履歴パネルとか出せるといいよね（願望）
    /// </summary>
    public class HDTFlowCoordinator : FlowCoordinator, IInitializable
    {
        //ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*
        #region // オーバーライドメソッド
        protected override void DidActivate(bool firstActivation, bool addedToHierarchy, bool screenSystemEnabling)
        {
            if (firstActivation) {
                this.SetTitle("HeadDistanceTravelled");
                this.showBackButton = true;
                this.ProvideInitialViewControllers(this._mainViewController, _leftViewController, _rightViewController);
            }
        }
        protected override void BackButtonWasPressed(ViewController topViewController)
        {
            BeatSaberUI.MainFlowCoordinator.DismissFlowCoordinator(this);
            base.BackButtonWasPressed(topViewController);
        }
        #endregion
        //ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*
        #region // パブリックメソッド
        public void Initialize()
        {
            this._menuButton = new MenuButton("HeadDistanceTravelled", "", this.ShowMainFlowCoodniator);
            MenuButtons.Instance?.RegisterButton(this._menuButton);
            if (!_database.AnyBeatmapCharacteristic()) {
                SaveDataConvert.Upgrade(_database);
            }
            else {
                // 既存 DB にも後から追加した特性の行を補う。
                _database.SetDefaultValue();
            }
        }

        public void OnDestroy()
        {
            MenuButtons.Instance?.UnregisterButton(this._menuButton);
        }
        #endregion
        //ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*
        #region // プライベートメソッド
        private void ShowMainFlowCoodniator()
        {
            BeatSaberUI.MainFlowCoordinator.PresentFlowCoordinator(this);
        }
        #endregion
        //ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*
        #region // メンバ変数
        private HeadDistanceTravelledMainViewController _mainViewController;
        private HeadDistanceTravelledLeftViewController _leftViewController;
        private HeadDistanceTravelledRightViewController _rightViewController;
        private MenuButton _menuButton;
        private IHDTDatabase _database;
        #endregion
        //ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*
        #region // 構築・破棄
        [Inject]
        public void Constractor(HeadDistanceTravelledMainViewController mainViewController, HeadDistanceTravelledLeftViewController leftViewController, HeadDistanceTravelledRightViewController rightViewController, IHDTDatabase hDTDatabase)
        {
            this._mainViewController = mainViewController;
            this._leftViewController = leftViewController;
            this._rightViewController = rightViewController;
            this._database = hDTDatabase;
        }
        #endregion
    }
}
