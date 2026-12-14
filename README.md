# RT_Mod_RuntimeBluePrintComparer

1. Cache runtime flags/etudes and compare them later to find those flags/etudes changed in game progression.
2. Export blueprints relative to actions in a readable format. Make it easier to find "who touched my flag?".

# Introduction

This mod was made to meet the need of my another mod(SkipPuzzle[https://github.com/chen8chen6/RT_Mod_SkipPuzzle]). By caching and comparing blueprints before/after solving a puzzle, I could easily find relative flags. By searching these flags in exported lists, it took me minutes, instand of hours, to find blueprints I needed to modify.

If you are a mod author and has similar problem, this mod may help you, as it helped me.

If you are not a mod author but are interested in hacking game progression with blueprints, this mod is also a good tool to start.

# UI
![UI image](https://github.com/chen8chen6/RT_Mod_RuntimeBluePrintComparer/raw/main/Image/UI.jpg)
|Element      |Description  |
|:------------|-------------|
|1. Cache|This button caches current status of all flags/etudes, s.t. users can compare them later. |
|2. Compare|This button compares current status of flags/etudes with the cached. Comparing Result is displayed in "Result" Area. |
|3. All|This button exports all supported blueprints to local files. |
|4. Result|This button exports Comparing Result to local file. |
|5. Open Dir|This button opens the exported path with explorer. |
|6. Status|This status bar displays, literally, status. |
|7. Result|This area displayes Comparing Result. |

# Functions
1. Cache & Compare: Find the flag of the shuttle num in Rykad Minoris and save all of nobilities, citizens, and the reactor.
	1. After dealing with the chaos space marine and returning to your flagship. Open the mod page and click "Cache".

	2. In game dialog, choose "Save the reactor" and refuse Heinrix. Open the mod page and click "Compare". The result should be as below: 
	```
	----- Flag Changed -----
	7c180edd0c624659b4284d8b5a2e83a6  NomosLearning_Hope              :   2 -> 3
	2324adb1a43b4604be331c91efd0b3e7  ShuttlesEvac                    :   3 -> 1
	
	----- Etude Changed -----
	73351feded8f493c8ebf4842ea6ce73d  RaycadCorruptedShip             : (Not Started) -> (Started)
	c4307a20497e482a8ecc56487bae473f  RaycadReactorSaved              : (Not Started) -> (Started)
	```

	3. Luckily these names are quite clear. "ShuttlesEvac" means the num of shuttles left used to evac. It decreases from 3 to 1. If we change it back to 3, we will have enough shuttles to evac citizens and nobilities later.

	4. Switch to ToyBox mod. Click "Search 'n Pick" tag. Then search "ShuttlesEvac", or its guid("2324adb1a43b4604be331c91efd0b3e7"). Change its value to 3. Go back to game, and we can choose to save both citizens and nobilities.

	5. The comparing result also shows the game records if reactor is saved with etude "RaycadReactorSaved". Therefore, if we want to boom Rykad but save the reactor, we can boom Rykad in dialog, and set "RaycadReactorSaved" to "Started" with ToyBox.

	* Note: If the result length is over 2048 bytes, this text area only shows part of it. You can click "Result" button to export it to local file.

2. Export Blueprints: Search blueprints relative to a puzzle(Navigator's Station - Reagent Mixing) in exported list and find a method to skip this puzzle.
	1. Click "Cache" before adding any reagent, then click "Compare" after adding. We can find a flag named "RightMixingProgression" changes from 0 to 1.

	2. Open mod page. Click "All" to export all supported blueprints. Click "Open Dir" to open the exported path. Search "RightMixingProgression" inside and we can find 2 relative ActionsHolders:

	```
	----------  Reagent2Container_Action          ----------
	Guid: bf38542ad63a4432a4eb959ec86ba55a
	0: (IncrementFlagValue) Increment unlocked flag value (RightMixingProgression)(1)
	1: (Conditional) Check (Flag RightMixingProgression value is in range [4;999]),
		ifTrue:
		0: (HideMapObject) Show Object from scene Mix
		1: (HideMapObject) HideObject from scene Reagent1Container_Catalisator
		2: (HideMapObject) HideObject from scene Reagent2Container_Metall
		3: (HideMapObject) HideObject from scene Reagent4Container_Blood
		4: (HideMapObject) HideObject from scene Reagent3Container_Programm
	
	----------  Reagent2Container_ActionRemove    ----------
	Guid: 44660b27c0be4e3180792795de14a840
	0: (IncrementFlagValue) Increment unlocked flag value (RightMixingProgression)(-1)
	1: (HideMapObject) HideObject from scene Mix
	```

	3. They work as the pseudo code below:

	```C
	//Add reagent to container
	void Reagent2Container_Action()
	{
		++RightMixingProgression;
		if ( 4 <= RightMixingProgression && RightMixingProgression <= 999)
		{
			//In fact, It shows/hides the "Interact" button of these objects
			ShowObject(Mix);
			HideObject(Catalisator, Metall, Blood, Programm);
		}
	}
	
	//Remove reagent from container
	void Reagent2Container_ActionRemove()
	{
		--RightMixingProgression;
		HideObject(Mix);
	}
	```
	
	4. The ActionsHolders above are triggered in game as "Players add 4 reagents to containers. 'Add reagent' buttons disappear. 'Mix' button appears".

	5. So who controls the mixing result? There are 3 methods to find it:
		1. According to names of the ActionsHolders above, assume that relative blueprints has similar names. Search "Reagent2".
		2. The names of some objects in the ActionsHolders above are quite unique, and may appear in relative blueprints. Search "Reagent1Container_Catalisator".
		3. Relative blueprints may appear close to each other in exported list. Just look around.

	6. No matter which method we use, it leads us to a ActionsHolder named "Reagent2MixRight_CheckPassedActions":

	```
	----------  Reagent2MixRight_CheckPassedActions               ----------
	Guid: 2525cfc3d08247d0a4534ee4336f0dba
	0: (Conditional) Check (Item First item from Reagent1Container_Catalisator blueprint is Ingridient1) and (Item First item from Reagent2Container_Metall blueprint is Ingridien_AdamantiumDust) and (Item First item from Reagent4Container_Blood blueprint is StrangeFlesh) and (Item First item from Reagent3Container_Programm blueprint is Programm1),
		ifTrue:
		0: (PlayCutscene) Play scene MutantBloodLoot
		ifFalse:
		0: (Conditional) Check (Item First item from Reagent1Container_Catalisator blueprint is Ingridient2) and (Item First item from Reagent2Container_Metall blueprint is Ingridien_CrystallDust) and (Item First item from Reagent4Container_Blood blueprint is MutantFlesh) and (Item First item from Reagent3Container_Programm blueprint is Programm3),
			ifTrue:
			0: (PlayCutscene) Play scene WierdLoot
			ifFalse:
			0: (PlayCutscene) Play scene MachineBlowUp
	1: (HideMapObject) HideObject from scene Mix
	```

	7. It works as the pseudo code below:

	```C
	//Click "Mix" button
	void Reagent2MixRight_CheckPassedActions()
	{
		if (IsCombination_1())
			PlayScene(MutantBloodLoot);
		else if (IsCombination_2())
			PlayScene(WierdLoot);
		else
			PlayScene(MachineBlowUp);
		HideObject(Mix);
	}
	```

	8. This is the ActionsHolder we are looking for. It checks reagent combination and detemines if we should get our reward.

	9. "MutantBloodLoot" and "WierdLoot" are 2 playable cutscenes. Search them in toybox. Click "play", and we can get our rewards without mixing reagents.

	10. We can also made a mod to skip this puzzle by changing the progression to "Get both rewards by interacting with any reagent device", as below.
	
	```C
	//Add reagent to container
	void Reagent2Container_Action()
	{
		PlayScene(MutantBloodLoot);
		PlayScene(WierdLoot);
	}
	```

	11. There are some other situations we should consider, and the final code is here: https://github.com/chen8chen6/RT_Mod_SkipPuzzle/blob/main/SkipPuzzle/MainCampaign/EuracV.cs

	* Note: If you change a lot of blueprints in your mod, but do not like checking them one by one in ToyBox, you can check them in exported files.

# Installation:

Method 1:

1. Open the zip file, click "Extract to...".
2. Input `"%userprofile%\AppData\LocalLow\Owlcat Games\Warhammer 40000 Rogue Trader\UnityModManager\RuntimeBlueprintComparer"` for target path. Press "Enter".
3. If everything goes right, the `"RuntimeBlueprintComparer.dll"` file's location should be `"UnityModManager\RuntimeBlueprintComparer\RuntimeBlueprintComparer.dll"`.


-- OR --


Method 2:

1. Download and install the ModFinder[https://www.nexusmods.com/warhammer40kroguetrader/mods/146].
2. Find "RuntimeBlueprintComparer" and press "Install".

# Special Thanks

All contributers of ToyBox[https://www.nexusmods.com/warhammer40kroguetrader/mods/1]

# RT_Mod_RuntimeBluePrintComparer

1. 缓存任意时刻的flag/etude状态, 供之后做对比, 指出哪些flag/etude在游戏流程中被改动.
2. 以可读性较高的方式导出动作相关的蓝图列表, 方便查询"谁动了我的flag?".

# 简介
这个Mod诞生自我的另一个Mod(SkipPuzzle[https://github.com/chen8chen6/RT_Mod_SkipPuzzle]). 当时, 我在寻找谜题相关的蓝图时, 常常要花几个小时猜测关键词搜索, 运气不好时甚至要遍历所有ActionsHolder.

于是我做出了这个mod, 通过缓存并对比解谜前后的蓝图缓存, 马上就可以知道相关的flag有哪些, 再把找到的flag放到导出的动作列表里一搜索, 立刻就能知道控制这些flag的actionsHolder有哪些. 通过这种方式, 原本耗费几个小时的工作, 现在缩减到了只要几分钟.

如果你是个Mod作者, 而且遇到了和我相似的问题, 那这个Mod也许也能帮到你.

即使你不是Mod作者, 但对通过蓝图修改游戏流程有兴趣, 那这个Mod也能有帮助.

# 界面
![UI image](https://github.com/chen8chen6/RT_Mod_RuntimeBluePrintComparer/raw/main/Image/UI.jpg)
|元素          |描述          |
|:------------|-------------|
|1. Cache|该按钮将当前Flag/Etude状态缓存下来, 供之后对比.|
|2. Compare|该按钮将当前Flag/Etude与缓存进行对比, 并将结果显示在Result区域.|
|3. All|该按钮将支持的蓝图导出到本地文件.|
|4. Result|该按钮将对比结果导出到本地文件.|
|5. Open Dir|该按钮打开导出目录.|
|6. Status|该状态栏显示命令执行状态.|
|7. Compare Result|该区域显示对比结果.|

# 功能
1. 缓存 & 对比: 找到储存小莱卡德穿梭机数量的flag, 同时救下贵族, 平民, 以及反应堆.
	1. 游戏流程推进到小莱卡德撤离, 打开Mod界面, 选择 "Cache" 缓存当前flag/etude

	2. 游戏中选择"拯救反应堆", 这时打开Mod界面,选择 "Compare" 得到如下对比结果:
	```
	----- Flag Changed -----
	7c180edd0c624659b4284d8b5a2e83a6  NomosLearning_Hope              :   2 -> 3
	2324adb1a43b4604be331c91efd0b3e7  ShuttlesEvac                    :   3 -> 1
	
	----- Etude Changed -----
	73351feded8f493c8ebf4842ea6ce73d  RaycadCorruptedShip             : (Not Started) -> (Started)
	c4307a20497e482a8ecc56487bae473f  RaycadReactorSaved              : (Not Started) -> (Started)
	```

	3. 这几个flag/etude的命名还算清晰. ShuttlesEvac表示用于撤离的穿梭机数量从3下降到了1. 把它从1改回3, 接下来我们就有足够的穿梭机来撤离平民和贵族了.

	4. 打开ToyBox, 选择 "Search 'n Pick" 功能, 在搜索栏中输入 "ShuttlesEvac", 或者它的guid("2324adb1a43b4604be331c91efd0b3e7"), 把数量重新改到3. 再选择 "拯救平民" 和 "拯救贵族" 时, 就不会提示穿梭机不足了.

	5. 从上面的对比结果, 我们也可以看出游戏通过 "RaycadReactorSaved" 这个etude来记录反应堆是否撤离. 所以想炸球又想保留反应堆的话, 在对话选择炸球后, 用ToyBox把RaycadReactorSaved设为Started就好.

	* 注: 如果对比结果太长, Mod界面不会完全显示, 需要点击 "Result" 按钮导出到本地文件查看.

2. 导出蓝图: 在导出文件里搜索谜题(导航者星站 - 试剂混合)相关的蓝图, 想办法跳过该谜题.
	1. 在投入原料前点击"Cache", 然后在投入原料后点击"Compare", 就能发现一个叫 "RightMixingProgression" 的 flag 从 0 变成了 1.

	2. 打开Mod界面, 选择 "All" 导出所有受支持的蓝图, 点击 "Open Dir" 打开导出目录. 在其中搜索 "RightMixingProgression", 可以找到2个相关的ActionsHolder.

	```
	----------  Reagent2Container_Action          ----------
	Guid: bf38542ad63a4432a4eb959ec86ba55a
	0: (IncrementFlagValue) Increment unlocked flag value (RightMixingProgression)(1)
	1: (Conditional) Check (Flag RightMixingProgression value is in range [4;999]),
		ifTrue:
		0: (HideMapObject) Show Object from scene Mix
		1: (HideMapObject) HideObject from scene Reagent1Container_Catalisator
		2: (HideMapObject) HideObject from scene Reagent2Container_Metall
		3: (HideMapObject) HideObject from scene Reagent4Container_Blood
		4: (HideMapObject) HideObject from scene Reagent3Container_Programm
	
	----------  Reagent2Container_ActionRemove    ----------
	Guid: 44660b27c0be4e3180792795de14a840
	0: (IncrementFlagValue) Increment unlocked flag value (RightMixingProgression)(-1)
	1: (HideMapObject) HideObject from scene Mix
	```

	3. 把它转换成容易理解的伪代码, 即为

	```C
	//对应将原料投入容器
	void Reagent2Container_Action()
	{
		++RightMixingProgression;
		if ( 4 <= RightMixingProgression && RightMixingProgression <= 999)
		{
			//实际上, 显示和隐藏的是这些物体的交互按钮
			ShowObject(Mix);
			HideObject(Catalisator, Metall, Blood, Programm);
		}
	}
	
	//对应将原料移出容器
	void Reagent2Container_ActionRemove()
	{
		--RightMixingProgression;
		HideObject(Mix);
	}
	```
	
	4. 上面2个ActionsHolder就对应着 "玩家将4种原料投入容器, '投料' 按钮消失, '混合' 按钮出现" 的流程. 

	5. 那混合结果又是在哪里控制的呢? 有3种搜索方案:
		1. 根据已发现的ActionsHolder名称, 猜测该谜题相关的蓝图有类似的名称, 搜索"Reagent2".
		2. 新引入的变量中, 有些名称较有辨识性, 搜索"Reagent1Container_Catalisator".
		3. 同一谜题的蓝图会在导出列表里集中出现. 在该ActionsHolder前后文本直接找找.

	6. 无论采用哪种方案, 最终都会把我们引向一个叫"Reagent2MixRight_CheckPassedActions"的ActionsHolder:

	```
	----------  Reagent2MixRight_CheckPassedActions               ----------
	Guid: 2525cfc3d08247d0a4534ee4336f0dba
	0: (Conditional) Check (Item First item from Reagent1Container_Catalisator blueprint is Ingridient1) and (Item First item from Reagent2Container_Metall blueprint is Ingridien_AdamantiumDust) and (Item First item from Reagent4Container_Blood blueprint is StrangeFlesh) and (Item First item from Reagent3Container_Programm blueprint is Programm1),
		ifTrue:
		0: (PlayCutscene) Play scene MutantBloodLoot
		ifFalse:
		0: (Conditional) Check (Item First item from Reagent1Container_Catalisator blueprint is Ingridient2) and (Item First item from Reagent2Container_Metall blueprint is Ingridien_CrystallDust) and (Item First item from Reagent4Container_Blood blueprint is MutantFlesh) and (Item First item from Reagent3Container_Programm blueprint is Programm3),
			ifTrue:
			0: (PlayCutscene) Play scene WierdLoot
			ifFalse:
			0: (PlayCutscene) Play scene MachineBlowUp
	1: (HideMapObject) HideObject from scene Mix
	```

	7. 同样, 把它转换成容易理解的伪代码:

	```C
	//对应点击"合成"按钮
	void Reagent2MixRight_CheckPassedActions()
	{
		if (IsCombination_1())
			PlayScene(MutantBloodLoot);
		else if (IsCombination_2())
			PlayScene(WierdLoot);
		else
			PlayScene(MachineBlowUp);
		HideObject(Mix);
	}
	```

	8. 可以看出, 这个ActionsHolder负责检测原料组合, 并决定合成结果.

	9. "MutantBloodLoot" 和 "WierdLoot" 是2个可播放的cutscene. 用Toybox找到它们然后点击 "Play". 原本在场景隐藏的合成药剂就直接出现了.

	10. 要制作mod跳过这个谜题的话, 我们可以将流程修改为: "投入任意原料后, 直接获取两种合成试剂", 即:
	
	```C
	//对应将原料投入容器
	void Reagent2Container_Action()
	{
		PlayScene(MutantBloodLoot);
		PlayScene(WierdLoot);
	}
	```

	11. 实际情况需要考虑到两个Scene同时播放会有运镜异常, 以及防止重复获取奖励, 最终代码见: https://github.com/chen8chen6/RT_Mod_SkipPuzzle/blob/main/SkipPuzzle/MainCampaign/EuracV.cs

	* 注: 如果你修改了一堆蓝图, 又不想在ToyBox挨个检查, 也可以通过导出列表的方式简化复核流程.

# 安装:

方法1:

1. 打开压缩文件, 选择 "解压到...".
2. 目标路径填入 `"%userprofile%\AppData\LocalLow\Owlcat Games\Warhammer 40000 Rogue Trader\UnityModManager\RuntimeBlueprintComparer"`, 按回车键确认.
3. 一切顺利的话, `"RuntimeBlueprintComparer.dll"`所在位置应该是`"UnityModManager\RuntimeBlueprintComparer\RuntimeBlueprintComparer.dll"`.


-- OR --


方法2:

1. 下载ModFinder[https://www.nexusmods.com/warhammer40kroguetrader/mods/146].
2. 找到"RuntimeBlueprintComparer" Mod并点击"Install"安装.

# 特别感谢

ToyBox的所有贡献者们[https://www.nexusmods.com/warhammer40kroguetrader/mods/1]
