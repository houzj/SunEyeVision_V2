
uint FUN_1807376b0(uint *param_1,longlong param_2,uint param_3)

{
  uint uVar1;
  
  uVar1 = *(uint *)(param_2 + (ulonglong)((*param_1 ^ param_3) & 0xff) * 4) ^ *param_1 >> 8;
  *param_1 = uVar1;
  uVar1 = ((uVar1 & 0xff) + param_1[1]) * 0x8088405 + 1;
  param_1[1] = uVar1;
  param_1[2] = *(uint *)(param_2 + (ulonglong)((uVar1 >> 0x18 ^ param_1[2]) & 0xff) * 4) ^
               param_1[2] >> 8;
  return param_3;
}

