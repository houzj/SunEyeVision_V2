
ulonglong FUN_1801c0a00(longlong param_1,undefined8 *param_2)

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
LAB_1801c0a25:
  pbVar2 = (byte *)*param_2;
  uVar9 = 0;
  if ((byte *)param_2[1] <= pbVar2) {
LAB_1801c0a43:
    uVar4 = FUN_1801a6440(param_2,uVar9);
    uVar9 = (ulonglong)uVar4;
    *(uint *)(param_2 + 4) = uVar4;
    uVar4 = uVar4 - 1;
    pcVar5 = (char *)(ulonglong)CONCAT31((int3)(uVar4 >> 8),uVar4 < 0x7f);
    if (uVar4 < 0x7f) goto LAB_1801c0a62;
    goto LAB_1801c0fbf;
  }
  bVar1 = *pbVar2;
  uVar9 = (ulonglong)bVar1;
  if ((char)bVar1 < '\x01') goto LAB_1801c0a43;
  *(uint *)(param_2 + 4) = (uint)bVar1;
  *param_2 = pbVar2 + 1;
LAB_1801c0a62:
  iVar8 = (int)uVar9;
  uVar4 = (int)(uVar9 >> 3) - 1;
  pcVar5 = (char *)(ulonglong)uVar4;
  if (0xb < uVar4) goto LAB_1801c0fbf;
  pcVar5 = (char *)(longlong)(int)uVar4;
  switch(uVar4) {
  case 0:
    if (iVar8 == 10) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
      if (*(longlong *)(param_1 + 0x18) == DAT_1802b15e8) {
        FUN_180001ac0(param_1 + 0x18);
      }
      pcVar5 = (char *)FUN_18019dfe0(param_2,*(undefined8 *)(param_1 + 0x18));
      if ((char)pcVar5 == '\0') goto LAB_1801c0ff9;
      pcVar5 = (char *)*param_2;
      if ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == '\x12')) {
        *param_2 = pcVar5 + 1;
LAB_1801c0ae0:
        *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
        if (*(longlong *)(param_1 + 0x20) == DAT_1802b15e8) {
          FUN_180001ac0(param_1 + 0x20);
        }
        pcVar5 = (char *)FUN_18019dfe0(param_2,*(undefined8 *)(param_1 + 0x20));
        if ((char)pcVar5 == '\0') goto LAB_1801c0ff9;
        pcVar5 = (char *)*param_2;
        if ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == '\x1a')) {
          *param_2 = pcVar5 + 1;
LAB_1801c0b36:
          do {
            piVar3 = *(int **)(param_1 + 0x38);
            if (piVar3 == (int *)0x0) {
LAB_1801c0b5d:
              FUN_1801a3ee0(param_1 + 0x28,*(int *)(param_1 + 0x34) + 1);
LAB_1801c0b6c:
              **(int **)(param_1 + 0x38) = **(int **)(param_1 + 0x38) + 1;
              uVar6 = FUN_18000ddc0(*(undefined8 *)(param_1 + 0x28));
              *(undefined8 *)
               (*(longlong *)(param_1 + 0x38) + 8 + (longlong)*(int *)(param_1 + 0x30) * 8) = uVar6;
              *(int *)(param_1 + 0x30) = *(int *)(param_1 + 0x30) + 1;
            }
            else {
              iVar8 = *(int *)(param_1 + 0x30);
              if (*piVar3 <= iVar8) {
                if (*piVar3 == *(int *)(param_1 + 0x34)) goto LAB_1801c0b5d;
                goto LAB_1801c0b6c;
              }
              uVar6 = *(undefined8 *)(piVar3 + (longlong)iVar8 * 2 + 2);
              *(int *)(param_1 + 0x30) = iVar8 + 1;
            }
            pcVar5 = (char *)FUN_18019dfe0(param_2,uVar6);
            if ((char)pcVar5 == '\0') goto LAB_1801c0ff9;
            pcVar5 = (char *)*param_2;
            if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != '\x1a')) goto LAB_1801c0bbb;
            *param_2 = pcVar5 + 1;
          } while( true );
        }
      }
      goto LAB_1801c0a25;
    }
    break;
  case 1:
    if (iVar8 == 0x12) goto LAB_1801c0ae0;
    break;
  case 2:
    if (iVar8 == 0x1a) goto LAB_1801c0b36;
    break;
  case 3:
    if (iVar8 != 0x22) break;
    goto LAB_1801c0be2;
  case 4:
    if (iVar8 != 0x2a) break;
    piVar3 = (int *)(param_2 + 7);
    *piVar3 = *piVar3 + -1;
    if (*piVar3 < 0) goto LAB_1801c0ff9;
    goto LAB_1801c0c73;
  case 5:
    if (iVar8 != 0x32) break;
    piVar3 = (int *)(param_2 + 7);
    *piVar3 = *piVar3 + -1;
    if (*piVar3 < 0) goto LAB_1801c0ff9;
    goto LAB_1801c0cf0;
  case 6:
    if (iVar8 != 0x3a) break;
    piVar3 = (int *)(param_2 + 7);
    *piVar3 = *piVar3 + -1;
    if (*piVar3 < 0) goto LAB_1801c0ff9;
    goto LAB_1801c0d80;
  case 7:
    if (iVar8 != 0x42) break;
    goto LAB_1801c0e00;
  case 8:
    if (iVar8 != 0x4a) break;
    goto LAB_1801c0e42;
  case 9:
    if (iVar8 == 0x50) goto LAB_1801c0e79;
    if (iVar8 == 0x52) {
      pcVar5 = (char *)FUN_18000f160(param_2,param_1 + 0x40);
      goto LAB_1801c0e8d;
    }
    break;
  case 10:
    if (iVar8 == 0x58) goto LAB_1801c0ebf;
    if (iVar8 == 0x5a) {
      pcVar5 = (char *)FUN_18000f160(param_2,param_1 + 0x50);
      goto LAB_1801c0ed3;
    }
    break;
  case 0xb:
    if (iVar8 != 0x62) break;
    goto LAB_1801c0f4b;
  }
