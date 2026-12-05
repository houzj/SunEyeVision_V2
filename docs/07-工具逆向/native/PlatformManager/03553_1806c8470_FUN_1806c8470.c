
longlong FUN_1806c8470(undefined8 param_1,undefined8 *param_2)

{
  byte *pbVar1;
  ulonglong uVar2;
  undefined8 uVar3;
  int iVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  int iStackX_10;
  
  if (0xf < (ulonglong)param_2[3]) {
    param_2 = (undefined8 *)*param_2;
  }
  uVar6 = 0xcbf29ce484222325;
  uVar2 = 0xffffffffffffffff;
  do {
    uVar2 = uVar2 + 1;
  } while (*(char *)((longlong)param_2 + uVar2) != '\0');
  uVar5 = 0;
  if (uVar2 != 0) {
    do {
      pbVar1 = (byte *)(uVar5 + (longlong)param_2);
      uVar5 = uVar5 + 1;
      uVar6 = (uVar6 ^ *pbVar1) * 0x100000001b3;
    } while (uVar5 < uVar2);
  }
  uVar3 = ldiv(((uint)(uVar6 >> 0x20) ^ (uint)uVar6) & 0x7fffffff,0x1f31d);
  iStackX_10 = (int)uVar3;
  iVar4 = (int)((ulonglong)uVar3 >> 0x20) * 0x41a7 + iStackX_10 * -0xb14;
  if (-1 < iVar4) {
    return (longlong)iVar4;
  }
  return (longlong)(iVar4 + 0x7fffffff);
}

