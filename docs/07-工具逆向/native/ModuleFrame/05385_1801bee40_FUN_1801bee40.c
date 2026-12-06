
ulonglong FUN_1801bee40(longlong param_1,undefined8 *param_2)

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
  
LAB_1801bee70:
  pbVar2 = (byte *)*param_2;
  uVar9 = 0;
  if (pbVar2 < (byte *)param_2[1]) {
    bVar1 = *pbVar2;
    uVar9 = (ulonglong)bVar1;
    if ((char)bVar1 < '\x01') goto LAB_1801bee8e;
    *(uint *)(param_2 + 4) = (uint)bVar1;
    *param_2 = pbVar2 + 1;
LAB_1801beeb4:
    iVar8 = (int)uVar9;
    uVar4 = (int)(uVar9 >> 3) - 1;
    pcVar5 = (char *)(ulonglong)uVar4;
    if (uVar4 < 10) {
      pcVar5 = (char *)(longlong)(int)uVar4;
      switch(uVar4) {
      case 0:
        if (iVar8 == 10) {
          *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
          if (*(longlong *)(param_1 + 0x18) == DAT_1802b15e8) {
            FUN_180001ac0(param_1 + 0x18);
          }
          pcVar5 = (char *)FUN_18019dfe0(param_2,*(undefined8 *)(param_1 + 0x18));
          if ((char)pcVar5 == '\0') goto LAB_1801bf49b;
          pcVar5 = (char *)*param_2;
          if ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == '\x12')) {
            pcVar5 = pcVar5 + 1;
            *param_2 = pcVar5;
LAB_1801bef3e:
            piVar3 = (int *)(param_2 + 7);
            *piVar3 = *piVar3 + -1;
            if (*piVar3 < 0) goto LAB_1801bf49b;
            while( true ) {
              uVar6 = FUN_18016e7a0(param_1 + 0x20,0);
              FUN_1801a61f0(param_2);
              pcVar5 = (char *)FUN_1801c0070(uVar6,param_2);
              if (((char)pcVar5 == '\0') ||
                 (pcVar5 = (char *)FUN_1801a5d10(param_2), (char)pcVar5 == '\0'))
              goto LAB_1801bf49b;
              pcVar5 = (char *)*param_2;
              if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != '\x12')) break;
              *param_2 = pcVar5 + 1;
            }
            pcVar5 = (char *)*param_2;
            if ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == '\x1a')) {
              *param_2 = pcVar5 + 1;
              goto LAB_1801befdc;
            }