LAB_1801c0fbf:
  if (((int)uVar9 == 0) || (pcVar5 = (char *)(uVar9 & 0xffffffffffffff07), (char)pcVar5 == '\x04'))
  goto LAB_1801c0fac;
  if ((*(byte *)(param_1 + 8) & 1) == 0) {
    uVar7 = FUN_180001be0();
  }
  else {
    uVar7 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
  }
  pcVar5 = (char *)FUN_1801a2980(param_2,uVar9,uVar7);
  if ((char)pcVar5 == '\0') goto LAB_1801c0ff9;
  goto LAB_1801c0a25;
LAB_1801c0bbb:
  pcVar5 = (char *)*param_2;
  if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != '\"')) goto LAB_1801c0a25;
  pcVar5 = pcVar5 + 1;
  *param_2 = pcVar5;
LAB_1801c0be2:
  piVar3 = (int *)(param_2 + 7);
  *piVar3 = *piVar3 + -1;
  if (-1 < *piVar3) {
    while( true ) {
      uVar6 = FUN_18016e5a0(param_1 + 0x60,0);
      FUN_1801a61f0(param_2);
      pcVar5 = (char *)FUN_1801bee40(uVar6,param_2);
      if (((char)pcVar5 == '\0') || (pcVar5 = (char *)FUN_1801a5d10(param_2), (char)pcVar5 == '\0'))
      goto LAB_1801c0ff9;
      pcVar5 = (char *)*param_2;
      if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != '\"')) break;
      *param_2 = pcVar5 + 1;
    }
    pcVar5 = (char *)*param_2;
    if ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == '*')) {
      *param_2 = pcVar5 + 1;
LAB_1801c0c73:
      while( true ) {
        uVar6 = FUN_18016e720(param_1 + 0x78,0);
        FUN_1801a61f0(param_2);
        pcVar5 = (char *)FUN_1801bf670(uVar6,param_2);
        if (((char)pcVar5 == '\0') ||
           (pcVar5 = (char *)FUN_1801a5d10(param_2), (char)pcVar5 == '\0')) goto LAB_1801c0ff9;
        pcVar5 = (char *)*param_2;
        if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != '*')) break;
        *param_2 = pcVar5 + 1;
      }
      pcVar5 = (char *)*param_2;
      if ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == '2')) {
        *param_2 = pcVar5 + 1;
LAB_1801c0cf0:
        while( true ) {
          uVar6 = FUN_18016e8a0(param_1 + 0x90,0);
          FUN_1801a61f0(param_2);
          pcVar5 = (char *)FUN_1801c2ad0(uVar6,param_2);
          if (((char)pcVar5 == '\0') ||
             (pcVar5 = (char *)FUN_1801a5d10(param_2), (char)pcVar5 == '\0')) goto LAB_1801c0ff9;
          pcVar5 = (char *)*param_2;
          if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != '2')) break;
          *param_2 = pcVar5 + 1;
        }
        pcVar5 = (char *)*param_2;
        if ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == ':')) {
          *param_2 = pcVar5 + 1;
LAB_1801c0d80:
          while( true ) {
            uVar6 = FUN_18016e7a0(param_1 + 0xa8,0);
            FUN_1801a61f0(param_2);
            pcVar5 = (char *)FUN_1801c0070(uVar6,param_2);
            if (((char)pcVar5 == '\0') ||
               (pcVar5 = (char *)FUN_1801a5d10(param_2), (char)pcVar5 == '\0')) goto LAB_1801c0ff9;
            pcVar5 = (char *)*param_2;
            if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != ':')) break;
            *param_2 = pcVar5 + 1;
          }
          pcVar5 = (char *)*param_2;
          *(int *)(param_2 + 7) = *(int *)(param_2 + 7) + 1;
          if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != 'B')) goto LAB_1801c0a25;
          *param_2 = pcVar5 + 1;
