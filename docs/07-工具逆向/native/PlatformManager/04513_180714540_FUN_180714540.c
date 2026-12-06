
ulonglong FUN_180714540(longlong param_1,undefined8 *param_2)

{
  byte bVar1;
  int iVar2;
  int *piVar3;
  char *pcVar4;
  uint uVar5;
  undefined4 uVar6;
  byte *pbVar7;
  ulonglong uVar8;
  undefined8 uVar9;
  int iVar10;
  ulonglong uVar11;
  
code_r0x000180714560:
  do {
    while( true ) {
      pbVar7 = (byte *)*param_2;
      uVar11 = 0;
      if (pbVar7 < (byte *)param_2[1]) break;
code_r0x00018071457e:
      uVar5 = FUN_1806f7cc0(param_2,uVar11);
      uVar11 = (ulonglong)uVar5;
      *(uint *)(param_2 + 4) = uVar5;
      uVar5 = uVar5 - 1;
      pbVar7 = (byte *)(ulonglong)CONCAT31((int3)(uVar5 >> 8),uVar5 < 0x7f);
      if (uVar5 < 0x7f) goto code_r0x000180714599;
code_r0x0001807145b3:
      if (((int)uVar11 == 0) ||
         (pbVar7 = (byte *)(uVar11 & 0xffffffffffffff07), (char)pbVar7 == '\x04'))
      goto code_r0x000180714742;
      if ((*(byte *)(param_1 + 8) & 1) == 0) {
        uVar8 = FUN_180571530();
      }
      else {
        uVar8 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
      }
      pbVar7 = (byte *)FUN_1806f41f0(param_2,uVar11,uVar8);
      if ((char)pbVar7 == '\0') {
code_r0x000180714779:
        return (ulonglong)pbVar7 & 0xffffffffffffff00;
      }
    }
    bVar1 = *pbVar7;
    uVar11 = (ulonglong)bVar1;
    if ((char)bVar1 < '\x01') goto code_r0x00018071457e;
    pbVar7 = pbVar7 + 1;
    *(uint *)(param_2 + 4) = (uint)bVar1;
    *param_2 = pbVar7;
code_r0x000180714599:
    iVar10 = (int)uVar11;
    iVar2 = (int)(uVar11 >> 3);
    if (iVar2 != 1) {
      if (iVar2 == 2) {
        if (iVar10 == 0x12) goto code_r0x000180714639;
        goto code_r0x0001807145b3;
      }
      if ((iVar2 != 3) || (iVar10 != 0x1a)) goto code_r0x0001807145b3;
      goto code_r0x000180714701;
    }
    if (iVar10 != 10) goto code_r0x0001807145b3;
    *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
    if (*(longlong *)(param_1 + 0x18) == lRam000000018085ce30) {
      FUN_180571410(param_1 + 0x18);
    }
    pbVar7 = (byte *)FUN_1806ef7b0(param_2,*(undefined8 *)(param_1 + 0x18));
    if ((char)pbVar7 == '\0') goto code_r0x000180714779;
    pcVar4 = (char *)*param_2;
  } while (((char *)param_2[1] <= pcVar4) || (*pcVar4 != '\x12'));
  pbVar7 = (byte *)(pcVar4 + 1);
  *param_2 = pbVar7;
code_r0x000180714639:
  piVar3 = (int *)(param_2 + 7);
  *piVar3 = *piVar3 + -1;
  if (-1 < *piVar3) {
    do {
      piVar3 = *(int **)(param_1 + 0x30);
      if (piVar3 == (int *)0x0) {
code_r0x000180714669:
        func_0x0001806f5760(param_1 + 0x20,*(int *)(param_1 + 0x2c) + 1);
code_r0x000180714678:
        **(int **)(param_1 + 0x30) = **(int **)(param_1 + 0x30) + 1;
        uVar9 = func_0x0001806d99e0(0,*(undefined8 *)(param_1 + 0x20));
        *(undefined8 *)(*(longlong *)(param_1 + 0x30) + 8 + (longlong)*(int *)(param_1 + 0x28) * 8)
             = uVar9;
        *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
      }
      else {
        iVar2 = *(int *)(param_1 + 0x28);
        if (*piVar3 <= iVar2) {
          if (*piVar3 == *(int *)(param_1 + 0x2c)) goto code_r0x000180714669;
          goto code_r0x000180714678;
        }
        uVar9 = *(undefined8 *)(piVar3 + (longlong)iVar2 * 2 + 2);
        *(int *)(param_1 + 0x28) = iVar2 + 1;
      }
      uVar6 = FUN_1806f7a80(param_2);
      pbVar7 = (byte *)FUN_180713be0(uVar9,param_2);
      if (((char)pbVar7 == '\0') ||
         (pbVar7 = (byte *)func_0x0001806f75a0(param_2,uVar6), (char)pbVar7 == '\0')) break;
      pcVar4 = (char *)*param_2;
      if (((char *)param_2[1] <= pcVar4) || (*pcVar4 != '\x12')) goto code_r0x0001807146e5;
      *param_2 = pcVar4 + 1;
    } while( true );
  }
  goto code_r0x000180714779;
code_r0x0001807146e5:
  *(int *)(param_2 + 7) = *(int *)(param_2 + 7) + 1;
  if ((pcVar4 < (char *)param_2[1]) && (*pcVar4 == '\x1a')) {
    *param_2 = pcVar4 + 1;
code_r0x000180714701:
    uVar9 = FUN_1806e3ef0(param_1);
    pbVar7 = (byte *)FUN_180706650(param_2,uVar9);
    if ((char)pbVar7 == '\0') goto code_r0x000180714779;
    pbVar7 = (byte *)param_2[1];
    if (((byte *)*param_2 == pbVar7) &&
       ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
        (pbVar7 = (byte *)(ulonglong)*(uint *)(param_2 + 5),
        *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
      *(undefined4 *)(param_2 + 4) = 0;
      *(undefined1 *)((longlong)param_2 + 0x24) = 1;
code_r0x000180714742:
      return CONCAT71((int7)((ulonglong)pbVar7 >> 8),1);
    }
  }
  goto code_r0x000180714560;
}

