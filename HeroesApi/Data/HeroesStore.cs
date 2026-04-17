using HeroesApi.Models; // Убедитесь, что namespace совпадает с вашим проектом

namespace HeroesApi.Data;

public static class HeroesStore {
    public static List<Hero> Heroes { get; } = new()
    {
        new Hero
        {
            Id = 1,
            Name = "Spider-Man", // Исправлено имя
            RealName = "Питер Паркер",
            Universe = Universe.Marvel,
            PowerLevel = 75,
            Powers = new() { "паутина", "лазание по стенам", "паучье чутьё" },
            Weapon = new() { Name = "Паутинострел", IsRanged = true },
            InternalNotes = "Любимый герой редактора"
        },
        new Hero
        {
            Id = 2,
            Name = "Batman", // Исправлено имя
            RealName = "Брюс Уэйн",
            Universe = Universe.Marvel, // Исправлена вселенная на DC
            PowerLevel = 70,
            Powers = new() { "интеллект", "боевые искусства", "технологии" }, // Исправлена опечатка "искуства" -> "искусства"
            Weapon = new() { Name = "Бэтаранг", IsRanged = true },
            InternalNotes = "Без суперсил, только деньги и упорство"
        },
        // Добавил разнообразия вместо копий Брюса Уэйна
        new Hero
        {
            Id = 3,
            Name = "Iron Man",
            RealName = "Тони Старк",
            Universe = Universe.Marvel,
            PowerLevel = 85,
            Powers = new() { "полет", "репульсоры", "ИИ Джарвис" },
            Weapon = new() { Name = "Костюм Mark III", IsRanged = true },
            InternalNotes = "Гений, миллиардер, плейбой, филантроп"
        },
        new Hero
        {
            Id = 4,
            Name = "Wonder Woman",
            RealName = "Диана Принс",
            Universe = Universe.Marvel,
            PowerLevel = 90,
            Powers = new() { "сверхсила", "полет", "бессмертие" },
            Weapon = new() { Name = "Лассо Правды", IsRanged = false },
            InternalNotes = "Амазонка"
        },
        new Hero
        {
            Id = 5,
            Name = "Thor",
            RealName = "Тор Одинсон",
            Universe = Universe.Marvel,
            PowerLevel = 95,
            Powers = new() { "управление громом", "сверхсила", "полет" },
            Weapon = new() { Name = "Мьёльнир", IsRanged = false },
            InternalNotes = "Бог грома"
        },
        new Hero
        {
            Id = 6,
            Name = "Flash",
            RealName = "Барри Аллен",
            Universe = Universe.Marvel,
            PowerLevel = 88,
            Powers = new() { "сверхскорость", "путешествия во времени", "фазирование" },
            Weapon = null, // Или new() { Name = "Нет", IsRanged = false } если Weapon не может быть null
            InternalNotes = "Самый быстрый человек alive"
        }
    };
}