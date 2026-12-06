
ulonglong FUN_180576f40(longlong param_1,undefined8 *param_2)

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
  
code_r0x000180576f60:
  do {
    pbVar7 = (byte *)*param_2;
    uVar11 = 0;
    if (pbVar7 < (byte *)param_2[1]) {
      bVar1 = *pbVar7;
      uVar11 = (ulonglong)bVar1;
      if ((char)bVar1 < '\x01') goto code_r0x000180576f7e;
      pbVar7 = pbVar7 + 1;
      *(uint *)(param_2 + 4) = (uint)bVar1;
      *param_2 = pbVar7;
code_r0x000180576f99:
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
code_r0x000180577057:
                func_0x0001806f5760(param_1 + 0x18,*(int *)(param_1 + 0x24) + 1);
code_r0x000180577066:
                **(int **)(param_1 + 0x28) = **(int **)(param_1 + 0x28) + 1;
                uVar10 = func_0x000180579350();
                *(undefined8 *)
                 (*(longlong *)(param_1 + 0x28) + 8 + (longlong)*(int *)(param_1 + 0x20) * 8) =
                     uVar10;
                *(int *)(param_1 + 0x20) = *(int *)(param_1 + 0x20) + 1;
              }
              else {
                iVar2 = *(int *)(param_1 + 0x20);
                if (*piVar3 <= iVar2) {
                  if (*piVar3 == *(int *)(param_1 + 0x24)) goto code_r0x000180577057;
                  goto code_r0x000180577066;
                }
                uVar10 = *(undefined8 *)(piVar3 + (longlong)iVar2 * 2 + 2);
                *(int *)(param_1 + 0x20) = iVar2 + 1;
              }
              uVar6 = FUN_1806f7a80(param_2);
              pbVar7 = (byte *)FUN_1805743e0(uVar10,param_2);
              if (((char)pbVar7 == '\0') ||
                 (pbVar7 = (byte *)func_0x0001806f75a0(param_2,uVar6), (char)pbVar7 == '\0')) break;
              pcVar9 = (char *)*param_2;
              if (((char *)param_2[1] <= pcVar9) || (*pcVar9 != '\n')) goto code_r0x0001805770d1;
              *param_2 = pcVar9 + 1;
            } while( true );
          }
          goto code_r0x000180576ff9;
        }
        goto code_r0x000180576fbc;
      }
      if (iVar2 == 2) {
        if (iVar12 == 0x12) {
          piVar3 = (int *)(param_2 + 7);
          *piVar3 = *piVar3 + -1;
          if (-1 < *piVar3) {
            do {
              piVar3 = *(int **)(param_1 + 0x40);
              if (piVar3 == (int *)0x0) {
code_r0x000180577117:
                func_0x0001806f5760(param_1 + 0x30,*(int *)(param_1 + 0x3c) + 1);
code_r0x000180577126:
                **(int **)(param_1 + 0x40) = **(int **)(param_1 + 0x40) + 1;
                uVar10 = func_0x000180579430();
                *(undefined8 *)
                 (*(longlong *)(param_1 + 0x40) + 8 + (longlong)*(int *)(param_1 + 0x38) * 8) =
                     uVar10;
                *(int *)(param_1 + 0x38) = *(int *)(param_1 + 0x38) + 1;
              }
              else {
                iVar2 = *(int *)(param_1 + 0x38);
                if (*piVar3 <= iVar2) {
                  if (*piVar3 == *(int *)(param_1 + 0x3c)) goto code_r0x000180577117;
                  goto code_r0x000180577126;
                }
                uVar10 = *(undefined8 *)(piVar3 + (longlong)iVar2 * 2 + 2);
                *(int *)(param_1 + 0x38) = iVar2 + 1;
              }
              uVar6 = FUN_1806f7a80(param_2);
              pbVar7 = (byte *)FUN_180575740(uVar10,param_2);
              if (((char)pbVar7 == '\0') ||
                 (pbVar7 = (byte *)func_0x0001806f75a0(param_2,uVar6), (char)pbVar7 == '\0')) break;
              pcVar9 = (char *)*param_2;
              if (((char *)param_2[1] <= pcVar9) || (*pcVar9 != '\x12')) goto code_r0x00018057718a;
code_r0x0001805770e7:
              *param_2 = pcVar9 + 1;
            } while( true );
          }
          goto code_r0x000180576ff9;
        }
        goto code_r0x000180576fbc;
      }
      if (iVar2 == 3) {
        if (iVar12 == 0x1a) {
          piVar3 = (int *)(param_2 + 7);
          *piVar3 = *piVar3 + -1;
          if (-1 < *piVar3) goto code_r0x0001805771a6;
          goto code_r0x000180576ff9;
        }
        goto code_r0x000180576fbc;
      }
      if (iVar2 == 4) {
        if (iVar12 == 0x22) {
          piVar3 = (int *)(param_2 + 7);
          *piVar3 = *piVar3 + -1;
          if (-1 < *piVar3) goto code_r0x000180577260;
          goto code_r0x000180576ff9;
        }
        goto code_r0x000180576fbc;
      }
      if ((iVar2 != 0xf) || (iVar12 != 0x7a)) goto code_r0x000180576fbc;
      goto code_r0x000180577319;
    }
