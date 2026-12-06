
void FUN_180076820(undefined8 param_1,undefined8 *param_2)

{
  byte *pbVar1;
  
  pbVar1 = (byte *)*param_2;
  while ((*pbVar1 < 0x21 && ((0x100002600U >> ((ulonglong)*pbVar1 & 0x3f) & 1) != 0))) {
    pbVar1 = pbVar1 + 1;
  }
  *param_2 = pbVar1;
  param_2[1] = param_2[1];
  return;
}

