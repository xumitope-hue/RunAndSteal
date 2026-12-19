# Rev13 Mod 接口索引

从本机导出声明索引 public 静态辅助方法和事件。对事件补充直接触发点，加载时点及版本限制另见正文。

## ModHook 事件

| 声明 | 触发点 |
| --- | --- |
| `OnModItemDirectoryInit` `Action<ModItemDirectory>` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:10>) | [ModItemDirectory.cs](<D:/probably stolen code/Assembly-CSharp/ModItemDirectory.cs:5>) |
| `OnGenerateCustomerVeryEarly` `Action<StoreClientManager>` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:12>) | [StoreClientManager.cs](<D:/probably stolen code/Assembly-CSharp/StoreClientManager.cs:155>) |
| `OnGenerateCustomerEarly` `Action<StoreClientManager>` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:14>) | [StoreClientManager.cs](<D:/probably stolen code/Assembly-CSharp/StoreClientManager.cs:168>) |
| `OnGenerateCustomerNormal` `Action<StoreClientManager>` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:16>) | [StoreClientManager.cs](<D:/probably stolen code/Assembly-CSharp/StoreClientManager.cs:176>) |
| `OnGenerateCustomerLate` `Action<StoreClientManager>` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:18>) | [StoreClientManager.cs](<D:/probably stolen code/Assembly-CSharp/StoreClientManager.cs:181>) |
| `OnGenerateCustomerVeryLate` `Action<StoreClientManager>` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:20>) | [StoreClientManager.cs](<D:/probably stolen code/Assembly-CSharp/StoreClientManager.cs:192>) |
| `OnGameLoadedInit` `Action` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:22>) | [PlayerStore.cs](<D:/probably stolen code/Assembly-CSharp/PlayerStore.cs:994>) |
| `OnGameLoadedEarly` `Action` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:24>) | [PlayerStore.cs](<D:/probably stolen code/Assembly-CSharp/PlayerStore.cs:1012>) |
| `OnGameLoadedNormal` `Action` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:26>) | [PlayerStore.cs](<D:/probably stolen code/Assembly-CSharp/PlayerStore.cs:1027>) |
| `OnGameLoadedLate` `Action` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:28>) | [PlayerStore.cs](<D:/probably stolen code/Assembly-CSharp/PlayerStore.cs:1097>) |
| `OnShutterOpenedEarly` `Action` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:30>) | [StoreShutterButton.cs](<D:/probably stolen code/Assembly-CSharp/StoreShutterButton.cs:110>) |
| `OnShutterOpenedLate` `Action` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:32>) | [StoreShutterButton.cs](<D:/probably stolen code/Assembly-CSharp/StoreShutterButton.cs:191>) |
| `OnShutterClosedEarly` `Action` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:34>) | [StoreShutterButton.cs](<D:/probably stolen code/Assembly-CSharp/StoreShutterButton.cs:216>) |
| `OnShutterClosedLate` `Action` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:36>) | [StoreShutterButton.cs](<D:/probably stolen code/Assembly-CSharp/StoreShutterButton.cs:252>) |
| `OnGoingSleepEarly` `Action` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:38>) | [PlayerStore.cs](<D:/probably stolen code/Assembly-CSharp/PlayerStore.cs:1700>) |
| `OnGoingSleepLate` `Action` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:40>) | [PlayerStore.cs](<D:/probably stolen code/Assembly-CSharp/PlayerStore.cs:1780>) |
| `OnWakingUpEarly` `Action` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:42>) | [StartOfDayUIManager.cs](<D:/probably stolen code/Assembly-CSharp/StartOfDayUIManager.cs:49>) |
| `OnWakingUpLate` `Action` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:44>) | [StartOfDayUIManager.cs](<D:/probably stolen code/Assembly-CSharp/StartOfDayUIManager.cs:55>) |
| `OnLeavingStoreEarly` `Action` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:46>) | [EmporiumEntry.cs](<D:/probably stolen code/Assembly-CSharp/EmporiumEntry.cs:727>) |
| `OnLeavingStoreLate` `Action` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:48>) | [EmporiumEntry.cs](<D:/probably stolen code/Assembly-CSharp/EmporiumEntry.cs:860>) |
| `OnReturningStoreEarly` `Action` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:50>) | [EmporiumEntry.cs](<D:/probably stolen code/Assembly-CSharp/EmporiumEntry.cs:910>) |
| `OnReturningStoreLate` `Action` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:52>) | [EmporiumEntry.cs](<D:/probably stolen code/Assembly-CSharp/EmporiumEntry.cs:930>) |
| `OnHandlingNightlyServicesEarly` `Action` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:54>) | [PlayerStore.cs](<D:/probably stolen code/Assembly-CSharp/PlayerStore.cs:1723>) |
| `OnHandlingNightlyServicesLate` `Action` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:56>) | [PlayerStore.cs](<D:/probably stolen code/Assembly-CSharp/PlayerStore.cs:1744>) |
| `OnPlaceInventorInventoryItemEarly` `Action<List<GameItem>>` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:58>) | [StoreClientList.cs](<D:/probably stolen code/Assembly-CSharp/StoreClientList.cs:493>) · [StoreClientList.cs](<D:/probably stolen code/Assembly-CSharp/StoreClientList.cs:587>) |
| `OnPlaceInventorInventoryItemLate` `Action<List<GameItem>>` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:60>) | [StoreClientList.cs](<D:/probably stolen code/Assembly-CSharp/StoreClientList.cs:553>) · [StoreClientList.cs](<D:/probably stolen code/Assembly-CSharp/StoreClientList.cs:1128>) |
| `OnCreateTooltipEarly` `Action<RichTextBuilder, GameItem>` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:62>) | [ModInternal.cs](<D:/probably stolen code/Assembly-CSharp/ModInternal.cs:5>) |
| `OnCreateTooltipLate` `Action<RichTextBuilder, GameItem>` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:64>) | [ModInternal.cs](<D:/probably stolen code/Assembly-CSharp/ModInternal.cs:15>) |
| `OnCreateDevTooltipEarly` `Action<RichTextBuilder, GameItem>` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:66>) | [ModInternal.cs](<D:/probably stolen code/Assembly-CSharp/ModInternal.cs:10>) |
| `OnCreateDevTooltipLate` `Action<RichTextBuilder, GameItem>` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:68>) | [ModInternal.cs](<D:/probably stolen code/Assembly-CSharp/ModInternal.cs:20>) |
| `OnModAssetsLoaded` `Action<LoadedMod>` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:70>) | [ModLoader.cs](<D:/probably stolen code/Assembly-CSharp/ModLoader.cs:1875>) |
| `OnModConfigApplied` `Action<string>` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:72>) | [ModConfigWindow.cs](<D:/probably stolen code/Assembly-CSharp/ModConfigWindow.cs:233>) |
| `OnLootTablesLoaded` `Action` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:74>) | [LootRegistry.cs](<D:/probably stolen code/Assembly-CSharp/LootRegistry.cs:117>) |
| `OnLootRolled` `Action<LootRollContext>` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:76>) | [LootRegistry.cs](<D:/probably stolen code/Assembly-CSharp/LootRegistry.cs:364>) |
| `OnPaperOpened` `Action<string, PaperUI>` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:78>) | [PaperBookRegistry.cs](<D:/probably stolen code/Assembly-CSharp/PaperBookRegistry.cs:325>) |
| `OnNetworkUpgradeUnlocked` `Action<string>` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:80>) | [NetworkUpgrade.cs](<D:/probably stolen code/Assembly-CSharp/NetworkUpgrade.cs:897>) |
| `OnNewGameStarted` `Action<string>` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:82>) | [NewGameData.cs](<D:/probably stolen code/Assembly-CSharp/NewGameData.cs:401>) |
| `OnDifficultyApplied` `Action<string>` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:84>) | [PlayerStore.cs](<D:/probably stolen code/Assembly-CSharp/PlayerStore.cs:816>) · [PlayerStore.cs](<D:/probably stolen code/Assembly-CSharp/PlayerStore.cs:1010>) |
| `OnAfterhourArriveEarly` `Action<string>` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:86>) | [MapUIManager.cs](<D:/probably stolen code/Assembly-CSharp/MapUIManager.cs:180>) |
| `OnAfterhourArriveLate` `Action<string>` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:88>) | [MapUIManager.cs](<D:/probably stolen code/Assembly-CSharp/MapUIManager.cs:202>) |
| `OnAfterhourLeaveEarly` `Action<string>` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:90>) | [MapUIManager.cs](<D:/probably stolen code/Assembly-CSharp/MapUIManager.cs:247>) |
| `OnAfterhourLeaveLate` `Action<string>` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:92>) | [MapUIManager.cs](<D:/probably stolen code/Assembly-CSharp/MapUIManager.cs:259>) |
| `OnAfterhourEventStarted` `Action<string, string>` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:94>) | [AfterhourEvents.cs](<D:/probably stolen code/Assembly-CSharp/AfterhourEvents.cs:176>) |
| `OnAfterhourEventEnded` `Action<string, string>` · [ModHook.cs](<D:/probably stolen code/Assembly-CSharp/ModHook.cs:96>) | [AfterhourEvents.cs](<D:/probably stolen code/Assembly-CSharp/AfterhourEvents.cs:226>) |

