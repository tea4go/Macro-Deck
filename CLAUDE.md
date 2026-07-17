# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 项目概述

Macro Deck 是一个基于 .NET 10 的 Windows 桌面应用程序，提供可编程的虚拟按钮面板系统。采用混合架构：桌面应用 + 内嵌 WebSocket 服务器，支持移动客户端/设备通过局域网连接并控制。

**核心技术栈**：WPF/WinForms（GUI）、ASP.NET Core（WebSocket 服务器）、Cottle（模板引擎）、SQLite（变量存储）、Serilog（日志）。

## 常用命令

### 构建与运行
```powershell
# 构建并发布到默认安装目录（需要管理员权限）
.\run_win.ps1 -Build

# 构建并运行
.\run_win.ps1 -Build -Run

# 便携模式运行（数据存于程序目录的 Data 子目录）
.\run_win.ps1 -Run -Portable

# 直接运行（标准模式，数据存于 %APPDATA%\Macro Deck）
.\run_win.ps1 -Run
```

### 测试
```bash
# 运行单元测试（需要 .NET 10 SDK）
dotnet test tests/MacroDeck.Tests/MacroDeck.Tests.csproj

# 端到端冒烟测试（需本地 GUI 环境）
powershell -ExecutionPolicy Bypass -File .\test-macrodeck.ps1
```

### 从 CI 安装
```powershell
# 安装最近一次成功的 CI 构建产物
.\update-macrodeck-local.ps1 -Install

# 触发新构建并安装
.\update-macrodeck-local.ps1 -Build
```

## 核心架构

### 应用启动流程
`Program.cs` → `MacroDeck.cs`（应用主控）→ 初始化路径/日志/配置 → `MacroDeckServer.cs`（启动 WebSocket）→ `PluginManager.cs`（加载插件）→ `ProfileManager.cs`（加载配置文件）→ `MainWindow.cs`（显示主窗口）

### 关键组件
- **MacroDeckServer**：WebSocket 服务器，处理设备连接、按钮事件、配置下发
- **ProfileManager**：配置文件管理（JSON 持久化），支持文件夹树、窗口焦点触发规则
- **PluginManager**：插件加载与生命周期管理，支持从 ZIP 安装/更新
- **VariableManager**：变量系统（SQLite 存储），与 Cottle 模板联动
- **DeviceManager**：设备配对与管理，维护已知设备列表
- **EventManager**：事件派发系统，触发插件动作执行

### 插件系统
- 插件继承 `MacroDeckPlugin` 基类，通过 `extension.json` 清单描述
- 内置插件位于 `InternalPlugins/`：ActionButton（按钮动作）、Variables（变量操作）、Folder（文件夹切换）、Device（设备控制）
- 插件动作通过 `IMacroDeckAction` 接口实现，支持配置 UI（`ActionConfigControl`）

### 配置文件结构
- `%APPDATA%\Macro Deck\config.json`：主配置
- `%APPDATA%\Macro Deck\profiles\*.json`：配置文件（按钮、文件夹、动作）
- `%APPDATA%\Macro Deck\devices.json`：已知设备列表
- `%APPDATA%\Macro Deck\variables.db`：SQLite 变量数据库

### WebSocket 消息协议
客户端发送消息包含 `Method` 字段：
- `CONNECTED`：设备握手，传递 API 版本、客户端 ID、设备类型、令牌
- `BUTTON_PRESS/BUTTON_RELEASE/BUTTON_LONG_PRESS`：按钮事件
- `GET_BUTTONS`：请求按钮列表

服务器响应包含设备状态、按钮更新、文件夹切换等。

### 模板渲染
使用 Cottle 模板语法，变量通过 `{{变量名}}` 注入。`TemplateManager.cs` 管理模板解析与渲染，支持自定义函数（时间戳、定时器等）。

## 开发注意事项

- **GUI 调试**：主窗口在 `GUI/MainWindow.cs`，视图系统支持动态切换（DeckView/DeviceManagerView/ExtensionsView/SettingsView/VariablesView）
- **日志位置**：`%APPDATA%\Macro Deck\logs\`，使用 Serilog 记录
- **版本号**：`MacroDeck.csproj` 中 `VersionPrefix` 为 2.15.0，`BetaNumber` 自动生成（UTC 时间戳）
- **安全模式**：插件加载失败时自动进入安全模式，阻止危险更改保存
- **并发控制**：`ProfileManager.SaveProfile()` 使用锁保护，`UpdateService` 使用信号量避免并发更新

## 测试覆盖
- 单元测试：`tests/MacroDeck.Tests/`，覆盖变量名规范化、字符串加解密、模板渲染、条件动作序列化
- E2E 测试：`test-macrodeck.ps1`，验证端口、REST API、WebSocket 握手、启动日志

## 关联客户端项目

本仓库为桌面服务端。手机端客户端在以下两个独立仓库：

- **Android / iOS 客户端**：`C:\MyWork\GitCode\Macro-Deck-Client-App`（Ionic + Angular + Capacitor，含 `android/`、`ios/` 原生工程）
- **HarmonyOS 客户端**：`C:\MyWork\GitCode\Macro-Deck-Client-Hap`（ArkTS，hvigor 构建）

**同步修改约定**：涉及手机端行为的改动（如 WebSocket 消息协议、握手字段、按钮事件、配对流程等），必须在安卓（App）与鸿蒙（Hap）两个客户端仓库同步实现，避免两端协议或行为不一致。修改一端后需检查另一端是否需要对应更新。
