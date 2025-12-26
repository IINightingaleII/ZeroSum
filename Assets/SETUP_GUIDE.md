# Project Zero Sum - Unity Editor Setup Guide

Panduan lengkap untuk setup scene di Unity Editor setelah semua scripts terinstall.

## Prerequisites

Pastikan packages berikut sudah terinstall via Package Manager (Window > Package Manager):

| Package | Status |
|---------|--------|
| Input System | ✅ Already Installed |
| Universal RP | ✅ Already Installed |
| TextMeshPro | Install jika belum ada |
| Cinemachine | **INSTALL** |
| ProBuilder | **INSTALL** (opsional untuk map) |

---

## Step 1: Create The Prototyping Box Map

### Option A: Using ProBuilder (Recommended)

1. Window > ProBuilder > ProBuilder Window
2. Click **New Shape** > **Cube**
3. Set scale to `(20, 1, 20)` untuk floor
4. Position di `(0, -0.5, 0)`
5. Create 4 wall cubes:
   - Front: Position `(0, 2, 10)`, Scale `(20, 5, 1)`
   - Back: Position `(0, 2, -10)`, Scale `(20, 5, 1)`
   - Left: Position `(-10, 2, 0)`, Scale `(1, 5, 20)`
   - Right: Position `(10, 2, 0)`, Scale `(1, 5, 20)`

### Option B: Using Primitives

1. GameObject > 3D Object > Cube
2. Rename to "Floor"
3. Scale to `(20, 1, 20)`
4. Create walls menggunakan cara yang sama

### Material (Optional)

1. Create > Material > nama "GridMaterial"
2. Set Shader ke Universal Render Pipeline/Lit
3. Set Base Color ke dark gray `#2A2A2A`
4. Apply ke semua surfaces

---

## Step 2: Create Player

### 2.1 Create Player GameObject

1. GameObject > 3D Object > Capsule
2. Rename to **"Player"**
3. Position di `(0, 1, 0)`
4. Tag sebagai **"Player"**

### 2.2 Add Components

1. Select Player
2. **Add Component** > **Character Controller**
   - Height: `2`
   - Radius: `0.5`
   - Center: `(0, 1, 0)`
   - Slope Limit: `45`
   - Step Offset: `0.3`

3. **Add Component** > Search "Player Controller" (dari Scripts/Player)

4. **Add Component** > Search "State Gizmos" (dari Scripts/Debug)

### 2.3 Configure PlayerController

1. Select Player > Inspector
2. Di **PlayerController** component:
   - **Input Actions**: Drag `Assets/InputSystem_Actions` ke field ini
   - **Combat Style**: Akan di-assign setelah membuat asset (Step 4)

3. Movement Settings (default sudah oke, atau tweak sesuai keinginan):
   ```
   Walk Speed: 5
   Sprint Speed: 10
   Walk Acceleration: 10
   Sprint Acceleration: 15
   Walk Smooth Time: 0.1
   Sprint Smooth Time: 0.15
   Air Control Multiplier: 0.5
   ```

4. Jump Settings:
   ```
   Jump Height: 2
   Gravity: -20
   Grounded Gravity: -2
   Fall Multiplier: 2
   ```

5. Ground Check:
   ```
   Ground Check Distance: 0.2
   Ground Mask: Everything (atau buat Layer "Ground")
   ```

---

## Step 3: Setup Camera (Cinemachine)

### 3.1 Create Cinemachine Camera

1. GameObject > Cinemachine > Virtual Camera
2. Rename to **"CM vcam Player"**

### 3.2 Configure Virtual Camera

1. Select CM vcam Player
2. Set **Follow**: Drag Player ke field ini
3. Set **Look At**: Drag Player ke field ini (opsional)

4. **Body** settings:
   - Binding Mode: `World Space`
   - Follow Offset: `(0, 5, -10)` (side-scroller) atau sesuaikan

