
ulonglong FUN_180713ef0(longlong param_1,longlong *param_2)

{
  ulonglong *puVar1;
  longlong *plVar2;
  byte bVar3;
  int iVar4;
  byte *pbVar5;
  int *piVar6;
  undefined4 uVar7;
  ulonglong uVar8;
  char *pcVar9;
  undefined8 uVar10;
  ulonglong uVar11;
  uint uVar12;
  ulonglong uStack_18;
  char cStack_10;
  
code_r0x000180713f10:
  while( true ) {
    pbVar5 = (byte *)*param_2;
    uVar11 = 0;
    if (pbVar5 < (byte *)param_2[1]) break;
code_r0x000180713f5f:
    uVar12 = FUN_1806f7cc0(param_2,uVar11);
    uVar11 = (ulonglong)uVar12;
    *(uint *)(param_2 + 4) = uVar12;
    uVar12 = uVar12 - 1;
    pcVar9 = (char *)(ulonglong)CONCAT31((int3)(uVar12 >> 8),uVar12 < 0x3fff);
    if (uVar12 < 0x3fff) goto code_r0x000180713f7c;
code_r0x000180713f99:
    if (((uint)uVar11 == 0) ||
       (pcVar9 = (char *)(uVar11 & 0xffffffffffffff07), (char)pcVar9 == '\x04'))
    goto code_r0x000180714131;
    puVar1 = (ulonglong *)(param_1 + 0x20);
    if ((uint)uVar11 < 8000) {
      if ((*(byte *)puVar1 & 1) == 0) {
        uVar10 = FUN_180571530();
        pcVar9 = (char *)FUN_1806f41f0(param_2,uVar11,uVar10);
      }
      else {
        pcVar9 = (char *)FUN_1806f41f0(param_2,uVar11,*puVar1 & 0xfffffffffffffffe);
      }
    }
    else {
      if ((*(byte *)puVar1 & 1) == 0) {
        uVar8 = FUN_180571530();
      }
      else {
        uVar8 = *puVar1 & 0xfffffffffffffffe;
      }
      pcVar9 = (char *)FUN_18072d370(param_1 + 8,uVar11,param_2,uRam000000018085d118,uVar8);
    }
    if ((char)pcVar9 == '\0') {
code_r0x000180714175:
      return (ulonglong)pcVar9 & 0xffffffffffffff00;
    }
  }
  bVar3 = *pbVar5;
  uVar11 = (ulonglong)bVar3;
  uVar12 = (uint)bVar3;
  if ((char)bVar3 < '\x01') {
    if (((byte *)param_2[1] <= pbVar5 + 1) || (bVar3 = pbVar5[1], (~(uint)bVar3 & uVar12) < 0x80))
    goto code_r0x000180713f5f;
    uVar12 = (uVar12 - 0x80) + (uint)bVar3 * 0x80;
    uVar11 = (ulonglong)uVar12;
    *param_2 = (longlong)(pbVar5 + 2);
    *(uint *)(param_2 + 4) = uVar12;
  }
  else {
    *(uint *)(param_2 + 4) = uVar12;
    *param_2 = (longlong)(pbVar5 + 1);
  }
code_r0x000180713f7c:
  pcVar9 = (char *)(uVar11 >> 3);
  if ((int)pcVar9 == 0x21) {
    if ((int)uVar11 != 0x108) goto code_r0x000180713f99;
    pbVar5 = (byte *)*param_2;
    if ((pbVar5 < (byte *)param_2[1]) && (bVar3 = *pbVar5, bVar3 < 0x80)) {
      *param_2 = (longlong)(pbVar5 + 1);
      uVar11 = (ulonglong)bVar3;
    }
    else {
      pcVar9 = (char *)FUN_1806f7fc0(param_2,&uStack_18);
      uVar11 = uStack_18;
      if (cStack_10 == '\0') goto code_r0x000180714175;
    }
    *(bool *)(param_1 + 0x48) = uVar11 != 0;
    *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 1;
    if ((((int)param_2[1] - (int)*param_2 < 2) || (pcVar9 = (char *)*param_2, *pcVar9 != -0x46)) ||
       (pcVar9[1] != '>')) goto code_r0x000180713f10;
    pcVar9 = pcVar9 + 2;
    *param_2 = (longlong)pcVar9;
  }
  else if (((int)pcVar9 != 999) || ((int)uVar11 != 0x1f3a)) goto code_r0x000180713f99;
  plVar2 = param_2 + 7;
  *(int *)plVar2 = (int)*plVar2 + -1;
  if (-1 < (int)*plVar2) {
    do {
      piVar6 = *(int **)(param_1 + 0x40);
      if (piVar6 == (int *)0x0) {
code_r0x00018071407d:
        func_0x0001806f5760(param_1 + 0x30,*(int *)(param_1 + 0x3c) + 1);
code_r0x00018071408c:
        **(int **)(param_1 + 0x40) = **(int **)(param_1 + 0x40) + 1;
        uVar10 = func_0x000180716000(0,*(undefined8 *)(param_1 + 0x30));
        *(undefined8 *)(*(longlong *)(param_1 + 0x40) + 8 + (longlong)*(int *)(param_1 + 0x38) * 8)
             = uVar10;
        *(int *)(param_1 + 0x38) = *(int *)(param_1 + 0x38) + 1;
      }
      else {
        iVar4 = *(int *)(param_1 + 0x38);
        if (*piVar6 <= iVar4) {
          if (*piVar6 == *(int *)(param_1 + 0x3c)) goto code_r0x00018071407d;
          goto code_r0x00018071408c;
        }
        uVar10 = *(undefined8 *)(piVar6 + (longlong)iVar4 * 2 + 2);
        *(int *)(param_1 + 0x38) = iVar4 + 1;
      }
      uVar7 = FUN_1806f7a80(param_2);
      pcVar9 = (char *)FUN_180714ec0(uVar10,param_2);
      if (((char)pcVar9 == '\0') ||
         (pcVar9 = (char *)func_0x0001806f75a0(param_2,uVar7), (char)pcVar9 == '\0')) break;
      if (((int)param_2[1] - (int)*param_2 < 2) ||
         ((pcVar9 = (char *)*param_2, *pcVar9 != -0x46 || (pcVar9[1] != '>'))))
      goto code_r0x000180714104;
      *param_2 = (longlong)(pcVar9 + 2);
    } while( true );
  }
  goto code_r0x000180714175;
code_r0x000180714104:
  pcVar9 = (char *)param_2[1];
  *(int *)(param_2 + 7) = (int)param_2[7] + 1;
  if (((char *)*param_2 == pcVar9) &&
     ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
      (pcVar9 = (char *)(ulonglong)*(uint *)(param_2 + 5),
      *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
    *(undefined4 *)(param_2 + 4) = 0;
    *(undefined1 *)((longlong)param_2 + 0x24) = 1;
code_r0x000180714131:
    return CONCAT71((int7)((ulonglong)pcVar9 >> 8),1);
  }
  goto code_r0x000180713f10;
}

