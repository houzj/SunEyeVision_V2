
ulonglong FUN_18000a310(longlong param_1,undefined8 *param_2)

{
  byte bVar1;
  byte *pbVar2;
  int *piVar3;
  longlong lVar4;
  uint uVar5;
  undefined4 uVar6;
  char *pcVar7;
  undefined8 uVar8;
  ulonglong uVar9;
  int iVar10;
  ulonglong uVar11;
  
LAB_18000a335:
  pbVar2 = (byte *)*param_2;
  uVar11 = 0;
  if ((byte *)param_2[1] <= pbVar2) {
LAB_18000a353:
    uVar5 = FUN_1801a6440(param_2,uVar11);
    uVar11 = (ulonglong)uVar5;
    *(uint *)(param_2 + 4) = uVar5;
    uVar5 = uVar5 - 1;
    pcVar7 = (char *)(ulonglong)CONCAT31((int3)(uVar5 >> 8),uVar5 < 0x7f);
    if (uVar5 < 0x7f) goto LAB_18000a372;
    goto LAB_18000a700;
  }
  bVar1 = *pbVar2;
  uVar11 = (ulonglong)bVar1;
  if ((char)bVar1 < '\x01') goto LAB_18000a353;
  *(uint *)(param_2 + 4) = (uint)bVar1;
  *param_2 = pbVar2 + 1;
LAB_18000a372:
  lVar4 = DAT_1802b15e8;
  iVar10 = (int)uVar11;
  uVar5 = (int)(uVar11 >> 3) - 1;
  pcVar7 = (char *)(ulonglong)uVar5;
  if (6 < uVar5) goto LAB_18000a700;
  pcVar7 = (char *)(longlong)(int)uVar5;
  switch(uVar5) {
  case 0:
    if (iVar10 == 10) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
      if (*(longlong *)(param_1 + 0x18) == lVar4) {
        FUN_180001ac0(param_1 + 0x18);
      }
      pcVar7 = (char *)FUN_18019dfe0(param_2,*(undefined8 *)(param_1 + 0x18));
      if ((char)pcVar7 == '\0') goto LAB_18000a73a;
      pcVar7 = (char *)*param_2;
      if ((pcVar7 < (char *)param_2[1]) && (*pcVar7 == '\x12')) {
        *param_2 = pcVar7 + 1;
LAB_18000a3f0:
        lVar4 = DAT_1802b15e8;
        *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
        if (*(longlong *)(param_1 + 0x20) == lVar4) {
          FUN_180001ac0(param_1 + 0x20);
        }
        pcVar7 = (char *)FUN_18019dfe0(param_2,*(undefined8 *)(param_1 + 0x20));
        if ((char)pcVar7 == '\0') goto LAB_18000a73a;
        pcVar7 = (char *)*param_2;
        if ((pcVar7 < (char *)param_2[1]) && (*pcVar7 == '\x1a')) {
          *param_2 = pcVar7 + 1;
LAB_18000a446:
          do {
            piVar3 = *(int **)(param_1 + 0x38);
            if (piVar3 == (int *)0x0) {
LAB_18000a46d:
              FUN_1801a3ee0(param_1 + 0x28,*(int *)(param_1 + 0x34) + 1);
LAB_18000a47c:
              **(int **)(param_1 + 0x38) = **(int **)(param_1 + 0x38) + 1;
              uVar8 = FUN_18000ddc0(*(undefined8 *)(param_1 + 0x28));
              *(undefined8 *)
               (*(longlong *)(param_1 + 0x38) + 8 + (longlong)*(int *)(param_1 + 0x30) * 8) = uVar8;
              *(int *)(param_1 + 0x30) = *(int *)(param_1 + 0x30) + 1;
            }
            else {
              iVar10 = *(int *)(param_1 + 0x30);
              if (*piVar3 <= iVar10) {
                if (*piVar3 == *(int *)(param_1 + 0x34)) goto LAB_18000a46d;
                goto LAB_18000a47c;
              }
              uVar8 = *(undefined8 *)(piVar3 + (longlong)iVar10 * 2 + 2);
              *(int *)(param_1 + 0x30) = iVar10 + 1;
            }
            pcVar7 = (char *)FUN_18019dfe0(param_2,uVar8);
            if ((char)pcVar7 == '\0') goto LAB_18000a73a;
            pcVar7 = (char *)*param_2;
            if ((char *)param_2[1] <= pcVar7) break;
            if (*pcVar7 != '\x1a') goto LAB_18000a4cf;
            *param_2 = pcVar7 + 1;
          } while( true );
        }
      }
      goto LAB_18000a335;
    }
    break;
  case 1:
    if (iVar10 == 0x12) goto LAB_18000a3f0;
    break;
  case 2:
    if (iVar10 == 0x1a) goto LAB_18000a446;
    break;
  case 3:
    if (iVar10 == 0x25) goto LAB_18000a4e8;
    if (iVar10 == 0x22) {
      pcVar7 = (char *)FUN_18000e580(param_2,param_1 + 0x40);
      goto LAB_18000a4f4;
    }
    break;
  case 4:
    if (iVar10 != 0x2a) break;
    goto LAB_18000a54e;
  case 5:
    if (iVar10 == 0x30) goto LAB_18000a614;
    if (iVar10 == 0x32) {
      pcVar7 = (char *)FUN_18000f160(param_2,param_1 + 0x68);
      goto LAB_18000a628;
    }
    break;
  case 6:
    if (iVar10 == 0x39) goto LAB_18000a65b;
    if (iVar10 == 0x3a) {
      pcVar7 = (char *)FUN_18000e760(param_2,param_1 + 0x78);
      goto LAB_18000a667;
    }
  }
