
undefined8 * FUN_1806ba9a0(ulonglong param_1,ulonglong param_2,undefined8 *param_3)

{
  longlong lVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  
  uVar2 = 0;
  uVar3 = (param_2 - param_1) + 7 >> 3;
  if (param_2 < param_1) {
    uVar3 = uVar2;
  }
  if (uVar3 != 0) {
    lVar1 = param_1 - (longlong)param_3;
    do {
      if (param_3 != (undefined8 *)0x0) {
        *param_3 = *(undefined8 *)(lVar1 + (longlong)param_3);
      }
      param_3 = param_3 + 1;
      uVar2 = uVar2 + 1;
    } while (uVar2 != uVar3);
  }
  return param_3;
}

