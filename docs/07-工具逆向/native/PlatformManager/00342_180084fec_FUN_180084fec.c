
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180084fec(undefined8 param_1)

{
  int iVar1;
  undefined1 auStack_168 [32];
  undefined8 *puStack_148;
  undefined4 *puStack_140;
  undefined8 uStack_138;
  undefined4 uStack_130;
  undefined1 auStack_12c [4];
  undefined8 auStack_128 [34];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_168;
  uStack_138 = 0;
  puStack_148 = &uStack_138;
  uStack_130 = 0x104;
  iVar1 = RegOpenKeyExA(0xffffffff80000002,&UNK_1807786b8,0,0x20119);
  if (iVar1 == 0) {
    puStack_140 = &uStack_130;
    puStack_148 = auStack_128;
    iVar1 = RegQueryValueExA(uStack_138,&UNK_1807786a8,0,auStack_12c);
    if (iVar1 == 0) {
      UuidFromStringA(auStack_128,param_1);
    }
    RegCloseKey(uStack_138);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_168);
  return;
}

