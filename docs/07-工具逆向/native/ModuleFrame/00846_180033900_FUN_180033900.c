
void FUN_180033900(longlong *param_1)

{
  undefined8 *puVar1;
  longlong lVar2;
  undefined8 *puVar3;
  ulonglong uVar4;
  
  puVar1 = (undefined8 *)param_1[1];
  lVar2 = ((longlong)puVar1 - *param_1) / 0x12 + ((longlong)puVar1 - *param_1 >> 0x3f);
  uVar4 = (lVar2 >> 3) - (lVar2 >> 0x3f);
  if (uVar4 < 7) {
    if (uVar4 < 6) {
      FUN_180035a90(param_1,6 - uVar4);
      lVar2 = param_1[1] - *param_1;
      lVar2 = lVar2 / 0x12 + (lVar2 >> 0x3f);
      FUN_1800381b0(param_1[1],6 - ((lVar2 >> 3) - (lVar2 >> 0x3f)));
      param_1[1] = param_1[1] + (6 - (param_1[1] - *param_1) / 0x90) * 0x90;
    }
  }
  else {
    for (puVar3 = puVar1 + (6 - uVar4) * 0x12; puVar3 != puVar1; puVar3 = puVar3 + 0x12) {
      (**(code **)*puVar3)(puVar3,0);
    }
    param_1[1] = (longlong)(puVar1 + (6 - uVar4) * 0x12);
  }
  return;
}

