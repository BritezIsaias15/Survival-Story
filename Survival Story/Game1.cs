using System;
using System.Collections.Generic;
using System.Linq;
using Entradas;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Survival_Story
{
    // [INICIO BASE GAME1 - ANIMALDATA]
    public struct AnimalData
    {
        public string Nombre;
        public Vector2 Posicion;
        public int Estado;
        public int Vida;
        public bool Esperando;
        public float Delay;
        public float Timer;
        public int Frame;
        public float AnimSpeed;
        public float AnimTimer;
        public float MoveDuration;
        public float MoveTimer;
        public bool Moviendo;
        public Vector2 Inicio;
        public Vector2 Destino;
        public bool HuyeDelJugador;
        public int UltimoMov;
        public int DireccionObjetivo;
        public int MovimientosObjetivo;
        public int DireccionSprite;
        public int[] FilasPorDireccion;
        public Vector2 OffsetVisual;
        public float LayerDepth;
        public int ColumnasSprite;
        public int FilasSprite;
        public int DropItemId;
        public float HitCooldown;
        public Texture2D SpriteSheet;
        public Texture2D DropTexture;
        public float AttackCooldown;
        public float DanioContacto;
    }
    // [FIN BASE GAME1 - ANIMALDATA]

    public class Game1 : Game
    {
        // [INICIO BASE GAME1 - CAMPOS Y TEXTURAS]
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Texture2D _pixel;
        private Texture2D _player;
        private Texture2D _rock;
        private Texture2D _rockDrop;
        private Texture2D _sand;
        private Texture2D _sandDrop;
        private Texture2D _topTree;
        private Texture2D _bottomTree;
        private Texture2D _treeDrop;
        private Texture2D _map;
        private Texture2D _inventory;
        private Texture2D _menu;
        private Texture2D _woodPicaxe;
        private Texture2D _woodAxe;
        private Texture2D _woodShovel;
        private Texture2D _select_controls;
        private Texture2D _select_play;
        private Texture2D _select_exit;
        private Texture2D _controls;
        private Texture2D _oveja;
        private Texture2D _toro;
        private Texture2D _mapNight;
        private Texture2D _casa;
        private Texture2D _pantmuerte;
        private Texture2D _registroacciones;
        private Texture2D _meatDrop;
        private Texture2D _error;

        private int[] rockState;
        private int[] treeState;
        private int[] sandState;
        private int rockCount = 0;
        private int treeCount = 0;
        private int sandCount = 0;
        private int meatCount = 0;
        private bool casaColocada = false;
        // [FIN BASE GAME1 - CAMPOS Y TEXTURAS]

        private SpriteFont _font;
        private bool _nameFieldActive;
        private readonly Rectangle _nameInputBounds = new Rectangle(37, 410, 288, 44);
        private float dayTimer = 0f;
        private float dayDuration = 5.0f;
        private int currentDay = 0;
        private bool isNight = false;
        private float playerHealth = 100f;
        private float playerHunger = 100f;
        private float playerEnergy = 100f;
        private string playerMoral = "Bueno";
        private float hungerDecayRate = 0.25f;
        private float energyDecayRate = 0.20f;
        private float healthRegenRate = 2.0f;

        // [INICIO COMER CARNE COCINADA - VARIABLES]
        private float cookedMeatHealAmount = 25f;
        private float cookedMeatEnergyAmount = 30f;
        // [FIN COMER CARNE COCINADA - VARIABLES]

        private Camera2D _camera;
        private Random _random;

        // [INICIO LLUVIA - VARIABLES]
        private bool isRaining = false;
        private float rainCheckTimer = 0f;
        private float rainCheckInterval = 10f;
        private float rainChance = 0.35f;
        private float rainStopChance = 0.50f;
        private float rainSpeedMultiplier = 0.5f;

        private struct RainDrop
        {
            public Vector2 Position;
            public float Speed;
            public float Length;
        }

        private RainDrop[] rainDrops;
        private int rainDropCount = 140;
        // [FIN LLUVIA - VARIABLES]

        // [EN CASA - VARIABLES]
        private Texture2D _tabla;
        private bool enCasa = false;
        private Vector2 posicionExteriorJugador;
        private Rectangle habitacionCasa = new Rectangle(200, 150, 71 * 6, 71 * 5);
        private Rectangle puertaSalidaCasa = new Rectangle(200 + 71 * 2 + 3, 150 + 71 * 5 - 28, 64, 28);
        private string avisoPuertaCasa = string.Empty;
        // [FIN EN CASA - VARIABLES]

        // [INICIO CHIMENEA CASA - VARIABLES]
        private bool chimeneaEncendida = false;
        private float chimeneaTimer = 0f;
        private float chimeneaDuracion = 15.0f;
        private Rectangle chimeneaBounds = new Rectangle(200 + 71 * 2, 150 + 12, 71, 56);
        private string avisoChimenea = string.Empty;
        // [FIN CHIMENEA CASA - VARIABLES]

        // [INICIO HORNO COLA CIRCULAR - ESTRUCTURA Y VARIABLES]
        private struct HornoItem
        {
            public int ItemEntrada;
            public int ItemResultado;
            public float Timer;
            public float CookDuration;
        }

        private const int HornoCapacidad = 4;
        private HornoItem[] hornoCola = new HornoItem[HornoCapacidad];
        private int hornoHead = 0;
        private int hornoTail = 0;
        private int hornoCount = 0;
        private List<int> hornoListos = new List<int>();
        private float hornoCookTime = 3.0f;
        // [FIN HORNO COLA CIRCULAR - ESTRUCTURA Y VARIABLES]

        // [INICIO HORNO TEXTURAS COCINADOS - VARIABLES]
        private Texture2D _carneCocinada;
        private Texture2D _vidrio;
        // [FIN HORNO TEXTURAS COCINADOS - VARIABLES]

        // [INICIO SPAWN ANIMALES - VARIABLES Y LIMITES]
        private List<AnimalData> ovejas = new List<AnimalData>();
        private List<AnimalData> toros = new List<AnimalData>();
        private const int MaxOvejasActivas = 6;
        private const int MaxTorosActivos = 4;
        private float animalSpawnTimer = 0f;
        private float animalSpawnInterval = 4.0f;
        private float animalSpawnChance = 0.65f;
        // [FIN SPAWN ANIMALES - VARIABLES Y LIMITES]

        private Vector2 casaPosition;

        private Vector2 movement, toolPosition;
        private Vector2 mapPosition = new Vector2(0, 0);
        private Vector2 playerPosition = new Vector2(710, 710);
        private Vector2[] rockPosition, treePosition, sandPosition;

        private bool menuOpen, controlsOpen, selectPlay, selectExit, selectExitControls, selectControls, isDead;
        private bool onGrass, onMountain;
        private bool[] toolEquipped = new bool[3];

        private float velocidadGlobal = 250.0f;

        private int playerWidth = 64;
        private int playerHeight = 64;
        private int toolIndicate = -1;

        // [INICIO INVENTARIO MATRIZ - VARIABLES]
        private int[,] inventoryStorage = new int[2, 5];
        private Rectangle[,] inventorySlot = new Rectangle[2, 5];
        // [FIN INVENTARIO MATRIZ - VARIABLES]

        // [INICIO INVENTARIO OFFSET Y - VARIABLE]
        private int inventoryItemOffsetY = 10;
        // [FIN INVENTARIO OFFSET Y - VARIABLE]

        // [INICIO INVENTARIO SELECCION Y MOVER - VARIABLES]
        private int selectedSlotFila = -1;
        private int selectedSlotCol = -1;
        // [FIN INVENTARIO SELECCION Y MOVER - VARIABLES]

        private float playerTimer;
        private int threshold;

        private Rectangle[,] playerRectangle;

        private byte previousAnimationIndex;
        private byte currentAnimationIndex;
        private int playerDirection;

        private bool _openInventory = false;
        private MouseState _curMS, _oldMS;
        private KeyboardState _curKS, _oldKS;
        private Stack<string> historialAcciones = new Stack<string>();
        private string ultimaAccion = "Ninguna accion";
        private string playerName = string.Empty;

        private int playerId;
        private int sessionId;
        private List<string> mensajesError = new List<string>();
        private float tiempoError = 0;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            Window.TextInput += OnTextInput;
        }

        // [INICIO SPAWN ANIMALES - METODOS]
        private AnimalData CrearOveja(Vector2 posicion)
        {
            return new AnimalData
            {
                Nombre = "la oveja",
                Posicion = posicion,
                Estado = 1,
                Vida = 3,
                Esperando = true,
                Delay = 1f,
                Frame = 1,
                AnimSpeed = 0.12f,
                MoveDuration = 0.3f,
                HuyeDelJugador = true,
                FilasPorDireccion = new int[] { 2, 6, 0, 4 },
                OffsetVisual = new Vector2(12, 7),
                LayerDepth = 0.297f,
                ColumnasSprite = 3,
                FilasSprite = 8,
                DropItemId = 4,
                DanioContacto = 0f,
                AttackCooldown = 0f,
                HitCooldown = 0f,
                SpriteSheet = _oveja,
                DropTexture = _meatDrop
            };
        }

        private AnimalData CrearToro(Vector2 posicion)
        {
            return new AnimalData
            {
                Nombre = "el toro",
                Posicion = posicion,
                Estado = 1,
                Vida = 5,
                Esperando = true,
                Delay = 1f,
                Frame = 1,
                AnimSpeed = 0.12f,
                MoveDuration = 0.3f,
                HuyeDelJugador = false,
                FilasPorDireccion = new int[] { 1, 3, 0, 2 },
                OffsetVisual = new Vector2(2, 2),
                LayerDepth = 0.296f,
                ColumnasSprite = 3,
                FilasSprite = 4,
                DropItemId = 4,
                DanioContacto = 15f,
                AttackCooldown = 0f,
                HitCooldown = 0f,
                SpriteSheet = _toro,
                DropTexture = _meatDrop
            };
        }

        private int ContarAnimalesActivos(List<AnimalData> lista)
        {
            int total = 0;
            for (int i = 0; i < lista.Count; i++)
            {
                if (lista[i].Estado == 1 || lista[i].Estado == 2)
                {
                    total++;
                }
            }
            return total;
        }

        private void LimpiarAnimalesInactivos()
        {
            ovejas.RemoveAll(a => a.Estado == 0);
            toros.RemoveAll(a => a.Estado == 0);
        }

        private bool BuscarPosicionSpawnValida(out Vector2 posicionEncontrada)
        {
            posicionEncontrada = Vector2.Zero;
            Rectangle jugadorCerca = new Rectangle(
                (int)playerPosition.X - Epos(2),
                (int)playerPosition.Y - Epos(2),
                playerWidth + Epos(4),
                playerHeight + Epos(4)
            );

            for (int intento = 0; intento < 25; intento++)
            {
                int col = _random.Next(7, 33);
                int fila = _random.Next(5, 31);
                Vector2 candidata = pos(col, fila);

                if (!PuedeMoverAnimal(candidata))
                    continue;

                Rectangle candidataBox = new Rectangle((int)candidata.X, (int)candidata.Y, 64, 64);
                if (jugadorCerca.Intersects(candidataBox))
                    continue;

                bool chocaConAnimal = false;
                for (int i = 0; i < ovejas.Count; i++)
                {
                    if (ovejas[i].Estado == 1 && candidataBox.Intersects(new Rectangle((int)ovejas[i].Posicion.X, (int)ovejas[i].Posicion.Y, 64, 64)))
                    {
                        chocaConAnimal = true;
                        break;
                    }
                }
                if (chocaConAnimal) continue;

                for (int i = 0; i < toros.Count; i++)
                {
                    if (toros[i].Estado == 1 && candidataBox.Intersects(new Rectangle((int)toros[i].Posicion.X, (int)toros[i].Posicion.Y, 64, 64)))
                    {
                        chocaConAnimal = true;
                        break;
                    }
                }
                if (chocaConAnimal) continue;

                posicionEncontrada = candidata;
                return true;
            }

            return false;
        }

        private void ActualizarSpawnAnimales(GameTime gameTime)
        {
            if (enCasa)
                return;

            LimpiarAnimalesInactivos();

            float delta = (float)gameTime.ElapsedGameTime.TotalSeconds;
            animalSpawnTimer += delta;

            if (animalSpawnTimer < animalSpawnInterval)
                return;

            animalSpawnTimer = 0f;

            if (_random.NextDouble() > animalSpawnChance)
                return;

            int ovejasActivas = ContarAnimalesActivos(ovejas);
            int torosActivos = ContarAnimalesActivos(toros);

            bool puedeSpawnearOveja = ovejasActivas < MaxOvejasActivas;
            bool puedeSpawnearToro = torosActivos < MaxTorosActivos;

            if (!puedeSpawnearOveja && !puedeSpawnearToro)
                return;

            bool elegirOveja;
            if (puedeSpawnearOveja && puedeSpawnearToro)
                elegirOveja = _random.Next(0, 100) < 65;
            else
                elegirOveja = puedeSpawnearOveja;

            if (BuscarPosicionSpawnValida(out Vector2 spawnPos))
            {
                if (elegirOveja)
                {
                    ovejas.Add(CrearOveja(spawnPos));
                }
                else
                {
                    toros.Add(CrearToro(spawnPos));
                }
            }
        }
        // [FIN SPAWN ANIMALES - METODOS]

        // [INICIO CHIMENEA CASA - LOGICA]
        private bool ConsumirUnaMadera()
        {
            for (int fila = 0; fila < inventoryStorage.GetLength(0); fila++)
            {
                for (int col = 0; col < inventoryStorage.GetLength(1); col++)
                {
                    if (inventoryStorage[fila, col] == 1)
                    {
                        inventoryStorage[fila, col] = 0;
                        if (selectedSlotFila == fila && selectedSlotCol == col)
                        {
                            selectedSlotFila = -1;
                            selectedSlotCol = -1;
                        }
                        return true;
                    }
                }
            }
            return false;
        }

        private void ActualizarChimenea(GameTime gameTime)
        {
            float delta = (float)gameTime.ElapsedGameTime.TotalSeconds;
            avisoChimenea = string.Empty;

            if (chimeneaEncendida)
            {
                chimeneaTimer -= delta;
                if (chimeneaTimer <= 0f)
                {
                    chimeneaTimer = 0f;
                    chimeneaEncendida = false;
                    RegistrarAccion("Se apago la chimenea");
                }
            }

            if (!enCasa)
                return;

            Rectangle playerHitbox = new Rectangle((int)playerPosition.X, (int)playerPosition.Y, playerWidth, playerHeight);
            Rectangle zonaInteraccionChimenea = new Rectangle(
                chimeneaBounds.X - 24,
                chimeneaBounds.Y - 24,
                chimeneaBounds.Width + 48,
                chimeneaBounds.Height + 48
            );

            if (playerHitbox.Intersects(zonaInteraccionChimenea))
            {
                if (!chimeneaEncendida)
                {
                    avisoChimenea = "Presiona F para encender chimenea (1 madera)";
                    if (_curKS.IsKeyDown(Keys.F) && _oldKS.IsKeyUp(Keys.F))
                    {
                        if (ConsumirUnaMadera())
                        {
                            chimeneaEncendida = true;
                            chimeneaTimer = chimeneaDuracion;
                            ConnectDB.actionLogData registroAccion = new ConnectDB.actionLogData
                            {
                                id_session = sessionId,
                                id_actionTypes = 2,
                                day = currentDay,
                                result = "Encendio la chimenea"
                            };
                            ConnectDB.actionLogs(registroAccion);
                            RegistrarAccion("Encendio la chimenea");
                        }
                        else
                        {
                            MostrarError("No tienes madera");
                        }
                    }
                }
                else
                {
                    avisoChimenea = $"Chimenea encendida ({(int)Math.Ceiling(chimeneaTimer)}s)";
                }
            }
        }
        // [FIN CHIMENEA CASA - LOGICA]

        private bool PuedeUsarPuertaCasa(out bool entrando)
        {
            entrando = false;
            avisoPuertaCasa = string.Empty;

            if (!casaColocada || _casa == null)
                return false;

            Rectangle playerHitbox = new Rectangle((int)playerPosition.X, (int)playerPosition.Y, playerWidth, playerHeight);

            if (!enCasa)
            {
                Rectangle zonaEntradaCasa = new Rectangle(
                    (int)casaPosition.X - 8,
                    (int)casaPosition.Y - 8,
                    _casa.Width + 16,
                    _casa.Height + 16
                );

                if (playerHitbox.Intersects(zonaEntradaCasa))
                {
                    entrando = true;
                    avisoPuertaCasa = "Presiona E para entrar";
                    return true;
                }
            }
            else
            {
                Rectangle zonaSalidaCasa = new Rectangle(
                    puertaSalidaCasa.X - 8,
                    puertaSalidaCasa.Y - 8,
                    puertaSalidaCasa.Width + 16,
                    puertaSalidaCasa.Height + 16
                );

                if (playerHitbox.Intersects(zonaSalidaCasa))
                {
                    entrando = false;
                    avisoPuertaCasa = "Presiona E para salir";
                    return true;
                }
            }

            return false;
        }

        private void gestionarEntradaCasa()
        {
            bool entrando;
            bool cercaDePuerta = PuedeUsarPuertaCasa(out entrando);

            if (enCasa)
            {
                playerPosition.X = MathHelper.Clamp(playerPosition.X, habitacionCasa.Left, habitacionCasa.Right - playerWidth);
                playerPosition.Y = MathHelper.Clamp(playerPosition.Y, habitacionCasa.Top, habitacionCasa.Bottom - playerHeight);
            }

            if (cercaDePuerta && _curKS.IsKeyDown(Keys.E) && _oldKS.IsKeyUp(Keys.E))
            {
                if (entrando)
                {
                    posicionExteriorJugador = playerPosition;
                    enCasa = true;
                    playerPosition = new Vector2(
                        habitacionCasa.Center.X - playerWidth / 2f,
                        habitacionCasa.Bottom - playerHeight - 40
                    );
                    ConnectDB.actionLogData registroAccion = new ConnectDB.actionLogData
                    {
                        id_session = sessionId,
                        id_actionTypes = 3,
                        day = currentDay,
                        result = "Entro a la casa"
                    };
                    ConnectDB.actionLogs(registroAccion);
                    RegistrarAccion("Entro a la casa");
                }
                else
                {
                    enCasa = false;
                    playerPosition = posicionExteriorJugador;
                    ConnectDB.actionLogData registroAccion = new ConnectDB.actionLogData
                    {
                        id_session = sessionId,
                        id_actionTypes = 3,
                        day = currentDay,
                        result = "Salio de la casa"
                    };
                    ConnectDB.actionLogs(registroAccion);
                    RegistrarAccion("Salio de la casa");
                }

                avisoPuertaCasa = string.Empty;
            }
        }

        private void moverEnCasa(GameTime gameTime)
        {
            float delta = (float)gameTime.ElapsedGameTime.TotalSeconds;
            float currentSpeed = isRaining ? velocidadGlobal * rainSpeedMultiplier : velocidadGlobal;

            playerPosition += movement * currentSpeed * delta;

            playerPosition.X = MathHelper.Clamp(
                playerPosition.X,
                habitacionCasa.Left,
                habitacionCasa.Right - playerWidth
            );
            playerPosition.Y = MathHelper.Clamp(
                playerPosition.Y,
                habitacionCasa.Top,
                habitacionCasa.Bottom - playerHeight
            );
        }

        private void OnTextInput(object sender, TextInputEventArgs e)
        {
            if (!menuOpen || controlsOpen || !_nameFieldActive || playerName.Length >= 16)
            {
                return;
            }

            char character = e.Character;
            bool isAsciiLetterOrDigit =
                (character >= 'A' && character <= 'Z') ||
                (character >= 'a' && character <= 'z') ||
                (character >= '0' && character <= '9');

            if (isAsciiLetterOrDigit || (character == ' ' && playerName.Length > 0 && !playerName.EndsWith(" ")))
            {
                playerName += character;
            }
        }

        private Vector2 pos(int posX, int posY)
        {
            int grPosX = 71;
            int grPosY = 71;
            return new Vector2(grPosX * posX, grPosY * posY);
        }

        private int Epos(int pos)
        {
            int PosEs = 71;
            pos = pos * PosEs;
            return pos;
        }

        private void ResetearEstadoInicial(bool limpiarIds = true)
        {
            if (limpiarIds)
            {
                playerId = 0;
                sessionId = 0;
                playerPosition = new Vector2(710, 710);
            }

            enCasa = false;
            avisoPuertaCasa = string.Empty;
            avisoChimenea = string.Empty;
            chimeneaEncendida = false;
            chimeneaTimer = 0f;
            currentDay = 1;
            dayTimer = 0f;
            isNight = false;
            isDead = false;

            playerHealth = 100f;
            playerHunger = 100f;
            playerEnergy = 100f;
            playerMoral = "Bueno";
        }

        private void GuardarTodosLosRecursos(int idSesion)
        {
            if (idSesion <= 0)
                return;

            if (treePosition != null && treeState != null)
            {
                int totalArboles = Math.Min(treePosition.Length, treeState.Length);
                for (int i = 0; i < totalArboles; i++)
                {
                    ConnectDB.mapResources(new ConnectDB.mapResourcesData
                    {
                        id_session = idSesion,
                        name = "tree",
                        axisX = (int)treePosition[i].X,
                        axisY = (int)treePosition[i].Y,
                        active = treeState[i]
                    });
                }
            }

            if (rockPosition != null && rockState != null)
            {
                int totalRocas = Math.Min(rockPosition.Length, rockState.Length);
                for (int i = 0; i < totalRocas; i++)
                {
                    ConnectDB.mapResources(new ConnectDB.mapResourcesData
                    {
                        id_session = idSesion,
                        name = "rock",
                        axisX = (int)rockPosition[i].X,
                        axisY = (int)rockPosition[i].Y,
                        active = rockState[i]
                    });
                }
            }

            if (sandPosition != null && sandState != null)
            {
                int totalArenas = Math.Min(sandPosition.Length, sandState.Length);
                for (int i = 0; i < totalArenas; i++)
                {
                    ConnectDB.mapResources(new ConnectDB.mapResourcesData
                    {
                        id_session = idSesion,
                        name = "sand",
                        axisX = (int)sandPosition[i].X,
                        axisY = (int)sandPosition[i].Y,
                        active = sandState[i]
                    });
                }
            }
        }

        private void GuardarPartida()
        {
            if (string.IsNullOrWhiteSpace(playerName))
                return;

            Vector2 posJugadorGuardar = enCasa ? posicionExteriorJugador : playerPosition;
            ConnectDB.actionLogData registroAccion = new ConnectDB.actionLogData
            {
                id_session = sessionId,
                id_actionTypes = 21,
                day = currentDay,
                result = "termino"
            };
            ConnectDB.actionLogs(registroAccion);
            ConnectDB.playerData perfil = new ConnectDB.playerData
            {
                name = playerName.Trim(),
                axisX = (int)posJugadorGuardar.X,
                axisY = (int)posJugadorGuardar.Y
            };
            ConnectDB.Jugador(perfil);

            int idJugador = ConnectDB.ObtenerIdJugador(perfil.name);
            if (idJugador <= 0)
            {
                return;
            }
            playerId = idJugador;

            ConnectDB.sessionData sesion = new ConnectDB.sessionData
            {
                id_player = idJugador,
                survived_days = currentDay,
                time_day = dayTimer
            };
            ConnectDB.Sesion(sesion);

            ConnectDB.sessionData? sesionGuardada = ConnectDB.CargarSesion(idJugador);
            if (sesionGuardada.HasValue)
            {
                sessionId = sesionGuardada.Value.id;

                ConnectDB.playerStateData sesion2 = new ConnectDB.playerStateData
                {
                    id_session = sessionId,
                    energy = (int)playerEnergy,
                    health = (int)playerHealth,
                    hunger = (int)playerHunger,
                    moral = playerMoral
                };
                ConnectDB.playerState(sesion2);

                ConnectDB.sesionResultData resultado = new ConnectDB.sesionResultData
                {
                    id_session = sessionId,
                    total_days = currentDay > 0 ? currentDay : 1,
                    remain_resources = treeCount + rockCount + sandCount + meatCount,
                    score = 67
                };
                ConnectDB.sesionResult(resultado);
                if (ovejas.Count > 0)
                {
                    ConnectDB.mapAnimals(new ConnectDB.mapAnimalsData
                    {
                        id_session = sessionId,
                        name = "oveja",
                        axisX = (int)ovejas[0].Posicion.X,
                        axisY = (int)ovejas[0].Posicion.Y,
                        active = ovejas[0].Estado,
                        health = ovejas[0].Vida
                    });
                }

                if (toros.Count > 0)
                {
                    ConnectDB.mapAnimals(new ConnectDB.mapAnimalsData
                    {
                        id_session = sessionId,
                        name = "toro",
                        axisX = (int)toros[0].Posicion.X,
                        axisY = (int)toros[0].Posicion.Y,
                        active = toros[0].Estado,
                        health = toros[0].Vida
                    });
                }

                GuardarTodosLosRecursos(sessionId);
            }
        }

        private void CargarPartida(string nombreJugador)
        {
            if (string.IsNullOrWhiteSpace(nombreJugador))
                return;

            string nombreLimpio = nombreJugador.Trim();
            playerName = nombreLimpio;
            enCasa = false;
            avisoPuertaCasa = string.Empty;
            avisoChimenea = string.Empty;

            ConnectDB.playerData? jugadorGuardado = ConnectDB.CargarJugador(nombreLimpio);

            if (!jugadorGuardado.HasValue)
            {
                ResetearEstadoInicial(limpiarIds: true);

                // Crear jugador y sesión inmediatamente para tener sessionId válido desde el inicio
                ConnectDB.Jugador(new ConnectDB.playerData
                {
                    name = nombreLimpio,
                    axisX = (int)playerPosition.X,
                    axisY = (int)playerPosition.Y
                });
                playerId = ConnectDB.ObtenerIdJugador(nombreLimpio);

                if (playerId > 0)
                {
                    ConnectDB.Sesion(new ConnectDB.sessionData
                    {
                        id_player = playerId,
                        survived_days = currentDay,
                        time_day = dayTimer
                    });
                    var nuevaSesion = ConnectDB.CargarSesion(playerId);
                    if (nuevaSesion.HasValue)
                        sessionId = nuevaSesion.Value.id;
                }
                return;
            }

            playerId = jugadorGuardado.Value.id;
            playerPosition = new Vector2(jugadorGuardado.Value.axisX, jugadorGuardado.Value.axisY);

            ConnectDB.sessionData? sesionGuardada = ConnectDB.CargarSesion(playerId);

            if (!sesionGuardada.HasValue)
            {
                ResetearEstadoInicial(limpiarIds: false);
                ConnectDB.Sesion(new ConnectDB.sessionData
                {
                    id_player = playerId,
                    survived_days = currentDay,
                    time_day = dayTimer
                });
                sesionGuardada = ConnectDB.CargarSesion(playerId);
                sessionId = sesionGuardada.HasValue ? sesionGuardada.Value.id : 0;
                return;
            }

            // ... resto de tu código de carga normal ...


            sessionId = sesionGuardada.Value.id;
            currentDay = sesionGuardada.Value.survived_days;
            dayTimer = sesionGuardada.Value.time_day;
            isNight = dayTimer >= (dayDuration / 2f);
            isDead = false;

            ConnectDB.playerStateData? estadoGuardado = ConnectDB.CargarEstadoJugador(sessionId);

            if (estadoGuardado.HasValue)
            {
                playerHealth = estadoGuardado.Value.health;
                playerHunger = estadoGuardado.Value.hunger;
                playerEnergy = estadoGuardado.Value.energy;
                playerMoral = string.IsNullOrWhiteSpace(estadoGuardado.Value.moral)
                    ? "Bueno"
                    : estadoGuardado.Value.moral;
            }
            else
            {
                playerHealth = 100f;
                playerHunger = 100f;
                playerEnergy = 100f;
                playerMoral = "Bueno";
            }

            List<ConnectDB.mapAnimalsData> animalesGuardados = ConnectDB.CargarMapaAnimales(sessionId);
            foreach (ConnectDB.mapAnimalsData animal in animalesGuardados)
            {
                if (animal.name == "oveja" && ovejas.Count > 0)
                {
                    var item = ovejas[0];
                    item.Posicion = new Vector2(animal.axisX, animal.axisY);
                    item.Estado = animal.active;
                    item.Vida = animal.health;
                    ovejas[0] = item;
                }
                else if (animal.name == "toro" && toros.Count > 0)
                {
                    var item = toros[0];
                    item.Posicion = new Vector2(animal.axisX, animal.axisY);
                    item.Estado = animal.active;
                    item.Vida = animal.health;
                    toros[0] = item;
                }
            }

            List<ConnectDB.mapResourcesData> recursosGuardados = ConnectDB.CargarMapaRecursos(sessionId);
            if (recursosGuardados.Count > 0)
            {
                List<Vector2> nuevasRocasPos = new List<Vector2>();
                List<int> nuevosRocasEstado = new List<int>();

                List<Vector2> nuevosArbolesPos = new List<Vector2>();
                List<int> nuevosArbolesEstado = new List<int>();

                List<Vector2> nuevasArenasPos = new List<Vector2>();
                List<int> nuevasArenasEstado = new List<int>();

                foreach (ConnectDB.mapResourcesData res in recursosGuardados)
                {
                    if (res.name == "rock")
                    {
                        nuevasRocasPos.Add(new Vector2(res.axisX, res.axisY));
                        nuevosRocasEstado.Add(res.active);
                    }
                    else if (res.name == "tree")
                    {
                        nuevosArbolesPos.Add(new Vector2(res.axisX, res.axisY));
                        nuevosArbolesEstado.Add(res.active);
                    }
                    else if (res.name == "sand")
                    {
                        nuevasArenasPos.Add(new Vector2(res.axisX, res.axisY));
                        nuevasArenasEstado.Add(res.active);
                    }
                }

                if (nuevasRocasPos.Count > 0)
                {
                    rockPosition = nuevasRocasPos.ToArray();
                    rockState = nuevosRocasEstado.ToArray();
                }

                if (nuevosArbolesPos.Count > 0)
                {
                    treePosition = nuevosArbolesPos.ToArray();
                    treeState = nuevosArbolesEstado.ToArray();
                }

                if (nuevasArenasPos.Count > 0)
                {
                    sandPosition = nuevasArenasPos.ToArray();
                    sandState = nuevasArenasEstado.ToArray();
                }
            }

            System.Diagnostics.Debug.WriteLine($"Partida cargada para '{playerName}' (sessionId={sessionId}).");
        }

        public class Camera2D
        {
            public Matrix Transform { get; private set; }
            public Vector2 Position { get; set; }

            private GraphicsDevice _graphicsDevice;

            public Camera2D(GraphicsDevice graphicsDevice)
            {
                _graphicsDevice = graphicsDevice;
                Position = Vector2.Zero;
            }

            public void Follow(Vector2 targetPosition, Viewport viewport)
            {
                Position = new Vector2(
                    targetPosition.X - viewport.Width / 2f,
                    targetPosition.Y - viewport.Height / 2f
                );

                Transform = Matrix.CreateTranslation(new Vector3(-Position, 0));
            }
        }

        protected override void Initialize()
        {
            Rectangle grassZone = new Rectangle(Epos(9), Epos(7), Epos(22), Epos(22));
            Rectangle mountainZone1 = new Rectangle(Epos(11), Epos(10), Epos(4), Epos(4));
            Rectangle mountainZone2 = new Rectangle(Epos(15), Epos(17), Epos(4), Epos(4));
            Rectangle mountainZone3 = new Rectangle(Epos(24), Epos(9), Epos(4), Epos(4));
            Rectangle mountainZone4 = new Rectangle(Epos(23), Epos(22), Epos(4), Epos(4));

            // [INICIO INVENTARIO MATRIZ - INICIALIZAR]
            for (int fila = 0; fila < inventoryStorage.GetLength(0); fila++)
            {
                for (int col = 0; col < inventoryStorage.GetLength(1); col++)
                {
                    inventoryStorage[fila, col] = 0;
                }
            }
            // [FIN INVENTARIO MATRIZ - INICIALIZAR]

            // [INICIO HORNO COLA CIRCULAR - REINICIAR]
            hornoHead = 0;
            hornoTail = 0;
            hornoCount = 0;
            hornoListos.Clear();
            // [FIN HORNO COLA CIRCULAR - REINICIAR]

            menuOpen = true;
            isDead = false;

            _camera = new Camera2D(GraphicsDevice);
            _random = new Random();

            // [INICIO LLUVIA - INICIALIZAR GOTAS]
            rainDrops = new RainDrop[rainDropCount];
            int initW = GraphicsDevice.Viewport.Width > 0 ? GraphicsDevice.Viewport.Width : 800;
            int initH = GraphicsDevice.Viewport.Height > 0 ? GraphicsDevice.Viewport.Height : 600;

            for (int i = 0; i < rainDropCount; i++)
            {
                rainDrops[i] = new RainDrop
                {
                    Position = new Vector2(_random.Next(0, initW), _random.Next(0, initH)),
                    Speed = _random.Next(550, 850),
                    Length = _random.Next(10, 20)
                };
            }
            // [FIN LLUVIA - INICIALIZAR GOTAS]

            int cantSand = 15;
            int cantRock = 10;
            int cantTree = 30;

            rockPosition = new Vector2[cantRock];
            rockState = new int[cantRock];

            treePosition = new Vector2[cantTree];
            treeState = new int[cantTree];

            sandPosition = new Vector2[cantSand];
            sandState = new int[cantSand];

            int minCol = 7;
            int maxCol = 33;
            int minFila = 5;
            int maxFila = 31;

            for (int i = 0; i < cantRock; i++)
            {
                int rockY, rockX;
                onMountain = false;
                var positionTry = Vector2.Zero;
                while (onMountain == false)
                {
                    rockX = _random.Next(minCol, maxCol);
                    rockY = _random.Next(minFila, maxFila);
                    positionTry = pos(rockX, rockY);
                    if (mountainZone1.Contains(positionTry) && !rockPosition.Take(i).Contains(positionTry) || mountainZone2.Contains(positionTry) && !rockPosition.Take(i).Contains(positionTry) || mountainZone3.Contains(positionTry) && !rockPosition.Take(i).Contains(positionTry) || mountainZone4.Contains(positionTry) && !rockPosition.Take(i).Contains(positionTry))
                    {
                        onMountain = true;
                    }
                    else
                    {
                        onMountain = false;
                    }
                }
                rockPosition[i] = positionTry;
                rockState[i] = 1;
            }

            for (int i = 0; i < cantTree; i++)
            {
                int treeY, treeX;
                onGrass = false;
                var positionTry = Vector2.Zero;
                while (onGrass == false)
                {
                    treeX = _random.Next(minCol, maxCol);
                    treeY = _random.Next(minFila, maxFila);
                    positionTry = pos(treeX, treeY);
                    if (grassZone.Contains(positionTry) && !mountainZone1.Contains(positionTry) && !mountainZone2.Contains(positionTry) && !mountainZone3.Contains(positionTry) && !mountainZone4.Contains(positionTry) && !treePosition.Take(i).Contains(positionTry))
                    {
                        onGrass = true;
                    }
                    else
                    {
                        onGrass = false;
                    }
                }
                treePosition[i] = positionTry;
                treeState[i] = 1;
            }

            for (int i = 0; i < cantSand; i++)
            {
                int sandY, sandX;
                onGrass = true;
                var positionTry = Vector2.Zero;
                while (onGrass == true)
                {
                    sandX = _random.Next(minCol, maxCol);
                    sandY = _random.Next(minFila, maxFila);
                    positionTry = pos(sandX, sandY);
                    if (grassZone.Contains(positionTry) || sandPosition.Take(i).Contains(positionTry))
                    {
                        onGrass = true;
                    }
                    else
                    {
                        onGrass = false;
                    }
                }
                sandPosition[i] = positionTry;
                sandState[i] = 1;
            }

            // [INICIO SPAWN ANIMALES - INICIALES]
            ovejas.Clear();
            toros.Clear();
            ovejas.Add(CrearOveja(pos(12, 12)));
            toros.Add(CrearToro(pos(20, 20)));
            animalSpawnTimer = 0f;
            // [FIN SPAWN ANIMALES - INICIALES]

            playerTimer = 0;
            threshold = 250;
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _pixel = new Texture2D(GraphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });
            _player = Content.Load<Texture2D>("assets/images/playerSheet");
            _rock = Content.Load<Texture2D>("assets/images/rock");
            _rockDrop = Content.Load<Texture2D>("assets/images/RockDrop");
            _sand = Content.Load<Texture2D>("assets/images/sand");
            _sandDrop = Content.Load<Texture2D>("assets/images/sandDrop");
            _topTree = Content.Load<Texture2D>("assets/images/topTree");
            _bottomTree = Content.Load<Texture2D>("assets/images/bottomTree");
            _treeDrop = Content.Load<Texture2D>("assets/images/treeDrop");
            _map = Content.Load<Texture2D>("assets/images/map");
            _inventory = Content.Load<Texture2D>("assets/images/inventory");
            _menu = Content.Load<Texture2D>("assets/images/menu");
            _woodPicaxe = Content.Load<Texture2D>("assets/images/woodPicaxe");
            _woodAxe = Content.Load<Texture2D>("assets/images/woodAxe");
            _woodShovel = Content.Load<Texture2D>("assets/images/woodShovel");
            _select_controls = Content.Load<Texture2D>("assets/images/controlButtons");
            _select_play = Content.Load<Texture2D>("assets/images/play");
            _select_exit = Content.Load<Texture2D>("assets/images/quit");
            _controls = Content.Load<Texture2D>("assets/images/controls");
            _oveja = Content.Load<Texture2D>("assets/images/Oveja");
            _toro = Content.Load<Texture2D>("assets/images/Toro");
            _mapNight = Content.Load<Texture2D>("assets/images/mapNight");
            _font = Content.Load<SpriteFont>("assets/fonts/font");
            _casa = Content.Load<Texture2D>("assets/images/house");
            _pantmuerte = Content.Load<Texture2D>("assets/images/pantallamuerte");
            _registroacciones = Content.Load<Texture2D>("assets/images/registro acciones");
            _meatDrop = Content.Load<Texture2D>("assets/images/meatDrop");
            _error = Content.Load<Texture2D>("assets/images/error");

            // [INICIO HORNO TEXTURAS COCINADOS - CARGAR]
            _carneCocinada = Content.Load<Texture2D>("assets/images/CarneCocinada");
            _vidrio = Content.Load<Texture2D>("assets/images/Vidrio");
            // [FIN HORNO TEXTURAS COCINADOS - CARGAR]

            _tabla = Content.Load<Texture2D>("assets/images/tabla");

            // [INICIO SPAWN ANIMALES - ASIGNAR TEXTURAS]
            for (int i = 0; i < ovejas.Count; i++)
            {
                var item = ovejas[i];
                item.SpriteSheet = _oveja;
                item.DropTexture = _meatDrop;
                ovejas[i] = item;
            }

            for (int i = 0; i < toros.Count; i++)
            {
                var item = toros[i];
                item.SpriteSheet = _toro;
                item.DropTexture = _meatDrop;
                toros[i] = item;
            }
            // [FIN SPAWN ANIMALES - ASIGNAR TEXTURAS]

            playerRectangle = new Rectangle[8, 3];
            int spriteWidth = 32;
            int spriteHeight = 32;
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    playerRectangle[i, j] = new Rectangle(j * spriteWidth, i * spriteHeight, spriteWidth, spriteHeight);
                }
            }

            // [INICIO INVENTARIO MATRIZ - SLOTS]
            inventorySlot[0, 0] = new Rectangle(128, 138, 70, 70);
            inventorySlot[0, 1] = new Rectangle(247, 138, 70, 70);
            inventorySlot[0, 2] = new Rectangle(366, 138, 70, 70);
            inventorySlot[0, 3] = new Rectangle(485, 138, 70, 70);
            inventorySlot[0, 4] = new Rectangle(597, 138, 70, 70);
            inventorySlot[1, 0] = new Rectangle(128, 250, 70, 70);
            inventorySlot[1, 1] = new Rectangle(247, 250, 70, 70);
            inventorySlot[1, 2] = new Rectangle(366, 250, 70, 70);
            inventorySlot[1, 3] = new Rectangle(485, 250, 70, 70);
            inventorySlot[1, 4] = new Rectangle(597, 250, 70, 70);
            // [FIN INVENTARIO MATRIZ - SLOTS]
        }

        void playerStats(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            playerHunger -= hungerDecayRate * deltaTime;
            playerEnergy -= energyDecayRate * deltaTime;
            playerHunger = MathHelper.Clamp(playerHunger, 0f, 100f);
            playerEnergy = MathHelper.Clamp(playerEnergy, 0f, 100f);
            if (playerHunger <= 0f)
            {
                playerHealth -= 5f * deltaTime;
            }
            if (playerHealth <= 0f)
            {
                playerHealth = 0f;
                isDead = true;
            }
        }

        private const float UmbralNocheOscura = 0.65f;

        void timeDay(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            dayTimer += deltaTime;
            if (dayTimer >= dayDuration)
            {
                dayTimer = 0f;
                currentDay++;
            }

            float nightIntensity = ObtenerIntensidadNoche();
            isNight = nightIntensity >= UmbralNocheOscura;

            // [INICIO CHIMENEA CASA - PROTECCION NOCTURNA]
            if (isNight && !enCasa && !chimeneaEncendida)
            {
                playerHealth -= 5f * deltaTime;
            }
            // [FIN CHIMENEA CASA - PROTECCION NOCTURNA]
        }

        // [INICIO LLUVIA - LOGICA DE CLIMA Y GOTAS]
        private void updateRain(GameTime gameTime)
        {
            float delta = (float)gameTime.ElapsedGameTime.TotalSeconds;
            rainCheckTimer += delta;

            if (rainCheckTimer >= rainCheckInterval)
            {
                rainCheckTimer = 0f;
                float roll = (float)_random.NextDouble();

                if (!isRaining && roll < rainChance)
                {
                    isRaining = true;
                }
                else if (isRaining && roll < rainStopChance)
                {
                    isRaining = false;
                }
            }

            if (!isRaining) return;

            int viewW = GraphicsDevice.Viewport.Width;
            int viewH = GraphicsDevice.Viewport.Height;

            for (int i = 0; i < rainDrops.Length; i++)
            {
                rainDrops[i].Position.X -= rainDrops[i].Speed * 0.25f * delta;
                rainDrops[i].Position.Y += rainDrops[i].Speed * delta;

                if (rainDrops[i].Position.Y > viewH || rainDrops[i].Position.X < -20f)
                {
                    rainDrops[i].Position.X = _random.Next(-50, viewW + 80);
                    rainDrops[i].Position.Y = _random.Next(-60, -10);
                }
            }
        }
        // [FIN LLUVIA - LOGICA DE CLIMA Y GOTAS]

        // [INICIO HORNO COLA CIRCULAR - LOGICA FIFO]
        private bool EncolarHorno(int itemEntrada, int itemResultado)
        {
            if (hornoCount >= HornoCapacidad)
            {
                MostrarError("Horno lleno");
                return false;
            }

            hornoCola[hornoTail] = new HornoItem
            {
                ItemEntrada = itemEntrada,
                ItemResultado = itemResultado,
                Timer = 0f,
                CookDuration = hornoCookTime
            };

            hornoTail = (hornoTail + 1) % HornoCapacidad;
            hornoCount++;
            return true;
        }

        private void ActualizarHorno(GameTime gameTime)
        {
            float delta = (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (_curKS.IsKeyDown(Keys.F) && _oldKS.IsKeyUp(Keys.F))
            {
                for (int fila = 0; fila < inventoryStorage.GetLength(0); fila++)
                {
                    bool metido = false;
                    for (int col = 0; col < inventoryStorage.GetLength(1); col++)
                    {
                        int item = inventoryStorage[fila, col];
                        if (item == 4 || item == 3)
                        {
                            int resultado = item == 4 ? 5 : 6;
                            if (EncolarHorno(item, resultado))
                            {
                                inventoryStorage[fila, col] = 0;
                                ConnectDB.actionLogData registroAccion = new ConnectDB.actionLogData
                                {
                                    id_session = sessionId,
                                    id_actionTypes = 4,
                                    day = currentDay,
                                    result = "Metio item al horno"
                                };
                                ConnectDB.actionLogs(registroAccion);
                                RegistrarAccion("Metio item al horno");
                                metido = true;
                            }
                            break;
                        }
                    }
                    if (metido) break;
                }
            }

            if (_curKS.IsKeyDown(Keys.G) && _oldKS.IsKeyUp(Keys.G) && hornoListos.Count > 0)
            {
                for (int i = hornoListos.Count - 1; i >= 0; i--)
                {
                    if (AgregarAlInventario(hornoListos[i]))
                    {
                        hornoListos.RemoveAt(i);
                        ConnectDB.actionLogData registroAccion = new ConnectDB.actionLogData
                        {
                            id_session = sessionId,
                            id_actionTypes = 5,
                            day = currentDay,
                            result = "saco  item del horno"
                        };
                        ConnectDB.actionLogs(registroAccion);
                        RegistrarAccion("Retiro item del horno");
                    }
                }
            }

            if (hornoCount > 0)
            {
                hornoCola[hornoHead].Timer += delta;

                if (hornoCola[hornoHead].Timer >= hornoCola[hornoHead].CookDuration)
                {
                    hornoListos.Add(hornoCola[hornoHead].ItemResultado);
                    hornoCola[hornoHead] = default;
                    hornoHead = (hornoHead + 1) % HornoCapacidad;
                    hornoCount--;
                    RegistrarAccion("Termino coccion en horno");
                }
            }
        }
        // [FIN HORNO COLA CIRCULAR - LOGICA FIFO]

        private void ActualizarAtaqueAnimal(GameTime gameTime, ref AnimalData animal)
        {
            if (animal.Estado != 1)
                return;

            float delta = (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (animal.HitCooldown > 0f)
                animal.HitCooldown -= delta;

            if (toolEquipped[1] && animal.HitCooldown <= 0f)
            {
                bool ataco = (_curMS.LeftButton == ButtonState.Pressed && _oldMS.LeftButton == ButtonState.Released) ||
                             (_curKS.IsKeyDown(Keys.E) && _oldKS.IsKeyUp(Keys.E));

                if (ataco)
                {
                    Rectangle alcanceHacha = new Rectangle(
                        (int)playerPosition.X - 24,
                        (int)playerPosition.Y - 24,
                        playerWidth + 48,
                        playerHeight + 48
                    );

                    Rectangle hitboxAnimal = new Rectangle(
                        (int)animal.Posicion.X,
                        (int)animal.Posicion.Y,
                        64,
                        64
                    );

                    if (alcanceHacha.Intersects(hitboxAnimal))
                    {
                        animal.Vida--;
                        animal.HitCooldown = 0.35f;

                        if (animal.Vida <= 0)
                        {
                            animal.Estado = 2;
                            animal.Moviendo = false;
                            ConnectDB.actionLogData registroAccion = new ConnectDB.actionLogData
                            {
                                id_session = sessionId,
                                id_actionTypes = 6,
                                day = currentDay,
                                result = $"Mato a{animal.Nombre}"
                            };
                            ConnectDB.actionLogs(registroAccion);
                            RegistrarAccion($"Mato a {animal.Nombre}");
                        }
                        else
                        {
                            ConnectDB.actionLogData registroAccion = new ConnectDB.actionLogData
                            {
                                id_session = sessionId,
                                id_actionTypes = 7,
                                day = currentDay,
                                result = $"Golpeo a {animal.Nombre}"
                            };
                            ConnectDB.actionLogs(registroAccion);
                            RegistrarAccion($"Golpeo a {animal.Nombre}");
                        }
                    }
                }
            }
        }

        private void RecogerDropAnimal(Rectangle playerHitbox, ref AnimalData animal, ref int count)
        {
            if (animal.Estado == 2 && animal.DropTexture != null)
            {
                Rectangle dropHitbox = new Rectangle(
                    (int)animal.Posicion.X,
                    (int)animal.Posicion.Y,
                    animal.DropTexture.Width,
                    animal.DropTexture.Height
                );

                if (playerHitbox.Intersects(dropHitbox) && _curKS.IsKeyDown(Keys.Q) && _oldKS.IsKeyUp(Keys.Q))
                {
                    if (AgregarAlInventario(animal.DropItemId))
                    {
                        animal.Estado = 0;
                        count++;
                        ConnectDB.actionLogData registroAccion = new ConnectDB.actionLogData
                        {
                            id_session = sessionId,
                            id_actionTypes = 7,
                            day = currentDay,
                            result = "Recogio carne"
                        };
                        ConnectDB.actionLogs(registroAccion);
                        RegistrarAccion("Recogio carne");
                    }
                }
            }
        }

        private void DibujarAnimal(AnimalData animal)
        {
            if (animal.Estado == 1 && animal.SpriteSheet != null)
            {
                int anchoFrame = animal.SpriteSheet.Width / animal.ColumnasSprite;
                int altoFrame = animal.SpriteSheet.Height / animal.FilasSprite;

                Rectangle sourceRect = new Rectangle(
                    animal.Frame * anchoFrame,
                    animal.DireccionSprite * altoFrame,
                    anchoFrame,
                    altoFrame
                );

                _spriteBatch.Draw(
                    animal.SpriteSheet,
                    animal.Posicion + animal.OffsetVisual,
                    sourceRect,
                    Color.White,
                    0f,
                    Vector2.Zero,
                    1f,
                    SpriteEffects.None,
                    animal.LayerDepth
                );
            }
            else if (animal.Estado == 2 && animal.DropTexture != null)
            {
                _spriteBatch.Draw(
                    animal.DropTexture,
                    animal.Posicion + animal.OffsetVisual,
                    null,
                    Color.White,
                    0f,
                    Vector2.Zero,
                    1f,
                    SpriteEffects.None,
                    0.1f
                );
            }
        }

        protected override void Update(GameTime gameTime)
        {
            _oldKS = _curKS;
            _curKS = Keyboard.GetState();
            _oldMS = _curMS;
            _curMS = Mouse.GetState();
            bool singleClick = _curMS.LeftButton == ButtonState.Pressed && _oldMS.LeftButton == ButtonState.Released;

            if (tiempoError > 0)
                tiempoError -= (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (_curKS.IsKeyDown(Keys.Escape) && _oldKS.IsKeyUp(Keys.Escape))
            {
                if (menuOpen)
                {
                    Exit();
                }
                else
                {
                    GuardarPartida();
                    menuOpen = true;
                }
            }

            Rectangle buttonPlay = new Rectangle(37, 90, 288, 96);
            Rectangle buttonControls = new Rectangle(91, 192, 288, 96);
            Rectangle buttonExit = new Rectangle(145, 294, 288, 96);
            Rectangle buttonExitControls = new Rectangle(345, 348, 288, 96);

            if (menuOpen)
            {
                _camera.Follow(Vector2.Zero, GraphicsDevice.Viewport);
                selectPlay = false;
                selectControls = false;
                selectExit = false;
                selectExitControls = false;

                if (!controlsOpen)
                {
                    if (singleClick)
                    {
                        _nameFieldActive = _nameInputBounds.Contains(_curMS.Position);
                    }
                    if (_nameFieldActive && _curKS.IsKeyDown(Keys.Back) && _oldKS.IsKeyUp(Keys.Back) && playerName.Length > 0)
                    {
                        playerName = playerName.Substring(0, playerName.Length - 1);
                    }
                    if (buttonPlay.Contains(_curMS.Position))
                    {
                        selectPlay = true;
                        if (singleClick && playerName != "")
                        {
                            CargarPartida(playerName);
                            menuOpen = false;
                        }
                    }
                    if (buttonControls.Contains(_curMS.Position))
                    {
                        selectControls = true;
                        if (singleClick) controlsOpen = true;
                    }
                    if (buttonExit.Contains(_curMS.Position))
                    {
                        selectExit = true;
                        if (singleClick) Exit();
                    }
                }
                else if (controlsOpen)
                {
                    if (buttonExitControls.Contains(_curMS.Position))
                    {
                        selectExitControls = true;
                        if (singleClick) controlsOpen = false;
                    }
                }
            }
            else if (!isDead)
            {
                inventory();
                actualizarSeleccionInventario(singleClick);
                comerCarneCocinada();
                movementPlayer(gameTime);
                gestionarEntradaCasa();
                ActualizarChimenea(gameTime);
                actualizarHerramienta();

                // [INICIO SPAWN ANIMALES - UPDATE LISTAS]
                ActualizarSpawnAnimales(gameTime);

                for (int i = 0; i < ovejas.Count; i++)
                {
                    var animal = ovejas[i];
                    ActualizarIAAnimal(gameTime, ref animal);
                    ActualizarAtaqueAnimal(gameTime, ref animal);
                    ovejas[i] = animal;
                }

                for (int i = 0; i < toros.Count; i++)
                {
                    var animal = toros[i];
                    ActualizarIAAnimal(gameTime, ref animal);
                    ActualizarDanioContactoAnimal(gameTime, ref animal);
                    ActualizarAtaqueAnimal(gameTime, ref animal);
                    toros[i] = animal;
                }
                // [FIN SPAWN ANIMALES - UPDATE LISTAS]

                playerStats(gameTime);
                timeDay(gameTime);
                updateRain(gameTime);
                ActualizarHorno(gameTime);

                if (!enCasa)
                {
                    collision(gameTime);
                    interact();
                    collectDrops();
                    colocarCasa();
                    _camera.Follow(new Vector2(playerPosition.X + playerWidth / 2f, playerPosition.Y + playerHeight / 2f), GraphicsDevice.Viewport);
                }
                else
                {
                    moverEnCasa(gameTime);
                    _camera.Follow(new Vector2(habitacionCasa.Center.X, habitacionCasa.Center.Y), GraphicsDevice.Viewport);
                }
            }
            else if (isDead)
            {
                _camera.Follow(new Vector2(playerPosition.X + playerWidth / 2f, playerPosition.Y + playerHeight / 2f), GraphicsDevice.Viewport);
                if (_curKS.IsKeyDown(Keys.Enter) && _oldKS.IsKeyUp(Keys.Enter))
                {
                    playerHealth = 100f;
                    playerHunger = 100f;
                    playerEnergy = 100f;
                    dayTimer = 0f;
                    isNight = false;
                    isDead = false;
                    enCasa = false;
                    chimeneaEncendida = false;
                    chimeneaTimer = 0f;
                    menuOpen = true;
                }
            }

            base.Update(gameTime);
        }

        // [INICIO INVENTARIO MATRIZ - AGREGAR ITEM]
        private bool AgregarAlInventario(int itemID)
        {
            for (int fila = 0; fila < inventoryStorage.GetLength(0); fila++)
            {
                for (int col = 0; col < inventoryStorage.GetLength(1); col++)
                {
                    if (inventoryStorage[fila, col] == 0)
                    {
                        inventoryStorage[fila, col] = itemID;
                        return true;
                    }
                }
            }
            MostrarError("No tienes suficiente espacio");
            return false;
        }
        // [FIN INVENTARIO MATRIZ - AGREGAR ITEM]

        private void checkDropPickup(Rectangle playerHitbox, Vector2[] dropPos, Texture2D dropTex, int[] state, ref int count, int itemID)
        {
            for (int i = 0; i < dropPos.Length; i++)
            {
                if (state[i] == 2)
                {
                    Rectangle dropHitbox = new Rectangle((int)dropPos[i].X, (int)dropPos[i].Y, dropTex.Width, dropTex.Height);
                    if (playerHitbox.Intersects(dropHitbox) && _curKS.IsKeyDown(Keys.Q) && _oldKS.IsKeyUp(Keys.Q))
                    {
                        if (AgregarAlInventario(itemID))
                        {
                            state[i] = 0;
                            count++;
                            if (itemID == 1)
                            {
                                ConnectDB.actionLogData registroAccion = new ConnectDB.actionLogData
                                {
                                    id_session = sessionId,
                                    id_actionTypes = 8,
                                    day = currentDay,
                                    result = "Recogio madera"
                                };
                                ConnectDB.actionLogs(registroAccion);
                                RegistrarAccion("Recogio madera");
                            }
                            else if (itemID == 2)
                            {
                                ConnectDB.actionLogData registroAccion = new ConnectDB.actionLogData
                                {
                                    id_session = sessionId,
                                    id_actionTypes = 9,
                                    day = currentDay,
                                    result = "Recogio piedra"
                                };
                                ConnectDB.actionLogs(registroAccion);
                                RegistrarAccion("Recogio piedra");
                            }
                            else if (itemID == 3)
                            {
                                ConnectDB.actionLogData registroAccion = new ConnectDB.actionLogData
                                {
                                    id_session = sessionId,
                                    id_actionTypes = 10,
                                    day = currentDay,
                                    result = "Recogio arena"
                                };
                                ConnectDB.actionLogs(registroAccion);
                                RegistrarAccion("Recogio arena");
                            }                
                        }
                    }
                }
            }
        }

        private void collectDrops()
        {
            Rectangle playerHitbox = new Rectangle((int)playerPosition.X, (int)playerPosition.Y, playerWidth, playerHeight);
            checkDropPickup(playerHitbox, rockPosition, _rockDrop, rockState, ref rockCount, 2);
            checkDropPickup(playerHitbox, treePosition, _treeDrop, treeState, ref treeCount, 1);
            checkDropPickup(playerHitbox, sandPosition, _sandDrop, sandState, ref sandCount, 3);

            // [INICIO SPAWN ANIMALES - RECOGER DROPS]
            for (int i = 0; i < ovejas.Count; i++)
            {
                var animal = ovejas[i];
                RecogerDropAnimal(playerHitbox, ref animal, ref meatCount);
                ovejas[i] = animal;
            }

            for (int i = 0; i < toros.Count; i++)
            {
                var animal = toros[i];
                RecogerDropAnimal(playerHitbox, ref animal, ref meatCount);
                toros[i] = animal;
            }
            // [FIN SPAWN ANIMALES - RECOGER DROPS]
        }

        private void drawResource(Texture2D res, Texture2D resDrop, Vector2[] resPosition, int[] resState)
        {
            for (int i = 0; i < resPosition.Length; i++)
            {
                if (resState[i] == 1)
                {
                    _spriteBatch.Draw(res, resPosition[i], null, Color.White, 0.0f, Vector2.Zero, 1.0f, SpriteEffects.None, 0.1f);
                }
                else if (resState[i] == 2)
                {
                    _spriteBatch.Draw(resDrop, resPosition[i], null, Color.White, 0.0f, Vector2.Zero, 1.0f, SpriteEffects.None, 0.1f);
                }
            }
        }

        private float ObtenerIntensidadNoche()
        {
            if (dayDuration <= 0f)
                return 0f;

            float dayProgress = dayTimer / dayDuration;
            return (MathF.Sin(dayProgress * MathF.PI * 2f - MathF.PI / 2f) + 1f) / 2f;
        }

        protected override void Draw(GameTime gameTime)
        {
            if (enCasa)
            {
                GraphicsDevice.Clear(Color.Black);
                _spriteBatch.Begin(SpriteSortMode.FrontToBack, BlendState.AlphaBlend, samplerState: SamplerState.PointClamp, transformMatrix: _camera.Transform);

                int tamTile = 71;
                for (int x = habitacionCasa.Left; x < habitacionCasa.Right; x += tamTile)
                {
                    for (int y = habitacionCasa.Top; y < habitacionCasa.Bottom; y += tamTile)
                    {
                        _spriteBatch.Draw(
                            _tabla,
                            new Vector2(x, y),
                            null,
                            Color.White,
                            0f,
                            Vector2.Zero,
                            1f,
                            SpriteEffects.None,
                            0.1f
                        );
                    }
                }

                // [INICIO CHIMENEA CASA - DIBUJAR CHIMENEA]
                Color colorChimenea = chimeneaEncendida ? new Color(255, 120, 30) : new Color(90, 90, 95);
                _spriteBatch.Draw(_pixel, chimeneaBounds, null, colorChimenea, 0f, Vector2.Zero, SpriteEffects.None, 0.16f);
                if (chimeneaEncendida)
                {
                    Rectangle llamaRect = new Rectangle(chimeneaBounds.X + 18, chimeneaBounds.Y + 12, chimeneaBounds.Width - 36, chimeneaBounds.Height - 22);
                    _spriteBatch.Draw(_pixel, llamaRect, null, new Color(255, 220, 70), 0f, Vector2.Zero, SpriteEffects.None, 0.17f);
                }
                // [FIN CHIMENEA CASA - DIBUJAR CHIMENEA]

                _spriteBatch.Draw(_pixel, puertaSalidaCasa, null, new Color(60, 35, 15, 180), 0f, Vector2.Zero, SpriteEffects.None, 0.18f);
                _spriteBatch.Draw(_player, playerPosition, playerRectangle[playerDirection, currentAnimationIndex], Color.White, 0f, Vector2.Zero, 2.0f, SpriteEffects.None, 0.3f);

                _spriteBatch.End();
            }
            else
            {
                GraphicsDevice.Clear(Color.CornflowerBlue);
                _spriteBatch.Begin(SpriteSortMode.FrontToBack, BlendState.AlphaBlend, samplerState: SamplerState.PointClamp, transformMatrix: _camera.Transform);
                _spriteBatch.Draw(_map, mapPosition, null, Color.White, 0.0f, Vector2.Zero, 1.0f, SpriteEffects.None, 0.0f);
                drawResource(_rock, _rockDrop, rockPosition, rockState);
                drawResource(_sand, _sandDrop, sandPosition, sandState);

                for (int i = 0; i < treePosition.Length; i++)
                {
                    if (treeState[i] == 1)
                    {
                        _spriteBatch.Draw(_bottomTree, treePosition[i], null, Color.White, 0.0f, Vector2.Zero, 1.0f, SpriteEffects.None, 0.3f);
                        _spriteBatch.Draw(_topTree, treePosition[i] - new Vector2(Epos(0), Epos(1)), null, Color.White, 0.0f, Vector2.Zero, 1.0f, SpriteEffects.None, 0.4f);
                    }
                    else if (treeState[i] == 2)
                    {
                        _spriteBatch.Draw(_treeDrop, treePosition[i], null, Color.White, 0.0f, Vector2.Zero, 1.0f, SpriteEffects.None, 0.1f);
                    }
                }

                if (casaColocada)
                {
                    _spriteBatch.Draw(_casa, casaPosition, null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0.35f);
                }

                // [INICIO SPAWN ANIMALES - DIBUJAR LISTAS]
                for (int i = 0; i < ovejas.Count; i++)
                {
                    var animal = ovejas[i];
                    if (animal.Estado == 1)
                    {
                        Rectangle areaVision = Rectangle.Empty;
                        switch (animal.UltimoMov)
                        {
                            case 0:
                                areaVision = new Rectangle((int)animal.Posicion.X, (int)animal.Posicion.Y - Epos(1), Epos(3), Epos(3));
                                break;
                            case 1:
                                areaVision = new Rectangle((int)animal.Posicion.X - Epos(2), (int)animal.Posicion.Y - Epos(1), Epos(3), Epos(3));
                                break;
                            case 2:
                                areaVision = new Rectangle((int)animal.Posicion.X - Epos(1), (int)animal.Posicion.Y, Epos(3), Epos(3));
                                break;
                            case 3:
                                areaVision = new Rectangle((int)animal.Posicion.X - Epos(1), (int)animal.Posicion.Y - Epos(2), Epos(3), Epos(3));
                                break;
                        }
                        _spriteBatch.Draw(_pixel, areaVision, null, new Color(255, 220, 80, 45), 0f, Vector2.Zero, SpriteEffects.None, 0.25f);
                    }
                    DibujarAnimal(animal);
                }

                for (int i = 0; i < toros.Count; i++)
                {
                    var animal = toros[i];
                    if (animal.Estado == 1)
                    {
                        Rectangle areaVisionToro = Rectangle.Empty;
                        switch (animal.UltimoMov)
                        {
                            case 0:
                                areaVisionToro = new Rectangle((int)animal.Posicion.X, (int)animal.Posicion.Y - Epos(1), Epos(3), Epos(3));
                                break;
                            case 1:
                                areaVisionToro = new Rectangle((int)animal.Posicion.X - Epos(2), (int)animal.Posicion.Y - Epos(1), Epos(3), Epos(3));
                                break;
                            case 2:
                                areaVisionToro = new Rectangle((int)animal.Posicion.X - Epos(1), (int)animal.Posicion.Y, Epos(3), Epos(3));
                                break;
                            case 3:
                                areaVisionToro = new Rectangle((int)animal.Posicion.X - Epos(1), (int)animal.Posicion.Y - Epos(2), Epos(3), Epos(3));
                                break;
                        }
                        _spriteBatch.Draw(_pixel, areaVisionToro, null, new Color(255, 70, 70, 55), 0f, Vector2.Zero, SpriteEffects.None, 0.251f);
                    }
                    DibujarAnimal(animal);
                }
                // [FIN SPAWN ANIMALES - DIBUJAR LISTAS]

                _spriteBatch.Draw(_player, playerPosition, playerRectangle[playerDirection, currentAnimationIndex], Color.White, 0.0f, Vector2.Zero, 2.0f, SpriteEffects.None, 0.298f);
                if (toolEquipped[0])
                {
                    _spriteBatch.Draw(_woodPicaxe, toolPosition, null, Color.White, 0.0f, Vector2.Zero, 0.3f, SpriteEffects.None, 0.299f);
                }
                else if (toolEquipped[1])
                {
                    _spriteBatch.Draw(_woodAxe, toolPosition, null, Color.White, 0.0f, Vector2.Zero, 0.3f, SpriteEffects.None, 0.299f);
                }
                else if (toolEquipped[2])
                {
                    _spriteBatch.Draw(_woodShovel, toolPosition, null, Color.White, 0.0f, Vector2.Zero, 0.3f, SpriteEffects.None, 0.299f);
                }
                _spriteBatch.End();
            }

            _spriteBatch.Begin(SpriteSortMode.FrontToBack, BlendState.AlphaBlend, samplerState: SamplerState.PointClamp);
            Color colorDay = Color.Transparent;
            Color colorNight = new Color(10, 15, 45) * 0.75f;
            float nightIntensity = (enCasa || chimeneaEncendida) ? 0f : ObtenerIntensidadNoche();
            Color actualTime = Color.Lerp(colorDay, colorNight, nightIntensity);
            Rectangle fullScreen = new Rectangle(0, 0, GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height);
            _spriteBatch.Draw(_mapNight, fullScreen, null, actualTime, 0.0f, Vector2.Zero, SpriteEffects.None, 0.01f);

            // [INICIO LLUVIA - DIBUJAR GOTAS]
            if (isRaining && !menuOpen && !isDead && !enCasa)
            {
                Color rainColor = new Color(170, 205, 255, 140);
                for (int i = 0; i < rainDrops.Length; i++)
                {
                    Rectangle dropRect = new Rectangle(
                        (int)rainDrops[i].Position.X,
                        (int)rainDrops[i].Position.Y,
                        2,
                        (int)rainDrops[i].Length
                    );
                    _spriteBatch.Draw(_pixel, dropRect, null, rainColor, -0.22f, Vector2.Zero, SpriteEffects.None, 0.75f);
                }
            }
            // [FIN LLUVIA - DIBUJAR GOTAS]

            // [INICIO HORNO COLA CIRCULAR - DIBUJAR ESTADO EN PANTALLA]
            if (!menuOpen && !isDead)
            {
                float progresoActual = hornoCount > 0
                    ? MathHelper.Clamp(hornoCola[hornoHead].Timer / hornoCola[hornoHead].CookDuration, 0f, 1f)
                    : 0f;
                string hornoTexto = $"Horno (FIFO): {hornoCount}/{HornoCapacidad} | Activo: {(int)(progresoActual * 100)}% | Listos: {hornoListos.Count} [F:Meter / G:Sacar]";
                _spriteBatch.DrawString(_font, hornoTexto, new Vector2(20, 80), Color.White, 0f, Vector2.Zero, 0.9f, SpriteEffects.None, 0.85f);

                // [INICIO CHIMENEA CASA - ESTADO HUD]
                string estadoChimeneaTexto = chimeneaEncendida
                    ? $"Chimenea: ENCENDIDA ({(int)Math.Ceiling(chimeneaTimer)}s)"
                    : "Chimenea: APAGADA";
                _spriteBatch.DrawString(_font, estadoChimeneaTexto, new Vector2(20, 106), chimeneaEncendida ? Color.Orange : Color.LightGray, 0f, Vector2.Zero, 0.9f, SpriteEffects.None, 0.85f);
                // [FIN CHIMENEA CASA - ESTADO HUD]

                // [INICIO SPAWN ANIMALES - HUD POBLACION]
                string faunaTexto = $"Fauna: Ovejas {ContarAnimalesActivos(ovejas)}/{MaxOvejasActivas} | Toros {ContarAnimalesActivos(toros)}/{MaxTorosActivos}";
                _spriteBatch.DrawString(_font, faunaTexto, new Vector2(20, 130), Color.White, 0f, Vector2.Zero, 0.85f, SpriteEffects.None, 0.85f);
                // [FIN SPAWN ANIMALES - HUD POBLACION]
            }
            // [FIN HORNO COLA CIRCULAR - DIBUJAR ESTADO EN PANTALLA]

            if (_openInventory && !isDead)
            {
                _spriteBatch.Draw(_inventory, new Vector2((GraphicsDevice.Viewport.Width / 2) - _inventory.Width / 2 * 7, (GraphicsDevice.Viewport.Height / 2) - _inventory.Height / 2 * 7), null, Color.White, 0.0f, Vector2.Zero, 7.0f, SpriteEffects.None, 0.8f);
                // [INICIO INVENTARIO MATRIZ - DIBUJAR ITEMS]
                for (int fila = 0; fila < inventoryStorage.GetLength(0); fila++)
                {
                    for (int col = 0; col < inventoryStorage.GetLength(1); col++)
                    {
                        int item = inventoryStorage[fila, col];
                        // [INICIO INVENTARIO OFFSET Y - RECTANGULO BAJADO]
                        Rectangle slotDestino = inventorySlot[fila, col];
                        slotDestino.Y += inventoryItemOffsetY;
                        // [FIN INVENTARIO OFFSET Y - RECTANGULO BAJADO]
                        if (item == 1)
                        {
                            _spriteBatch.Draw(_treeDrop, slotDestino, null, Color.White, 0.0f, Vector2.Zero, SpriteEffects.None, 0.9f);
                        }
                        if (item == 2)
                        {
                            _spriteBatch.Draw(_rockDrop, slotDestino, null, Color.White, 0.0f, Vector2.Zero, SpriteEffects.None, 0.9f);
                        }
                        if (item == 3)
                        {
                            _spriteBatch.Draw(_sandDrop, slotDestino, null, Color.White, 0.0f, Vector2.Zero, SpriteEffects.None, 0.9f);
                        }
                        if (item == 4)
                        {
                            _spriteBatch.Draw(_meatDrop, slotDestino, null, Color.White, 0.0f, Vector2.Zero, SpriteEffects.None, 0.9f);
                        }
                        // [INICIO HORNO TEXTURAS COCINADOS - DIBUJAR]
                        if (item == 5)
                        {
                            _spriteBatch.Draw(_carneCocinada, slotDestino, null, Color.White, 0.0f, Vector2.Zero, SpriteEffects.None, 0.9f);
                        }
                        if (item == 6)
                        {
                            _spriteBatch.Draw(_vidrio, slotDestino, null, Color.White, 0.0f, Vector2.Zero, SpriteEffects.None, 0.9f);
                        }
                        // [FIN HORNO TEXTURAS COCINADOS - DIBUJAR]

                        // [INICIO INVENTARIO SELECCION Y MOVER - RESALTAR SLOT]
                        if (fila == selectedSlotFila && col == selectedSlotCol)
                        {
                            Rectangle slotRect = inventorySlot[fila, col];
                            Color highlightColor = new Color(255, 230, 80, 110);
                            _spriteBatch.Draw(_pixel, slotRect, null, highlightColor, 0f, Vector2.Zero, SpriteEffects.None, 0.85f);
                        }
                        // [FIN INVENTARIO SELECCION Y MOVER - RESALTAR SLOT]
                    }
                }
                // [FIN INVENTARIO MATRIZ - DIBUJAR ITEMS]
            }

            _spriteBatch.DrawString(_font, "Ultima accion: " + ultimaAccion, new Vector2(20, 50), Color.White);
            if (_curKS.IsKeyDown(Keys.H))
            {
                int espacioR = 33;
                _spriteBatch.Draw(_registroacciones, new Vector2(620, 60), null, Color.White, 0.0f, Vector2.Zero, 1.0f, SpriteEffects.None, 0.98f);
                foreach (string accion in historialAcciones)
                {
                    espacioR += 32;
                    if (espacioR + 32 > 350)
                        break;
                    _spriteBatch.DrawString(_font, accion, new Vector2(630, espacioR), Color.White, 0.0f, Vector2.Zero, 1.0f, SpriteEffects.None, 0.99f);
                }
            }

            if (tiempoError > 0)
            {
                _spriteBatch.Draw(_error, new Vector2(20, 300), null, Color.White, 0f, Vector2.Zero, 1.1f, SpriteEffects.None, 0.98f);
                foreach (string mensaje in mensajesError)
                {
                    _spriteBatch.DrawString(_font, mensaje, new Vector2(80, 325), Color.Red, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0.99f);
                }
            }

            string avisoMostrar = !string.IsNullOrEmpty(avisoChimenea) ? avisoChimenea : avisoPuertaCasa;
            if (!string.IsNullOrEmpty(avisoMostrar) && !menuOpen && !isDead)
            {
                Vector2 tamTexto = _font.MeasureString(avisoMostrar);
                Vector2 posTexto = new Vector2(
                    (GraphicsDevice.Viewport.Width - tamTexto.X) / 2f,
                    GraphicsDevice.Viewport.Height - 80f
                );

                Rectangle fondoAviso = new Rectangle(
                    (int)posTexto.X - 12,
                    (int)posTexto.Y - 6,
                    (int)tamTexto.X + 24,
                    (int)tamTexto.Y + 12
                );

                _spriteBatch.Draw(_pixel, fondoAviso, null, new Color(0, 0, 0, 180), 0f, Vector2.Zero, SpriteEffects.None, 0.95f);
                _spriteBatch.DrawString(_font, avisoMostrar, posTexto, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0.96f);
            }

            if (menuOpen)
            {
                _spriteBatch.Draw(_menu, new Vector2(0, 0), null, Color.White, 0.0f, Vector2.Zero, 1.0f, SpriteEffects.None, 0.98f);
                if (!controlsOpen)
                {
                    Color nameFieldBorder = _nameFieldActive ? Color.Cyan : Color.LightGray;
                    _spriteBatch.DrawString(_font, "Nombre de usuario", new Vector2(37, 392), Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0.995f);
                    _spriteBatch.Draw(_pixel, _nameInputBounds, null, nameFieldBorder, 0f, Vector2.Zero, SpriteEffects.None, 0.996f);
                    _spriteBatch.Draw(_pixel, new Rectangle(_nameInputBounds.X + 2, _nameInputBounds.Y + 2, _nameInputBounds.Width - 4, _nameInputBounds.Height - 4), null, new Color(25, 28, 52), 0f, Vector2.Zero, SpriteEffects.None, 0.997f);
                    string nameText = playerName.Length == 0 ? "Haz clic para escribir..." : playerName;
                    _spriteBatch.DrawString(_font, nameText, new Vector2(_nameInputBounds.X + 10, _nameInputBounds.Y + 13), Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0.998f);
                }
                if (selectPlay)
                {
                    _spriteBatch.Draw(_select_play, new Vector2(37, 90), null, Color.White, 0.0f, Vector2.Zero, 1.0f, SpriteEffects.None, 0.99f);
                }
                if (selectControls)
                {
                    _spriteBatch.Draw(_select_controls, new Vector2(91, 192), null, Color.White, 0.0f, Vector2.Zero, 1.0f, SpriteEffects.None, 0.99f);
                }
                if (selectExit)
                {
                    _spriteBatch.Draw(_select_exit, new Vector2(145, 294), null, Color.White, 0.0f, Vector2.Zero, 1.0f, SpriteEffects.None, 0.99f);
                }
                if (controlsOpen)
                {
                    _spriteBatch.Draw(_controls, new Vector2(0, 0), null, Color.White, 0.0f, Vector2.Zero, 1.0f, SpriteEffects.None, 0.99f);
                    if (selectExitControls)
                    {
                        _spriteBatch.Draw(_select_exit, new Vector2(345, 348), null, Color.White, 0.0f, Vector2.Zero, 1.0f, SpriteEffects.None, 0.995f);
                    }
                }
            }

            string statsText = $"Salud: {(int)playerHealth} | Hambre: {(int)playerHunger} | Energia: {(int)playerEnergy} | Moral: {playerMoral}";
            _spriteBatch.DrawString(_font, statsText, new Vector2(20, 20), Color.White, 0.0f, Vector2.Zero, 1.0f, SpriteEffects.None, 0.8f);
            string dayText = $"Dia: {currentDay}";
            Vector2 textSize = _font.MeasureString(dayText);
            float textX = GraphicsDevice.Viewport.Width - textSize.X - 20f;
            float textY = 20f;
            _spriteBatch.DrawString(_font, dayText, new Vector2(textX, textY), Color.White, 0.0f, Vector2.Zero, 1.0f, SpriteEffects.None, 0.8f);

            if (isDead)
            {
                _spriteBatch.Draw(_pantmuerte, fullScreen, null, Color.White, 0.0f, Vector2.Zero, SpriteEffects.None, 1.0f);
            }

            _spriteBatch.End();
            base.Draw(gameTime);
        }

        private void movementPlayer(GameTime gameTime)
        {
            movement = Vector2.Zero;
            if (_curKS.IsKeyDown(Keys.W)) movement.Y -= 1;
            if (_curKS.IsKeyDown(Keys.S)) movement.Y += 1;
            if (_curKS.IsKeyDown(Keys.A)) movement.X -= 1;
            if (_curKS.IsKeyDown(Keys.D)) movement.X += 1;
            if (movement != Vector2.Zero)
            {
                movement.Normalize();
                if (movement.X < 0 && movement.Y < 0) playerDirection = 6;
                else if (movement.X > 0 && movement.Y < 0) playerDirection = 7;
                else if (movement.X < 0 && movement.Y > 0) playerDirection = 4;
                else if (movement.X > 0 && movement.Y > 0) playerDirection = 5;
                else if (movement.Y < 0) playerDirection = 1;
                else if (movement.Y > 0) playerDirection = 0;
                else if (movement.X < 0) playerDirection = 2;
                else if (movement.X > 0) playerDirection = 3;
            }
            else
            {
                playerTimer = 0f;
            }
            animation(gameTime);
        }

        private void CheckCollisions(ref Vector2 playerPosition, ref Rectangle playerHitbox, Vector2[] objPosition, int[] objState, Texture2D obj, float movement, bool movementX)
        {
            for (int i = 0; i < objPosition.Length; i++)
            {
                if (objState[i] != 1) continue;
                Rectangle objHitbox = new Rectangle((int)objPosition[i].X, (int)objPosition[i].Y, obj.Width, obj.Height);
                if (playerHitbox.Intersects(objHitbox))
                {
                    if (movementX)
                    {
                        if (movement > 0) playerPosition.X = objHitbox.Left - playerWidth;
                        else if (movement < 0) playerPosition.X = objHitbox.Right;
                        playerHitbox.X = (int)playerPosition.X;
                    }
                    else
                    {
                        if (movement > 0) playerPosition.Y = objHitbox.Top - playerHeight;
                        else if (movement < 0) playerPosition.Y = objHitbox.Bottom;
                        playerHitbox.Y = (int)playerPosition.Y;
                    }
                }
            }
        }

        private void collision(GameTime gameTime)
        {
            float delta = (float)gameTime.ElapsedGameTime.TotalSeconds;

            // [INICIO LLUVIA - VELOCIDAD CON LLUVIA]
            float currentSpeed = isRaining ? velocidadGlobal * rainSpeedMultiplier : velocidadGlobal;
            // [FIN LLUVIA - VELOCIDAD CON LLUVIA]

            playerPosition.X += movement.X * currentSpeed * delta;
            if (playerPosition.X < 497) playerPosition.X = 497;
            if (playerPosition.X > 2279) playerPosition.X = 2279;
            Rectangle playerHitboxX = new Rectangle((int)playerPosition.X, (int)playerPosition.Y, playerWidth, playerHeight);
            CheckCollisions(ref playerPosition, ref playerHitboxX, rockPosition, rockState, _rock, movement.X, true);
            CheckCollisions(ref playerPosition, ref playerHitboxX, treePosition, treeState, _bottomTree, movement.X, true);
            CheckCollisions(ref playerPosition, ref playerHitboxX, sandPosition, sandState, _sand, movement.X, true);

            playerPosition.Y += movement.Y * currentSpeed * delta;
            if (playerPosition.Y < 355) playerPosition.Y = 355;
            if (playerPosition.Y > 2137) playerPosition.Y = 2137;
            Rectangle playerHitboxY = new Rectangle((int)playerPosition.X, (int)playerPosition.Y, playerWidth, playerHeight);
            CheckCollisions(ref playerPosition, ref playerHitboxY, rockPosition, rockState, _rock, movement.Y, false);
            CheckCollisions(ref playerPosition, ref playerHitboxY, treePosition, treeState, _bottomTree, movement.Y, false);
            CheckCollisions(ref playerPosition, ref playerHitboxY, sandPosition, sandState, _sand, movement.Y, false);
        }

        private void inventory()
        {
            if (_curKS.IsKeyDown(Keys.Tab) && _oldKS.IsKeyUp(Keys.Tab))
            {
                _openInventory = !_openInventory;

                // [INICIO INVENTARIO SELECCION Y MOVER - LIMPIAR AL CERRAR]
                if (!_openInventory)
                {
                    selectedSlotFila = -1;
                    selectedSlotCol = -1;
                }
                // [FIN INVENTARIO SELECCION Y MOVER - LIMPIAR AL CERRAR]
            }
        }

        // [INICIO INVENTARIO SELECCION Y MOVER - LOGICA]
        private void actualizarSeleccionInventario(bool singleClick)
        {
            if (!_openInventory)
            {
                selectedSlotFila = -1;
                selectedSlotCol = -1;
                return;
            }

            if (!singleClick) return;

            Point mousePos = _curMS.Position;

            for (int fila = 0; fila < inventorySlot.GetLength(0); fila++)
            {
                for (int col = 0; col < inventorySlot.GetLength(1); col++)
                {
                    if (inventorySlot[fila, col].Contains(mousePos))
                    {
                        if (selectedSlotFila == -1 && selectedSlotCol == -1)
                        {
                            if (inventoryStorage[fila, col] != 0)
                            {
                                selectedSlotFila = fila;
                                selectedSlotCol = col;
                            }
                        }
                        else if (selectedSlotFila == fila && selectedSlotCol == col)
                        {
                            selectedSlotFila = -1;
                            selectedSlotCol = -1;
                        }
                        else
                        {
                            int itemOrigen = inventoryStorage[selectedSlotFila, selectedSlotCol];
                            int itemDestino = inventoryStorage[fila, col];

                            inventoryStorage[fila, col] = itemOrigen;
                            inventoryStorage[selectedSlotFila, selectedSlotCol] = itemDestino;

                            selectedSlotFila = -1;
                            selectedSlotCol = -1;
                            ConnectDB.actionLogData registroAccion = new ConnectDB.actionLogData
                            {
                                id_session = sessionId,
                                id_actionTypes = 11,
                                day = currentDay,
                                result = "Movio item"
                            };
                            ConnectDB.actionLogs(registroAccion);
                            RegistrarAccion("Movio item en inventario");
                        }
                        return;
                    }
                }
            }
        }
        // [FIN INVENTARIO SELECCION Y MOVER - LOGICA]

        // [INICIO COMER CARNE COCINADA - LOGICA]
        private void comerCarneCocinada()
        {
            if (!_openInventory)
                return;

            if (selectedSlotFila < 0 || selectedSlotCol < 0)
                return;

            if (inventoryStorage[selectedSlotFila, selectedSlotCol] == 5)
            {
                if (_curKS.IsKeyDown(Keys.Enter) && _oldKS.IsKeyUp(Keys.Enter))
                {
                    inventoryStorage[selectedSlotFila, selectedSlotCol] = 0;
                    selectedSlotFila = -1;
                    selectedSlotCol = -1;
                    playerHealth = MathHelper.Clamp(playerHealth + cookedMeatHealAmount, 0f, 100f);
                    playerEnergy = MathHelper.Clamp(playerEnergy + cookedMeatEnergyAmount, 0f, 100f);
                    ConnectDB.actionLogData registroAccion = new ConnectDB.actionLogData
                    {
                        id_session = sessionId,
                        id_actionTypes = 12,
                        day = currentDay,
                        result = "Comio carne cocinada"
                    };
                    ConnectDB.actionLogs(registroAccion);
                    RegistrarAccion("Comio carne cocinada");
                }
            }
        }
        // [FIN COMER CARNE COCINADA - LOGICA]

        private bool PuedeMoverAnimal(Vector2 destino)
        {
            Rectangle animalHitbox = new Rectangle((int)destino.X, (int)destino.Y, 64, 64);
            if (destino.X < 497 || destino.X > 2279 || destino.Y < 355 || destino.Y > 2137)
                return false;

            for (int i = 0; i < rockPosition.Length; i++)
            {
                if (rockState[i] == 1)
                {
                    Rectangle obstaculo = new Rectangle((int)rockPosition[i].X, (int)rockPosition[i].Y, _rock.Width, _rock.Height);
                    if (animalHitbox.Intersects(obstaculo)) return false;
                }
            }

            for (int i = 0; i < treePosition.Length; i++)
            {
                if (treeState[i] == 1)
                {
                    Rectangle obstaculo = new Rectangle((int)treePosition[i].X, (int)treePosition[i].Y, _bottomTree.Width, _bottomTree.Height);
                    if (animalHitbox.Intersects(obstaculo)) return false;
                }
            }

            for (int i = 0; i < sandPosition.Length; i++)
            {
                if (sandState[i] == 1)
                {
                    Rectangle obstaculo = new Rectangle((int)sandPosition[i].X, (int)sandPosition[i].Y, _sand.Width, _sand.Height);
                    if (animalHitbox.Intersects(obstaculo)) return false;
                }
            }

            return true;
        }

        private Vector2 ObtenerVectorDireccion(int dir)
        {
            return dir switch
            {
                0 => new Vector2(1, 0),
                1 => new Vector2(-1, 0),
                2 => new Vector2(0, 1),
                3 => new Vector2(0, -1),
                _ => Vector2.Zero
            };
        }

        private void ActualizarDanioContactoAnimal(GameTime gameTime, ref AnimalData animal)
        {
            if (animal.Estado != 1 || animal.DanioContacto <= 0f)
                return;

            float delta = (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (animal.AttackCooldown > 0f)
                animal.AttackCooldown -= delta;

            if (animal.AttackCooldown <= 0f)
            {
                Rectangle jugadorHitbox = new Rectangle(
                    (int)playerPosition.X,
                    (int)playerPosition.Y,
                    playerWidth,
                    playerHeight
                );

                Rectangle toroHitbox = new Rectangle(
                    (int)animal.Posicion.X,
                    (int)animal.Posicion.Y,
                    64,
                    64
                );

                if (jugadorHitbox.Intersects(toroHitbox))
                {
                    playerHealth -= animal.DanioContacto;
                    playerHealth = MathHelper.Clamp(playerHealth, 0f, 100f);
                    animal.AttackCooldown = 1.0f;

                    RegistrarAccion($"El toro te golpeo (-{(int)animal.DanioContacto} salud)");

                    if (playerHealth <= 0f)
                    {
                        playerHealth = 0f;
                        isDead = true;
                    }
                }
            }
        }

        private void ActualizarIAAnimal(GameTime gameTime, ref AnimalData animal)
        {
            if (animal.Estado != 1)
                return;

            float delta = (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (animal.Moviendo)
            {
                animal.MoveTimer += delta;
                animal.AnimTimer += delta;
                float progreso = MathHelper.Clamp(animal.MoveTimer / animal.MoveDuration, 0f, 1f);
                animal.Posicion = Vector2.Lerp(animal.Inicio, animal.Destino, progreso);

                if (animal.AnimTimer >= animal.AnimSpeed)
                {
                    animal.Frame = (animal.Frame + 1) % animal.ColumnasSprite;
                    animal.AnimTimer = 0f;
                }

                if (progreso >= 1f)
                {
                    animal.Posicion = animal.Destino;
                    animal.Moviendo = false;
                    animal.Frame = 1;
                    animal.Timer = 0f;
                    animal.Esperando = true;
                    animal.Delay = animal.MovimientosObjetivo > 0 ? 0.2f : 1f;
                }
                return;
            }

            if (animal.Esperando)
            {
                animal.Timer += delta;
                if (animal.Timer < animal.Delay)
                    return;

                animal.Esperando = false;
                animal.Timer = 0f;

                Point jugador = new Point((int)(playerPosition.X + playerWidth / 2), (int)(playerPosition.Y + playerHeight / 2));
                Rectangle visionDerecha = new Rectangle((int)animal.Posicion.X, (int)animal.Posicion.Y - Epos(1), Epos(3), Epos(3));
                Rectangle visionIzquierda = new Rectangle((int)animal.Posicion.X - Epos(2), (int)animal.Posicion.Y - Epos(1), Epos(3), Epos(3));
                Rectangle visionArriba = new Rectangle((int)animal.Posicion.X - Epos(1), (int)animal.Posicion.Y - Epos(2), Epos(3), Epos(3));
                Rectangle visionAbajo = new Rectangle((int)animal.Posicion.X - Epos(1), (int)animal.Posicion.Y, Epos(3), Epos(3));

                bool vioDerecha = visionDerecha.Contains(jugador) && animal.UltimoMov == 0;
                bool vioIzquierda = visionIzquierda.Contains(jugador) && animal.UltimoMov == 1;
                bool vioAbajo = visionAbajo.Contains(jugador) && animal.UltimoMov == 2;
                bool vioArriba = visionArriba.Contains(jugador) && animal.UltimoMov == 3;

                if (vioDerecha)
                {
                    animal.DireccionObjetivo = animal.HuyeDelJugador ? 1 : 0;
                    animal.MovimientosObjetivo = 11;
                }
                else if (vioIzquierda)
                {
                    animal.DireccionObjetivo = animal.HuyeDelJugador ? 0 : 1;
                    animal.MovimientosObjetivo = 11;
                }
                else if (vioArriba)
                {
                    animal.DireccionObjetivo = animal.HuyeDelJugador ? 2 : 3;
                    animal.MovimientosObjetivo = 11;
                }
                else if (vioAbajo)
                {
                    animal.DireccionObjetivo = animal.HuyeDelJugador ? 3 : 2;
                    animal.MovimientosObjetivo = 11;
                }

                bool persiguiendoOHuyendo = animal.MovimientosObjetivo > 0;
                int mov = (persiguiendoOHuyendo && _random.Next(0, 100) < 70)
                    ? animal.DireccionObjetivo
                    : _random.Next(0, 4);

                animal.MoveDuration = persiguiendoOHuyendo ? 0.01f : 0.3f;
                if (animal.MovimientosObjetivo > 0)
                    animal.MovimientosObjetivo--;

                Vector2 movimiento = ObtenerVectorDireccion(mov);
                animal.UltimoMov = mov;
                animal.DireccionSprite = animal.FilasPorDireccion[mov];

                Vector2 destinoPropuesto = animal.Posicion + movimiento * Epos(1);

                if (!PuedeMoverAnimal(destinoPropuesto))
                {
                    bool encontroCamino = false;
                    int[] direccionesAlternativas = { 0, 1, 2, 3 };
                    direccionesAlternativas = direccionesAlternativas.OrderBy(x => _random.Next()).ToArray();

                    foreach (int direccion in direccionesAlternativas)
                    {
                        Vector2 destinoAlternativo = animal.Posicion + ObtenerVectorDireccion(direccion) * Epos(1);
                        if (PuedeMoverAnimal(destinoAlternativo))
                        {
                            destinoPropuesto = destinoAlternativo;
                            animal.UltimoMov = direccion;
                            animal.DireccionSprite = animal.FilasPorDireccion[direccion];
                            encontroCamino = true;
                            break;
                        }
                    }

                    if (!encontroCamino)
                    {
                        animal.Frame = 1;
                        animal.Timer = 0f;
                        animal.Esperando = true;
                        animal.Delay = 0.5f;
                        return;
                    }
                }

                animal.Inicio = animal.Posicion;
                animal.Destino = destinoPropuesto;
                animal.MoveTimer = 0f;
                animal.AnimTimer = 0f;
                animal.Frame = 0;
                animal.Moviendo = true;
            }
        }

        private int checkResource(ref Vector2 playerCenter, Vector2[] objPosition, Texture2D obj, int[] objState, bool herramientaCorrecta)
        {
            for (int i = 0; i < objPosition.Length; i++)
            {
                if (objState[i] == 1)
                {
                    Vector2 objCenter = new Vector2(objPosition[i].X + (obj.Width / 2), objPosition[i].Y + (obj.Height / 2));
                    float distance = Vector2.Distance(playerCenter, objCenter);
                    if (distance < 80.0f)
                    {
                        if (herramientaCorrecta)
                        {
                            objState[i] = 2;
                        }
                        return 1;
                    }
                }
            }
            return 0;
        }

        private void colocarCasa()
        {
            if (_curKS.IsKeyDown(Keys.C) && _oldKS.IsKeyUp(Keys.C))
            {
                switch (playerDirection)
                {
                    case 0:
                        casaPosition.X = (float)Math.Floor((playerPosition.X + 32) / 71f) * 71f;
                        casaPosition.Y = (float)Math.Floor((playerPosition.Y + 32) / 71f) * 71f + 71;
                        casaColocada = true;
                        break;
                    case 1:
                        casaPosition.X = (float)Math.Floor((playerPosition.X + 32) / 71f) * 71f;
                        casaPosition.Y = (float)Math.Floor((playerPosition.Y + 32) / 71f) * 71f - 142;
                        casaColocada = true;
                        break;
                    case 2:
                        casaPosition.X = (float)Math.Floor((playerPosition.X + 32) / 71f) * 71f - 142;
                        casaPosition.Y = (float)Math.Floor((playerPosition.Y + 32) / 71f) * 71f;
                        casaColocada = true;
                        break;
                    case 3:
                        casaPosition.X = (float)Math.Floor((playerPosition.X + 32) / 71f) * 71f + 71;
                        casaPosition.Y = (float)Math.Floor((playerPosition.Y + 32) / 71f) * 71f;
                        casaColocada = true;
                        break;
                    case 4:
                        casaPosition.X = (float)Math.Floor((playerPosition.X + 32) / 71f) * 71f - 142;
                        casaPosition.Y = (float)Math.Floor((playerPosition.Y + 32) / 71f) * 71f + 71;
                        casaColocada = true;
                        break;
                    case 5:
                        casaPosition.X = (float)Math.Floor((playerPosition.X + 32) / 71f) * 71f + 71;
                        casaPosition.Y = (float)Math.Floor((playerPosition.Y + 32) / 71f) * 71f + 71;
                        casaColocada = true;
                        break;
                    case 6:
                        casaPosition.X = (float)Math.Floor((playerPosition.X + 32) / 71f) * 71f - 142;
                        casaPosition.Y = (float)Math.Floor((playerPosition.Y + 32) / 71f) * 71f - 142;
                        casaColocada = true;
                        break;
                    case 7:
                        casaPosition.X = (float)Math.Floor((playerPosition.X + 32) / 71f) * 71f + 71;
                        casaPosition.Y = (float)Math.Floor((playerPosition.Y + 32) / 71f) * 71f - 142;
                        casaColocada = true;
                        break;
                }
                ConnectDB.actionLogData registroAccion = new ConnectDB.actionLogData
                {
                    id_session = sessionId,
                    id_actionTypes = 13,
                    day = currentDay,
                    result = "Construyo casa"
                };
                ConnectDB.actionLogs(registroAccion);
                RegistrarAccion("Construyo casa");
            }
        }

        private void interact()
        {
            Vector2 playerCenter = new Vector2(playerPosition.X + (playerWidth / 2f), playerPosition.Y + (playerHeight / 2f));
            if (_curKS.IsKeyDown(Keys.R) && toolIndicate != 0) 
            {
                ConnectDB.actionLogData registroAccion = new ConnectDB.actionLogData
                {
                    id_session = sessionId,
                    id_actionTypes = 14,
                    day = currentDay,
                    result = "Equipo pico"
                };
                ConnectDB.actionLogs(registroAccion);
                toolIndicate = 0; RegistrarAccion("Equipo pico"); 
            }
            if (_curKS.IsKeyDown(Keys.T) && toolIndicate != 1) 
            {
                ConnectDB.actionLogData registroAccion = new ConnectDB.actionLogData
                {
                    id_session = sessionId,
                    id_actionTypes = 15,
                    day = currentDay,
                    result = "Equipo hacha"
                };
                ConnectDB.actionLogs(registroAccion);
                toolIndicate = 1; RegistrarAccion("Equipo hacha"); 
            }
            if (_curKS.IsKeyDown(Keys.Y) && toolIndicate != 2) 
            {
                ConnectDB.actionLogData registroAccion = new ConnectDB.actionLogData
                {
                    id_session = sessionId,
                    id_actionTypes = 16,
                    day = currentDay,
                    result = "Equipo pala"
                };
                ConnectDB.actionLogs(registroAccion);
                toolIndicate = 2; RegistrarAccion("Equipo pala"); 
            }
            if (_curKS.IsKeyDown(Keys.U) && toolIndicate != -1) 
            {
                ConnectDB.actionLogData registroAccion = new ConnectDB.actionLogData
                {
                    id_session = sessionId,
                    id_actionTypes = 17,
                    day = currentDay,
                    result = "Desequipo"
                };
                ConnectDB.actionLogs(registroAccion);
                toolIndicate = -1; RegistrarAccion("Desequipo"); 
            }
            for (int i = 0; i < toolEquipped.Length; i++)
            {
                toolEquipped[i] = (i == toolIndicate);
            }
            if (_curKS.IsKeyDown(Keys.E) && _oldKS.IsKeyUp(Keys.E))
            {
                if (toolEquipped[0])
                {
                    if (checkResource(ref playerCenter, rockPosition, _rock, rockState, true) == 1)
                    {
                        ConnectDB.actionLogData registroAccion = new ConnectDB.actionLogData
                        {
                            id_session = sessionId,
                            id_actionTypes = 18,
                            day = currentDay,
                            result = "Pico piedra"
                        };
                        ConnectDB.actionLogs(registroAccion);
                        RegistrarAccion("Pico piedra");
                    }
                    else if (checkResource(ref playerCenter, treePosition, _bottomTree, treeState, false) == 1 ||
                    checkResource(ref playerCenter, sandPosition, _sand, sandState, false) == 1)
                    {
                        MostrarError("Herramienta incorrecta");
                    }
                }
                else if (toolEquipped[1])
                {
                    if (checkResource(ref playerCenter, treePosition, _bottomTree, treeState, true) == 1)
                    {
                        ConnectDB.actionLogData registroAccion = new ConnectDB.actionLogData
                        {
                            id_session = sessionId,
                            id_actionTypes = 19,
                            day = currentDay,
                            result = "Talo arbol"
                        };
                        ConnectDB.actionLogs(registroAccion);
                        RegistrarAccion("Talo arbol");
                    }
                    else if (checkResource(ref playerCenter, rockPosition, _rock, rockState, false) == 1 ||
                    checkResource(ref playerCenter, sandPosition, _sand, sandState, false) == 1)
                    {
                        MostrarError("Herramienta incorrecta");
                    }
                }
                else if (toolEquipped[2])
                {
                    if (checkResource(ref playerCenter, sandPosition, _sand, sandState, true) == 1)
                    {
                        ConnectDB.actionLogData registroAccion = new ConnectDB.actionLogData
                        {
                            id_session = sessionId,
                            id_actionTypes = 20,
                            day = currentDay,
                            result = "Paleo arena"
                        };
                        ConnectDB.actionLogs(registroAccion);
                        RegistrarAccion("Paleo arena");
                    }
                    else if (checkResource(ref playerCenter, rockPosition, _rock, rockState, false) == 1 ||
                    checkResource(ref playerCenter, treePosition, _bottomTree, treeState, false) == 1)
                    {
                        MostrarError("Herramienta incorrecta");
                    }
                }
            }
        }

        private void MostrarError(string mensaje)
        {
            mensajesError.Add(mensaje);
            tiempoError = 0.7f;
            if (mensajesError.Count > 1)
            {
                mensajesError.RemoveAt(0);
            }
        }

        private void animation(GameTime gameTime)
        {
            playerTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
            if (playerTimer > threshold)
            {
                if (currentAnimationIndex == 1)
                {
                    currentAnimationIndex = (previousAnimationIndex == 0) ? (byte)2 : (byte)0;
                    previousAnimationIndex = currentAnimationIndex;
                }
                else
                {
                    currentAnimationIndex = 1;
                }
                playerTimer -= threshold;
            }
        }

        private void RegistrarAccion(string accion)
        {
            historialAcciones.Push(accion);
            ultimaAccion = accion;
        }

        private void actualizarHerramienta()
        {
            switch (playerDirection)
            {
                case 0: toolPosition = playerPosition + new Vector2(5, 5); break;
                case 1: toolPosition = playerPosition + new Vector2(47, 0); break;
                case 2: toolPosition = playerPosition + new Vector2(20, 3); break;
                case 3: toolPosition = playerPosition + new Vector2(20, 27); break;
                case 4: toolPosition = playerPosition + new Vector2(3, 5); break;
                case 5: toolPosition = playerPosition + new Vector2(3, 20); break;
                case 6: toolPosition = playerPosition + new Vector2(38, 2); break;
                case 7: toolPosition = playerPosition + new Vector2(43, 12); break;
            }
        }
    }
}
