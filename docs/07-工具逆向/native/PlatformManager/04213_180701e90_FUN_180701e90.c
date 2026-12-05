
undefined1 *
FUN_180701e90(undefined1 *param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  undefined8 uVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  uVar3 = 0;
  uVar2 = func_0x000180745af4(param_2[2] + 1);
  if (0xf < (ulonglong)param_2[3]) {
    param_2 = (undefined8 *)*param_2;
  }
  iVar1 = FUN_180701b40(param_2,uVar2,0,param_4,uVar3,uVar4);
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  FUN_180577de0(param_1,uVar2,(longlong)iVar1);
  func_0x000180745ca0(uVar2);
  return param_1;
}

