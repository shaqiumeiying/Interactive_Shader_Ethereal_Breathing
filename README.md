<h1 align="center">🌫️ Ethereal Breathing</h1>

<p align="center">
  <em>A VR shader that breathes with you and answers your gaze.</em>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Unity-2022.3%20LTS-000?logo=unity&logoColor=white" alt="Unity">
  <img src="https://img.shields.io/badge/Shader%20Graph-URP-4B0082" alt="Shader Graph">
  <img src="https://img.shields.io/badge/VR-XR%20Toolkit-1E90FF" alt="VR">
  <img src="https://img.shields.io/badge/input-microphone-FF6B6B" alt="Microphone">
  <img src="https://img.shields.io/badge/license-MIT-green" alt="License">
</p>

<p align="center">
  <video src="https://github.com/shaqiumeiying/Interactive_Shader_Ethereal_Breathing/raw/main/Images/interactive_env.mp4" width="720" controls></video>
</p>

---

## ✨ Overview

**Ethereal Breathing** is a real-time VR shader that responds to two of the most
intimate human signals — **where you look** and **how you breathe**. As you turn your
head, the surface blooms toward your gaze; as you breathe, your own breath drives the
material's rhythm through the headset's microphone. A static material becomes something
quietly alive, breathing in sync with the person wearing the headset.

## 🌀 Features

- **Gaze-reactive** — tracks the VR headset's orientation, blooming and shifting the shader toward wherever you look
- **Breath-driven animation** — the headset microphone picks up your breathing and feeds it into the shader, driving displacement, opacity, and color in real time
- **Ethereal aesthetic** — a soft, translucent, volumetric look built entirely in Shader Graph
- **Built for immersion** — designed to be experienced in VR, live and responsive

## 🎥 Demo

<p align="center">
  <img src="Images/interactive_env.gif" width="720" alt="Ethereal Breathing demo">
</p>

## 🛠️ Built With

- **Unity** — Universal Render Pipeline (URP)
- **Shader Graph** — all shading and animation authored visually
- **XR** — headset orientation for gaze input
- **Microphone input** — real-time breath detection

## 🚀 Getting Started

### Prerequisites
- Unity (2022.3 LTS recommended) — install via [Unity Hub](https://unity.com/download)
- A VR headset with a microphone
- Microphone permission enabled

### Run it
```bash
git clone https://github.com/shaqiumeiying/Interactive_Shader_Ethereal_Breathing.git
```
1. Open **Unity Hub** → **Add** → select the cloned folder
2. Let Unity import the project
3. Open the main scene in `Assets/`
4. Connect your VR headset and press ▶ **Play**
5. Allow microphone access when prompted, then look around and breathe

## 🎮 How to Interact

| Input | Response |
|-------|----------|
| 👀 Head / gaze direction | The shader blooms and shifts toward where you look |
| 🌬️ Breathing (via mic) | Your breath drives the material's pulse, opacity, and color |

## 📁 Project Structure

```
Assets/           # Scenes, Shader Graphs, materials, scripts
Packages/         # Unity package manifest
ProjectSettings/  # Unity project configuration
```

## 🙏 Credits

Created by [**@shaqiumeiying**](https://github.com/shaqiumeiying).

## 📄 License

Released under the MIT License — see [`LICENSE`](LICENSE) for details.