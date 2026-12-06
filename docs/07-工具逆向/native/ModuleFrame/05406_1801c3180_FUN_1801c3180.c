
ulonglong FUN_1801c3180(longlong param_1,undefined8 *param_2)

{
  byte bVar1;
  int iVar2;
  int *piVar3;
  uint uVar4;
  byte *pbVar5;
  ulonglong uVar6;
  char *pcVar7;
  undefined8 uVar8;
  ulonglong uVar9;
  int iVar10;
  undefined4 uVar11;
  
  uVar11 = 0;
LAB_1801c31a0:
  do {
    pbVar5 = (byte *)*param_2;
    uVar9 = 0;
    if ((byte *)param_2[1] <= pbVar5) {
LAB_1801c31be:
      uVar4 = FUN_1801a6440(param_2,uVar9);
      uVar9 = (ulonglong)uVar4;
      *(uint *)(param_2 + 4) = uVar4;
      uVar4 = uVar4 - 1;
      pbVar5 = (byte *)(ulonglong)CONCAT31((int3)(uVar4 >> 8),uVar4 < 0x7f);
      if (uVar4 < 0x7f) goto LAB_1801c31d9;
      goto LAB_1801c31fc;
    }
    bVar1 = *pbVar5;
    uVar9 = (ulonglong)bVar1;
    if ((char)bVar1 < '\x01') goto LAB_1801c31be;
    pbVar5 = pbVar5 + 1;
    *(uint *)(param_2 + 4) = (uint)bVar1;
    *param_2 = pbVar5;
LAB_1801c31d9:
    iVar10 = (int)uVar9;
    iVar2 = (int)(uVar9 >> 3);
    if (iVar2 == 1) {
      if (iVar10 == 10) {
        uVar9 = FUN_18000f160(param_2,param_1 + 0x18);
      }
      else {
        if (iVar10 != 8) goto LAB_1801c31fc;
        uVar9 = FUN_18000e950(1,10,param_2,param_1 + 0x18,uVar11);
      }
      if ((char)uVar9 == '\0') goto LAB_1801c3438;
      pcVar7 = (char *)*param_2;
      if ((pcVar7 < (char *)param_2[1]) && (*pcVar7 == '\x12')) {
        *param_2 = pcVar7 + 1;
LAB_1801c32ac:
        uVar9 = FUN_18000f160(param_2,param_1 + 0x30);
LAB_1801c32b8:
        if ((char)uVar9 == '\0') goto LAB_1801c3438;
        pcVar7 = (char *)*param_2;
        if ((pcVar7 < (char *)param_2[1]) && (*pcVar7 == '\x1a')) {
          *param_2 = pcVar7 + 1;
LAB_1801c32dc:
          *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 4;
          if (*(longlong *)(param_1 + 0x48) == DAT_1802b15e8) {
            FUN_180001ac0(param_1 + 0x48);
          }
          uVar9 = FUN_18019dfe0(param_2,*(undefined8 *)(param_1 + 0x48));
          if ((char)uVar9 == '\0') goto LAB_1801c3438;
          pcVar7 = (char *)*param_2;
          if ((pcVar7 < (char *)param_2[1]) && (*pcVar7 == '\"')) {
            *param_2 = pcVar7 + 1;
LAB_1801c3326:
            *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 8;
            if (*(longlong *)(param_1 + 0x50) == DAT_1802b15e8) {
              FUN_180001ac0(param_1 + 0x50);
            }
            uVar9 = FUN_18019dfe0(param_2,*(undefined8 *)(param_1 + 0x50));
            if ((char)uVar9 == '\0') goto LAB_1801c3438;
            pcVar7 = (char *)*param_2;
            if ((pcVar7 < (char *)param_2[1]) && (*pcVar7 == '2')) {
              do {
                *param_2 = pcVar7 + 1;
LAB_1801c3370:
                piVar3 = *(int **)(param_1 + 0x68);
                if (piVar3 == (int *)0x0) {
LAB_1801c3395:
                  FUN_1801a3ee0(param_1 + 0x58,*(int *)(param_1 + 100) + 1);
LAB_1801c33a3:
                  **(int **)(param_1 + 0x68) = **(int **)(param_1 + 0x68) + 1;
                  uVar8 = FUN_18000ddc0(*(undefined8 *)(param_1 + 0x58));
                  *(undefined8 *)
                   (*(longlong *)(param_1 + 0x68) + 8 + (longlong)*(int *)(param_1 + 0x60) * 8) =
                       uVar8;
                  *(int *)(param_1 + 0x60) = *(int *)(param_1 + 0x60) + 1;
                }
                else {
                  iVar2 = *(int *)(param_1 + 0x60);
                  if (*piVar3 <= iVar2) {
                    if (*piVar3 == *(int *)(param_1 + 100)) goto LAB_1801c3395;
                    goto LAB_1801c33a3;
                  }
                  uVar8 = *(undefined8 *)(piVar3 + (longlong)iVar2 * 2 + 2);
                  *(int *)(param_1 + 0x60) = iVar2 + 1;
                }
                uVar9 = FUN_18019dfe0(param_2,uVar8);
                if ((char)uVar9 == '\0') goto LAB_1801c3438;
                pcVar7 = (char *)*param_2;
              } while ((pcVar7 < (char *)param_2[1]) && (*pcVar7 == '2'));
              pbVar5 = (byte *)param_2[1];
              if (((byte *)*param_2 == pbVar5) &&
                 ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
                  (pbVar5 = (byte *)(ulonglong)*(uint *)(param_2 + 5),
                  *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
                *(undefined4 *)(param_2 + 4) = 0;
                *(undefined1 *)((longlong)param_2 + 0x24) = 1;
LAB_1801c340c:
                return CONCAT71((int7)((ulonglong)pbVar5 >> 8),1);
              }
            }
          }
        }
      }
      goto LAB_1801c31a0;
    }
    if (iVar2 == 2) {
      if (iVar10 == 0x12) goto LAB_1801c32ac;
      if (iVar10 != 0x10) goto LAB_1801c31fc;
      uVar9 = FUN_18000e950(1,0x12,param_2,param_1 + 0x30,uVar11);
      goto LAB_1801c32b8;
    }
    if (iVar2 == 3) {
      if (iVar10 != 0x1a) goto LAB_1801c31fc;
      goto LAB_1801c32dc;
    }
    if (iVar2 == 4) {
      if (iVar10 != 0x22) goto LAB_1801c31fc;
      goto LAB_1801c3326;
    }
    if ((iVar2 == 6) && (iVar10 == 0x32)) goto LAB_1801c3370;
LAB_1801c31fc:
    if (((int)uVar9 == 0) || (pbVar5 = (byte *)(uVar9 & 0xffffffffffffff07), (char)pbVar5 == '\x04')
       ) goto LAB_1801c340c;
    if ((*(byte *)(param_1 + 8) & 1) == 0) {
      uVar6 = FUN_180001be0();
    }
    else {
      uVar6 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
    }
    uVar9 = FUN_1801a2980(param_2,uVar9,uVar6);
    if ((char)uVar9 == '\0') {
LAB_1801c3438:
      return uVar9 & 0xffffffffffffff00;
    }
  } while( true );
}