LAB_1801befbd:
            *(int *)(param_2 + 7) = *(int *)(param_2 + 7) + 1;
          }
          goto LAB_1801bee70;
        }
        break;
      case 1:
        if (iVar8 == 0x12) goto LAB_1801bef3e;
        break;
      case 2:
        if (iVar8 == 0x1a) {
          piVar3 = (int *)(param_2 + 7);
          *piVar3 = *piVar3 + -1;
          if (*piVar3 < 0) goto LAB_1801bf49b;
LAB_1801befdc:
          while( true ) {
            uVar6 = FUN_18016e5a0(param_1 + 0x50,0);
            FUN_1801a61f0(param_2);
            pcVar5 = (char *)FUN_1801bee40(uVar6,param_2);
            if (((char)pcVar5 == '\0') ||
               (pcVar5 = (char *)FUN_1801a5d10(param_2), (char)pcVar5 == '\0')) goto LAB_1801bf49b;
            pcVar5 = (char *)*param_2;
            if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != '\x1a')) break;
            *param_2 = pcVar5 + 1;
          }
          pcVar5 = (char *)*param_2;
          if ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == '\"')) {
            *param_2 = pcVar5 + 1;
            goto LAB_1801bf063;
          }
          goto LAB_1801befbd;
        }
        break;
      case 3:
        if (iVar8 == 0x22) {
          piVar3 = (int *)(param_2 + 7);
          *piVar3 = *piVar3 + -1;
          if (*piVar3 < 0) goto LAB_1801bf49b;
LAB_1801bf063:
          while( true ) {
            uVar6 = FUN_18016e720(param_1 + 0x68,0);
            FUN_1801a61f0(param_2);
            pcVar5 = (char *)FUN_1801bf670(uVar6,param_2);
            if (((char)pcVar5 == '\0') ||
               (pcVar5 = (char *)FUN_1801a5d10(param_2), (char)pcVar5 == '\0')) goto LAB_1801bf49b;
            pcVar5 = (char *)*param_2;
            if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != '\"')) break;
            *param_2 = pcVar5 + 1;
          }
          pcVar5 = (char *)*param_2;
          if ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == '*')) {
            *param_2 = pcVar5 + 1;
            goto LAB_1801bf0f7;
          }
          goto LAB_1801befbd;
        }
        break;
      case 4:
        if (iVar8 == 0x2a) {
          piVar3 = (int *)(param_2 + 7);
          *piVar3 = *piVar3 + -1;
          if (*piVar3 < 0) goto LAB_1801bf49b;
LAB_1801bf0f7:
          while( true ) {
            uVar6 = FUN_18016e620(param_1 + 0x80,0);
            FUN_1801a61f0(param_2);
            pcVar5 = (char *)FUN_1801bf4e0(uVar6,param_2);
            if (((char)pcVar5 == '\0') ||
               (pcVar5 = (char *)FUN_1801a5d10(param_2), (char)pcVar5 == '\0')) goto LAB_1801bf49b;
            pcVar5 = (char *)*param_2;
            if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != '*')) break;
            *param_2 = pcVar5 + 1;
          }
          pcVar5 = (char *)*param_2;
          if ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == '2')) {
            *param_2 = pcVar5 + 1;
            goto LAB_1801bf187;
          }
          goto LAB_1801befbd;
        }
        break;
      case 5:
        if (iVar8 == 0x32) {
          piVar3 = (int *)(param_2 + 7);
          *piVar3 = *piVar3 + -1;
          if (*piVar3 < 0) goto LAB_1801bf49b;
LAB_1801bf187:
          while( true ) {
            uVar6 = FUN_18016e7a0(param_1 + 0x38,0);
            FUN_1801a61f0(param_2);
            pcVar5 = (char *)FUN_1801c0070(uVar6,param_2);
            if (((char)pcVar5 == '\0') ||
               (pcVar5 = (char *)FUN_1801a5d10(param_2), (char)pcVar5 == '\0')) goto LAB_1801bf49b;
            pcVar5 = (char *)*param_2;
            if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != '2')) break;
            *param_2 = pcVar5 + 1;
          }
          pcVar5 = (char *)*param_2;
          *(int *)(param_2 + 7) = *(int *)(param_2 + 7) + 1;
          if ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == ':')) {
            *param_2 = pcVar5 + 1;
LAB_1801bf21f:
            uVar6 = FUN_180192270(param_1);
            pcVar5 = (char *)FUN_1801b4c90(param_2,uVar6);
            if ((char)pcVar5 == '\0') goto LAB_1801bf49b;
            pcVar5 = (char *)*param_2;
            if ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == 'B')) {
              pcVar5 = pcVar5 + 1;
              *param_2 = pcVar5;
LAB_1801bf26f:
              piVar3 = (int *)(param_2 + 7);
              *piVar3 = *piVar3 + -1;
              if (*piVar3 < 0) goto LAB_1801bf49b;
              while( true ) {
                uVar6 = FUN_18016e820(param_1 + 0x98,0);
                FUN_1801a61f0(param_2);
                pcVar5 = (char *)FUN_1801c2740(uVar6,param_2);
                if (((char)pcVar5 == '\0') ||
                   (pcVar5 = (char *)FUN_1801a5d10(param_2), (char)pcVar5 == '\0'))
                goto LAB_1801bf49b;
                pcVar5 = (char *)*param_2;
                if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != 'B')) break;
                *param_2 = pcVar5 + 1;
              }
              pcVar5 = (char *)*param_2;
              if ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == 'J')) {
                *param_2 = pcVar5 + 1;
                goto LAB_1801bf307;
              }
              goto LAB_1801befbd;
            }
          }
          goto LAB_1801bee70;
        }
        break;
      case 6:
        if (iVar8 == 0x3a) goto LAB_1801bf21f;
        break;
      case 7:
        if (iVar8 == 0x42) goto LAB_1801bf26f;
        break;
      case 8:
        if (iVar8 == 0x4a) {
          piVar3 = (int *)(param_2 + 7);
          *piVar3 = *piVar3 + -1;
          if (*piVar3 < 0) goto LAB_1801bf49b;
LAB_1801bf307:
          while( true ) {
            uVar6 = FUN_18016e6a0(param_1 + 0xb8,0);
            FUN_1801a61f0(param_2);
            pcVar5 = (char *)FUN_1801bf4e0(uVar6,param_2);
            if (((char)pcVar5 == '\0') ||
               (pcVar5 = (char *)FUN_1801a5d10(param_2), (char)pcVar5 == '\0')) goto LAB_1801bf49b;
            pcVar5 = (char *)*param_2;
            if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != 'J')) break;
            *param_2 = pcVar5 + 1;
          }
          pcVar5 = (char *)*param_2;
          *(int *)(param_2 + 7) = *(int *)(param_2 + 7) + 1;
          if ((pcVar5 < (char *)param_2[1]) && (*pcVar5 == 'R')) {
            *param_2 = pcVar5 + 1;
LAB_1801bf39f:
            do {
              piVar3 = *(int **)(param_1 + 0xe0);
              if (piVar3 == (int *)0x0) {
LAB_1801bf3cb:
                FUN_1801a3ee0((undefined8 *)(param_1 + 0xd0),*(int *)(param_1 + 0xdc) + 1);
LAB_1801bf3d8:
                **(int **)(param_1 + 0xe0) = **(int **)(param_1 + 0xe0) + 1;
                uVar6 = FUN_18000ddc0(*(undefined8 *)(param_1 + 0xd0));
                *(undefined8 *)
                 (*(longlong *)(param_1 + 0xe0) + 8 + (longlong)*(int *)(param_1 + 0xd8) * 8) =
                     uVar6;
                *(int *)(param_1 + 0xd8) = *(int *)(param_1 + 0xd8) + 1;
              }
              else {
                iVar8 = *(int *)(param_1 + 0xd8);
                if (*piVar3 <= iVar8) {
                  if (*piVar3 == *(int *)(param_1 + 0xdc)) goto LAB_1801bf3cb;
                  goto LAB_1801bf3d8;
                }
                uVar6 = *(undefined8 *)(piVar3 + (longlong)iVar8 * 2 + 2);
                *(int *)(param_1 + 0xd8) = iVar8 + 1;
              }
              pcVar5 = (char *)FUN_18019dfe0(param_2,uVar6);
              if ((char)pcVar5 == '\0') goto LAB_1801bf49b;
              pcVar5 = (char *)*param_2;
              if (((char *)param_2[1] <= pcVar5) || (*pcVar5 != 'R')) goto LAB_1801bf422;
              *param_2 = pcVar5 + 1;
            } while( true );
          }
          goto LAB_1801bee70;
        }
        break;
      case 9:
        if (iVar8 == 0x52) goto LAB_1801bf39f;
      }
    }
  }
  else {
LAB_1801bee8e:
    uVar4 = FUN_1801a6440(param_2,uVar9);
    uVar9 = (ulonglong)uVar4;
    *(uint *)(param_2 + 4) = uVar4;
    uVar4 = uVar4 - 1;
    pcVar5 = (char *)(ulonglong)CONCAT31((int3)(uVar4 >> 8),uVar4 < 0x7f);
    if (uVar4 < 0x7f) goto LAB_1801beeb4;
  }
  if (((int)uVar9 == 0) || (pcVar5 = (char *)(uVar9 & 0xffffffffffffff07), (char)pcVar5 == '\x04'))
  goto LAB_1801bf453;
  if ((*(byte *)(param_1 + 8) & 1) == 0) {
    uVar7 = FUN_180001be0();
  }
  else {
    uVar7 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
  }
  pcVar5 = (char *)FUN_1801a2980(param_2,uVar9,uVar7);
  if ((char)pcVar5 == '\0') {
LAB_1801bf49b:
    return (ulonglong)pcVar5 & 0xffffffffffffff00;
  }
  goto LAB_1801bee70;
LAB_1801bf422:
  pcVar5 = (char *)param_2[1];
  if (((char *)*param_2 == pcVar5) &&
     ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
      (pcVar5 = (char *)(ulonglong)*(uint *)(param_2 + 5),
      *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
    *(undefined4 *)(param_2 + 4) = 0;
    *(undefined1 *)((longlong)param_2 + 0x24) = 1;
LAB_1801bf453:
    return CONCAT71((int7)((ulonglong)pcVar5 >> 8),1);
  }
  goto LAB_1801bee70;
}

