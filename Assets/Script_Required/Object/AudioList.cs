using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum AudioList
{
    //他のクラスから名称で呼び出すため、一応数値を割り当てる
    //AudioManagerのbgmClipsと紐づける
    //メリット：他のクラスから数値ではなく名称で呼び出せる
    //デメリット：AudioManagerのbgmClipsに手動で合わせるため、管理がめんどくさい
    TitleBGM = 0,
    ResultBGM = 1
    
}
