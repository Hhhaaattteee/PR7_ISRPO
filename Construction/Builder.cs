using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Construction
{
    /// <summary>
    /// Класс Builder для расчета материалов для ремонта.
    /// </summary>
    public class Builder
    {
        /// <summary>
        /// Рассчитывает количество рулонов обоев, необходимое для оклейки комнаты.
        /// </summary>
        /// <param name="width">Ширина комнаты в метрах.</param>
        /// <param name="length">Длина комнаты в метрах.</param>
        /// <param name="height">Высота комнаты в метрах.</param>
        /// <param name="windowHeight">Высота окна в метрах.</param>
        /// <param name="windowWidth">Ширина окна в метрах.</param>
        /// <param name="doorHeight">Высота дверного проёма в метрах.</param>
        /// <param name="doorWidth">Ширина дверного проёма в метрах.</param>
        /// <param name="rollWidth">Ширина рулона обоев (0.5 или 1 м).</param>
        /// <returns>Количество рулонов обоев, необходимое для оклейки комнаты.</returns>
        public int PasteWallpaper(double width, double length, double height, double windowHeight, double windowWidth, double doorHeight, double doorWidth, double rollWidth)
        {
            // Площадь стен
            double wallArea = 2 * height * (width + length);
            // Площадь окна и двери
            double windowArea = windowHeight * windowWidth;
            double doorArea = doorHeight * doorWidth;
            // Общая площадь для оклейки
            double totalArea = wallArea - (windowArea + doorArea);
            // Площадь одного рулона обоев
            double rollArea = rollWidth * 10.5; // высота рулона обоев 10.5 м
            // Количество рулонов
            int rollsNeeded = (int)Math.Ceiling(totalArea / rollArea);
            return rollsNeeded;
        }

        /// <summary>
        /// Рассчитывает количество метров линолеума, необходимое для покрытия пола.
        /// </summary>
        /// <param name="width">Ширина комнаты в метрах.</param>
        /// <param name="length">Длина комнаты в метрах.</param>
        /// <param name="linoleumWidth">Ширина линолеума (2, 2.5, 3 или 3.5 м).</param>
        /// <returns>Количество метров линолеума, необходимое для комнаты.</returns>
        public double LayLinoleum(double width, double length, double linoleumWidth)
        {
            // Площадь пола
            double floorArea = width * length;
            // Количество метров линолеума
            double metersNeeded = Math.Ceiling(floorArea / linoleumWidth);
            return metersNeeded;
        }

        /// <summary>
        /// Рассчитывает количество банок краски, необходимое для покраски потолка.
        /// </summary>
        /// <param name="width">Ширина комнаты в метрах.</param>
        /// <param name="length">Длина комнаты в метрах.</param>
        /// <param name="paintConsumption">Расход краски на 1 м.кв. в литрах.</param>
        /// <param name="canVolume">Объём банки краски в литрах.</param>
        /// <returns>Количество банок краски, необходимое для покраски потолка.</returns>
        public int CeilingPainting(double width, double length, double paintConsumption, double canVolume)
        {
            // Площадь потолка
            double ceilingArea = width * length;
            // Общее количество краски, необходимое для покраски потолка
            double totalPaintNeeded = ceilingArea * paintConsumption;
            // Количество банок краски
            int cansNeeded = (int)Math.Ceiling(totalPaintNeeded / canVolume);
            return cansNeeded;
        }
    }
}
