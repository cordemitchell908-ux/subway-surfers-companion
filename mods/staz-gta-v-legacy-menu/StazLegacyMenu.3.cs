using System;
using System.Drawing;
using System.Windows.Forms;
using GTA;
using GTA.Math;
using GTA.Native;
using GTA.UI;

/// <summary>
/// STAZ Legacy Story Mode Menu
/// ScriptHookVDotNet v3 source script. Story Mode only.
/// Open: F5 | Navigate: Up/Down | Select: Enter | Close: Backspace
/// </summary>
public sealed class StazLegacyMenu : Script
{
    private bool _menuOpen;
    private int _selected;
    private bool _playerInvincible;
    private bool _superJump;
    private bool _sprintBoost;
    private bool _vehicleInvincible;
    private bool _npcPanicOnGunfire;
    private bool _cameraFeedback = true;
    private int _weatherIndex;
    private int _vehicleIndex;
    private int _lastCrowdReaction;
    private int _lastShotReaction;
    private int _lastCameraFeedback;

    private readonly string[] _weatherNames =
    {
        "EXTRASUNNY", "CLEAR", "CLOUDS", "OVERCAST",
        "CLEARING", "RAIN", "FOGGY", "SMOG", "THUNDER"
    };

    private readonly string[] _vehicleNames =
    {
        "Comet", "Sultan", "Banshee", "Buffalo", "Elegy"
    };

    private readonly VehicleHash[] _vehicles =
    {
        VehicleHash.Comet2,
        VehicleHash.Sultan,
        VehicleHash.Banshee,
        VehicleHash.Buffalo,
        VehicleHash.Elegy2
    };

    private readonly string[] _items =
    {
        "PLAYER  /  INVINCIBILITY",
        "PLAYER  /  SUPER JUMP",
        "PLAYER  /  SPRINT BOOST",
        "VEHICLE /  SPAWN SELECTED CAR",
        "VEHICLE /  NEXT CAR: ",
        "VEHICLE /  REPAIR + CLEAN",
        "VEHICLE /  VEHICLE INVINCIBILITY",
        "WORLD   /  NEXT WEATHER: ",
        "WORLD   /  SET NOON",
        "WORLD   /  SET MIDNIGHT",
        "NPC     /  CROWD FLEE REACTION",
        "NPC     /  PANIC ON GUNFIRE",
        "MONEY   /  SET STORY CASH TO MAX",
        "FEEL    /  CAMERA FEEDBACK",
        "CLOSE MENU"
    };

    public StazLegacyMenu()
    {
        Interval = 0;
        Tick += OnTick;
        KeyDown += OnKeyDown;
        Aborted += OnAborted;
    }

