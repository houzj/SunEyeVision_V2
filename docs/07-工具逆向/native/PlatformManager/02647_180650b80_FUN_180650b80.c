
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180650b80(longlong param_1,longlong *param_2)

{
  undefined2 *puVar1;
  char *pcVar2;
  longlong lVar3;
  short *psVar4;
  short *psVar5;
  char *pcVar6;
  longlong lVar7;
  undefined1 auStack_78 [32];
  longlong alStack_58 [4];
  undefined1 auStack_38 [16];
  undefined4 uStack_28;
  uint uStack_24;
  ulonglong uStack_18;
  
  if (*(longlong *)(param_1 + 0x10) != 0) {
    pcVar6 = *(char **)(param_1 + 8);
    psVar5 = (short *)*param_2;
    pcVar2 = (char *)(*(longlong *)(param_1 + 0x10) + *(longlong *)(param_1 + 8));
    lVar7 = 0;
    lVar3 = (longlong)pcVar2 - (longlong)pcVar6;
    if (pcVar2 < pcVar6) {
      lVar3 = lVar7;
    }
    psVar4 = psVar5;
    if (lVar3 != 0) {
      do {
        lVar7 = lVar7 + 1;
        psVar5 = psVar4 + 1;
        *psVar4 = (short)*pcVar6;
        pcVar6 = pcVar6 + 1;
        psVar4 = psVar5;
      } while (lVar7 != lVar3);
    }
    *param_2 = (longlong)psVar5;
  }
  puVar1 = (undefined2 *)*param_2;
  for (lVar3 = *(longlong *)(param_1 + 0x20); lVar3 != 0; lVar3 = lVar3 + -1) {
    *puVar1 = *(undefined2 *)(param_1 + 0x18);
    puVar1 = puVar1 + 1;
  }
  *param_2 = (longlong)puVar1;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  lVar3 = *param_2;
  alStack_58[0] = param_1 + 0x30;
  uStack_28 = 0;
  alStack_58[1] = 1;
  alStack_58[2] = (ulonglong)uStack_24 << 0x20;
  lVar7 = FUN_180650e70(auStack_38,*(undefined4 *)(param_1 + 0x28),*(undefined4 *)(param_1 + 0x2c),
                        alStack_58);
  lVar7 = (lVar7 - (longlong)auStack_38 >> 1) * 2;
  memmove(lVar3,auStack_38,lVar7);
  *param_2 = lVar7 + lVar3;
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_78);
  return;
}