5. **Aim** settings:
   - Composer atau Do Nothing (tergantung preference)

### 3.3 Alternative: Simple Side-Scroller Setup

Untuk side-scroller murni (2.5D):
1. Follow Offset: `(0, 3, -10)`
2. Dead Zone: `0` (camera selalu follow)
3. Lock Y movement jika perlu

---

## Step 4: Create Combat Style Asset

### 4.1 Create MoveData Assets

1. Right-click di Project > Create > Zero Sum > Move Data
2. Rename ke **"Light1_Jab"**
3. Configure:
   ```
   Move Name: Jab
   Damage: 10
   Hitbox Size: (1, 1, 1)
   Hitbox Offset: (0.5, 0, 0)
   Startup Frames: 3
   Active Frames: 2
   Recovery Frames: 8
   ```

4. Create 2 more moves:
   - **"Light2_Cross"**: Damage 12
   - **"Light3_Hook"**: Damage 15

### 4.2 Create CombatStyle Asset

1. Right-click di Project > Create > Zero Sum > Combat Style
2. Rename ke **"DefaultStyle"**
3. Configure:
   ```
   Style Name: Street Brawler
   Base Speed Modifier: 1.0
   Base Damage Modifier: 1.0
   ```
4. Drag 3 MoveData assets ke **Moveset** list (urutan: Jab, Cross, Hook)

### 4.3 Assign to Player

1. Select Player
2. Di PlayerController component
3. Drag **DefaultStyle** ke **Combat Style** field

---

## Step 5: Create Debug UI

### 5.1 Create Canvas

1. GameObject > UI > Canvas
2. Rename to **"DebugCanvas"**
3. Canvas settings:
   - Render Mode: `Screen Space - Overlay`
   - Sort Order: `100`

### 5.2 Add Debug Text

1. Right-click DebugCanvas > UI > Text - TextMeshPro
   - Jika prompted, Import TMP Essentials
2. Rename to **"StateText"**
3. Configure RectTransform:
   - Anchor: Top Left
   - Position: `(20, -20)`
   - Width: `400`, Height: `200`
4. Configure TMP:
   - Font Size: `24`
   - Color: White
   - Alignment: Top Left

### 5.3 Add DebugUI Script

1. Select DebugCanvas
2. Add Component > Search "Debug UI"
3. Configure:
   - **Player Controller**: Drag Player
   - **State Text**: Drag StateText TMP

---

## Step 6: Test Scene

### 6.1 Save Scene

1. File > Save As
2. Save sebagai **"PrototypingBox"** di `Assets/Scenes/`

### 6.2 Test Controls

| Input | Action |
|-------|--------|
| WASD / Arrow Keys | Move |
| Left Shift | Sprint |
| Space | Jump |
| Left Mouse / Enter | Attack |
| Right Mouse | Block (untuk V0.2) |

### 6.3 Debug Verification

- **Console**: Tidak ada error merah
- **Debug UI**: Menampilkan current state
- **Scene View**: Gizmo sphere berubah warna sesuai state
  - Green: Idle
  - Blue: Walk
  - Cyan: Sprint
  - Yellow: Jump
  - Orange: Fall
  - Red: Attack

---

## Troubleshooting

### "InputActionAsset belum di-assign"
- Pastikan drag `InputSystem_Actions` ke PlayerController

### Character tidak bergerak
- Check CharacterController > Enabled
- Check PlayerController > Input Actions assigned
- Check Input System active (Project Settings > Input System Package)

### Gizmos tidak terlihat
- Scene View > Toggle "Gizmos" button
- StateGizmos > Show In Play Mode = true

### DebugUI tidak update
- Pastikan reference ke PlayerController dan StateText di-assign

---

## Next Steps (V0.2)

- [ ] Implement BlockState dengan fuel system
- [ ] Add animation integration
- [ ] Implement hitbox spawning
- [ ] Add enemy AI
- [ ] Implement damage system
