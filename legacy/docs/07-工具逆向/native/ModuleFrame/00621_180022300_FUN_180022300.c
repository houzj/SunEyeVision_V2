
longlong FUN_180022300(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  FUN_180030de0(param_1,0x200,param_3,param_4,0xfffffffffffffffe);
  FUN_180030de0(param_1 + 0x18,0);
  FUN_180031180(param_1 + 0x38);
  *(undefined8 *)(param_1 + 0x150) = 0x200;
  *(undefined8 *)(param_1 + 0x158) = 0;
  *(undefined8 *)(param_1 + 0x160) = 0;
  FUN_180021b30(param_1 + 0x168);
  FUN_180031d90(param_1 + 0x378);
  FUN_180031d90(param_1 + 0x390);
  *(undefined8 *)(param_1 + 0x3a8) = 0;
  FUN_180032160(param_1 + 0x3b8);
  *(undefined8 *)(param_1 + 0x3d0) = 0;
  *(undefined8 *)(param_1 + 0x3d8) = 0;
  *(undefined8 *)(param_1 + 0x3e0) = 0;
  return param_1;
}

