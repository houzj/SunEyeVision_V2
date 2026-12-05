
byte * FUN_1801a7270(undefined8 *param_1,byte *param_2)

{
  undefined8 uVar1;
  uint uVar2;
  
  for (uVar2 = *(uint *)(param_1 + 2); 0x7f < uVar2; uVar2 = uVar2 >> 7) {
    *param_2 = (byte)uVar2 | 0x80;
    param_2 = param_2 + 1;
  }
  *param_2 = (byte)uVar2;
  uVar1 = param_1[2];
  if (0xf < (ulonglong)param_1[3]) {
    param_1 = (undefined8 *)*param_1;
  }
  memcpy(param_2 + 1,param_1,(longlong)(int)uVar1);
  return param_2 + 1 + (int)uVar1;
}

