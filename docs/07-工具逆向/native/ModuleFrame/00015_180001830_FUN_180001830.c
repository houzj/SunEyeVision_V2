
undefined1 * FUN_180001830(undefined8 param_1,undefined1 *param_2,int param_3,undefined8 param_4)

{
  if (param_3 == 1) {
    *(undefined8 *)(param_2 + 0x18) = 0xf;
    *(undefined8 *)(param_2 + 0x10) = 0;
    *param_2 = 0;
    FUN_180006300(param_2,"iostream stream error",0x15,param_4,0);
    return param_2;
  }
  FUN_1800017b0();
  return param_2;
}