## ModHelper 公共静态方法

- `void AddCredit(int amount, bool playSound = true)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:56>)
- `GameItem SpawnItem(string id)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:61>)
- `GameItem SetItemOwnerShip(GameItem item, bool isOwn)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:66>)
- `void MoveItemToFrontCounter(GameItem item)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:72>)
- `void MoveItemToBackCounter(GameItem item)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:77>)
- `void MoveItemToInventory(GameItem item)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:82>)
- `void MoveItemToTrash(GameItem item)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:87>)
- `void MoveItemToDisplayCase(GameItem item)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:92>)
- `void MoveItemToAfterhours(GameItem item)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:97>)
- `Locale GetCurrentLocale()` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:102>)
- `string GetLocalized(string modId, string key, params object[] args)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:107>)
- `string GetSoundIdentifier(string modId, string soundKey)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:152>)
- `bool PlaySound(string modId, string soundKey)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:157>)
- `bool PlaySound2(string modId, string soundKey)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:162>)
- `bool PlaySound3(string modId, string soundKey)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:167>)
- `void SetSource(GameItem item, string modId, string modName)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:172>)
- `void SetClientSource(StoreClient client, string modId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:184>)
- `void AddDebugFunction(string modId, string category, string name, Action action, bool tall = false)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:192>)
- `int RemoveDebugFunctions(string modId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:197>)
- `ModConfig GetConfig(string modId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:202>)
- `string GameOptionId(string modId, string optionId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:207>)
- `void AddGameOptionSection(string modId, string sectionId, Func<string> label)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:221>)
- `void AddGameOptionToggle(string modId, string sectionId, string optionId, Func<string> label, Func<bool> get, Action<bool> set, Func<string> tooltip = null)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:226>)
- `void AddGameOptionSlider(string modId, string sectionId, string optionId, Func<string> label, Func<float> get, Action<float> set, float min = 0f, float max = 1f, bool wholeNumbers = false, Func<string> tooltip = null, Func<float, string> valueText = null)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:233>)
- `void AddGameOptionSlider(string modId, string sectionId, string optionId, Func<string> label, Func<float> get, Action<float> set, float min, float max, bool wholeNumbers, Func<string> tooltip)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:240>)
- `void AddGameOptionDropdown(string modId, string sectionId, string optionId, Func<string> label, Func<IList<string>> options, Func<int> get, Action<int> set, Func<string> tooltip = null)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:245>)
- `void AddGameOptionKeyBind(string modId, string sectionId, string optionId, Func<string> label, Func<KeyCode> get, Action<KeyCode> set, Func<string> tooltip = null)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:252>)
- `bool RemoveGameOption(string modId, string optionId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:259>)
- `int RemoveGameOptions(string modId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:264>)
- `void RegisterLootTable(string modId, string tableId, params (string itemId, float weight)[] entries)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:269>)
- `void AddNetworkUpgrade(string modId, string id, int cost, string subtitle, Func<string> title, Func<string> description, Action onUnlock, string tab = null, string iconKey = null, string[] prerequisites = null, int cooldownDays = 0, Func<string> subtitleLabel = null, Func<string> alreadyBought = null, bool recommended = false)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:274>)
- `void SetNetworkTabLabel(string tab, Func<string> label)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:304>)
- `int RemoveNetworkUpgrades(string modId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:309>)
- `bool IsNetworkUpgradeUnlocked(string id)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:314>)
- `NetworkUpgrade GetNetworkUpgrade(string id)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:323>)
- `void OpenWildNetwork()` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:336>)
- `void CloseWildNetwork()` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:341>)
- `void AddStartingScenario(string modId, string id, Func<string> title, Func<string> description, Func<string>[] startWith, Action onStart, string iconKey = null, Func<string> tag = null, StartingScenario.TagTone tagTone = StartingScenario.TagTone.Warning, bool skipIntro = false, bool comingSoon = false)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:346>)
- `int RemoveStartingScenarios(string modId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:374>)
- `string GetStartingScenarioId()` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:379>)
- `bool IsStartingScenario(string id)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:388>)
- `void OpenNewGameSpecialization()` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:397>)
- `void CloseNewGameSpecialization()` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:402>)
- `void AddStartingPerk(string modId, string id, int cost, StartingPerk.StartingPerkType type, Func<string> name, Func<string> description, string iconKey = null, string[] incompatiblePerks = null, int extraPerkSlots = 0, bool mindEditable = false)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:407>)
- `int RemoveStartingPerks(string modId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:433>)
- `bool IsStartingPerkActive(string id)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:438>)
- `List<string> GetStartingPerkIds()` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:447>)
- `void OpenNewGamePerks()` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:461>)
- `void CloseNewGamePerks()` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:466>)
- `void AddDifficulty(string modId, string id, int order, Func<string> title, Func<string> subtitle, Action<DifficultyRules> configure = null, string basedOn = "normal", Func<string>[] notes = null, string iconKey = null)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:471>)
- `void ModifyDifficulty(string id, Action<Difficulty> modify)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:504>)
- `int RemoveDifficulties(string modId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:522>)
- `string GetDifficultyId()` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:527>)
- `DifficultyRules GetDifficultyRules()` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:532>)
- `bool IsDifficultyAtLeast(string id)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:537>)
- `void AddAppraisalItem(string modId, string id, string itemId, int unlockRank, Func<GameItem> createRandom, Func<GameItem, int> getCorrectValue, Func<GameItem, bool> isType = null, string guideItemId = null, Func<string> displayName = null)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:542>)
- `int RemoveAppraisalItems(string modId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:563>)
- `int GetAppraiserRank()` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:568>)
- `DelegateAfterhourLocation AddAfterhourLocation(string modId, string id, Func<string> title, Action onArrive = null, Action onLeave = null, Action<CustomUIBuilder> buildPanel = null, string imageKey = null, string backgroundKey = null, string ambienceId = null, Func<bool> isDiscovered = null, Func<bool> isAvailable = null)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:577>)
- `void AddAfterhourLocation(AfterhourLocation location)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:602>)
- `PaperUI OpenPaper(string modId, string bookId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:607>)
- `PaperUI OpenPaper(string fullId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:612>)
- `void ClosePaper(string modId, string bookId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:617>)
- `bool IsPaperOpen(string modId, string bookId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:622>)
- `PaperUI GetOpenPaper(string modId, string bookId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:627>)
- `void OnPaperOpened(string modId, string bookId, Action<PaperUI> callback)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:632>)
- `void RegisterPaperBook(string modId, PaperBookData data)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:637>)
- `PaperBookData ParsePaperBook(string json)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:642>)
- `int RemovePaperBooks(string modId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:647>)
- `List<string> GetPaperBookIds(string modId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:652>)
- `PaperUI CreatePaper(string modId, string bookId, string background, float width = 0f, float height = 0f)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:665>)
- `GameItem SpawnPaperItem(string modId, string bookId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:670>)
- `int RemoveAfterhourLocations(string modId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:675>)
- `AfterhourLocation GetAfterhourLocation(string id)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:680>)
- `string GetCurrentAfterhourLocationId()` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:685>)
- `bool IsOutsideStore()` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:694>)
- `void ReturnFromAfterhour(bool askAboutGroundItems = true)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:703>)
- `bool RegisterAfterhourAmbience(string modId, string id, string soundKey)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:718>)
- `bool RegisterAfterhourAmbience(string id, AudioClip clip)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:729>)
- `int GetAfterhourVisits(string locationId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:739>)
- `int GetAfterhourCounter(string locationId, string key, int fallback = 0)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:748>)
- `void SetAfterhourCounter(string locationId, string key, int value)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:757>)
- `AfterhourEventDefinition AddAfterhourEvent(string modId, string id, string locationId, Func<string> title, int durationDays, Func<string> description = null, IEnumerable<AfterhourEffect> effects = null, float dailyChancePercent = 0f, AfterhourEventTone? tone = null, Func<bool> canStart = null, Action onStart = null, Action onEnd = null, IEnumerable<AfterhourWeekday> weekdays = null, bool closesLocation = false)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:765>)
- `AfterhourEffect AfterhourEffect(Func<string> text, string modifierKey = null, float modifierValue = 0f, AfterhourEffectPolarity polarity = AfterhourEffectPolarity.Neutral)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:808>)
- `int RemoveAfterhourEvents(string modId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:813>)
- `bool StartAfterhourEvent(string eventId, int durationDays = 0)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:818>)
- `bool EndAfterhourEvent(string eventId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:823>)
- `void EndAllAfterhourEvents(string locationId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:828>)
- `bool IsAfterhourEventActive(string eventId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:833>)
- `List<string> GetActiveAfterhourEventIds(string locationId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:838>)
- `float GetAfterhourModifier(string locationId, string key)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:848>)
- `void AddLootEntry(string modId, string tableId, string itemId, float weight)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:853>)
- `void RemoveLootEntry(string modId, string tableId, string itemId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:858>)
- `void SetLootWeight(string modId, string tableId, string itemId, float weight)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:863>)
- `void ClearLootTable(string modId, string tableId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:868>)
- `void RegisterLootGroup(string modId, string groupId, params (string tableId, float weight)[] entries)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:873>)
- `void AddLootGroupEntry(string modId, string groupId, string tableId, float weight)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:878>)
- `void RemoveLootGroupEntry(string modId, string groupId, string tableId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:883>)
- `void SetLootGroupWeight(string modId, string groupId, string tableId, float weight)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:888>)
- `void ClearLootGroup(string modId, string groupId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:893>)
- `List<LootEntry> GetLootEntries(string tableId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:898>)
- `List<LootEntry> GetLootGroupEntries(string groupId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:903>)
- `string RollLootTable(string tableId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:908>)
- `string RollLootGroup(string groupId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:913>)
- `GameItem SpawnFromLootTable(string tableId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:918>)
- `GameItem SpawnFromLootGroup(string groupId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:923>)
- `bool RequestSteamAuthTicket(string serverIdentity, Action<byte[]> onTicket)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:928>)
- `void CancelSteamAuthTicket()` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:933>)
- `void SetModData(string modId, string key, string value)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:953>)
- `string GetModData(string modId, string key, string fallback = null)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:962>)
- `bool HasModData(string modId, string key)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:972>)
- `bool RemoveModData(string modId, string key)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:977>)
- `List<string> GetModDataKeys(string modId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:982>)
- `int ClearModData(string modId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:995>)
- `void SetModDataInt(string modId, string key, int value)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1011>)
- `int GetModDataInt(string modId, string key, int fallback = 0)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1016>)
- `void SetModDataFloat(string modId, string key, float value)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1026>)
- `float GetModDataFloat(string modId, string key, float fallback = 0f)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1031>)
- `void SetModDataBool(string modId, string key, bool value)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1041>)
- `bool GetModDataBool(string modId, string key, bool fallback = false)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1046>)
- `Coroutine StartCoroutine(string modId, IEnumerator routine)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1056>)
- `void StopCoroutine(string modId, Coroutine coroutine)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1066>)
- `void StopAllCoroutines(string modId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1076>)
- `Coroutine Delay(string modId, float seconds, Action action)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1082>)
- `bool RunInBackground(string modId, Action<CancellationToken> work, Action onFinished = null)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1092>)
- `void RunOnMainThread(string modId, Action action)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1127>)
- `void Expose(string modId, string key, object service)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1279>)
- `T Lookup<T>(string modId, string key)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1300>)
- `bool IsModRunning(string modId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1335>)
- `void OnMessage(string listenerModId, string channel, Action<string, object> handler)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1340>)
- `void OffMessage(string listenerModId, string channel, Action<string, object> handler = null)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1357>)
- `int SendMessage(string senderModId, string channel, object payload)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1369>)
- `string GetModFolder(string modId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1437>)
- `string GetModDataFolder(string modId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1442>)
- `bool ModFileExists(string modId, string relativePath)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1449>)
- `byte[] ReadModFileBytes(string modId, string relativePath)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1459>)
- `string ReadModFileText(string modId, string relativePath)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1469>)
- `AssetBundle LoadModAssetBundle(string modId, string relativePath)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1479>)
- `bool ModDataFileExists(string modId, string relativePath)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1489>)
- `byte[] ReadModDataFileBytes(string modId, string relativePath)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1499>)
- `string ReadModDataFileText(string modId, string relativePath)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1509>)
- `void WriteModDataFileBytes(string modId, string relativePath, byte[] bytes)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1519>)
- `void WriteModDataFileText(string modId, string relativePath, string text)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1527>)
- `bool DeleteModDataFile(string modId, string relativePath)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1535>)
- `List<string> ListModDataFiles(string modId)` · [ModHelper.cs](<D:/probably stolen code/Assembly-CSharp/ModHelper.cs:1547>)
