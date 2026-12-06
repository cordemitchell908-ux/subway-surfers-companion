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
    private int _weatherIndex;
    private int _vehicleIndex;
    private int _lastCrowdReaction;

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
        "MONEY   /  SET STORY CASH TO MAX",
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
        if (Game.Player.Character != null && Game.Player.Character.Exists())
            Function.Call(Hash.SET_ENTITY_INVINCIBLE, Game.Player.Character.Handle, false);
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
                SetMaximumStoryCash();
                break;
            case 12:
                _menuOpen = false;
                break;
        }
    }

    private void SetMaximumStoryCash()
    {
        // ScriptHookVDotNet exposes the active protagonist's Story Mode cash
        // through Player.Money. This is capped at Int32.MaxValue, not literal infinity.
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

        int affected = 0;
        foreach (Ped ped in World.GetAllPeds())
        {
            if (ped == null || !ped.Exists() || ped == player || ped.IsDead || ped.IsInVehicle())
                continue;
            if (ped.IsPersistent || ped.Position.DistanceTo(player.Position) > 20.0f)
                continue;

            Function.Call(Hash.TASK_SMART_FLEE_PED, ped.Handle, player.Handle,
                45.0f, 4500, false, false);
            Function.Call(Hash.SET_PED_KEEP_TASK, ped.Handle, true);
            affected++;
            if (affected >= 12) break;
        }
        Notify("Nearby NPCs reacted: " + affected);
    }

    private void DrawMenu()
    {
        int x = 36;
        int y = 72;
        DrawText("STAZ  //  STORY MODE", x, y, 0.48f, Color.FromArgb(255, 190, 125, 255));
        DrawText("F5 TOGGLE   |   ARROWS NAVIGATE   |   ENTER SELECT   |   BACKSPACE CLOSE",
            x, y + 27, 0.22f, Color.Gainsboro);

        for (int i = 0; i < _items.Length; i++)
        {
            string label = _items[i];
            if (i == 4) label += _vehicleNames[_vehicleIndex];
            if (i == 7) label += _weatherNames[_weatherIndex];
            if (i == 0) label += _playerInvincible ? "  [ON]" : "  [OFF]";
            if (i == 1) label += _superJump ? "  [ON]" : "  [OFF]";
            if (i == 2) label += _sprintBoost ? "  [ON]" : "  [OFF]";
            if (i == 6) label += _vehicleInvincible ? "  [ON]" : "  [OFF]";

            string prefix = i == _selected ? "> " : "  ";
            Color color = i == _selected
                ? Color.FromArgb(255, 205, 155, 255)
                : Color.White;
            DrawText(prefix + label, x, y + 55 + i * 24, 0.29f, color);
        }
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