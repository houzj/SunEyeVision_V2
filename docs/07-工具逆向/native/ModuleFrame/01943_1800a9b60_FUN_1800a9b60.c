
undefined4 * FUN_1800a9b60(undefined4 *param_1,undefined4 *param_2)

{
  int *piVar1;
  undefined8 uVar2;
  
  *param_1 = *param_2;
  param_1[1] = param_2[1];
  param_1[2] = param_2[2];
  *(undefined8 *)(param_1 + 4) = *(undefined8 *)(param_2 + 4);
  *(undefined8 *)(param_1 + 0xc) = 0xf;
  *(undefined8 *)(param_1 + 10) = 0;
  *(undefined1 *)(param_1 + 6) = 0;
  FUN_180006470(param_1 + 6,param_2 + 6,0,0xffffffffffffffff,0xfffffffffffffffe);
  FUN_1800a9a20(param_1 + 0xe,param_2 + 0xe);
  *(undefined8 *)(param_1 + 0x32) = 0;
  *(undefined8 *)(param_1 + 0x34) = 0;
  uVar2 = *(undefined8 *)(param_2 + 0x32);
  if (*(longlong *)(param_2 + 0x34) != 0) {
    LOCK();
    piVar1 = (int *)(*(longlong *)(param_2 + 0x34) + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(param_1 + 0x32,uVar2);
  param_1[0x36] = param_2[0x36];
  param_1[0x37] = param_2[0x37];
  FUN_1800a9a20(param_1 + 0x38,param_2 + 0x38);
  return param_1;
}

