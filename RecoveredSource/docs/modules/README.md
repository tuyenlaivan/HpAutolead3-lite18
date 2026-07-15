# Danh mục mô-đun

| Mô-đun | Tài liệu | Lớp chính |
|---|---|---|
| UI và điều phối | [UI_ORCHESTRATION.md](UI_ORCHESTRATION.md) | `Program`, `Form1Reg`, `OfferOption` |
| Thiết bị và điều khiển | [DEVICE_CONTROL.md](DEVICE_CONTROL.md) | `command`, `DeviceCommunicator`, `commandResult` |
| Kịch bản và workflow | [SCRIPT_WORKFLOW.md](SCRIPT_WORKFLOW.md) | `ScriptEntity`, `offerItem`, `RunData` |
| Ứng dụng và trạng thái | [APP_STATE.md](APP_STATE.md) | `app`, `appDetail`, `backup` |
| Network và truyền tệp | [NETWORK_FILE_TRANSFER.md](NETWORK_FILE_TRANSFER.md) | `sshcommand`, `SshChecker`, `NetworkHelper` |
| Hồ sơ thiết bị | [DEVICE_PROFILE.md](DEVICE_PROFILE.md) | `iDevice`, `DeviceGeneral`, `DeviceScreen` |
| HTTP và tích hợp | [HTTP_INTEGRATIONS.md](HTTP_INTEGRATIONS.md) | `RequestsClient`, API DTO, `UpdateHelpter` |
| Hạ tầng dùng chung | [INFRASTRUCTURE.md](INFRASTRUCTURE.md) | `ThreadManager`, `DataConfig`, crypto helpers |

Hai form lớn `Form1.cs` và `Form1Reg.cs` có nhiều phần trùng nhau. Entry point hiện dùng `Form1Reg`; tài liệu coi đây là implementation chính.

Danh sách lớp và model đầy đủ: [CLASS_INVENTORY.md](CLASS_INVENTORY.md).
