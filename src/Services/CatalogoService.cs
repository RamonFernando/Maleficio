namespace Maleficio
{
    /// <summary>
    /// Clase auxiliar para deserializar el JSON de catálogos
    /// </summary>
    public class CatalogsData
    {
        public List<Enemy> Enemies { get; set; } = new();
        public List<Item> Items { get; set; } = new();
    }

    /// <summary>
    /// Clase auxiliar para deserializar el JSON de ataques
    /// </summary>
    public class AttacksData
    {
        public List<Attack> Attacks { get; set; } = new();
    }

    public static class CatalogService
    {
        private static readonly string CatalogsPath = Path.Combine("src", "json", "catalogs.json");
        private static readonly string AttacksPath = Path.Combine("src", "json", "attacks.json");

        // =========================
        // ENEMIGOS
        // =========================
        public static List<Enemy> GetEnemiesCatalog()
        {
            var catalogs = LoadCatalogsFromJson();
            if (catalogs?.Enemies != null && catalogs.Enemies.Any())
            {
                return catalogs.Enemies;
            }

            // Fallback a datos por defecto si no se puede cargar desde JSON
            return GetDefaultEnemies();
        }

        // =========================
        // OBJETOS
        // =========================
        public static List<Item> GetItemsCatalog()
        {
            var catalogs = LoadCatalogsFromJson();
            if (catalogs?.Items != null && catalogs.Items.Any())
            {
                return catalogs.Items;
            }

            // Fallback a datos por defecto si no se puede cargar desde JSON
            return GetDefaultItems();
        }

        /// <summary>
        /// Carga los catálogos desde el archivo JSON.
        /// Devuelve null si hay algún error o el archivo no existe.
        /// </summary>
        private static CatalogsData? LoadCatalogsFromJson()
        {
            try
            {
                if (!File.Exists(CatalogsPath))
                {
                    return null;
                }

                string json = File.ReadAllText(CatalogsPath);
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                return JsonSerializer.Deserialize<CatalogsData>(json, options);
            }
            catch
            {
                // Si hay cualquier error al cargar, devolvemos null para usar los datos por defecto
                return null;
            }
        }

        /// <summary>
        /// Devuelve la lista por defecto de enemigos (fallback)
        /// </summary>
        private static List<Enemy> GetDefaultEnemies()
        {
            return new List<Enemy>
            {
                // Niveles 1-3 (enemigos normales)
                new Enemy { Id = 1, Name = "Orco", Health = 30, MaxHealth = 30, Attack = 5, Type = "Orco", LevelMin = 1 },
                new Enemy { Id = 2, Name = "Esqueleto", Health = 20, MaxHealth = 20, Attack = 4, Type = "No-Muerto", LevelMin = 1 },
                new Enemy { Id = 3, Name = "Lobo", Health = 25, MaxHealth = 25, Attack = 6, Type = "Bestia", LevelMin = 1 },

                // Niveles 4-6 (enemigos evolucionados)
                new Enemy { Id = 4, Name = "Lobo Alfa", Health = 35, MaxHealth = 35, Attack = 8, Type = "Bestia", LevelMin = 4 },
                new Enemy { Id = 5, Name = "Guerrero Orco", Health = 40, MaxHealth = 40, Attack = 9, Type = "Orco", LevelMin = 5 },
                new Enemy { Id = 6, Name = "Nigromante", Health = 35, MaxHealth = 35, Attack = 7, Type = "No-Muerto", LevelMin = 4 },

                // Niveles 7-8 (enemigos peligrosos)
                new Enemy { Id = 7, Name = "Trol", Health = 50, MaxHealth = 50, Attack = 11, Type = "Orco", LevelMin = 6 },
                new Enemy { Id = 8, Name = "Caballero Espectral", Health = 45, MaxHealth = 45, Attack = 12, Type = "No-Muerto", LevelMin = 7 },
                new Enemy { Id = 9, Name = "Colmillo Oscuro", Health = 55, MaxHealth = 55, Attack = 12, Type = "Bestia", LevelMin = 7 },

                // Boss de nivel 4 y 8
                new Enemy { Id = 10, Name = "Señor del Maleficio", Health = 100, MaxHealth = 100, Attack = 20, IsBoss = true, Type = "Boss", LevelMin = 4 },
                new Enemy { Id = 11, Name = "Señor Supremo del Maleficio", Health = 200, MaxHealth = 200, Attack = 25, IsBoss = true, Type = "Boss", LevelMin = 8 },
                // Este boss es extremadamente raro y poderoso y puede aparecer en cualquier nivel
                new Enemy { Id = 12, Name = "Señor Ancestral del Maleficio", Health = 150, MaxHealth = 150, Attack = 30, IsBoss = true, Type = "Boss" },
                
                // Este es el archi-enemigo es tu equivalente
                new Enemy { Id = 13, Name = "Archi-Enemigo Ancestral", Health = 50, MaxHealth = 50, Attack = 5, Type = "No-Muerto" },
            };
        }

        // =========================
        // ATAQUES
        // =========================
        public static List<Attack> GetAttacksCatalog()
        {
            try
            {
                if (!File.Exists(AttacksPath))
                {
                    return GetDefaultAttacks();
                }

                string json = File.ReadAllText(AttacksPath);
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var attacksData = JsonSerializer.Deserialize<AttacksData>(json, options);
                if (attacksData?.Attacks != null && attacksData.Attacks.Any())
                {
                    return attacksData.Attacks;
                }
            }
            catch
            {
                // Si hay error, usar datos por defecto
            }

            return GetDefaultAttacks();
        }

        /// <summary>
        /// Devuelve la lista por defecto de ataques (fallback)
        /// </summary>
        private static List<Attack> GetDefaultAttacks()
        {
            return new List<Attack>
            {
                new Attack { Id = 1, Name = "Golpe Básico", Description = "Un golpe simple con tu arma", BaseDamage = 0, ManaCost = 1, LevelRequired = 1, Type = "Físico" },
                new Attack { Id = 2, Name = "Corte Rápido", Description = "Un ataque rápido que hace daño adicional", BaseDamage = 5, ManaCost = 3, LevelRequired = 2, Type = "Físico" },
                new Attack { Id = 3, Name = "Espada Ardiente", Description = "Envuelve tu espada en llamas para hacer más daño", BaseDamage = 8, ManaCost = 5, LevelRequired = 3, Type = "Mágico", EnemyTypeBonus = "No-Muerto", EnemyTypeBonusDamage = 5 }
            };
        }

        /// <summary>
        /// Devuelve la lista por defecto de items (fallback)
        /// </summary>
        private static List<Item> GetDefaultItems()
        {
            return new List<Item>
            {
                // Comunes
                new Item { Id = 1, Name = "Espada Oxidada", Type = "Arma", Value = 5, Rarity = "Comun" },
                new Item { Id = 2, Name = "Poción Menor", Type = "Poción", Value = 10, Rarity = "Comun" },
                new Item { Id = 3, Name = "Armadura de Cuero", Type = "Armadura", Value = 6, Rarity = "Comun" },

                // Raros
                new Item { Id = 4, Name = "Hacha de Guerra", Type = "Arma", Value = 9, Rarity = "Raro" },
                new Item { Id = 5, Name = "Poción Mediana", Type = "Poción", Value = 20, Rarity = "Raro" },
                new Item { Id = 6, Name = "Poción Mayor", Type = "Poción", Value = 30, Rarity = "Raro" },

                // Épicos
                new Item { Id = 7, Name = "Espada Rúnica", Type = "Arma", Value = 12, Rarity = "Epico" },
                new Item { Id = 8, Name = "Armadura del Vacío", Type = "Armadura", Value = 14, Rarity = "Epico" },
                
                // MÍTICOS (muy raros)
                new Item { Id = 9, Name = "Colmillo del Lobo Primigenio", Type = "Arma", Value = 20, Rarity = "Mitico" },
                new Item { Id = 10, Name = "Corazón del Maleficio", Type = "Armadura", Value = 25, Rarity = "Mitico" },
                
                // Objeto mítico adicional solo lo da el boss raro (Señor Ancestral del Maleficio)
                new Item { Id = 11, Name = "Capa de las Sombras Eternas", Type = "Armadura", Value = 22, Rarity = "Mitico" },

                // Pociones de maná
                new Item { Id = 12, Name = "Poción de Mana Menor", Type = "Poción de Mana", Value = 8, Rarity = "Comun" },
                new Item { Id = 13, Name = "Poción de Mana Mediana", Type = "Poción de Mana", Value = 15, Rarity = "Raro" },
                new Item { Id = 14, Name = "Poción de Mana Mayor", Type = "Poción de Mana", Value = 25, Rarity = "Raro" },

                // Legendaria: necesaria para el final verdadero (derrotar al jefe final por segunda vez)
                new Item { Id = 15, Name = "Espada Legendaria", Type = "Arma", Value = 30, Rarity = "Legendaria" }
            };
        }
    }
}