LAB_1801c0e00:
          FUN_1801923c0(param_1);
          pcVar5 = (char *)FUN_1801b4c00(param_2);
          if ((char)pcVar5 != '\0') {
            pcVar5 = (char *)*param_2;
            if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != 'J')) goto LAB_1801c0a25;
            *param_2 = pcVar5 + 1;
LAB_1801c0e42:
            FUN_180192510(param_1);
            pcVar5 = (char *)FUN_1801b4ed0(param_2);
            if ((char)pcVar5 != '\0') {
              pcVar5 = (char *)*param_2;
              if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != 'P')) goto LAB_1801c0a25;
              do {
                *param_2 = pcVar5 + 1;
LAB_1801c0e79:
                pcVar5 = (char *)FUN_18000e950(1,0x50,param_2,param_1 + 0x40,uVar10);
LAB_1801c0e8d:
                if ((char)pcVar5 == '\0') goto LAB_1801c0ff9;
                pcVar5 = (char *)*param_2;
              } while ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == 'P'));
              pcVar5 = (char *)*param_2;
              if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != 'X')) goto LAB_1801c0a25;
              do {
                *param_2 = pcVar5 + 1;
LAB_1801c0ebf:
                pcVar5 = (char *)FUN_18000e950(1,0x58,param_2,param_1 + 0x50,uVar10);
LAB_1801c0ed3:
                if ((char)pcVar5 == '\0') goto LAB_1801c0ff9;
                pcVar5 = (char *)*param_2;
              } while ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == 'X'));
              pcVar5 = (char *)*param_2;
              if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != 'b')) goto LAB_1801c0a25;
              *param_2 = pcVar5 + 1;
LAB_1801c0f4b:
              *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x800;
              if (*(longlong *)(param_1 + 0xd0) == DAT_1802b15e8) {
                FUN_180001ac0(param_1 + 0xd0);
              }
              pcVar5 = (char *)FUN_18019dfe0(param_2);
              if ((char)pcVar5 != '\0') {
                pcVar5 = (char *)param_2[1];
                if (((char *)*param_2 == pcVar5) &&
                   ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
                    (pcVar5 = (char *)(ulonglong)*(uint *)(param_2 + 5),
                    *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
                  *(undefined4 *)(param_2 + 4) = 0;
                  *(undefined1 *)((longlong)param_2 + 0x24) = 1;
LAB_1801c0fac:
                  return CONCAT71((int7)((ulonglong)pcVar5 >> 8),1);
                }
                goto LAB_1801c0a25;
              }
            }
          }
          goto LAB_1801c0ff9;
        }
      }
    }
    *(int *)(param_2 + 7) = *(int *)(param_2 + 7) + 1;
    goto LAB_1801c0a25;
  }
LAB_1801c0ff9:
  return (ulonglong)pcVar5 & 0xffffffffffffff00;
}

