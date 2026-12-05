
ulonglong FUN_180004860(longlong param_1,undefined8 *param_2)

{
  byte bVar1;
  int iVar2;
  int *piVar3;
  longlong lVar4;
  uint uVar5;
  undefined4 uVar6;
  byte *pbVar7;
  ulonglong uVar8;
  char *pcVar9;
  undefined8 uVar10;
  ulonglong uVar11;
  int iVar12;
  
LAB_180004880:
  do {
    pbVar7 = (byte *)*param_2;
    uVar11 = 0;
    if (pbVar7 < (byte *)param_2[1]) {
      bVar1 = *pbVar7;
      uVar11 = (ulonglong)bVar1;
      if ((char)bVar1 < '\x01') goto LAB_18000489e;
      pbVar7 = pbVar7 + 1;
      *(uint *)(param_2 + 4) = (uint)bVar1;
      *param_2 = pbVar7;
LAB_1800048b9:
      iVar12 = (int)uVar11;
      iVar2 = (int)(uVar11 >> 3);
      if (iVar2 == 1) {
        if (iVar12 == 10) {
          piVar3 = (int *)(param_2 + 7);
          *piVar3 = *piVar3 + -1;
          if (-1 < *piVar3) {
            do {
              piVar3 = *(int **)(param_1 + 0x28);
              if (piVar3 == (int *)0x0) {
LAB_180004957:
                FUN_1801a3ee0(param_1 + 0x18,*(int *)(param_1 + 0x24) + 1);
LAB_180004966:
                **(int **)(param_1 + 0x28) = **(int **)(param_1 + 0x28) + 1;
                uVar10 = FUN_180006d70();
                *(undefined8 *)
                 (*(longlong *)(param_1 + 0x28) + 8 + (longlong)*(int *)(param_1 + 0x20) * 8) =
                     uVar10;
                *(int *)(param_1 + 0x20) = *(int *)(param_1 + 0x20) + 1;
              }
              else {
                iVar2 = *(int *)(param_1 + 0x20);
                if (*piVar3 <= iVar2) {
                  if (*piVar3 == *(int *)(param_1 + 0x24)) goto LAB_180004957;
                  goto LAB_180004966;
                }
                uVar10 = *(undefined8 *)(piVar3 + (longlong)iVar2 * 2 + 2);
                *(int *)(param_1 + 0x20) = iVar2 + 1;
              }
              uVar6 = FUN_1801a61f0(param_2);
              pbVar7 = (byte *)FUN_180004070(uVar10,param_2);
              if (((char)pbVar7 == '\0') ||
                 (pbVar7 = (byte *)FUN_1801a5d10(param_2,uVar6), (char)pbVar7 == '\0')) break;
              pcVar9 = (char *)*param_2;
              if ((char *)param_2[1] <= pcVar9) goto LAB_180004b67;
              if (*pcVar9 != '\n') goto LAB_1800049d5;
              *param_2 = pcVar9 + 1;
            } while( true );
          }
          goto LAB_18000491f;
        }
        goto LAB_1800048d7;
      }
      if (iVar2 == 2) {
        if (iVar12 == 0x12) {
          piVar3 = (int *)(param_2 + 7);
          *piVar3 = *piVar3 + -1;
          if (-1 < *piVar3) goto LAB_1800049f0;
          goto LAB_18000491f;
        }
        goto LAB_1800048d7;
      }
      if (iVar2 == 3) {
        if (iVar12 != 0x1a) goto LAB_1800048d7;
        goto LAB_180004aa6;
      }
      if ((iVar2 != 4) || (iVar12 != 0x22)) goto LAB_1800048d7;
      goto LAB_180004af1;
    }
LAB_18000489e:
    uVar5 = FUN_1801a6440(param_2,uVar11);
    uVar11 = (ulonglong)uVar5;
    *(uint *)(param_2 + 4) = uVar5;
    uVar5 = uVar5 - 1;
    pbVar7 = (byte *)(ulonglong)CONCAT31((int3)(uVar5 >> 8),uVar5 < 0x7f);
    if (uVar5 < 0x7f) goto LAB_1800048b9;
LAB_1800048d7:
    if (((int)uVar11 == 0) ||
       (pbVar7 = (byte *)(uVar11 & 0xffffffffffffff07), (char)pbVar7 == '\x04')) goto LAB_180004b4a;
    if ((*(byte *)(param_1 + 8) & 1) == 0) {
      uVar8 = FUN_180001be0();
    }
    else {
      uVar8 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
    }
    uVar11 = FUN_1801a2980(param_2,uVar11,uVar8);
    if ((char)uVar11 == '\0') {
      return uVar11;
    }
  } while( true );
LAB_1800049d5:
  if (((char *)param_2[1] <= pcVar9) || (*pcVar9 != '\x12')) {
LAB_180004b67:
    *(int *)(param_2 + 7) = *(int *)(param_2 + 7) + 1;
    goto LAB_180004880;
  }
  do {
    *param_2 = pcVar9 + 1;
LAB_1800049f0:
    piVar3 = *(int **)(param_1 + 0x40);
    if (piVar3 == (int *)0x0) {
LAB_180004a17:
      FUN_1801a3ee0(param_1 + 0x30,*(int *)(param_1 + 0x3c) + 1);
LAB_180004a26:
      **(int **)(param_1 + 0x40) = **(int **)(param_1 + 0x40) + 1;
      uVar10 = FUN_180006d70();
      *(undefined8 *)(*(longlong *)(param_1 + 0x40) + 8 + (longlong)*(int *)(param_1 + 0x38) * 8) =
           uVar10;
      *(int *)(param_1 + 0x38) = *(int *)(param_1 + 0x38) + 1;
    }
    else {
      iVar2 = *(int *)(param_1 + 0x38);
      if (*piVar3 <= iVar2) {
        if (*piVar3 == *(int *)(param_1 + 0x3c)) goto LAB_180004a17;
        goto LAB_180004a26;
      }
      uVar10 = *(undefined8 *)(piVar3 + (longlong)iVar2 * 2 + 2);
      *(int *)(param_1 + 0x38) = iVar2 + 1;
    }
    uVar6 = FUN_1801a61f0(param_2);
    pbVar7 = (byte *)FUN_180004070(uVar10,param_2);
    if (((char)pbVar7 == '\0') ||
       (pbVar7 = (byte *)FUN_1801a5d10(param_2,uVar6), (char)pbVar7 == '\0')) goto LAB_18000491f;
    pcVar9 = (char *)*param_2;
  } while ((pcVar9 < (char *)param_2[1]) && (*pcVar9 == '\x12'));
  *(int *)(param_2 + 7) = *(int *)(param_2 + 7) + 1;
  if ((pcVar9 < (char *)param_2[1]) && (*pcVar9 == '\x1a')) {
    *param_2 = pcVar9 + 1;
LAB_180004aa6:
    lVar4 = DAT_1802b15e8;
    *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 4;
    if (*(longlong *)(param_1 + 0x48) == lVar4) {
      FUN_180001ac0(param_1 + 0x48);
    }
    pbVar7 = (byte *)FUN_18019dfe0(param_2,*(undefined8 *)(param_1 + 0x48));
    if ((char)pbVar7 != '\0') {
      pcVar9 = (char *)*param_2;
      if (((char *)param_2[1] <= pcVar9) || (*pcVar9 != '\"')) goto LAB_180004880;
      *param_2 = pcVar9 + 1;
LAB_180004af1:
      lVar4 = DAT_1802b15e8;
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 8;
      if (*(longlong *)(param_1 + 0x50) == lVar4) {
        FUN_180001ac0(param_1 + 0x50);
      }
      pbVar7 = (byte *)FUN_18019dfe0(param_2,*(undefined8 *)(param_1 + 0x50));
      if ((char)pbVar7 != '\0') {
        pbVar7 = (byte *)param_2[1];
        if (((byte *)*param_2 == pbVar7) &&
           ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
            (pbVar7 = (byte *)(ulonglong)*(uint *)(param_2 + 5),
            *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
          *(undefined4 *)(param_2 + 4) = 0;
          *(undefined1 *)((longlong)param_2 + 0x24) = 1;
LAB_180004b4a:
          return CONCAT71((int7)((ulonglong)pbVar7 >> 8),1);
        }
        goto LAB_180004880;
      }
    }
LAB_18000491f:
    return (ulonglong)pbVar7 & 0xffffffffffffff00;
  }
  goto LAB_180004880;
}

