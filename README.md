![Starter Samples Banner](./Documentation/Medias/banner.png "StarterSamples")

# Unity Starter Samples
The starter samples you will find here are to help you navigate and understand our APIs with more flexibility. We encourage you to look into them, test them out and inspire yourself on how the APIs can be used in your own project.

This project was built using the [Unity engine](https://unity.com/download).

## Getting The Code
Clone this repo using the "Code" button above, or this command:
```sh
git clone https://github.com/oculus-samples/Unity-StarterSamples.git
```

## How to run the project in Unity
1. Make sure you're using  *Unity 6000.0.66f2* or newer.
2. In the Project window, navigate to [Assets/StarterSamples/Usage](Assets/StarterSamples/Usage).
3. Click on individual scenes.
4. Click **Play** button to explore scene functionality in Unity.

## How to test on device
1. Navigate to **Meta** > **Samples** > **Build Starter Scene** to build an APK that will launch the **Starter Scene**.
    <div style="margin-left: 4.5em;"><img src="./Documentation/Medias/buildsamples.png" width="300"></div>
    * In this apk you will be able to cycle through the different sample scenes to test them out on device.
2. Navigate to the `Unity-StarterSamples` folder and copy the `StartScene.apk` to your device using [Meta Quest Developer Hub](https://developers.meta.com/horizon/documentation/unity/ts-mqdh-deploy-build/).

## SDK Dependencies
All Meta SDKs can be found in the [Unity Asset Store](https://assetstore.unity.com/publishers/25353).
This project depends on SDKs defined in the [Packages/manifest.json](./Packages/manifest.json):
* [Meta XR Core SDK](https://assetstore.unity.com/packages/tools/integration/meta-xr-core-sdk-269169)

## Integrate Samples to your own project
1. Make sure your project uses the same SDK version
2. Move the samples to your project
   <details>
      <summary><b>Copy Samples directory</b></summary>

      + Copy [Assets/StarterSamples](./Assets/StarterSamples) directory to your own project
    </details>
    <details>
      <summary><b>Create UnityPackage and Import it</b></summary>

      1. Open Unity-StarterSamples project in Unity
      2. Right-click on [Assets/StarterSamples](./Assets/StarterSamples) and select <i>Export Package...</i>
      3. Save package in an easy location to retrieve
      4. Open your own project (where you want the samples to be added)
      5. Click on <i>Assets->Import Package->Custom Package...</i> from the menu bar
      6. Find the package we saved in step 3 and click <i>Open</i>
    </details>

## License

The majority of Starter Samples is licensed under the [MIT LICENSE](./LICENSE); however, files from [Audio360](./Assets/StarterSamples/Core/Video/Plugins/Android/Audio360) are licensed under their respective licensing terms.

## Meta VR AI tooling

With Node.js installed, run the current CLI and configure your AI agent:

```sh
npx -y metavr@latest init
```

Or install the native Meta VR CLI from the public installer:

macOS / Linux:

```sh
curl -fsSL https://developers.meta.com/vr/install-cli/ | sh
```

Windows PowerShell:

```powershell
iwr -useb https://developers.meta.com/vr/install-cli/windows/ | iex
```

After a native install, run `metavr init` to configure your AI agent.

The native CLI runs without Node.js; invoking it through `npx` requires Node.js. `metavr init` sets up global agent configuration; it does not rewrite checked-in project MCP files.
