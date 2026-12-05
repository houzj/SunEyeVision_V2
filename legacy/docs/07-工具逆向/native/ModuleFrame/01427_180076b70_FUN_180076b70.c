
undefined4 * FUN_180076b70(undefined4 *param_1,undefined4 *param_2)

{
  int *piVar1;
  undefined8 uVar2;
  
  *param_1 = *param_2;
  *(undefined1 *)(param_1 + 1) = *(undefined1 *)(param_2 + 1);
  param_1[2] = param_2[2];
  param_1[3] = param_2[3];
  *(undefined8 *)(param_1 + 4) = *(undefined8 *)(param_2 + 4);
  *(undefined8 *)(param_1 + 6) = *(undefined8 *)(param_2 + 6);
  *(undefined8 *)(param_1 + 8) = *(undefined8 *)(param_2 + 8);
  *(undefined8 *)(param_1 + 0x10) = 7;
  *(undefined8 *)(param_1 + 0xe) = 0;
  *(undefined2 *)(param_1 + 10) = 0;
  FUN_18003efa0(param_1 + 10,param_2 + 10,0,0xffffffffffffffff);
  *(undefined8 *)(param_1 + 0x12) = 0;
  *(undefined8 *)(param_1 + 0x14) = 0;
  uVar2 = *(undefined8 *)(param_2 + 0x12);
  if (*(longlong *)(param_2 + 0x14) != 0) {
    LOCK();
    piVar1 = (int *)(*(longlong *)(param_2 + 0x14) + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(param_1 + 0x12,uVar2);
  return param_1;
}

