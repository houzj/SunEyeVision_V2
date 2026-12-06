
undefined4 *
FUN_1805a5d40(undefined4 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  *(undefined8 *)(param_1 + 8) = 0xf;
  *(undefined8 *)(param_1 + 6) = 0;
  *(undefined1 *)(param_1 + 2) = 0;
  *(undefined8 *)(param_1 + 0x10) = 0xf;
  *(undefined8 *)(param_1 + 0xe) = 0;
  *(undefined1 *)(param_1 + 10) = 0;
  *param_1 = 0xffffffff;
  FUN_180577de0(param_1 + 2,&UNK_1807c90ad,0,param_4,0xfffffffffffffffe);
  FUN_180577de0(param_1 + 10,&UNK_1807c90ad,0);
  return param_1;
}

