namespace lab5678.MovementStrategy
{
    /// <summary>
    /// Фабрика по созданию экземпляров шаблонов перемещения
    /// </summary>
    public static class TemplateMovementFactory
    {
        public static string[] Values => new[] { "К центру", "К правому нижнему краю" };

        public static BaseTemplateMovement? CreateTemplateMovement(string value)
        {
            return value switch
            {
                "К центру" => new MoveToCenter(),
                "К правому нижнему краю" => new MoveToRightDownBorder(),
                _ => null
            };
        }
    }
}