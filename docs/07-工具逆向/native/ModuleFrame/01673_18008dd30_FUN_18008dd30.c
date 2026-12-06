
void FUN_18008dd30(undefined8 *param_1,longlong param_2,longlong param_3)

{
  void *pvVar1;
  ulonglong uVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  
  if (param_2 != param_3) {
    uVar2 = (param_3 - param_2) / 0x28;
    pvVar1 = (void *)*param_1;
    uVar4 = (param_1[2] - (longlong)pvVar1) / 0x28;
    if (uVar4 < uVar2) {
      if (0x666666666666666 - (uVar4 >> 1) < uVar4) {
        uVar4 = 0;
      }
      else {
        uVar4 = uVar4 + (uVar4 >> 1);
      }
      if (uVar4 < uVar2) {
        uVar4 = uVar2;
      }
      if (pvVar1 != (void *)0x0) {
        operator_delete(pvVar1);
        *param_1 = 0;
        param_1[1] = 0;
        param_1[2] = 0;
      }
      FUN_18008e0c0(param_1,uVar4);
    }
    uVar3 = FUN_18008e180(param_2,param_3,*param_1);
    param_1[1] = uVar3;
  }
  return;
}

