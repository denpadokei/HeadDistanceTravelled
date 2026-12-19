using HeadDistanceTravelled.Databases.Interfaces;
using HeadDistanceTravelled.Jsons;
using HeadDistanceTravelled.Models;
using LiteDB;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using UnityEngine;

namespace HeadDistanceTravelled.Databases
{
    internal class HDTDatabase : IDisposable, IHDTDatabase
    {
        //ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*
        #region // プロパティ
        public LiteDatabase RawDatabase => this._liteDatabase;
        #endregion
        //ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*
        #region // コマンド
        #endregion
        //ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*
        #region // コマンド用メソッド
        #endregion
        //ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*
        #region // オーバーライドメソッド
        #endregion
        //ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*
        #region // パブリックメソッド
        public bool AnyBeatmapCharacteristic()
        {
            return _liteDatabase.GetCollection<BeatmapCharacteristicText>(nameof(BeatmapCharacteristicText)).FindAll().Any();
        }

        public void SetDefaultValue()
        {
            var collections = _liteDatabase.GetCollection<BeatmapCharacteristicText>(nameof(BeatmapCharacteristicText));
            collections.EnsureIndex(x => x.BeatmapCharacteristicEnumValue, true);

            // 既存 DB にも後から追加した enum メンバーの行だけを補う。
            var existingValues = new HashSet<HDTBeatmapCharacteristic>(
                collections.FindAll().Select(x => x.BeatmapCharacteristicEnumValue));
            var enumTextEntities = Enum.GetValues(typeof(HDTBeatmapCharacteristic))
                .OfType<HDTBeatmapCharacteristic>()
                .Where(x => !existingValues.Contains(x))
                .Select(x => new BeatmapCharacteristicText
                {
                    BeatmapCharacteristicEnumValue = x,
                    Key = x.ToString(),
                    DisplayName = x.GetDescription()
                })
                .ToList();
            if (enumTextEntities.Count == 0) {
                return;
            }

            _liteDatabase.BeginTrans();
            foreach (var beatmapChara in enumTextEntities) {
                try {
                    collections.Insert(beatmapChara);
                }
                catch (Exception e) {
                    Plugin.Log.Error(e);
                }
            }
            _liteDatabase.Commit();
        }

        public BsonValue Insert<T>(T entity)
        {
            _liteDatabase.BeginTrans();
            var result = _liteDatabase.GetCollection<T>(typeof(T).Name).Insert(entity);
            _liteDatabase.Commit();
            return result;
        }

        public void InsertBulk<T>(IEnumerable<T> enties)
        {
            _liteDatabase.BeginTrans();
            _liteDatabase.GetCollection<T>(typeof(T).Name).Insert(enties);
            _liteDatabase.Commit();
        }

        public void Update<T>(T entity)
        {
            _liteDatabase.GetCollection<T>(typeof(T).Name).Update(entity);
        }

        public IEnumerable<T> Find<T>(Expression<Func<T, bool>> expression, int skip = 0, int limit = int.MaxValue)
        {
            return _liteDatabase.GetCollection<T>(typeof(T).Name).Find(expression, skip, limit);
        }
        #endregion
        //ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*
        #region // プライベートメソッド
        private void Connect()
        {
            lock (_lock) {
                if (this._liteDatabase != null) {
                    this._liteDatabase.Dispose();
                }
                this._liteDatabase = new LiteDatabase($"filename=\"{s_dbPath}\";connection=Shared");
                Plugin.Log.Debug($"database connected.");
            }
        }

        private void DisConnect()
        {
            lock (_lock) {
                if (this._liteDatabase == null) {
                    return;
                }
                this._liteDatabase.Dispose();
                this._liteDatabase = null;
                Plugin.Log.Debug($"database is disposed.");
            }
        }
        #endregion
        //ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*
        #region // メンバ変数
        private bool _disposedValue;
        private static readonly string s_dbPath = Path.Combine(Application.persistentDataPath, "HMDDistance.litedb");
        private LiteDatabase _liteDatabase;
        private static readonly object _lock = new object();
        #endregion
        //ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*ﾟ+｡｡+ﾟ*｡+ﾟ ﾟ+｡*
        #region // 構築・破棄
        static HDTDatabase()
        {
            BsonMapper.Global.EnumAsInteger = true;
        }

        public HDTDatabase()
        {
            this.Connect();
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposedValue) {
                if (disposing) {
                    // TODO: マネージド状態を破棄します (マネージド オブジェクト)
                    this.DisConnect();
                }

                // TODO: アンマネージド リソース (アンマネージド オブジェクト) を解放し、ファイナライザーをオーバーライドします
                // TODO: 大きなフィールドを null に設定します
                _disposedValue = true;
            }
        }

        public void Dispose()
        {
            // このコードを変更しないでください。クリーンアップ コードを 'Dispose(bool disposing)' メソッドに記述します
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
        #endregion
    }
}