code_r0x000180576f7e:
    uVar5 = FUN_1806f7cc0(param_2,uVar11);
    uVar11 = (ulonglong)uVar5;
    *(uint *)(param_2 + 4) = uVar5;
    uVar5 = uVar5 - 1;
    pbVar7 = (byte *)(ulonglong)CONCAT31((int3)(uVar5 >> 8),uVar5 < 0x7f);
    if (uVar5 < 0x7f) goto code_r0x000180576f99;
code_r0x000180576fbc:
    if (((int)uVar11 == 0) ||
       (pbVar7 = (byte *)(uVar11 & 0xffffffffffffff07), (char)pbVar7 == '\x04'))
    goto code_r0x000180577372;
    if ((*(byte *)(param_1 + 8) & 1) == 0) {
      uVar8 = FUN_180571530();
    }
    else {
      uVar8 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
    }
    uVar11 = FUN_1806f41f0(param_2,uVar11,uVar8);
    if ((char)uVar11 == '\0') {
      return uVar11;
    }
  } while( true );
code_r0x0001805770d1:
  pcVar9 = (char *)*param_2;
  if ((pcVar9 < (char *)param_2[1]) && (*pcVar9 == '\x12')) goto code_r0x0001805770e7;
  goto code_r0x00018057738f;
code_r0x00018057718a:
  pcVar9 = (char *)*param_2;
  if ((pcVar9 < (char *)param_2[1]) && (*pcVar9 == '\x1a')) {
    do {
      *param_2 = pcVar9 + 1;
code_r0x0001805771a6:
      piVar3 = *(int **)(param_1 + 0x58);
      if (piVar3 == (int *)0x0) {
code_r0x0001805771cd:
        func_0x0001806f5760(param_1 + 0x48,*(int *)(param_1 + 0x54) + 1);
code_r0x0001805771dc:
        **(int **)(param_1 + 0x58) = **(int **)(param_1 + 0x58) + 1;
        uVar10 = func_0x000180579510();
        *(undefined8 *)(*(longlong *)(param_1 + 0x58) + 8 + (longlong)*(int *)(param_1 + 0x50) * 8)
             = uVar10;
        *(int *)(param_1 + 0x50) = *(int *)(param_1 + 0x50) + 1;
      }
      else {
        iVar2 = *(int *)(param_1 + 0x50);
        if (*piVar3 <= iVar2) {
          if (*piVar3 == *(int *)(param_1 + 0x54)) goto code_r0x0001805771cd;
          goto code_r0x0001805771dc;
        }
        uVar10 = *(undefined8 *)(piVar3 + (longlong)iVar2 * 2 + 2);
        *(int *)(param_1 + 0x50) = iVar2 + 1;
      }
      uVar6 = FUN_1806f7a80(param_2);
      pbVar7 = (byte *)FUN_180576040(uVar10,param_2);
      if (((char)pbVar7 == '\0') ||
         (pbVar7 = (byte *)func_0x0001806f75a0(param_2,uVar6), (char)pbVar7 == '\0'))
      goto code_r0x000180576ff9;
      pcVar9 = (char *)*param_2;
    } while ((pcVar9 < (char *)param_2[1]) && (*pcVar9 == '\x1a'));
    pcVar9 = (char *)*param_2;
    if ((pcVar9 < (char *)param_2[1]) && (*pcVar9 == '\"')) {
      do {
        *param_2 = pcVar9 + 1;
code_r0x000180577260:
        piVar3 = *(int **)(param_1 + 0x70);
        if (piVar3 == (int *)0x0) {
code_r0x000180577287:
          func_0x0001806f5760(param_1 + 0x60,*(int *)(param_1 + 0x6c) + 1);
code_r0x000180577296:
          **(int **)(param_1 + 0x70) = **(int **)(param_1 + 0x70) + 1;
          uVar10 = func_0x0001805795f0();
          *(undefined8 *)
           (*(longlong *)(param_1 + 0x70) + 8 + (longlong)*(int *)(param_1 + 0x68) * 8) = uVar10;
          *(int *)(param_1 + 0x68) = *(int *)(param_1 + 0x68) + 1;
        }
        else {
          iVar2 = *(int *)(param_1 + 0x68);
          if (*piVar3 <= iVar2) {
            if (*piVar3 == *(int *)(param_1 + 0x6c)) goto code_r0x000180577287;
            goto code_r0x000180577296;
          }
          uVar10 = *(undefined8 *)(piVar3 + (longlong)iVar2 * 2 + 2);
          *(int *)(param_1 + 0x68) = iVar2 + 1;
        }
        uVar6 = FUN_1806f7a80(param_2);
        pbVar7 = (byte *)FUN_180576640(uVar10,param_2);
        if (((char)pbVar7 == '\0') ||
           (pbVar7 = (byte *)func_0x0001806f75a0(param_2,uVar6), (char)pbVar7 == '\0'))
        goto code_r0x000180576ff9;
        pcVar9 = (char *)*param_2;
      } while ((pcVar9 < (char *)param_2[1]) && (*pcVar9 == '\"'));
      pcVar9 = (char *)*param_2;
      *(int *)(param_2 + 7) = *(int *)(param_2 + 7) + 1;
      if ((pcVar9 < (char *)param_2[1]) && (*pcVar9 == 'z')) {
        *param_2 = pcVar9 + 1;
code_r0x000180577319:
        lVar4 = lRam000000018085ce30;
        *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x10;
        if (*(longlong *)(param_1 + 0x78) == lVar4) {
          FUN_180571410(param_1 + 0x78);
        }
        pbVar7 = (byte *)FUN_1806ef7b0(param_2,*(undefined8 *)(param_1 + 0x78));
        if ((char)pbVar7 == '\0') {
code_r0x000180576ff9:
          return (ulonglong)pbVar7 & 0xffffffffffffff00;
        }
        pbVar7 = (byte *)param_2[1];
        if (((byte *)*param_2 == pbVar7) &&
           ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
            (pbVar7 = (byte *)(ulonglong)*(uint *)(param_2 + 5),
            *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
          *(undefined4 *)(param_2 + 4) = 0;
          *(undefined1 *)((longlong)param_2 + 0x24) = 1;
code_r0x000180577372:
          return CONCAT71((int7)((ulonglong)pbVar7 >> 8),1);
        }
      }
      goto code_r0x000180576f60;
    }
  }
code_r0x00018057738f:
  *(int *)(param_2 + 7) = *(int *)(param_2 + 7) + 1;
  goto code_r0x000180576f60;
}

