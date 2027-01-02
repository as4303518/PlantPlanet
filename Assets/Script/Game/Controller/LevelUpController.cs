using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using PlantPlanet.StaticData;
using PlantPlanet.User;
using static PlantPlanet.Game.PacCell;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 建築升級 MVC Controller（純 C#，全面使用新版靜態資料字串 ID 與 StaticDataStageQuery）
    /// </summary>
    public sealed class LevelUpController : IDisposable
    {
        private readonly string _buildingId;
        private readonly byte _curLevel;
        private readonly Inventory _userInventory;
        private readonly LevelUpPopup _view;
        private readonly Action _onConfirmLevelUp;
        private readonly Func<ProductionAndConsumption, UniTask> _onOpenConsumeInfo;
        private readonly Func<UniTask> _onCloseAllPopups;

        private bool _isBound;
        private bool _isDisposed;

        public LevelUpController(
            string buildingId,
            byte curLevel,
            Inventory userInventory,
            LevelUpPopup view,
            Action onConfirmLevelUp,
            Func<ProductionAndConsumption, UniTask> onOpenConsumeInfo,
            Func<UniTask> onCloseAllPopups)
        {
            _buildingId = buildingId ?? string.Empty;
            _curLevel = curLevel;
            _userInventory = userInventory;
            _view = view;
            _onConfirmLevelUp = onConfirmLevelUp;
            _onOpenConsumeInfo = onOpenConsumeInfo;
            _onCloseAllPopups = onCloseAllPopups;
        }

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

        private void HandleInventoryUpdated(Dictionary<string, int> _)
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
            if (_curLevel >= StaticDataStageQuery.GetMaxLevel(_buildingId)) return;

            var condition = StaticDataStageQuery.GetConsumeCondition(_buildingId, nextLevel);
            var insufficientKinds = GetInsufficientIngredientIds(condition.levelUpConsume);

            if (insufficientKinds.Count == 0)
            {
                _onConfirmLevelUp?.Invoke();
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

        private HashSet<string> GetInsufficientIngredientIds(List<VolumeAndCount> requirements)
        {
            var insufficient = new HashSet<string>(StringComparer.Ordinal);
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
            bool canUpgradeByLevel = _curLevel < StaticDataStageQuery.GetMaxLevel(_buildingId);

            var consumeItems = BuildConsumeItems(nextLevel);
            var infoGroups = BuildInfoGroups(nextLevel);

            return new LevelUpViewData(
                _buildingId,
                _curLevel,
                nextLevel,
                canUpgradeByLevel,
                consumeItems,
                infoGroups);
        }

        private List<LevelUpConsumeItemViewData> BuildConsumeItems(byte nextLevel)
        {
            var result = new List<LevelUpConsumeItemViewData>();
            var condition = StaticDataStageQuery.GetConsumeCondition(_buildingId, nextLevel);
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
            var archType = StaticDataStageQuery.GetArchitectureType(_buildingId);

            switch (archType)
            {
                case ArchitectureType.Production:
                case ArchitectureType.Fabrication:
                    var popStyles = BuildPopulationStyles(nextLevel);
                    if (popStyles.Count > 0)
                        groups.Add(new LevelUpInfoGroupViewData(popStyles));

                    var levelUpInfo = StaticDataStageQuery.GetConsumeCondition(_buildingId, nextLevel);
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
            var originePop = StaticDataStageQuery.GetMaxWorkers(_buildingId, _curLevel);
            var newPop = StaticDataStageQuery.GetMaxWorkers(_buildingId, nextLevel);

            if (originePop < newPop)
            {
                var style = StaticDataStageQuery.IsPlotProduction(_buildingId)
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
            var accumulateCondition = StaticDataStageQuery.GetCumulativeProductionList(_buildingId, _curLevel);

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
                    var conditionKind = condition.productIngredient.First(c => string.Equals(vac.kind, c.kind, StringComparison.Ordinal));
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
                    var conditionKind = condition.consumeExchange.First(c => string.Equals(vac.kind, c.kind, StringComparison.Ordinal));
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

            if (StaticDataStageQuery.TryGetEffectInfo(_buildingId, _curLevel, out var effectType, out var curVal, out _) &&
                StaticDataStageQuery.TryGetEffectInfo(_buildingId, nextLevel, out _, out var newVal, out _) &&
                curVal < newVal)
            {
                list.Add(new PacCellFunc()
                {
                    mStyle = LevelUpInfoPacCell.ProductionStyle.AddEffecience,
                    addStyle = EffectAdditionStyle.CurrentPlanet,
                    typeName = StaticDataStageQuery.MapEffectTypeToArchitectureType(effectType),
                    newCount = newVal,
                    curCount = curVal
                });
            }

            return list;
        }

        #endregion
    }
}
