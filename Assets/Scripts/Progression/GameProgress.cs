using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GameProgress
{
    public int money = 0;
    public int finishedQuota = 0;
    //Сохранение предемов скорее всего будет проходить через отдельную структуру. Нужно обределиться с начальным набором материалов и перед квотой передавать их ждля спавна
    //Множитель, который будет менять цену предметов, но пока я хз как его реализовать
}
