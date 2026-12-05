
undefined1 *
FUN_1801b04d0(undefined1 *param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  void *pvVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  uVar3 = 0;
  pvVar2 = operator_new(param_2[2] + 1);
  if (0xf < (ulonglong)param_2[3]) {
    param_2 = (undefined8 *)*param_2;
  }
  iVar1 = FUN_1801b0180(param_2,pvVar2,0,param_4,uVar3,uVar4);
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  FUN_180006300(param_1,pvVar2,(longlong)iVar1);
  operator_delete__(pvVar2);
  return param_1;
}

