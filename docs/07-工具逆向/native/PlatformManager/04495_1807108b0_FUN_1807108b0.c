
ulonglong FUN_1807108b0(longlong param_1,undefined8 *param_2)

{
  byte bVar1;
  byte *pbVar2;
  int *piVar3;
  uint uVar4;
  char *pcVar5;
  undefined8 uVar6;
  ulonglong uVar7;
  int iVar8;
  ulonglong uVar9;
  
code_r0x0001807108e0:
  pbVar2 = (byte *)*param_2;
  uVar9 = 0;
  if (pbVar2 < (byte *)param_2[1]) {
    bVar1 = *pbVar2;
    uVar9 = (ulonglong)bVar1;
    if ((char)bVar1 < '\x01') goto code_r0x0001807108fe;
    *(uint *)(param_2 + 4) = (uint)bVar1;
    *param_2 = pbVar2 + 1;
code_r0x000180710924:
    iVar8 = (int)uVar9;
    uVar4 = (int)(uVar9 >> 3) - 1;
    pcVar5 = (char *)(ulonglong)uVar4;
    if (uVar4 < 10) {
      pcVar5 = (char *)(longlong)(int)uVar4;
      switch(uVar4) {
      case 0:
        if (iVar8 == 10) {
          *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
          if (*(longlong *)(param_1 + 0x18) == lRam000000018085ce30) {
            FUN_180571410(param_1 + 0x18);
          }
          pcVar5 = (char *)FUN_1806ef7b0(param_2,*(undefined8 *)(param_1 + 0x18));
          if ((char)pcVar5 == '\0') goto code_r0x000180710f0b;
          pcVar5 = (char *)*param_2;
          if ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == '\x12')) {
            pcVar5 = pcVar5 + 1;
            *param_2 = pcVar5;
code_r0x0001807109ae:
            piVar3 = (int *)(param_2 + 7);
            *piVar3 = *piVar3 + -1;
            if (*piVar3 < 0) goto code_r0x000180710f0b;
            while( true ) {
              uVar6 = FUN_1806c0590(param_1 + 0x20,0);
              FUN_1806f7a80(param_2);
              pcVar5 = (char *)FUN_180711ae0(uVar6,param_2);
              if (((char)pcVar5 == '\0') ||
                 (pcVar5 = (char *)func_0x0001806f75a0(param_2), (char)pcVar5 == '\0'))
              goto code_r0x000180710f0b;
              pcVar5 = (char *)*param_2;
              if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != '\x12')) break;
              *param_2 = pcVar5 + 1;
            }
            pcVar5 = (char *)*param_2;
            if ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == '\x1a')) {
              *param_2 = pcVar5 + 1;
              goto code_r0x000180710a4c;
            }
