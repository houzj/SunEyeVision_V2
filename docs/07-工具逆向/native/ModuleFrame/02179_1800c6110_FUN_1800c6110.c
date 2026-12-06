
ulonglong FUN_1800c6110(longlong param_1,undefined8 *param_2)

{
  longlong *plVar1;
  byte *pbVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  
  plVar1 = param_2 + 2;
  if (7 < (ulonglong)param_2[3]) {
    param_2 = (undefined8 *)*param_2;
  }
  uVar4 = 0;
  uVar3 = 0xcbf29ce484222325;
  if (*plVar1 * 2 != 0) {
    do {
      pbVar2 = (byte *)((longlong)param_2 + uVar4);
      uVar4 = uVar4 + 1;
      uVar3 = (uVar3 ^ *pbVar2) * 0x100000001b3;
    } while (uVar4 < (ulonglong)(*plVar1 * 2));
  }
  uVar3 = (uVar3 >> 0x20 ^ uVar3) & *(ulonglong *)(param_1 + 0x28);
  if (*(ulonglong *)(param_1 + 0x30) <= uVar3) {
    uVar3 = uVar3 + (-1 - (*(ulonglong *)(param_1 + 0x28) >> 1));
  }
  return uVar3;
}

