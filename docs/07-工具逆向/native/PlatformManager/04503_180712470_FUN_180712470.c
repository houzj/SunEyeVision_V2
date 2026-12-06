
ulonglong FUN_180712470(longlong param_1,undefined8 *param_2)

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
  undefined4 uVar10;
  
  uVar10 = 0;
code_r0x000180712495:
  pbVar2 = (byte *)*param_2;
  uVar9 = 0;
  if ((byte *)param_2[1] <= pbVar2) {
code_r0x0001807124b3:
    uVar4 = FUN_1806f7cc0(param_2,uVar9);
    uVar9 = (ulonglong)uVar4;
    *(uint *)(param_2 + 4) = uVar4;
    uVar4 = uVar4 - 1;
    pcVar5 = (char *)(ulonglong)CONCAT31((int3)(uVar4 >> 8),uVar4 < 0x7f);
    if (uVar4 < 0x7f) goto code_r0x0001807124d2;
    goto code_r0x000180712a2f;
  }
  bVar1 = *pbVar2;
  uVar9 = (ulonglong)bVar1;
  if ((char)bVar1 < '\x01') goto code_r0x0001807124b3;
  *(uint *)(param_2 + 4) = (uint)bVar1;
  *param_2 = pbVar2 + 1;
code_r0x0001807124d2:
  iVar8 = (int)uVar9;
  uVar4 = (int)(uVar9 >> 3) - 1;
  pcVar5 = (char *)(ulonglong)uVar4;
  if (0xb < uVar4) goto code_r0x000180712a2f;
  pcVar5 = (char *)(longlong)(int)uVar4;
  switch(uVar4) {
  case 0:
    if (iVar8 == 10) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
      if (*(longlong *)(param_1 + 0x18) == lRam000000018085ce30) {
        FUN_180571410(param_1 + 0x18);
      }
      pcVar5 = (char *)FUN_1806ef7b0(param_2,*(undefined8 *)(param_1 + 0x18));
      if ((char)pcVar5 == '\0') goto code_r0x000180712a69;
      pcVar5 = (char *)*param_2;
      if ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == '\x12')) {
        *param_2 = pcVar5 + 1;
code_r0x000180712550:
        *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
        if (*(longlong *)(param_1 + 0x20) == lRam000000018085ce30) {
          FUN_180571410(param_1 + 0x20);
        }
        pcVar5 = (char *)FUN_1806ef7b0(param_2,*(undefined8 *)(param_1 + 0x20));
        if ((char)pcVar5 == '\0') goto code_r0x000180712a69;
        pcVar5 = (char *)*param_2;
        if ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == '\x1a')) {
          *param_2 = pcVar5 + 1;
code_r0x0001807125a6:
          do {
            piVar3 = *(int **)(param_1 + 0x38);
            if (piVar3 == (int *)0x0) {
code_r0x0001807125cd:
              func_0x0001806f5760(param_1 + 0x28,*(int *)(param_1 + 0x34) + 1);
code_r0x0001807125dc:
              **(int **)(param_1 + 0x38) = **(int **)(param_1 + 0x38) + 1;
              uVar6 = FUN_180578400(*(undefined8 *)(param_1 + 0x28));
              *(undefined8 *)
               (*(longlong *)(param_1 + 0x38) + 8 + (longlong)*(int *)(param_1 + 0x30) * 8) = uVar6;
              *(int *)(param_1 + 0x30) = *(int *)(param_1 + 0x30) + 1;
            }
            else {
              iVar8 = *(int *)(param_1 + 0x30);
              if (*piVar3 <= iVar8) {
                if (*piVar3 == *(int *)(param_1 + 0x34)) goto code_r0x0001807125cd;
                goto code_r0x0001807125dc;
              }
              uVar6 = *(undefined8 *)(piVar3 + (longlong)iVar8 * 2 + 2);
              *(int *)(param_1 + 0x30) = iVar8 + 1;
            }
            pcVar5 = (char *)FUN_1806ef7b0(param_2,uVar6);
            if ((char)pcVar5 == '\0') goto code_r0x000180712a69;
            pcVar5 = (char *)*param_2;
            if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != '\x1a')) goto code_r0x00018071262b;
            *param_2 = pcVar5 + 1;
          } while( true );
        }
      }
      goto code_r0x000180712495;
    }
    break;
  case 1:
    if (iVar8 == 0x12) goto code_r0x000180712550;
    break;
  case 2:
    if (iVar8 == 0x1a) goto code_r0x0001807125a6;
    break;
  case 3:
    if (iVar8 != 0x22) break;
    goto code_r0x000180712652;
  case 4:
    if (iVar8 != 0x2a) break;
    piVar3 = (int *)(param_2 + 7);
    *piVar3 = *piVar3 + -1;
    if (*piVar3 < 0) goto code_r0x000180712a69;
    goto code_r0x0001807126e3;
  case 5:
    if (iVar8 != 0x32) break;
    piVar3 = (int *)(param_2 + 7);
    *piVar3 = *piVar3 + -1;
    if (*piVar3 < 0) goto code_r0x000180712a69;
    goto code_r0x000180712760;
  case 6:
    if (iVar8 != 0x3a) break;
    piVar3 = (int *)(param_2 + 7);
    *piVar3 = *piVar3 + -1;
    if (*piVar3 < 0) goto code_r0x000180712a69;
    goto code_r0x0001807127f0;
  case 7:
    if (iVar8 != 0x42) break;
    goto code_r0x000180712870;
  case 8:
    if (iVar8 != 0x4a) break;
    goto code_r0x0001807128b2;
  case 9:
    if (iVar8 == 0x50) goto code_r0x0001807128e9;
    if (iVar8 == 0x52) {
      pcVar5 = (char *)FUN_180706770(param_2,param_1 + 0x40);
      goto code_r0x0001807128fd;
    }
    break;
  case 10:
    if (iVar8 == 0x58) goto code_r0x00018071292f;
    if (iVar8 == 0x5a) {
      pcVar5 = (char *)FUN_180706770(param_2,param_1 + 0x50);
      goto code_r0x000180712943;
    }
    break;
  case 0xb:
    if (iVar8 != 0x62) break;
    goto code_r0x0001807129bb;
  }
