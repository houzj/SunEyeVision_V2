
undefined4 FUN_180022a70(undefined8 *param_1,undefined8 param_2)

{
  undefined4 uVar1;
  void *pvVar2;
  
  FUN_1800320d0(param_1 + 0x7a,param_1 + 0x76);
  pvVar2 = operator_new(0x7c);
  if (pvVar2 == (void *)0x0) {
    pvVar2 = (void *)0x0;
  }
  else {
    pvVar2 = (void *)FUN_180021f90(pvVar2);
  }
  *(undefined1 *)((longlong)pvVar2 + 0x42) = 1;
  uVar1 = FUN_1800257c0(param_1,param_2,pvVar2);
  param_1[0x76] = *(undefined8 *)(param_1[0x7b] + -8);
  param_1[0x7b] = param_1[0x7b] + -8;
  FUN_180021bf0(param_1 + 0x2d,*param_1);
  FUN_180021560(param_1 + 3,0,*param_1);
  FUN_180023650(param_1);
  FUN_1800256e0(param_1);
  operator_delete(pvVar2);
  return uVar1;
}

