namespace Maleficio
{
    public static class CatalogService
    {
        // =========================
        // ENEMIGOS
        // =========================
        public static List<Enemy> GetEnemiesCatalog()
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
        // OBJETOS
        // =========================
        public static List<Item> GetItemsCatalog()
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
                new Item { Id = 11, Name = "Capa de las Sombras Eternas", Type = "Armadura", Value = 22, Rarity = "Mitico" }
            };
        }
    }
}
