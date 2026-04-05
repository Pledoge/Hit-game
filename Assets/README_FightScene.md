# 对打场景设置指南

## 场景概述

这个场景包含两个使用 Punching 模型的拳击手，可以进行对打并有血条显示。

## 主要功能

### 1. 第一人称视角摄像机
- 摄像机跟随 Fighter1 的头部位置
- 自动看向对手 Fighter2
- 平滑过渡效果

### 2. 拳击手位置
- Fighter1 位置: (-1.5, 0, 0)
- Fighter2 位置: (1.5, 0, 0)
- 平台尺寸: 8 x 1 x 6

### 3. 血条系统
- 顶部显示两个拳击手的血条
- Fighter1: 红色血条 (左侧)
- Fighter2: 蓝色血条 (右侧)
- 每次受击扣除 10 点血量

### 4. 动画系统
- Idle: 待机姿势（第一帧姿态）
- Punch: 出拳动画

## 控制说明

| 按键 | 动作 | 拳击手 |
|------|------|--------|
| **A** | 出拳 | Fighter1 (左侧/红色) |
| **L** | 出拳 | Fighter2 (右侧/蓝色) |

## 文件清单

```
Assets/
├── SceneSetup.cs           # 场景设置脚本
├── CameraFollow.cs         # 摄像机跟随脚本
├── FighterPunch.cs        # 出拳和伤害检测
├── FighterHealth.cs       # 血量管理
├── Fighter1Controller.cs  # Fighter1 控制器
├── Fighter2Controller.cs  # Fighter2 控制器
├── PunchingModel/
│   ├── Punching.fbx
│   ├── PunchController.controller
│   ├── mixamo.com.anim    # 出拳动画
│   └── IdlePose.anim      # 待机姿势
└── README_FightScene.md
```

## 技术细节

### CameraFollow 组件
- 跟随 Fighter1 的头部
- 平滑过渡到目标位置
- 自动看向对手

### FighterHealth 组件
- 管理血量（最大值 100）
- 更新血条 UI
- 显示伤害信息

### FighterPunch 组件
- 触发出拳动画
- 检测攻击范围
- 在出拳动作的特定帧造成伤害

### 伤害系统
- 攻击范围: 1.5 单位
- 伤害值: 10 点
- 伤害检测时机: 出拳动画的 0.1-0.2 秒

## 使用方法

1. 创建空对象 "SceneManager"
2. 添加 SceneSetup.cs 脚本
3. 运行游戏
4. 按 A/L 键控制拳击手出拳