    private void OnAborted(object sender, EventArgs e)
    {
        Function.Call(Hash.SET_PLAYER_INVINCIBLE, Game.Player.Handle, false);
        Function.Call(Hash.SET_RUN_SPRINT_MULTIPLIER_FOR_PLAYER, Game.Player.Handle, 1.0f);
        Ped player = Game.Player.Character;
        if (player != null && player.Exists())
        {
            Function.Call(Hash.SET_ENTITY_INVINCIBLE, player.Handle, false);
            if (player.IsInVehicle() && player.CurrentVehicle != null && player.CurrentVehicle.Exists())
                Function.Call(Hash.SET_ENTITY_INVINCIBLE, player.CurrentVehicle.Handle, false);
        }
    }

    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F5)
        {
            _menuOpen = !_menuOpen;
            return;
        }

        if (!_menuOpen) return;

        if (e.KeyCode == Keys.Up)
            _selected = (_selected - 1 + _items.Length) % _items.Length;
        else if (e.KeyCode == Keys.Down)
            _selected = (_selected + 1) % _items.Length;
        else if (e.KeyCode == Keys.Enter)
            ActivateSelected();
        else if (e.KeyCode == Keys.Back)
            _menuOpen = false;
    }

    private void OnTick(object sender, EventArgs e)
    {
        Ped player = Game.Player.Character;
        if (player == null || !player.Exists()) return;

        if (_superJump)
            Function.Call(Hash.SET_SUPER_JUMP_THIS_FRAME, Game.Player.Handle);

        Function.Call(Hash.SET_RUN_SPRINT_MULTIPLIER_FOR_PLAYER,
            Game.Player.Handle, _sprintBoost ? 1.35f : 1.0f);

        // Optional ambient crowd response. This is a non-graphic flee reaction.
        if (_npcPanicOnGunfire && Function.Call<bool>(Hash.IS_PED_SHOOTING, player.Handle))
        {
            int now = Game.GameTime;
            if (now - _lastShotReaction > 3000)
            {
                _lastShotReaction = now;
                ReactNearbyPeds(player, 32.0f, 12, true);
            }
        }

        // Subtle, game-only camera feedback while the player is firing.
        if (_cameraFeedback && Function.Call<bool>(Hash.IS_PED_SHOOTING, player.Handle))
        {
            int now = Game.GameTime;
            if (now - _lastCameraFeedback > 180)
            {
                _lastCameraFeedback = now;
                Function.Call(Hash.SHAKE_GAMEPLAY_CAM, "SMALL_EXPLOSION_SHAKE", 0.035f);
            }
        }

        if (_menuOpen)
            DrawMenu();
    }

    private void ActivateSelected()
    {
        Ped player = Game.Player.Character;
        if (player == null || !player.Exists()) return;

        switch (_selected)
        {
            case 0:
                _playerInvincible = !_playerInvincible;
                Function.Call(Hash.SET_PLAYER_INVINCIBLE, Game.Player.Handle, _playerInvincible);
                Notify("Player invincibility " + State(_playerInvincible));
                break;
            case 1:
                _superJump = !_superJump;
                Notify("Super jump " + State(_superJump));
                break;
            case 2:
                _sprintBoost = !_sprintBoost;
                Notify("Sprint boost " + State(_sprintBoost));
                break;
            case 3:
                SpawnSelectedVehicle(player);
                break;
            case 4:
                _vehicleIndex = (_vehicleIndex + 1) % _vehicles.Length;
                Notify("Selected vehicle: " + _vehicleNames[_vehicleIndex]);
                break;
            case 5:
                RepairCurrentVehicle(player);
                break;
            case 6:
                ToggleVehicleInvincibility(player);
                break;
            case 7:
                _weatherIndex = (_weatherIndex + 1) % _weatherNames.Length;
                Function.Call(Hash.SET_WEATHER_TYPE_NOW_PERSIST, _weatherNames[_weatherIndex]);
                Notify("Weather: " + _weatherNames[_weatherIndex]);
                break;
            case 8:
                Function.Call(Hash.SET_CLOCK_TIME, 12, 0, 0);
                Notify("Time set to noon");
                break;
            case 9:
                Function.Call(Hash.SET_CLOCK_TIME, 0, 0, 0);
                Notify("Time set to midnight");
                break;
            case 10:
                TriggerCrowdReaction(player);
                break;
            case 11:
                _npcPanicOnGunfire = !_npcPanicOnGunfire;
                Notify("NPC panic on gunfire " + State(_npcPanicOnGunfire));
                break;
            case 12:
                SetMaximumStoryCash();
                break;
            case 13:
                _cameraFeedback = !_cameraFeedback;
                if (!_cameraFeedback)
                    Function.Call(Hash.STOP_GAMEPLAY_CAM_SHAKING, true);
                Notify("Camera feedback " + State(_cameraFeedback));
                break;
            case 14:
                _menuOpen = false;
                break;
        }
    }

    private void SetMaximumStoryCash()
    {
        // Sets the active protagonist's Story Mode cash to the maximum
        // supported integer value. This is not literal or continuously enforced infinity.
        Game.Player.Money = int.MaxValue;
        Notify("Maximum Story Mode cash set for this character");
    }

    private void SpawnSelectedVehicle(Ped player)
    {
        Vector3 spawnPosition = player.Position + player.ForwardVector * 5.0f;
        Vehicle vehicle = World.CreateVehicle(_vehicles[_vehicleIndex], spawnPosition, player.Heading);
        if (vehicle == null || !vehicle.Exists())
        {
            Notify("Vehicle spawn failed");
            return;
        }

        vehicle.IsPersistent = true;
        vehicle.IsEngineRunning = true;
        vehicle.PlaceOnGround();
        vehicle.CanTiresBurst = false;
        vehicle.Mods.LicensePlate = "STAZ";
        vehicle.Mods.CustomPrimaryColor = Color.FromArgb(80, 35, 120);
        vehicle.Mods.CustomSecondaryColor = Color.FromArgb(25, 25, 30);
        player.SetIntoVehicle(vehicle, VehicleSeat.Driver);
        Notify(_vehicleNames[_vehicleIndex] + " spawned");
    }

    private void RepairCurrentVehicle(Ped player)
    {
        if (!player.IsInVehicle())
        {
            Notify("Get in a vehicle first");
            return;
        }

        Vehicle vehicle = player.CurrentVehicle;
        if (vehicle == null || !vehicle.Exists()) return;

        vehicle.Repair();
        vehicle.Wash();
        vehicle.EngineHealth = 1000.0f;
        vehicle.PetrolTankHealth = 1000.0f;
        Notify("Vehicle repaired and cleaned");
    }

    private void ToggleVehicleInvincibility(Ped player)
    {
        if (!player.IsInVehicle())
        {
            Notify("Get in a vehicle first");
            return;
        }

        _vehicleInvincible = !_vehicleInvincible;
        Function.Call(Hash.SET_ENTITY_INVINCIBLE, player.CurrentVehicle.Handle, _vehicleInvincible);
        Notify("Current vehicle invincibility " + State(_vehicleInvincible));
    }

    private void TriggerCrowdReaction(Ped player)
    {
        int now = Game.GameTime;
        if (now - _lastCrowdReaction < 5000)
        {
            Notify("Crowd reaction cooling down");
            return;
        }

        _lastCrowdReaction = now;
        int affected = ReactNearbyPeds(player, 20.0f, 12, true);
        Notify("Nearby NPCs reacted: " + affected);
    }

    private int ReactNearbyPeds(Ped player, float radius, int limit, bool voiceReaction)
    {
        int affected = 0;
        Ped firstAffected = null;

        foreach (Ped ped in World.GetAllPeds())
        {
            if (ped == null || !ped.Exists() || ped == player || ped.IsDead || ped.IsInVehicle())
                continue;
            if (ped.IsPersistent || ped.Position.DistanceTo(player.Position) > radius)
                continue;

            Function.Call(Hash.TASK_SMART_FLEE_PED, ped.Handle, player.Handle,
                radius + 25.0f, 6500, false, false);
            Function.Call(Hash.SET_PED_KEEP_TASK, ped.Handle, true);

            if (firstAffected == null)
                firstAffected = ped;

            affected++;
            if (affected >= limit) break;
        }

        // One voice cue per crowd event avoids stacking several voices at once.
        if (voiceReaction && firstAffected != null && firstAffected.Exists())
        {
            Function.Call(Hash.PLAY_PED_AMBIENT_SPEECH_NATIVE,
                firstAffected.Handle, "GENERIC_FRIGHTENED_HIGH", "SPEECH_PARAMS_FORCE");
        }

        return affected;
    }

    private void DrawMenu()
    {
        int x = 36;
        int y = 72;

        // Dark panel and purple selection stripe give the menu a consistent STAZ identity.
        Function.Call(Hash.DRAW_RECT, 0.205f, 0.390f, 0.385f, 0.690f, 17, 13, 25, 225);
        Function.Call(Hash.DRAW_RECT, 0.014f, 0.390f, 0.006f, 0.690f, 150, 65, 220, 255);
        Function.Call(Hash.DRAW_RECT, 0.205f, 0.180f, 0.385f, 0.0025f, 150, 65, 220, 255);

        DrawText("STAZ  //  STORY MODE", x, y, 0.48f, Color.FromArgb(255, 205, 155, 255));
        DrawText("LEGACY  •  SINGLE PLAYER", x, y + 25, 0.22f, Color.FromArgb(255, 175, 165, 185));
        DrawText("UP/DOWN SELECT  •  ENTER CONFIRM  •  BACKSPACE CLOSE",
            x, y + 47, 0.20f, Color.Gainsboro);

        for (int i = 0; i < _items.Length; i++)
        {
            int rowY = y + 82 + i * 23;
            float normalizedY = (rowY + 9.0f) / 720.0f;
            if (i == _selected)
                Function.Call(Hash.DRAW_RECT, 0.205f, normalizedY, 0.365f, 0.025f, 74, 35, 100, 225);

            string label = _items[i];
            if (i == 4) label += _vehicleNames[_vehicleIndex];
            if (i == 7) label += _weatherNames[_weatherIndex];
            if (i == 0) label += _playerInvincible ? "  [ON]" : "  [OFF]";
            if (i == 1) label += _superJump ? "  [ON]" : "  [OFF]";
            if (i == 2) label += _sprintBoost ? "  [ON]" : "  [OFF]";
            if (i == 6) label += _vehicleInvincible ? "  [ON]" : "  [OFF]";
            if (i == 11) label += _npcPanicOnGunfire ? "  [ON]" : "  [OFF]";
            if (i == 13) label += _cameraFeedback ? "  [ON]" : "  [OFF]";

            string prefix = i == _selected ? "> " : "  ";
            Color color = i == _selected
                ? Color.FromArgb(255, 235, 215, 255)
                : Color.FromArgb(255, 225, 220, 230);
            DrawText(prefix + label, x, rowY, 0.27f, color);
        }

        DrawText("STAZ  /  BUILD 02", x, y + 82 + _items.Length * 23, 0.20f,
            Color.FromArgb(255, 160, 145, 175));
    }

    private void DrawText(string value, int x, int y, float scale, Color color)
    {
        TextElement element = new TextElement(value, new Point(x, y), scale,
            color, Font.ChaletLondon, Alignment.Left);
        element.Outline = true;
        element.Draw();
    }

    private void Notify(string message)
    {
        Screen.ShowSubtitle("~p~STAZ MENU~s~  " + message, 2500);
    }

    private string State(bool enabled)
    {
        return enabled ? "enabled" : "disabled";
    }
}