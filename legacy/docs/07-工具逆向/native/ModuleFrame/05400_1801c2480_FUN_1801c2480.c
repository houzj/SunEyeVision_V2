
ulonglong FUN_1801c2480(longlong param_1,longlong *param_2)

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
  ulonglong local_18;
  char local_10;
  
LAB_1801c24a0:
  while( true ) {
    pbVar5 = (byte *)*param_2;
    uVar11 = 0;
    if (pbVar5 < (byte *)param_2[1]) break;
LAB_1801c24ef:
    uVar12 = FUN_1801a6440(param_2,uVar11);
    uVar11 = (ulonglong)uVar12;
    *(uint *)(param_2 + 4) = uVar12;
    uVar12 = uVar12 - 1;
    pcVar9 = (char *)(ulonglong)CONCAT31((int3)(uVar12 >> 8),uVar12 < 0x3fff);
    if (uVar12 < 0x3fff) goto LAB_1801c250c;
LAB_1801c2529:
    if (((uint)uVar11 == 0) ||
       (pcVar9 = (char *)(uVar11 & 0xffffffffffffff07), (char)pcVar9 == '\x04')) goto LAB_1801c26c1;
    puVar1 = (ulonglong *)(param_1 + 0x20);
    if ((uint)uVar11 < 8000) {
      if ((*(byte *)puVar1 & 1) == 0) {
        uVar10 = FUN_180001be0();
        pcVar9 = (char *)FUN_1801a2980(param_2,uVar11,uVar10);
      }
      else {
        pcVar9 = (char *)FUN_1801a2980(param_2,uVar11,*puVar1 & 0xfffffffffffffffe);
      }
    }
    else {
      if ((*(byte *)puVar1 & 1) == 0) {
        uVar8 = FUN_180001be0();
      }
      else {
        uVar8 = *puVar1 & 0xfffffffffffffffe;
      }
      pcVar9 = (char *)FUN_1801db6b0(param_1 + 8,uVar11,param_2,DAT_1802b18d0,uVar8);
    }
    if ((char)pcVar9 == '\0') {
LAB_1801c2705:
      return (ulonglong)pcVar9 & 0xffffffffffffff00;
    }
  }
  bVar3 = *pbVar5;
  uVar11 = (ulonglong)bVar3;
  uVar12 = (uint)bVar3;
  if ((char)bVar3 < '\x01') {
    if (((byte *)param_2[1] <= pbVar5 + 1) || (bVar3 = pbVar5[1], (~(uint)bVar3 & uVar12) < 0x80))
    goto LAB_1801c24ef;
    uVar12 = (uVar12 - 0x80) + (uint)bVar3 * 0x80;
    uVar11 = (ulonglong)uVar12;
    *param_2 = (longlong)(pbVar5 + 2);
    *(uint *)(param_2 + 4) = uVar12;
  }
  else {
    *(uint *)(param_2 + 4) = uVar12;
    *param_2 = (longlong)(pbVar5 + 1);
  }
LAB_1801c250c:
  pcVar9 = (char *)(uVar11 >> 3);
  if ((int)pcVar9 == 0x21) {
    if ((int)uVar11 != 0x108) goto LAB_1801c2529;
    pbVar5 = (byte *)*param_2;
    if ((pbVar5 < (byte *)param_2[1]) && (bVar3 = *pbVar5, bVar3 < 0x80)) {
      *param_2 = (longlong)(pbVar5 + 1);
      uVar11 = (ulonglong)bVar3;
    }
    else {
      pcVar9 = (char *)FUN_1801a6740(param_2,&local_18);
      uVar11 = local_18;
      if (local_10 == '\0') goto LAB_1801c2705;
    }
    *(bool *)(param_1 + 0x48) = uVar11 != 0;
    *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 1;
    if ((((int)param_2[1] - (int)*param_2 < 2) || (pcVar9 = (char *)*param_2, *pcVar9 != -0x46)) ||
       (pcVar9[1] != '>')) goto LAB_1801c24a0;
    pcVar9 = pcVar9 + 2;
    *param_2 = (longlong)pcVar9;
  }
  else if (((int)pcVar9 != 999) || ((int)uVar11 != 0x1f3a)) goto LAB_1801c2529;
  plVar2 = param_2 + 7;
  *(int *)plVar2 = (int)*plVar2 + -1;
  if (-1 < (int)*plVar2) {
    do {
      piVar6 = *(int **)(param_1 + 0x40);
      if (piVar6 == (int *)0x0) {
LAB_1801c260d:
        FUN_1801a3ee0(param_1 + 0x30,*(int *)(param_1 + 0x3c) + 1);
LAB_1801c261c:
        **(int **)(param_1 + 0x40) = **(int **)(param_1 + 0x40) + 1;
        uVar10 = FUN_1801c4590(0,*(undefined8 *)(param_1 + 0x30));
        *(undefined8 *)(*(longlong *)(param_1 + 0x40) + 8 + (longlong)*(int *)(param_1 + 0x38) * 8)
             = uVar10;
        *(int *)(param_1 + 0x38) = *(int *)(param_1 + 0x38) + 1;
      }
      else {
        iVar4 = *(int *)(param_1 + 0x38);
        if (*piVar6 <= iVar4) {
          if (*piVar6 == *(int *)(param_1 + 0x3c)) goto LAB_1801c260d;
          goto LAB_1801c261c;
        }
        uVar10 = *(undefined8 *)(piVar6 + (longlong)iVar4 * 2 + 2);
        *(int *)(param_1 + 0x38) = iVar4 + 1;
      }
      uVar7 = FUN_1801a61f0(param_2);
      pcVar9 = (char *)FUN_1801c3450(uVar10,param_2);
      if (((char)pcVar9 == '\0') ||
         (pcVar9 = (char *)FUN_1801a5d10(param_2,uVar7), (char)pcVar9 == '\0')) break;
      if (((int)param_2[1] - (int)*param_2 < 2) ||
         ((pcVar9 = (char *)*param_2, *pcVar9 != -0x46 || (pcVar9[1] != '>')))) goto LAB_1801c2694;
      *param_2 = (longlong)(pcVar9 + 2);
    } while( true );
  }
  goto LAB_1801c2705;
LAB_1801c2694:
  pcVar9 = (char *)param_2[1];
  *(int *)(param_2 + 7) = (int)param_2[7] + 1;
  if (((char *)*param_2 == pcVar9) &&
     ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
      (pcVar9 = (char *)(ulonglong)*(uint *)(param_2 + 5),
      *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
    *(undefined4 *)(param_2 + 4) = 0;
    *(undefined1 *)((longlong)param_2 + 0x24) = 1;
LAB_1801c26c1:
    return CONCAT71((int7)((ulonglong)pcVar9 >> 8),1);
  }
  goto LAB_1801c24a0;
}