code_r0x000180712a2f:
  if (((int)uVar9 == 0) || (pcVar5 = (char *)(uVar9 & 0xffffffffffffff07), (char)pcVar5 == '\x04'))
  goto code_r0x000180712a1c;
  if ((*(byte *)(param_1 + 8) & 1) == 0) {
    uVar7 = FUN_180571530();
  }
  else {
    uVar7 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
  }
  pcVar5 = (char *)FUN_1806f41f0(param_2,uVar9,uVar7);
  if ((char)pcVar5 == '\0') goto code_r0x000180712a69;
  goto code_r0x000180712495;
code_r0x00018071262b:
  pcVar5 = (char *)*param_2;
  if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != '\"')) goto code_r0x000180712495;
  pcVar5 = pcVar5 + 1;
  *param_2 = pcVar5;
code_r0x000180712652:
  piVar3 = (int *)(param_2 + 7);
  *piVar3 = *piVar3 + -1;
  if (-1 < *piVar3) {
    while( true ) {
      uVar6 = FUN_1806c0390(param_1 + 0x60,0);
      FUN_1806f7a80(param_2);
      pcVar5 = (char *)FUN_1807108b0(uVar6,param_2);
      if (((char)pcVar5 == '\0') ||
         (pcVar5 = (char *)func_0x0001806f75a0(param_2), (char)pcVar5 == '\0'))
      goto code_r0x000180712a69;
      pcVar5 = (char *)*param_2;
      if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != '\"')) break;
      *param_2 = pcVar5 + 1;
    }
    pcVar5 = (char *)*param_2;
    if ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == '*')) {
      *param_2 = pcVar5 + 1;
code_r0x0001807126e3:
      while( true ) {
        uVar6 = FUN_1806c0510(param_1 + 0x78,0);
        FUN_1806f7a80(param_2);
        pcVar5 = (char *)FUN_1807110e0(uVar6,param_2);
        if (((char)pcVar5 == '\0') ||
           (pcVar5 = (char *)func_0x0001806f75a0(param_2), (char)pcVar5 == '\0'))
        goto code_r0x000180712a69;
        pcVar5 = (char *)*param_2;
        if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != '*')) break;
        *param_2 = pcVar5 + 1;
      }
      pcVar5 = (char *)*param_2;
      if ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == '2')) {
        *param_2 = pcVar5 + 1;
code_r0x000180712760:
        while( true ) {
          uVar6 = FUN_1806c0690(param_1 + 0x90,0);
          FUN_1806f7a80(param_2);
          pcVar5 = (char *)FUN_180714540(uVar6,param_2);
          if (((char)pcVar5 == '\0') ||
             (pcVar5 = (char *)func_0x0001806f75a0(param_2), (char)pcVar5 == '\0'))
          goto code_r0x000180712a69;
          pcVar5 = (char *)*param_2;
          if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != '2')) break;
          *param_2 = pcVar5 + 1;
        }
        pcVar5 = (char *)*param_2;
        if ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == ':')) {
          *param_2 = pcVar5 + 1;
code_r0x0001807127f0:
          while( true ) {
            uVar6 = FUN_1806c0590(param_1 + 0xa8,0);
            FUN_1806f7a80(param_2);
            pcVar5 = (char *)FUN_180711ae0(uVar6,param_2);
            if (((char)pcVar5 == '\0') ||
               (pcVar5 = (char *)func_0x0001806f75a0(param_2), (char)pcVar5 == '\0'))
            goto code_r0x000180712a69;
            pcVar5 = (char *)*param_2;
            if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != ':')) break;
            *param_2 = pcVar5 + 1;
          }
          pcVar5 = (char *)*param_2;
          *(int *)(param_2 + 7) = *(int *)(param_2 + 7) + 1;
          if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != 'B')) goto code_r0x000180712495;
          *param_2 = pcVar5 + 1;
