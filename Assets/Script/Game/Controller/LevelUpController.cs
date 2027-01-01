using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using PlantPlanet.User;
using static PlantPlanet.Game.PacCell;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 建築升級 MVC Controller 樣板（純 C#，不繼承 MonoBehaviour、不直接存取 Singleton）：
    /// - 負責所有升級規則判斷、升級資訊組裝、庫存事件訂閱
    /// - View 只負責多語言顯示、Addressables 載圖、動畫、物件池元件與轉發玩家操作事件
    /// </summary>
    public sealed class LevelUpController : IDisposable
    {
        private readonly ArchitectureKind _kind;
        private readonly byte _curLevel;
        private readonly Inventory _userInventory;
        private readonly LevelUpPopup _view;
        private readonly Action _onConfirmLevelUp;
        private readonly Func<ProductionAndConsumption, UniTask> _onOpenConsumeInfo;
        private readonly Func<UniTask> _onCloseAllPopups;

        private bool _isBound;
        private bool _isDisposed;

        public LevelUpController(
            ArchitectureKind kind,
            byte curLevel,
            Inventory userInventory,
            LevelUpPopup view,
            Action onConfirmLevelUp,
            Func<ProductionAndConsumption, UniTask> onOpenConsumeInfo,
            Func<UniTask> onCloseAllPopups)
        {
            _kind = kind;
            _curLevel = curLevel;
            _userInventory = userInventory;
            _view = view;
            _onConfirmLevelUp = onConfirmLevelUp;
            _onOpenConsumeInfo = onOpenConsumeInfo;
            _onCloseAllPopups = onCloseAllPopups;
        }

        /// <summary>
        /// 組裝顯示資料、綁定事件並驅動 View 非同步渲染
        /// </summary>
        public async UniTask OpenAsync()
        {
            if (_isDisposed || _view == null) return;

            BindEvents();
            var viewData = BuildViewData();
            await _view.RenderAsync(viewData);
        }

        private void BindEvents()
        {
            if (_isBound) return;
            _isBound = true;

            _view.OnConfirmClicked += HandleConfirmClicked;
            _view.OnInfoPacClicked += HandleInfoPacClicked;
            _view.OnClosed += HandleViewClosed;

            if (_userInventory != null)
                _userInventory.OnInventoryUpdate += HandleInventoryUpdated;
        }

        private void UnbindEvents()
        {
            if (!_isBound) return;
            _isBound = false;

            if (_view != null)
            {
                _view.OnConfirmClicked -= HandleConfirmClicked;
                _view.OnInfoPacClicked -= HandleInfoPacClicked;
                _view.OnClosed -= HandleViewClosed;
            }

            if (_userInventory != null)
                _userInventory.OnInventoryUpdate -= HandleInventoryUpdated;
        }

        private void HandleInventoryUpdated(Dictionary<IngredientKind, int> _)
        {
            if (_isDisposed || _view == null || _userInventory == null) return;
            _view.RefreshConsumeCounts(_userInventory.GetIngredientCount);
        }

        private void HandleInfoPacClicked(ProductionAndConsumption pac)
        {
            if (_isDisposed) return;
            _onOpenConsumeInfo?.Invoke(pac).Forget();
        }

        private void HandleConfirmClicked()
        {
            if (_isDisposed || _view == null) return;

            byte nextLevel = (byte)(_curLevel + 1);
            if (_curLevel >= _kind.MaxLevel()) return;

            var condition = _kind.GetArchitectureConsumeInfo(nextLevel);
            var insufficientKinds = GetInsufficientIngredientKinds(condition.levelUpConsume);

            if (insufficientKinds.Count == 0)
            {
                _onConfirmLevelUp?.Invoke();
                // 統一由 CloseAllPopups -> OnClickCloseBtn -> View.Dispose -> OnClosed 釋放，避免雙重 Dispose
                _onCloseAllPopups?.Invoke().Forget();
            }
            else
            {
                _view.PlayInsufficientShake(insufficientKinds);
            }
        }

        private void HandleViewClosed()
        {
            Dispose();
        }

        public void Dispose()
        {
            if (_isDisposed) return;
            _isDisposed = true;
            UnbindEvents();
        }

        #region Business Rules & ViewData Builders

        private HashSet<IngredientKind> GetInsufficientIngredientKinds(List<VolumeAndCount> requirements)
        {
            var insufficient = new HashSet<IngredientKind>();
            if (requirements == null || _userInventory == null) return insufficient;

            for (int i = 0; i < requirements.Count; i++)
            {
                var req = requirements[i];
                if (_userInventory.GetIngredientCount(req.kind) < req.count)
                {
                    insufficient.Add(req.kind);
                }
            }

            return insufficient;
        }

        private LevelUpViewData BuildViewData()
        {
            byte nextLevel = (byte)(_curLevel + 1);
            bool canUpgradeByLevel = _curLevel < _kind.MaxLevel();

            var consumeItems = BuildConsumeItems(nextLevel);
            var infoGroups = BuildInfoGroups(nextLevel);

            return new LevelUpViewData(
                _kind,
                _curLevel,
                nextLevel,
                canUpgradeByLevel,
                consumeItems,
                infoGroups);
        }

        private List<LevelUpConsumeItemViewData> BuildConsumeItems(byte nextLevel)
        {
            var result = new List<LevelUpConsumeItemViewData>();
            var condition = _kind.GetArchitectureConsumeInfo(nextLevel);
            if (condition.levelUpConsume == null) return result;

            for (int i = 0; i < condition.levelUpConsume.Count; i++)
            {
                var req = condition.levelUpConsume[i];
                int possess = _userInventory != null ? _userInventory.GetIngredientCount(req.kind) : 0;
                result.Add(new LevelUpConsumeItemViewData(req, possess));
            }

            return result;
        }

        private List<LevelUpInfoGroupViewData> BuildInfoGroups(byte nextLevel)
        {
            var groups = new List<LevelUpInfoGroupViewData>();
            var archType = _kind.GetArchitectureType();

            switch (archType)
            {
                case ArchitectureType.Production:
                case ArchitectureType.Fabrication:
                    var popStyles = BuildPopulationStyles(nextLevel);
                    if (popStyles.Count > 0)
                        groups.Add(new LevelUpInfoGroupViewData(popStyles));

                    var levelUpInfo = _kind.GetArchitectureConsumeInfo(nextLevel);
                    if (levelUpInfo.productionAndConsumptionList != null)
                    {
                        for (int i = 0; i < levelUpInfo.productionAndConsumptionList.Count; i++)
                        {
                            var pac = levelUpInfo.productionAndConsumptionList[i];
                            var prodStyles = BuildProductionStyles(pac);
                            if (prodStyles.Count > 0)
                                groups.Add(new LevelUpInfoGroupViewData(prodStyles, pac));
                        }
                    }
                    break;

                case ArchitectureType.ImproveMorale:
                case ArchitectureType.ImproveProduct:
                case ArchitectureType.ImproveSpeed:
                    var effectStyles = BuildEffectStyles(nextLevel);
                    for (int i = 0; i < effectStyles.Count; i++)
                    {
                        groups.Add(new LevelUpInfoGroupViewData(new List<PacCellFunc> { effectStyles[i] }));
                    }
                    break;
            }

            return groups;
        }

        private List<PacCellFunc> BuildPopulationStyles(byte nextLevel)
        {
            var list = new List<PacCellFunc>();
            var originePop = _kind.GetArchitecturePopulationFormLevelOfKind(_curLevel);
            var newPop = _kind.GetArchitecturePopulationFormLevelOfKind(nextLevel);

            if (originePop < newPop)
            {
                var style = ArchitectureFixedData.SpecialProductionArchitecture.Contains(_kind)
                    ? LevelUpInfoPacCell.ProductionStyle.AddField
                    : LevelUpInfoPacCell.ProductionStyle.Population;

                list.Add(new PacCellFunc()
                {
                    mStyle = style,
                    curCount = originePop,
                    newCount = newPop
                });
            }

            return list;
        }

        private List<PacCellFunc> BuildProductionStyles(ProductionAndConsumption pac)
        {
            var list = new List<PacCellFunc>();
            var accumulateCondition = _kind.GetArchitectureProduceList(_curLevel);

            if (!accumulateCondition.Contains(pac))
            {
                list.Add(new PacCellFunc()
                {
                    mStyle = LevelUpInfoPacCell.ProductionStyle.NewProductionCondition,
                    newPac = pac
                });
                return list;
            }

            var condition = accumulateCondition.First(c => c == pac);

            if (pac.consumeTime < condition.consumeTime)
            {
                list.Add(new PacCellFunc()
                {
                    mStyle = LevelUpInfoPacCell.ProductionStyle.ProductionReduceOfTime,
                    kind = pac.GetMainProduct(),
                    newCount = pac.consumeTime,
                    curCount = condition.consumeTime
                });
            }

            if (pac.productIngredient != null)
            {
                for (int i = 0; i < pac.productIngredient.Count; i++)
                {
                    var vac = pac.productIngredient[i];
                    var conditionKind = condition.productIngredient.First(c => vac.kind == c.kind);
                    if (conditionKind.count < vac.count)
                    {
                        list.Add(new PacCellFunc()
                        {
                            mStyle = LevelUpInfoPacCell.ProductionStyle.ProductionAdd,
                            kind = vac.kind,
                            newCount = vac.count,
                            curCount = conditionKind.count
                        });
                    }
                }
            }

            if (pac.consumeExchange != null)
            {
                for (int i = 0; i < pac.consumeExchange.Count; i++)
                {
                    var vac = pac.consumeExchange[i];
                    var conditionKind = condition.consumeExchange.First(c => vac.kind == c.kind);
                    if (conditionKind.count > vac.count)
                    {
                        list.Add(new PacCellFunc()
                        {
                            mStyle = LevelUpInfoPacCell.ProductionStyle.ProductionConsumeReduce,
                            kind = vac.kind,
                            newCount = vac.count,
                            curCount = conditionKind.count
                        });
                    }
                }
            }

            return list;
        }

        private List<PacCellFunc> BuildEffectStyles(byte nextLevel)
        {
            var list = new List<PacCellFunc>();
            var extraDataList = _kind.GetInfo().extraAdditions;
            if (extraDataList == null) return list;

            var origineValueList = _kind.GetArchitectureEffectTotalFormLevelOfKind(_curLevel);
            var newValueList = _kind.GetArchitectureEffectTotalFormLevelOfKind(nextLevel);

            for (int i = 0; i < extraDataList.Length; i++)
            {
                var newVal = newValueList[i];
                var curVal = origineValueList[i];
                if (curVal >= newVal) continue;

                var extraData = extraDataList[i];
                list.Add(new PacCellFunc()
                {
                    mStyle = LevelUpInfoPacCell.ProductionStyle.AddEffecience,
                    addStyle = extraData.addStyle,
                    typeName = extraData.addType,
                    newCount = newVal,
                    curCount = curVal
                });
            }

            return list;
        }

        #endregion
    }
}
