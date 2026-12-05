
undefined1 * FUN_180571180(undefined8 param_1,undefined1 *param_2,int param_3,undefined8 param_4)

{
  if (param_3 == 1) {
    *(undefined8 *)(param_2 + 0x18) = 0xf;
    *(undefined8 *)(param_2 + 0x10) = 0;
    *param_2 = 0;
    FUN_180577de0(param_2,&UNK_1807c5430,0x15,param_4,0);
    return param_2;
  }
  FUN_180571100();
  return param_2;
}

