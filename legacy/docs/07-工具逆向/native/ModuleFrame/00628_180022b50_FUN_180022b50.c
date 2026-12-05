
undefined4 FUN_180022b50(undefined8 *param_1,undefined8 param_2)

{
  undefined4 uVar1;
  void *pvVar2;
  longlong lVar3;
  
  FUN_1800320d0(param_1 + 0x7a,param_1 + 0x76);
  pvVar2 = operator_new(0x7c);
  lVar3 = 0;
  if (pvVar2 != (void *)0x0) {
    lVar3 = FUN_180021f90(pvVar2);
  }
  *(undefined1 *)(lVar3 + 0x42) = 2;
  uVar1 = FUN_1800257c0(param_1,param_2,lVar3);
  param_1[0x76] = *(undefined8 *)(param_1[0x7b] + -8);
  param_1[0x7b] = param_1[0x7b] + -8;
  FUN_180021bf0(param_1 + 0x2d,*param_1);
  FUN_180021560(param_1 + 3,0,*param_1);
  FUN_180023650(param_1);
  FUN_1800256e0(param_1);
  return uVar1;
}

