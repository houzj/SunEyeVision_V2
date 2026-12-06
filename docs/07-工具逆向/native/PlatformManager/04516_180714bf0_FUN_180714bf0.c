
ulonglong FUN_180714bf0(longlong param_1,undefined8 *param_2)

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
code_r0x000180714c10:
  do {
    pbVar5 = (byte *)*param_2;
    uVar9 = 0;
    if ((byte *)param_2[1] <= pbVar5) {
code_r0x000180714c2e:
      uVar4 = FUN_1806f7cc0(param_2,uVar9);
      uVar9 = (ulonglong)uVar4;
      *(uint *)(param_2 + 4) = uVar4;
      uVar4 = uVar4 - 1;
      pbVar5 = (byte *)(ulonglong)CONCAT31((int3)(uVar4 >> 8),uVar4 < 0x7f);
      if (uVar4 < 0x7f) goto code_r0x000180714c49;
      goto code_r0x000180714c6c;
    }
    bVar1 = *pbVar5;
    uVar9 = (ulonglong)bVar1;
    if ((char)bVar1 < '\x01') goto code_r0x000180714c2e;
    pbVar5 = pbVar5 + 1;
    *(uint *)(param_2 + 4) = (uint)bVar1;
    *param_2 = pbVar5;
code_r0x000180714c49:
    iVar10 = (int)uVar9;
    iVar2 = (int)(uVar9 >> 3);
    if (iVar2 == 1) {
      if (iVar10 == 10) {
        uVar9 = FUN_180706770(param_2,param_1 + 0x18);
      }
      else {
        if (iVar10 != 8) goto code_r0x000180714c6c;
        uVar9 = FUN_180706860(1,10,param_2,param_1 + 0x18,uVar11);
      }
      if ((char)uVar9 == '\0') goto code_r0x000180714ea8;
      pcVar7 = (char *)*param_2;
      if ((pcVar7 < (char *)param_2[1]) && (*pcVar7 == '\x12')) {
        *param_2 = pcVar7 + 1;
code_r0x000180714d1c:
        uVar9 = FUN_180706770(param_2,param_1 + 0x30);
code_r0x000180714d28:
        if ((char)uVar9 == '\0') goto code_r0x000180714ea8;
        pcVar7 = (char *)*param_2;
        if ((pcVar7 < (char *)param_2[1]) && (*pcVar7 == '\x1a')) {
          *param_2 = pcVar7 + 1;
code_r0x000180714d4c:
          *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 4;
          if (*(longlong *)(param_1 + 0x48) == lRam000000018085ce30) {
            FUN_180571410(param_1 + 0x48);
          }
          uVar9 = FUN_1806ef7b0(param_2,*(undefined8 *)(param_1 + 0x48));
          if ((char)uVar9 == '\0') goto code_r0x000180714ea8;
          pcVar7 = (char *)*param_2;
          if ((pcVar7 < (char *)param_2[1]) && (*pcVar7 == '\"')) {
            *param_2 = pcVar7 + 1;
code_r0x000180714d96:
            *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 8;
            if (*(longlong *)(param_1 + 0x50) == lRam000000018085ce30) {
              FUN_180571410(param_1 + 0x50);
            }
            uVar9 = FUN_1806ef7b0(param_2,*(undefined8 *)(param_1 + 0x50));
            if ((char)uVar9 == '\0') goto code_r0x000180714ea8;
            pcVar7 = (char *)*param_2;
            if ((pcVar7 < (char *)param_2[1]) && (*pcVar7 == '2')) {
              do {
                *param_2 = pcVar7 + 1;
code_r0x000180714de0:
                piVar3 = *(int **)(param_1 + 0x68);
                if (piVar3 == (int *)0x0) {
code_r0x000180714e05:
                  func_0x0001806f5760(param_1 + 0x58,*(int *)(param_1 + 100) + 1);
code_r0x000180714e13:
                  **(int **)(param_1 + 0x68) = **(int **)(param_1 + 0x68) + 1;
                  uVar8 = FUN_180578400(*(undefined8 *)(param_1 + 0x58));
                  *(undefined8 *)
                   (*(longlong *)(param_1 + 0x68) + 8 + (longlong)*(int *)(param_1 + 0x60) * 8) =
                       uVar8;
                  *(int *)(param_1 + 0x60) = *(int *)(param_1 + 0x60) + 1;
                }
                else {
                  iVar2 = *(int *)(param_1 + 0x60);
                  if (*piVar3 <= iVar2) {
                    if (*piVar3 == *(int *)(param_1 + 100)) goto code_r0x000180714e05;
                    goto code_r0x000180714e13;
                  }
                  uVar8 = *(undefined8 *)(piVar3 + (longlong)iVar2 * 2 + 2);
                  *(int *)(param_1 + 0x60) = iVar2 + 1;
                }
                uVar9 = FUN_1806ef7b0(param_2,uVar8);
                if ((char)uVar9 == '\0') goto code_r0x000180714ea8;
                pcVar7 = (char *)*param_2;
              } while ((pcVar7 < (char *)param_2[1]) && (*pcVar7 == '2'));
              pbVar5 = (byte *)param_2[1];
              if (((byte *)*param_2 == pbVar5) &&
                 ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
                  (pbVar5 = (byte *)(ulonglong)*(uint *)(param_2 + 5),
                  *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
                *(undefined4 *)(param_2 + 4) = 0;
                *(undefined1 *)((longlong)param_2 + 0x24) = 1;
code_r0x000180714e7c:
                return CONCAT71((int7)((ulonglong)pbVar5 >> 8),1);
              }
            }
          }
        }
      }
      goto code_r0x000180714c10;
    }
    if (iVar2 == 2) {
      if (iVar10 == 0x12) goto code_r0x000180714d1c;
      if (iVar10 != 0x10) goto code_r0x000180714c6c;
      uVar9 = FUN_180706860(1,0x12,param_2,param_1 + 0x30,uVar11);
      goto code_r0x000180714d28;
    }
    if (iVar2 == 3) {
      if (iVar10 != 0x1a) goto code_r0x000180714c6c;
      goto code_r0x000180714d4c;
    }
    if (iVar2 == 4) {
      if (iVar10 != 0x22) goto code_r0x000180714c6c;
      goto code_r0x000180714d96;
    }
    if ((iVar2 == 6) && (iVar10 == 0x32)) goto code_r0x000180714de0;
code_r0x000180714c6c:
    if (((int)uVar9 == 0) || (pbVar5 = (byte *)(uVar9 & 0xffffffffffffff07), (char)pbVar5 == '\x04')
       ) goto code_r0x000180714e7c;
    if ((*(byte *)(param_1 + 8) & 1) == 0) {
      uVar6 = FUN_180571530();
    }
    else {
      uVar6 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
    }
    uVar9 = FUN_1806f41f0(param_2,uVar9,uVar6);
    if ((char)uVar9 == '\0') {
code_r0x000180714ea8:
      return uVar9 & 0xffffffffffffff00;
    }
  } while( true );
}

