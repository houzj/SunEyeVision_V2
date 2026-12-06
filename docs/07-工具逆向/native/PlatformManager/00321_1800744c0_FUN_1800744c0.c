
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800744c0(ulonglong param_1)

{
  uint *puVar1;
  uint uVar2;
  uint *puVar3;
  uint *puVar4;
  longlong unaff_GS_OFFSET;
  undefined1 auStack_138 [40];
  uint auStack_110 [62];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_138;
  param_1 = param_1 & 0xffffffff;
  uVar2 = func_0x0001800743f8();
  puVar1 = *(uint **)(*(longlong *)(unaff_GS_OFFSET + 0x30) + 8);
  puVar3 = auStack_110 + 2;
  puVar4 = auStack_110;
  while( true ) {
    if (puVar1 <= puVar3) break;
    *puVar4 = *puVar4 ^ uVar2 & 0xfff0;
    uVar2 = (uVar2 & 0xfff0) + *puVar4;
    puVar3 = puVar4 + 4;
    puVar4 = puVar4 + 2;
  }
  (*pcRam000000018085db40)(param_1 & 0xffffffff);
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_138);
  return;
}

