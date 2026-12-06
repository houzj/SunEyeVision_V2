
void FUN_18015f970(ulonglong param_1,int *param_2)

{
  param_2[3] = (uint)(param_1 >> 0x10) & 0x1f;
  param_2[5] = ((uint)(param_1 >> 0x19) & 0x7f) + 0x7bc;
  param_2[4] = ((uint)(param_1 >> 0x15) & 0xf) - 1;
  param_2[2] = (uint)(param_1 >> 0xb) & 0x1f;
  *param_2 = ((uint)param_1 & 0x1f) * 2;
  param_2[1] = (uint)(param_1 >> 5) & 0x3f;
  return;
}

