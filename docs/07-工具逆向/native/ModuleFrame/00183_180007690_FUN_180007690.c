
byte * FUN_180007690(uint param_1,byte *param_2)

{
  byte *pbVar1;
  
  if (-1 < (int)param_1) {
    for (; 0x7f < param_1; param_1 = param_1 >> 7) {
      *param_2 = (byte)param_1 | 0x80;
      param_2 = param_2 + 1;
    }
    *param_2 = (byte)param_1;
    return param_2 + 1;
  }
  pbVar1 = (byte *)thunk_FUN_1801a7420((longlong)(int)param_1);
  return pbVar1;
}

