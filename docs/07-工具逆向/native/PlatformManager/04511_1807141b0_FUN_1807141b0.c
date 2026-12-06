
ulonglong FUN_1807141b0(longlong param_1,undefined8 *param_2)

{
  byte bVar1;
  char *pcVar2;
  int iVar3;
  uint uVar4;
  byte *pbVar5;
  ulonglong uVar6;
  undefined8 uVar7;
  ulonglong uVar8;
  
code_r0x0001807141c5:
  do {
    while( true ) {
      pbVar5 = (byte *)*param_2;
      uVar8 = 0;
      if (pbVar5 < (byte *)param_2[1]) break;
code_r0x0001807141e3:
      uVar4 = FUN_1806f7cc0(param_2,uVar8);
      uVar8 = (ulonglong)uVar4;
      *(uint *)(param_2 + 4) = uVar4;
      uVar4 = uVar4 - 1;
      pbVar5 = (byte *)(ulonglong)CONCAT31((int3)(uVar4 >> 8),uVar4 < 0x7f);
      if (uVar4 < 0x7f) goto code_r0x0001807141fe;
code_r0x000180714210:
      if (((int)uVar8 == 0) ||
         (pbVar5 = (byte *)(uVar8 & 0xffffffffffffff07), (char)pbVar5 == '\x04'))
      goto code_r0x0001807142ce;
      if ((*(byte *)(param_1 + 8) & 1) == 0) {
        uVar6 = FUN_180571530();
      }
      else {
        uVar6 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
      }
      uVar8 = FUN_1806f41f0(param_2,uVar8,uVar6);
      if ((char)uVar8 == '\0') {
code_r0x0001807142fa:
        return uVar8 & 0xffffffffffffff00;
      }
    }
    bVar1 = *pbVar5;
    uVar8 = (ulonglong)bVar1;
    if ((char)bVar1 < '\x01') goto code_r0x0001807141e3;
    pbVar5 = pbVar5 + 1;
    *(uint *)(param_2 + 4) = (uint)bVar1;
    *param_2 = pbVar5;
code_r0x0001807141fe:
    iVar3 = (int)(uVar8 >> 3);
    if (iVar3 != 1) break;
    if ((int)uVar8 != 10) goto code_r0x000180714210;
    *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
    if (*(longlong *)(param_1 + 0x18) == lRam000000018085ce30) {
      FUN_180571410(param_1 + 0x18);
    }
    uVar8 = FUN_1806ef7b0(param_2,*(undefined8 *)(param_1 + 0x18));
    if ((char)uVar8 == '\0') goto code_r0x0001807142fa;
    pcVar2 = (char *)*param_2;
    if ((pcVar2 < (char *)param_2[1]) && (*pcVar2 == '\x12')) {
      *param_2 = pcVar2 + 1;
      goto code_r0x00018071428d;
    }
  } while( true );
  if ((iVar3 != 2) || ((int)uVar8 != 0x12)) goto code_r0x000180714210;
code_r0x00018071428d:
  uVar7 = FUN_1806e3ea0(param_1);
  uVar8 = FUN_1807065c0(param_2,uVar7);
  if ((char)uVar8 == '\0') goto code_r0x0001807142fa;
  pbVar5 = (byte *)param_2[1];
  if (((byte *)*param_2 == pbVar5) &&
     ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
      (pbVar5 = (byte *)(ulonglong)*(uint *)(param_2 + 5),
      *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
    *(undefined4 *)(param_2 + 4) = 0;
    *(undefined1 *)((longlong)param_2 + 0x24) = 1;
code_r0x0001807142ce:
    return CONCAT71((int7)((ulonglong)pbVar5 >> 8),1);
  }
  goto code_r0x0001807141c5;
}

