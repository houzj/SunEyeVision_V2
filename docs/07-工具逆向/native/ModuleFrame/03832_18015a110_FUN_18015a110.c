
undefined8 * FUN_18015a110(ulonglong param_1,ulonglong param_2,undefined8 *param_3)

{
  undefined8 uVar1;
  longlong lVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  
  uVar3 = 0;
  uVar4 = (param_2 - param_1) + 7 >> 3;
  if (param_2 < param_1) {
    uVar4 = uVar3;
  }
  if (uVar4 != 0) {
    lVar2 = param_1 - (longlong)param_3;
    do {
      if (param_3 != (undefined8 *)0x0) {
        uVar1 = *(undefined8 *)(lVar2 + (longlong)param_3);
        *(undefined8 *)(lVar2 + (longlong)param_3) = 0;
        *param_3 = uVar1;
      }
      uVar3 = uVar3 + 1;
      param_3 = param_3 + 1;
    } while (uVar3 != uVar4);
  }
  return param_3;
}

