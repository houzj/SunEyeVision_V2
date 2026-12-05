
undefined8 FUN_1801ab5a0(longlong param_1,ulonglong param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  ulonglong *puVar3;
  byte bVar4;
  longlong lVar5;
  ulonglong uVar6;
  ulonglong local_res8 [4];
  
  uVar1 = *(ulonglong *)(param_1 + 8);
  uVar2 = uVar1 * 3 & 0x3fffffffffffffff;
  uVar6 = uVar2 >> 2;
  if (param_2 < uVar6) {
    if ((param_2 <= uVar2 >> 4) && (8 < uVar1)) {
      bVar4 = 1;
      lVar5 = (param_2 * 5 >> 2) + 1;
      uVar2 = lVar5 * 2;
      while (uVar2 < uVar6) {
        bVar4 = bVar4 + 1;
        uVar2 = lVar5 << (bVar4 & 0x3f);
      }
      local_res8[1] = 8;
      local_res8[0] = uVar1 >> (bVar4 & 0x3f);
      puVar3 = local_res8;
      if (local_res8[0] < 9) {
        puVar3 = local_res8 + 1;
      }
      if (*puVar3 != uVar1) {
        FUN_1801ab470(param_1);
        return 1;
      }
    }
  }
  else if (uVar1 < 0x800000000000001) {
    FUN_1801ab470(param_1,uVar1 * 2);
    return 1;
  }
  return 0;
}

