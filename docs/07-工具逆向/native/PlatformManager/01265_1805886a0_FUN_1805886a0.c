
void FUN_1805886a0(longlong *param_1,uint *param_2,undefined1 *param_3)

{
  char cVar1;
  undefined8 *puVar2;
  longlong lVar3;
  undefined1 *puVar4;
  ulonglong uVar5;
  undefined1 *puVar6;
  ulonglong uVar7;
  
  puVar2 = (undefined8 *)*param_1;
  lVar3 = puVar2[2];
  uVar7 = lVar3 + 1;
  if ((ulonglong)*param_2 < 2) {
    if ((ulonglong)puVar2[3] < uVar7) {
      (**(code **)*puVar2)(puVar2,uVar7);
    }
    puVar2[2] = uVar7;
    *(undefined1 *)(lVar3 + puVar2[1]) = *param_3;
  }
  else {
    uVar5 = (ulonglong)*param_2 - 1;
    uVar7 = uVar7 + uVar5;
    if ((ulonglong)puVar2[3] < uVar7) {
      (**(code **)*puVar2)(puVar2,uVar7);
    }
    puVar6 = (undefined1 *)(lVar3 + puVar2[1]);
    puVar2[2] = uVar7;
    cVar1 = (char)param_2[1];
    if (param_2[2] == 2) {
      func_0x000180746610(puVar6,(int)cVar1,uVar5);
      puVar6[uVar5] = *param_3;
    }
    else {
      if (param_2[2] == 3) {
        uVar7 = uVar5 >> 1;
        func_0x000180746610(puVar6,(int)cVar1,uVar7);
        puVar4 = puVar6 + uVar7 + 1;
        puVar6[uVar7] = *param_3;
        uVar5 = uVar5 - uVar7;
      }
      else {
        puVar4 = puVar6 + 1;
        *puVar6 = *param_3;
      }
      func_0x000180746610(puVar4,(int)cVar1,uVar5);
    }
  }
  return;
}