code_r0x000180710a2d:
            *(int *)(param_2 + 7) = *(int *)(param_2 + 7) + 1;
          }
          goto code_r0x0001807108e0;
        }
        break;
      case 1:
        if (iVar8 == 0x12) goto code_r0x0001807109ae;
        break;
      case 2:
        if (iVar8 == 0x1a) {
          piVar3 = (int *)(param_2 + 7);
          *piVar3 = *piVar3 + -1;
          if (*piVar3 < 0) goto code_r0x000180710f0b;
code_r0x000180710a4c:
          while( true ) {
            uVar6 = FUN_1806c0390(param_1 + 0x50,0);
            FUN_1806f7a80(param_2);
            pcVar5 = (char *)FUN_1807108b0(uVar6,param_2);
            if (((char)pcVar5 == '\0') ||
               (pcVar5 = (char *)func_0x0001806f75a0(param_2), (char)pcVar5 == '\0'))
            goto code_r0x000180710f0b;
            pcVar5 = (char *)*param_2;
            if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != '\x1a')) break;
            *param_2 = pcVar5 + 1;
          }
          pcVar5 = (char *)*param_2;
          if ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == '\"')) {
            *param_2 = pcVar5 + 1;
            goto code_r0x000180710ad3;
          }
          goto code_r0x000180710a2d;
        }
        break;
      case 3:
        if (iVar8 == 0x22) {
          piVar3 = (int *)(param_2 + 7);
          *piVar3 = *piVar3 + -1;
          if (*piVar3 < 0) goto code_r0x000180710f0b;
code_r0x000180710ad3:
          while( true ) {
            uVar6 = FUN_1806c0510(param_1 + 0x68,0);
            FUN_1806f7a80(param_2);
            pcVar5 = (char *)FUN_1807110e0(uVar6,param_2);
            if (((char)pcVar5 == '\0') ||
               (pcVar5 = (char *)func_0x0001806f75a0(param_2), (char)pcVar5 == '\0'))
            goto code_r0x000180710f0b;
            pcVar5 = (char *)*param_2;
            if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != '\"')) break;
            *param_2 = pcVar5 + 1;
          }
          pcVar5 = (char *)*param_2;
          if ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == '*')) {
            *param_2 = pcVar5 + 1;
            goto code_r0x000180710b67;
          }
          goto code_r0x000180710a2d;
        }
        break;
      case 4:
        if (iVar8 == 0x2a) {
          piVar3 = (int *)(param_2 + 7);
          *piVar3 = *piVar3 + -1;
          if (*piVar3 < 0) goto code_r0x000180710f0b;
code_r0x000180710b67:
          while( true ) {
            uVar6 = FUN_1806c0410(param_1 + 0x80,0);
            FUN_1806f7a80(param_2);
            pcVar5 = (char *)FUN_180710f50(uVar6,param_2);
            if (((char)pcVar5 == '\0') ||
               (pcVar5 = (char *)func_0x0001806f75a0(param_2), (char)pcVar5 == '\0'))
            goto code_r0x000180710f0b;
            pcVar5 = (char *)*param_2;
            if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != '*')) break;
            *param_2 = pcVar5 + 1;
          }
          pcVar5 = (char *)*param_2;
          if ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == '2')) {
            *param_2 = pcVar5 + 1;
            goto code_r0x000180710bf7;
          }
          goto code_r0x000180710a2d;
        }
        break;
      case 5:
        if (iVar8 == 0x32) {
          piVar3 = (int *)(param_2 + 7);
          *piVar3 = *piVar3 + -1;
          if (*piVar3 < 0) goto code_r0x000180710f0b;
code_r0x000180710bf7:
          while( true ) {
            uVar6 = FUN_1806c0590(param_1 + 0x38,0);
            FUN_1806f7a80(param_2);
            pcVar5 = (char *)FUN_180711ae0(uVar6,param_2);
            if (((char)pcVar5 == '\0') ||
               (pcVar5 = (char *)func_0x0001806f75a0(param_2), (char)pcVar5 == '\0'))
            goto code_r0x000180710f0b;
            pcVar5 = (char *)*param_2;
            if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != '2')) break;
            *param_2 = pcVar5 + 1;
          }
          pcVar5 = (char *)*param_2;
          *(int *)(param_2 + 7) = *(int *)(param_2 + 7) + 1;
          if ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == ':')) {
            *param_2 = pcVar5 + 1;
code_r0x000180710c8f:
            uVar6 = FUN_1806e3ca0(param_1);
            pcVar5 = (char *)FUN_1807064a0(param_2,uVar6);
            if ((char)pcVar5 == '\0') goto code_r0x000180710f0b;
            pcVar5 = (char *)*param_2;
            if ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == 'B')) {
              pcVar5 = pcVar5 + 1;
              *param_2 = pcVar5;
code_r0x000180710cdf:
              piVar3 = (int *)(param_2 + 7);
              *piVar3 = *piVar3 + -1;
              if (*piVar3 < 0) goto code_r0x000180710f0b;
              while( true ) {
                uVar6 = FUN_1806c0610(param_1 + 0x98,0);
                FUN_1806f7a80(param_2);
                pcVar5 = (char *)FUN_1807141b0(uVar6,param_2);
                if (((char)pcVar5 == '\0') ||
                   (pcVar5 = (char *)func_0x0001806f75a0(param_2), (char)pcVar5 == '\0'))
                goto code_r0x000180710f0b;
                pcVar5 = (char *)*param_2;
                if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != 'B')) break;
                *param_2 = pcVar5 + 1;
              }
              pcVar5 = (char *)*param_2;
              if ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == 'J')) {
                *param_2 = pcVar5 + 1;
                goto code_r0x000180710d77;
              }
              goto code_r0x000180710a2d;
            }
          }
          goto code_r0x0001807108e0;
        }
        break;
      case 6:
        if (iVar8 == 0x3a) goto code_r0x000180710c8f;
        break;
      case 7:
        if (iVar8 == 0x42) goto code_r0x000180710cdf;
        break;
      case 8:
        if (iVar8 == 0x4a) {
          piVar3 = (int *)(param_2 + 7);
          *piVar3 = *piVar3 + -1;
          if (*piVar3 < 0) goto code_r0x000180710f0b;
code_r0x000180710d77:
          while( true ) {
            uVar6 = FUN_1806c0490(param_1 + 0xb8,0);
            FUN_1806f7a80(param_2);
            pcVar5 = (char *)FUN_180710f50(uVar6,param_2);
            if (((char)pcVar5 == '\0') ||
               (pcVar5 = (char *)func_0x0001806f75a0(param_2), (char)pcVar5 == '\0'))
            goto code_r0x000180710f0b;
            pcVar5 = (char *)*param_2;
            if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != 'J')) break;
            *param_2 = pcVar5 + 1;
          }
          pcVar5 = (char *)*param_2;
          *(int *)(param_2 + 7) = *(int *)(param_2 + 7) + 1;
          if ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == 'R')) {
            *param_2 = pcVar5 + 1;
code_r0x000180710e0f:
            do {
              piVar3 = *(int **)(param_1 + 0xe0);
              if (piVar3 == (int *)0x0) {
code_r0x000180710e3b:
                func_0x0001806f5760((undefined8 *)(param_1 + 0xd0),*(int *)(param_1 + 0xdc) + 1);
code_r0x000180710e48:
                **(int **)(param_1 + 0xe0) = **(int **)(param_1 + 0xe0) + 1;
                uVar6 = FUN_180578400(*(undefined8 *)(param_1 + 0xd0));
                *(undefined8 *)
                 (*(longlong *)(param_1 + 0xe0) + 8 + (longlong)*(int *)(param_1 + 0xd8) * 8) =
                     uVar6;
                *(int *)(param_1 + 0xd8) = *(int *)(param_1 + 0xd8) + 1;
              }
              else {
                iVar8 = *(int *)(param_1 + 0xd8);
                if (*piVar3 <= iVar8) {
                  if (*piVar3 == *(int *)(param_1 + 0xdc)) goto code_r0x000180710e3b;
                  goto code_r0x000180710e48;
                }
                uVar6 = *(undefined8 *)(piVar3 + (longlong)iVar8 * 2 + 2);
                *(int *)(param_1 + 0xd8) = iVar8 + 1;
              }
              pcVar5 = (char *)FUN_1806ef7b0(param_2,uVar6);
              if ((char)pcVar5 == '\0') goto code_r0x000180710f0b;
              pcVar5 = (char *)*param_2;
              if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != 'R')) goto code_r0x000180710e92;
              *param_2 = pcVar5 + 1;
            } while( true );
          }
          goto code_r0x0001807108e0;
        }
        break;
      case 9:
        if (iVar8 == 0x52) goto code_r0x000180710e0f;
      }
    }
  }
  else {
code_r0x0001807108fe:
    uVar4 = FUN_1806f7cc0(param_2,uVar9);
    uVar9 = (ulonglong)uVar4;
    *(uint *)(param_2 + 4) = uVar4;
    uVar4 = uVar4 - 1;
    pcVar5 = (char *)(ulonglong)CONCAT31((int3)(uVar4 >> 8),uVar4 < 0x7f);
    if (uVar4 < 0x7f) goto code_r0x000180710924;
  }
  if (((int)uVar9 == 0) || (pcVar5 = (char *)(uVar9 & 0xffffffffffffff07), (char)pcVar5 == '\x04'))
  goto code_r0x000180710ec3;
  if ((*(byte *)(param_1 + 8) & 1) == 0) {
    uVar7 = FUN_180571530();
  }
  else {
    uVar7 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
  }
  pcVar5 = (char *)FUN_1806f41f0(param_2,uVar9,uVar7);
  if ((char)pcVar5 == '\0') {
code_r0x000180710f0b:
    return (ulonglong)pcVar5 & 0xffffffffffffff00;
  }
  goto code_r0x0001807108e0;
code_r0x000180710e92:
  pcVar5 = (char *)param_2[1];
  if (((char *)*param_2 == pcVar5) &&
     ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
      (pcVar5 = (char *)(ulonglong)*(uint *)(param_2 + 5),
      *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
    *(undefined4 *)(param_2 + 4) = 0;
    *(undefined1 *)((longlong)param_2 + 0x24) = 1;
code_r0x000180710ec3:
    return CONCAT71((int7)((ulonglong)pcVar5 >> 8),1);
  }
  goto code_r0x0001807108e0;
}

