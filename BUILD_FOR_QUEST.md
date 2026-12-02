# How to build the flight sim for Meta Quest 3 / 3S

This guide turns the Unity project into an app (an `.apk` file) that runs on its own on a Meta Quest 3 or Quest 3S, with no PC or cable needed while you play.

## What you need

- **Unity 6000.5.5f1**, installed through Unity Hub. Other versions may upgrade or break the project.
- Unity's **Android Build Support** module, with **OpenJDK** and **Android SDK & NDK Tools** checked. To add it, go to Unity Hub → **Installs** → the gear icon next to 6000.5.5f1 → **Add modules**.
- A **Meta Quest 3 or 3S** with **developer mode** turned on (see below).
- A **USB-C cable that carries data**. Some charging-only cables won't work.

## 1. Open the project

1. In Unity Hub, click **Add** → **Add project from disk**.
2. Select the **`Flight Sim`** folder inside this repository, not the repository root.
3. Open it. The first open can take several minutes while Unity imports everything.

## 2. Build the APK

1. In Unity's menu bar, choose **Build → Build Quest APK (EnvTerrain)**.
2. Wait for the build to finish. The first build is slow because Unity switches the project to Android and compiles everything. Later builds are faster.
3. When the Console shows `Build Succeeded`, the app is at:

   ```text
   Flight Sim/Builds/FlightSim.apk
   ```

This menu item always builds the **EnvTerrain** scene, and it applies every Quest setting the app needs, so you don't have to change anything by hand. The `Builds` folder and `.apk` files are ignored by Git, so builds never get committed.

> **Don't use File → Build Profiles → Build.** The scene list there doesn't include EnvTerrain, so that build would open the wrong scene.

### Settings the build applies

For reference, these are the settings applied by **Build → Configure for Quest**, which the build runs automatically:

| Setting | Value |
| --- | --- |
| Platform | Android |
| Package name | `com.jack.flightsim` |
| App name | VR Flight Sim |
| Scripting backend | IL2CPP |
| Architecture | ARM64 |
| Minimum Android API | 29 |
| Graphics API | Vulkan |
| OpenXR features | Meta Quest Support, Oculus Touch Controller Profile |

The project also has fixed foveated rendering turned on for better performance in the headset.

## 3. Turn on developer mode (one time per headset)

1. Install the **Meta Horizon** app on your phone and sign in with the account the headset uses.
2. In the app, open **Devices** → select your headset → **Headset settings** → **Developer mode**, and turn it on. If Meta asks you to register as a developer, follow the prompts. It's free.
3. Restart the headset.

## 4. Install the app on the headset

1. Plug the headset into your computer with the USB-C cable.
2. Put the headset on. When it asks to **Allow USB debugging**, choose **Always allow from this computer**.
3. Install the APK using either option:

   **Option A: Meta Quest Developer Hub (easiest).** Download and install **Meta Quest Developer Hub** from Meta's developer website, then open it. It should list your headset. Drag `FlightSim.apk` onto the device panel.

   **Option B: command line.** Unity includes `adb`. In PowerShell, run the following, changing the first path if Unity is installed somewhere else:

   ```powershell
   & "C:\Program Files\Unity\Hub\Editor\6000.5.5f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe" install -r "Flight Sim\Builds\FlightSim.apk"
   ```

   It prints `Success` when the install is done.

## 5. Launch it

1. In the headset, open the **Library**.
2. Change the filter at the top right from **All** to **Unknown Sources**.
3. Select **VR Flight Sim**.

You can unplug the cable once the app is installed.

## Controls in the headset

The standalone app uses the **Quest controllers**. The browser control page described in [HOW_TO_LAUNCH_WEB_CONTROLS.md](HOW_TO_LAUNCH_WEB_CONTROLS.md) only works in the Unity Editor or a desktop build on the same computer. The headset can't reach it.

## If something goes wrong

- **No Build menu in Unity**: the project's editor scripts haven't compiled. Check the Console for red errors and fix those first.
- **Build fails mentioning Android, SDK, NDK, or JDK**: Android Build Support or one of its sub-modules is missing. Add them in Unity Hub (see [What you need](#what-you-need)) and restart Unity.
- **Console says "OpenXR settings for Android not found"**: open **Edit → Project Settings → XR Plug-in Management**. On the **Android** tab (the robot icon), check **OpenXR**, then build again.
- **Headset isn't detected**: try another cable or USB port, and make sure you accepted the **Allow USB debugging** prompt inside the headset. If you dismissed the prompt, unplug the cable and plug it back in to see it again.
- **Install fails with `INSTALL_FAILED_UPDATE_INCOMPATIBLE`**: an older copy was signed differently. Uninstall it first, then install again:

  ```powershell
  & "<path to adb.exe>" uninstall com.jack.flightsim
  ```

- **App isn't in the Library**: set the Library filter to **Unknown Sources**.
- **App opens to a black screen or returns to the home screen**: confirm **OpenXR** is checked on the Android tab of XR Plug-in Management, and that **Meta Quest Support** is enabled under **OpenXR** → **Android**. Rebuild and reinstall.
