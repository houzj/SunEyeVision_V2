
ulonglong FUN_1801c2ad0(longlong param_1,undefined8 *param_2)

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
  
LAB_1801c2af0:
  do {
    while( true ) {
      pbVar7 = (byte *)*param_2;
      uVar11 = 0;
      if (pbVar7 < (byte *)param_2[1]) break;
LAB_1801c2b0e:
      uVar5 = FUN_1801a6440(param_2,uVar11);
      uVar11 = (ulonglong)uVar5;
      *(uint *)(param_2 + 4) = uVar5;
      uVar5 = uVar5 - 1;
      pbVar7 = (byte *)(ulonglong)CONCAT31((int3)(uVar5 >> 8),uVar5 < 0x7f);
      if (uVar5 < 0x7f) goto LAB_1801c2b29;
LAB_1801c2b43:
      if (((int)uVar11 == 0) ||
         (pbVar7 = (byte *)(uVar11 & 0xffffffffffffff07), (char)pbVar7 == '\x04'))
      goto LAB_1801c2cd2;
      if ((*(byte *)(param_1 + 8) & 1) == 0) {
        uVar8 = FUN_180001be0();
      }
      else {
        uVar8 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
      }
      pbVar7 = (byte *)FUN_1801a2980(param_2,uVar11,uVar8);
      if ((char)pbVar7 == '\0') {
LAB_1801c2d09:
        return (ulonglong)pbVar7 & 0xffffffffffffff00;
      }
    }
    bVar1 = *pbVar7;
    uVar11 = (ulonglong)bVar1;
    if ((char)bVar1 < '\x01') goto LAB_1801c2b0e;
    pbVar7 = pbVar7 + 1;
    *(uint *)(param_2 + 4) = (uint)bVar1;
    *param_2 = pbVar7;
LAB_1801c2b29:
    iVar10 = (int)uVar11;
    iVar2 = (int)(uVar11 >> 3);
    if (iVar2 != 1) {
      if (iVar2 == 2) {
        if (iVar10 == 0x12) goto LAB_1801c2bc9;
        goto LAB_1801c2b43;
      }
      if ((iVar2 != 3) || (iVar10 != 0x1a)) goto LAB_1801c2b43;
      goto LAB_1801c2c91;
    }
    if (iVar10 != 10) goto LAB_1801c2b43;
    *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
    if (*(longlong *)(param_1 + 0x18) == DAT_1802b15e8) {
      FUN_180001ac0(param_1 + 0x18);
    }
    pbVar7 = (byte *)FUN_18019dfe0(param_2,*(undefined8 *)(param_1 + 0x18));
    if ((char)pbVar7 == '\0') goto LAB_1801c2d09;
    pcVar4 = (char *)*param_2;
  } while (((char *)param_2[1] <= pcVar4) || (*pcVar4 != '\x12'));
  pbVar7 = (byte *)(pcVar4 + 1);
  *param_2 = pbVar7;
LAB_1801c2bc9:
  piVar3 = (int *)(param_2 + 7);
  *piVar3 = *piVar3 + -1;
  if (-1 < *piVar3) {
    do {
      piVar3 = *(int **)(param_1 + 0x30);
      if (piVar3 == (int *)0x0) {
LAB_1801c2bf9:
        FUN_1801a3ee0(param_1 + 0x20,*(int *)(param_1 + 0x2c) + 1);
LAB_1801c2c08:
        **(int **)(param_1 + 0x30) = **(int **)(param_1 + 0x30) + 1;
        uVar9 = FUN_180187720(0,*(undefined8 *)(param_1 + 0x20));
        *(undefined8 *)(*(longlong *)(param_1 + 0x30) + 8 + (longlong)*(int *)(param_1 + 0x28) * 8)
             = uVar9;
        *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
      }
      else {
        iVar2 = *(int *)(param_1 + 0x28);
        if (*piVar3 <= iVar2) {
          if (*piVar3 == *(int *)(param_1 + 0x2c)) goto LAB_1801c2bf9;
          goto LAB_1801c2c08;
        }
        uVar9 = *(undefined8 *)(piVar3 + (longlong)iVar2 * 2 + 2);
        *(int *)(param_1 + 0x28) = iVar2 + 1;
      }
      uVar6 = FUN_1801a61f0(param_2);
      pbVar7 = (byte *)FUN_1801c2170(uVar9,param_2);
      if (((char)pbVar7 == '\0') ||
         (pbVar7 = (byte *)FUN_1801a5d10(param_2,uVar6), (char)pbVar7 == '\0')) break;
      pcVar4 = (char *)*param_2;
      if (((char *)param_2[1] <= pcVar4) || (*pcVar4 != '\x12')) goto LAB_1801c2c75;
      *param_2 = pcVar4 + 1;
    } while( true );
  }
  goto LAB_1801c2d09;
LAB_1801c2c75:
  *(int *)(param_2 + 7) = *(int *)(param_2 + 7) + 1;
  if ((pcVar4 < (char *)param_2[1]) && (*pcVar4 == '\x1a')) {
    *param_2 = pcVar4 + 1;
LAB_1801c2c91:
    uVar9 = FUN_1801924c0(param_1);
    pbVar7 = (byte *)FUN_1801b4e40(param_2,uVar9);
    if ((char)pbVar7 == '\0') goto LAB_1801c2d09;
    pbVar7 = (byte *)param_2[1];
    if (((byte *)*param_2 == pbVar7) &&
       ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
        (pbVar7 = (byte *)(ulonglong)*(uint *)(param_2 + 5),
        *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
      *(undefined4 *)(param_2 + 4) = 0;
      *(undefined1 *)((longlong)param_2 + 0x24) = 1;
LAB_1801c2cd2:
      return CONCAT71((int7)((ulonglong)pbVar7 >> 8),1);
    }
  }
  goto LAB_1801c2af0;
}

