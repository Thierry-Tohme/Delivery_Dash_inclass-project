# Delivery Dash — student setup

## Required software

- Unity Hub
- Unity **6000.3.11f1** (Unity 6.3 LTS)
- On Apple Silicon Macs, install Rosetta 2 if macOS or Unity asks for it.

## Open the project

1. Extract or copy the entire `Delivery Dash - Students` folder to a local folder such as `~/UnityProjects/`.
2. Avoid iCloud Drive, Dropbox, OneDrive, or another folder that can offload files while Unity is running.
3. In Unity Hub, choose **Add > Add project from disk** and select the project folder.
4. Open it with Unity `6000.3.11f1` and allow the first import to finish.
5. Open `Assets/Scenes/SampleScene.unity` and press Play.

The first import takes longer because generated folders such as `Library` are intentionally not included. Do not copy a `Library`, `Temp`, `Logs`, or `UserSettings` folder from another computer.

## Controls

- Drive: **W/A/S/D**
- Collect the pink package and deliver it to the customer.

## If Unity reports a stale build-backend error

Close Unity, delete only the generated `Library` folder, and reopen the project. Never delete `Assets`, `Packages`, or `ProjectSettings`.
