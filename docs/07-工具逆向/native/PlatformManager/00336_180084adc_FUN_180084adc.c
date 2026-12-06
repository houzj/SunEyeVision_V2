
undefined8 FUN_180084adc(short *param_1,short *param_2,undefined8 param_3)

{
  while( true ) {
    if (param_2 <= param_1) {
      return 0xffffffff;
    }
    if (((char)*param_1 == '\x01') && (0x19 < *(byte *)((longlong)param_1 + 1))) break;
    for (param_1 = (short *)((longlong)param_1 + (ulonglong)*(byte *)((longlong)param_1 + 1));
        *param_1 != 0; param_1 = (short *)((longlong)param_1 + 1)) {
    }
    param_1 = param_1 + 1;
  }
  func_0x000180746604(param_3,param_1 + 4,0x10);
  return 0;
}

