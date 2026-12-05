
void FUN_180033dd0(longlong *param_1)

{
  undefined8 *puVar1;
  ulonglong uVar2;
  undefined8 *puVar3;
  
  puVar1 = (undefined8 *)param_1[1];
  uVar2 = ((longlong)puVar1 - *param_1) / 0x70;
  if (uVar2 < 2) {
    if (uVar2 == 0) {
      FUN_180035c00(param_1,1);
      FUN_1800382e0(param_1[1],1 - (param_1[1] - *param_1) / 0x70);
      param_1[1] = param_1[1] + (1 - (param_1[1] - *param_1) / 0x70) * 0x70;
    }
  }
  else {
    for (puVar3 = puVar1 + uVar2 * -0xe + 0xe; puVar3 != puVar1; puVar3 = puVar3 + 0xe) {
      (**(code **)*puVar3)(puVar3,0);
    }
    param_1[1] = (longlong)(puVar1 + uVar2 * -0xe + 0xe);
  }
  return;
}

