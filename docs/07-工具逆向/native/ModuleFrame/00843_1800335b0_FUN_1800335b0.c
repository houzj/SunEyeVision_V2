
void FUN_1800335b0(longlong *param_1)

{
  undefined8 *puVar1;
  ulonglong uVar2;
  undefined8 *puVar3;
  
  puVar1 = (undefined8 *)param_1[1];
  uVar2 = ((longlong)puVar1 - *param_1) / 0x68;
  if (uVar2 < 0x16) {
    if (uVar2 < 0x15) {
      FUN_180035980(param_1,0x15 - uVar2);
      FUN_180038030(param_1[1],0x15 - (param_1[1] - *param_1) / 0x68);
      param_1[1] = param_1[1] + (0x15 - (param_1[1] - *param_1) / 0x68) * 0x68;
    }
  }
  else {
    for (puVar3 = puVar1 + (0x15 - uVar2) * 0xd; puVar3 != puVar1; puVar3 = puVar3 + 0xd) {
      (**(code **)*puVar3)(puVar3,0);
    }
    param_1[1] = (longlong)(puVar1 + (0x15 - uVar2) * 0xd);
  }
  return;
}

