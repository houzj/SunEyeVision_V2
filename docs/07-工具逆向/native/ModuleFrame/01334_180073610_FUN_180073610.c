
undefined4 *
FUN_180073610(undefined4 *param_1,undefined8 *param_2,undefined8 *param_3,undefined8 param_4,
             undefined8 *param_5,undefined8 *param_6,undefined8 *param_7,undefined4 *param_8,
             undefined4 *param_9,undefined1 *param_10,undefined4 *param_11)

{
  int *piVar1;
  undefined8 uVar2;
  
  *param_1 = *param_11;
  *(undefined1 *)(param_1 + 1) = *param_10;
  param_1[2] = *param_9;
  param_1[3] = *param_8;
  *(undefined8 *)(param_1 + 4) = *param_7;
  *(undefined8 *)(param_1 + 6) = *param_6;
  *(undefined8 *)(param_1 + 8) = *param_5;
  *(undefined8 *)(param_1 + 0x10) = 7;
  *(undefined8 *)(param_1 + 0xe) = 0;
  *(undefined2 *)(param_1 + 10) = 0;
  FUN_18003efa0(param_1 + 10,param_4,0,0xffffffffffffffff,0xfffffffffffffffe);
  *(undefined8 *)(param_1 + 0x12) = 0;
  *(undefined8 *)(param_1 + 0x14) = 0;
  uVar2 = *param_3;
  if (param_3[1] != 0) {
    LOCK();
    piVar1 = (int *)(param_3[1] + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(param_1 + 0x12,uVar2);
  *(undefined8 *)(param_1 + 0x16) = *param_2;
  return param_1;
}

