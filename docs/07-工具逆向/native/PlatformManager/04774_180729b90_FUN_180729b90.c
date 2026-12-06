
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180729b90(char *param_1)

{
  char *pcVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  byte bVar4;
  uint uVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  undefined1 auStack_58 [32];
  undefined8 auStack_38 [3];
  ulonglong uStack_20;
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  if (*(longlong *)(param_1 + 0x10) != 0) {
    pcVar1 = param_1;
    if (0xf < *(ulonglong *)(param_1 + 0x18)) {
      pcVar1 = *(char **)param_1;
    }
    if (((byte)(*pcVar1 + 0xbfU) < 0x3a) &&
       ((0x3ffffff43ffffffU >> ((longlong)(char)(*pcVar1 + 0xbfU) & 0x3fU) & 1) != 0)) {
      puVar2 = (undefined8 *)FUN_1805815f0(param_1,auStack_38,1);
      uVar6 = 0;
      if (puVar2[2] != 0) {
        uVar7 = uVar6;
        do {
          puVar3 = puVar2;
          if (0xf < (ulonglong)puVar2[3]) {
            puVar3 = (undefined8 *)*puVar2;
          }
          if ((0x19 < (byte)(*(char *)((longlong)puVar3 + uVar7) + 0x9fU)) &&
             ((bVar4 = *(char *)((longlong)puVar3 + uVar7) - 0x30, 0x2f < bVar4 ||
              ((0x87fffffe03ffU >> ((longlong)(char)bVar4 & 0x3fU) & 1) == 0)))) break;
          uVar5 = (int)uVar6 + 1;
          uVar6 = (ulonglong)uVar5;
          uVar7 = uVar7 + 1;
        } while ((ulonglong)(longlong)(int)uVar5 < (ulonglong)puVar2[2]);
      }
      if (0xf < uStack_20) {
        func_0x000180745cac(auStack_38[0]);
      }
      FUN_180745b60(uStack_18 ^ (ulonglong)auStack_58);
      return;
    }
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_58);
  return;
}

