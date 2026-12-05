
uint FUN_180161280(uint param_1,uint *param_2,ulonglong param_3)

{
  ulonglong uVar1;
  uint uVar2;
  uint *puVar3;
  
  param_1 = ~param_1;
  for (; (param_3 != 0 && (((ulonglong)param_2 & 3) != 0));
      param_2 = (uint *)((longlong)param_2 + 1)) {
    param_1 = *(uint *)(&DAT_180204c30 + (ulonglong)(byte)((byte)*param_2 ^ (byte)param_1) * 4) ^
              param_1 >> 8;
    param_3 = param_3 - 1;
  }
  if (0x1f < param_3) {
    uVar1 = param_3 >> 5;
    param_3 = param_3 + uVar1 * -0x20;
    puVar3 = param_2;
    do {
      param_1 = param_1 ^ *puVar3;
      uVar2 = *(uint *)(&DAT_180205030 + (ulonglong)(byte)(param_1 >> 0x10) * 4) ^
              *(uint *)(&DAT_180205430 + (ulonglong)(byte)(param_1 >> 8) * 4) ^
              *(uint *)(&DAT_180204c30 + (ulonglong)(param_1 >> 0x18) * 4) ^
              *(uint *)(&DAT_180205830 + (ulonglong)(param_1 & 0xff) * 4) ^ puVar3[1];
      uVar2 = *(uint *)(&DAT_180205030 + (ulonglong)(byte)(uVar2 >> 0x10) * 4) ^
              *(uint *)(&DAT_180205430 + (ulonglong)(byte)(uVar2 >> 8) * 4) ^
              *(uint *)(&DAT_180204c30 + (ulonglong)(uVar2 >> 0x18) * 4) ^
              *(uint *)(&DAT_180205830 + (ulonglong)(uVar2 & 0xff) * 4) ^ puVar3[2];
      uVar2 = *(uint *)(&DAT_180205030 + (ulonglong)(byte)(uVar2 >> 0x10) * 4) ^
              *(uint *)(&DAT_180205430 + (ulonglong)(byte)(uVar2 >> 8) * 4) ^
              *(uint *)(&DAT_180204c30 + (ulonglong)(uVar2 >> 0x18) * 4) ^
              *(uint *)(&DAT_180205830 + (ulonglong)(uVar2 & 0xff) * 4) ^ puVar3[3];
      uVar2 = *(uint *)(&DAT_180205030 + (ulonglong)(byte)(uVar2 >> 0x10) * 4) ^
              *(uint *)(&DAT_180205430 + (ulonglong)(byte)(uVar2 >> 8) * 4) ^
              *(uint *)(&DAT_180204c30 + (ulonglong)(uVar2 >> 0x18) * 4) ^
              *(uint *)(&DAT_180205830 + (ulonglong)(uVar2 & 0xff) * 4) ^ puVar3[4];
      uVar2 = *(uint *)(&DAT_180205030 + (ulonglong)(byte)(uVar2 >> 0x10) * 4) ^
              *(uint *)(&DAT_180205430 + (ulonglong)(byte)(uVar2 >> 8) * 4) ^
              *(uint *)(&DAT_180204c30 + (ulonglong)(uVar2 >> 0x18) * 4) ^
              *(uint *)(&DAT_180205830 + (ulonglong)(uVar2 & 0xff) * 4) ^ puVar3[5];
      param_2 = puVar3 + 8;
      uVar2 = *(uint *)(&DAT_180205030 + (ulonglong)(byte)(uVar2 >> 0x10) * 4) ^
              *(uint *)(&DAT_180205430 + (ulonglong)(byte)(uVar2 >> 8) * 4) ^
              *(uint *)(&DAT_180204c30 + (ulonglong)(uVar2 >> 0x18) * 4) ^
              *(uint *)(&DAT_180205830 + (ulonglong)(uVar2 & 0xff) * 4) ^ puVar3[6];
      uVar2 = *(uint *)(&DAT_180205030 + (ulonglong)(byte)(uVar2 >> 0x10) * 4) ^
              *(uint *)(&DAT_180205430 + (ulonglong)(byte)(uVar2 >> 8) * 4) ^
              *(uint *)(&DAT_180204c30 + (ulonglong)(uVar2 >> 0x18) * 4) ^
              *(uint *)(&DAT_180205830 + (ulonglong)(uVar2 & 0xff) * 4) ^ puVar3[7];
      param_1 = *(uint *)(&DAT_180205030 + (ulonglong)(byte)(uVar2 >> 0x10) * 4) ^
                *(uint *)(&DAT_180205430 + (ulonglong)(byte)(uVar2 >> 8) * 4) ^
                *(uint *)(&DAT_180204c30 + (ulonglong)(uVar2 >> 0x18) * 4) ^
                *(uint *)(&DAT_180205830 + (ulonglong)(uVar2 & 0xff) * 4);
      uVar1 = uVar1 - 1;
      puVar3 = param_2;
    } while (uVar1 != 0);
  }
  if (3 < param_3) {
    uVar1 = param_3 >> 2;
    param_3 = param_3 + uVar1 * -4;
    do {
      param_1 = param_1 ^ *param_2;
      param_2 = param_2 + 1;
      param_1 = *(uint *)(&DAT_180205030 + (ulonglong)(byte)(param_1 >> 0x10) * 4) ^
                *(uint *)(&DAT_180205430 + (ulonglong)(byte)(param_1 >> 8) * 4) ^
                *(uint *)(&DAT_180204c30 + (ulonglong)(param_1 >> 0x18) * 4) ^
                *(uint *)(&DAT_180205830 + (ulonglong)(param_1 & 0xff) * 4);
      uVar1 = uVar1 - 1;
    } while (uVar1 != 0);
  }
  for (; param_3 != 0; param_3 = param_3 - 1) {
    uVar2 = *param_2;
    param_2 = (uint *)((longlong)param_2 + 1);
    param_1 = *(uint *)(&DAT_180204c30 + (ulonglong)(byte)((byte)uVar2 ^ (byte)param_1) * 4) ^
              param_1 >> 8;
  }
  return ~param_1;
}

