using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ModeManagerInterface
{
    public bool isFinished { get; set; }
    public void modeSettingFunction(GameObject[] gameObjects);
}