LAB_18000a700:
  if (((int)uVar11 == 0) || (pcVar7 = (char *)(uVar11 & 0xffffffffffffff07), (char)pcVar7 == '\x04')
     ) goto LAB_18000a6a7;
  if ((*(byte *)(param_1 + 8) & 1) == 0) {
    uVar9 = FUN_180001be0();
  }
  else {
    uVar9 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
  }
  pcVar7 = (char *)FUN_1801a2980(param_2,uVar11,uVar9);
  if ((char)pcVar7 == '\0') goto LAB_18000a73a;
  goto LAB_18000a335;
LAB_18000a4cf:
  if ((pcVar7 < (char *)param_2[1]) && (*pcVar7 == '%')) {
    do {
      *param_2 = pcVar7 + 1;
LAB_18000a4e8:
      pcVar7 = (char *)FUN_18000e130();
LAB_18000a4f4:
      if ((char)pcVar7 == '\0') goto LAB_18000a73a;
      pcVar7 = (char *)*param_2;
      if ((char *)param_2[1] <= pcVar7) goto LAB_18000a335;
    } while (*pcVar7 == '%');
    if ((pcVar7 < (char *)param_2[1]) && (*pcVar7 == '*')) {
      pcVar7 = pcVar7 + 1;
      *param_2 = pcVar7;
LAB_18000a54e:
      piVar3 = (int *)(param_2 + 7);
      *piVar3 = *piVar3 + -1;
      if (-1 < *piVar3) {
        do {
          piVar3 = *(int **)(param_1 + 0x60);
          if (piVar3 == (int *)0x0) {
LAB_18000a57e:
            FUN_1801a3ee0(param_1 + 0x50,*(int *)(param_1 + 0x5c) + 1);
LAB_18000a58d:
            **(int **)(param_1 + 0x60) = **(int **)(param_1 + 0x60) + 1;
            uVar8 = FUN_18000f480();
            *(undefined8 *)
             (*(longlong *)(param_1 + 0x60) + 8 + (longlong)*(int *)(param_1 + 0x58) * 8) = uVar8;
            *(int *)(param_1 + 0x58) = *(int *)(param_1 + 0x58) + 1;
          }
          else {
            iVar10 = *(int *)(param_1 + 0x58);
            if (*piVar3 <= iVar10) {
              if (*piVar3 == *(int *)(param_1 + 0x5c)) goto LAB_18000a57e;
              goto LAB_18000a58d;
            }
            uVar8 = *(undefined8 *)(piVar3 + (longlong)iVar10 * 2 + 2);
            *(int *)(param_1 + 0x58) = iVar10 + 1;
          }
          uVar6 = FUN_1801a61f0(param_2);
          pcVar7 = (char *)FUN_180009b10(uVar8,param_2);
          if (((char)pcVar7 == '\0') ||
             (pcVar7 = (char *)FUN_1801a5d10(param_2,uVar6), (char)pcVar7 == '\0')) break;
          pcVar7 = (char *)*param_2;
          if (((char *)param_2[1] <= pcVar7) || (*pcVar7 != '*')) goto LAB_18000a5f8;
          *param_2 = pcVar7 + 1;
        } while( true );
      }
LAB_18000a73a:
      return (ulonglong)pcVar7 & 0xffffffffffffff00;
    }
  }
  goto LAB_18000a335;
LAB_18000a5f8:
  *(int *)(param_2 + 7) = *(int *)(param_2 + 7) + 1;
  if ((pcVar7 < (char *)param_2[1]) && (*pcVar7 == '0')) {
    do {
      *param_2 = pcVar7 + 1;
LAB_18000a614:
      pcVar7 = (char *)FUN_18000e950(1,0x30,param_2,param_1 + 0x68);
LAB_18000a628:
      if ((char)pcVar7 == '\0') goto LAB_18000a73a;
      pcVar7 = (char *)*param_2;
      if ((char *)param_2[1] <= pcVar7) goto LAB_18000a335;
    } while (*pcVar7 == '0');
    if ((pcVar7 < (char *)param_2[1]) && (*pcVar7 == '9')) {
      do {
        *param_2 = pcVar7 + 1;
LAB_18000a65b:
        pcVar7 = (char *)FUN_18000e350();
LAB_18000a667:
        if ((char)pcVar7 == '\0') goto LAB_18000a73a;
        pcVar7 = (char *)*param_2;
      } while ((pcVar7 < (char *)param_2[1]) && (*pcVar7 == '9'));
      pcVar7 = (char *)param_2[1];
      if (((char *)*param_2 == pcVar7) &&
         ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
          (pcVar7 = (char *)(ulonglong)*(uint *)(param_2 + 5),
          *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
        *(undefined4 *)(param_2 + 4) = 0;
        *(undefined1 *)((longlong)param_2 + 0x24) = 1;
LAB_18000a6a7:
        return CONCAT71((int7)((ulonglong)pcVar7 >> 8),1);
      }
    }
  }
  goto LAB_18000a335;
}