code_r0x000180712870:
          FUN_1806e3df0(param_1);
          pcVar5 = (char *)FUN_180706410(param_2);
          if ((char)pcVar5 != '\0') {
            pcVar5 = (char *)*param_2;
            if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != 'J')) goto code_r0x000180712495;
            *param_2 = pcVar5 + 1;
code_r0x0001807128b2:
            FUN_1806e3f40(param_1);
            pcVar5 = (char *)FUN_1807066e0(param_2);
            if ((char)pcVar5 != '\0') {
              pcVar5 = (char *)*param_2;
              if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != 'P')) goto code_r0x000180712495;
              do {
                *param_2 = pcVar5 + 1;
code_r0x0001807128e9:
                pcVar5 = (char *)FUN_180706860(1,0x50,param_2,param_1 + 0x40,uVar10);
code_r0x0001807128fd:
                if ((char)pcVar5 == '\0') goto code_r0x000180712a69;
                pcVar5 = (char *)*param_2;
              } while ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == 'P'));
              pcVar5 = (char *)*param_2;
              if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != 'X')) goto code_r0x000180712495;
              do {
                *param_2 = pcVar5 + 1;
code_r0x00018071292f:
                pcVar5 = (char *)FUN_180706860(1,0x58,param_2,param_1 + 0x50,uVar10);
code_r0x000180712943:
                if ((char)pcVar5 == '\0') goto code_r0x000180712a69;
                pcVar5 = (char *)*param_2;
              } while ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == 'X'));
              pcVar5 = (char *)*param_2;
              if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != 'b')) goto code_r0x000180712495;
              *param_2 = pcVar5 + 1;
code_r0x0001807129bb:
              *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x800;
              if (*(longlong *)(param_1 + 0xd0) == lRam000000018085ce30) {
                FUN_180571410(param_1 + 0xd0);
              }
              pcVar5 = (char *)FUN_1806ef7b0(param_2);
              if ((char)pcVar5 != '\0') {
                pcVar5 = (char *)param_2[1];
                if (((char *)*param_2 == pcVar5) &&
                   ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
                    (pcVar5 = (char *)(ulonglong)*(uint *)(param_2 + 5),
                    *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
                  *(undefined4 *)(param_2 + 4) = 0;
                  *(undefined1 *)((longlong)param_2 + 0x24) = 1;
code_r0x000180712a1c:
                  return CONCAT71((int7)((ulonglong)pcVar5 >> 8),1);
                }
                goto code_r0x000180712495;
              }
            }
          }
          goto code_r0x000180712a69;
        }
      }
    }
    *(int *)(param_2 + 7) = *(int *)(param_2 + 7) + 1;
    goto code_r0x000180712495;
  }
code_r0x000180712a69:
  return (ulonglong)pcVar5 & 0xffffffffffffff00;
}

