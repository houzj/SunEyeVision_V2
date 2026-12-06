
ulonglong FUN_18000b8d0(longlong param_1,undefined8 *param_2)

{
  int *piVar1;
  byte bVar2;
  byte *pbVar3;
  uint uVar4;
  undefined4 uVar5;
  char *pcVar6;
  ulonglong uVar7;
  undefined8 uVar8;
  ulonglong uVar9;
  int iVar10;
  
LAB_18000b900:
  pbVar3 = (byte *)*param_2;
  uVar7 = 0;
  if ((byte *)param_2[1] <= pbVar3) {
LAB_18000b91e:
    uVar4 = FUN_1801a6440(param_2,uVar7);
    uVar7 = (ulonglong)uVar4;
    *(uint *)(param_2 + 4) = uVar4;
    uVar4 = uVar4 - 1;
    pcVar6 = (char *)(ulonglong)CONCAT31((int3)(uVar4 >> 8),uVar4 < 0x7f);
    if (uVar4 < 0x7f) goto LAB_18000b93d;
    goto LAB_18000bc77;
  }
  bVar2 = *pbVar3;
  uVar7 = (ulonglong)bVar2;
  if ((char)bVar2 < '\x01') goto LAB_18000b91e;
  *(uint *)(param_2 + 4) = (uint)bVar2;
  *param_2 = pbVar3 + 1;
LAB_18000b93d:
  iVar10 = (int)uVar7;
  uVar4 = (int)(uVar7 >> 3) - 1;
  pcVar6 = (char *)(ulonglong)uVar4;
  if (7 < uVar4) goto LAB_18000bc77;
  pcVar6 = (char *)(longlong)(int)uVar4;
  switch(uVar4) {
  case 0:
    if (iVar10 != 8) break;
    pbVar3 = (byte *)*param_2;
    pcVar6 = (char *)0x0;
    if ((pbVar3 < (byte *)param_2[1]) && (pcVar6 = (char *)(ulonglong)*pbVar3, *pbVar3 < 0x80)) {
      *param_2 = pbVar3 + 1;
    }
    else {
      pcVar6 = (char *)FUN_1801a6560(param_2,pcVar6);
      if ((longlong)pcVar6 < 0) goto LAB_18000bcb0;
    }
    iVar10 = (int)pcVar6;
    if (iVar10 - 1U < 5) {
      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
      *(int *)(param_1 + 0x18) = iVar10;
    }
    else {
      if ((*(byte *)(param_1 + 8) & 1) == 0) {
        uVar7 = FUN_180001be0();
      }
      else {
        uVar7 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
      }
      FUN_1801a5010(uVar7,1,(longlong)iVar10);
    }
    pcVar6 = (char *)*param_2;
    if ((pcVar6 < (char *)param_2[1]) && (*pcVar6 == '\x10')) {
      *param_2 = pcVar6 + 1;
LAB_18000b9f9:
      pbVar3 = (byte *)*param_2;
      pcVar6 = (char *)0x0;
      if ((pbVar3 < (byte *)param_2[1]) && (pcVar6 = (char *)(ulonglong)*pbVar3, *pbVar3 < 0x80)) {
        *param_2 = pbVar3 + 1;
      }
      else {
        pcVar6 = (char *)FUN_1801a6560(param_2,pcVar6);
        if ((longlong)pcVar6 < 0) goto LAB_18000bcb0;
      }
      iVar10 = (int)pcVar6;
      if (iVar10 - 1U < 2) {
        *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
        *(int *)(param_1 + 0x1c) = iVar10;
      }
      else {
        if ((*(byte *)(param_1 + 8) & 1) == 0) {
          uVar7 = FUN_180001be0();
        }
        else {
          uVar7 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
        }
        FUN_1801a5010(uVar7,2,(longlong)iVar10);
      }
      pcVar6 = (char *)*param_2;
      if ((pcVar6 < (char *)param_2[1]) && (*pcVar6 == '\x1a')) {
        *param_2 = pcVar6 + 1;
LAB_18000ba8d:
        uVar8 = FUN_1800073a0(param_1);
        pcVar6 = (char *)FUN_18000ea90(param_2,uVar8);
        if ((char)pcVar6 == '\0') goto LAB_18000bcb0;
        pcVar6 = (char *)*param_2;
        if ((pcVar6 < (char *)param_2[1]) && (*pcVar6 == '\"')) {
          *param_2 = pcVar6 + 1;
LAB_18000bacf:
          uVar8 = FUN_180007410(param_1);
          pcVar6 = (char *)FUN_18000eb20(param_2,uVar8);
          if ((char)pcVar6 == '\0') goto LAB_18000bcb0;
          pcVar6 = (char *)*param_2;
          if ((pcVar6 < (char *)param_2[1]) && (*pcVar6 == '*')) {
            *param_2 = pcVar6 + 1;
LAB_18000bb11:
            uVar8 = FUN_180007490(param_1);
            pcVar6 = (char *)FUN_18000ebb0(param_2,uVar8);
            if ((char)pcVar6 == '\0') goto LAB_18000bcb0;
            pcVar6 = (char *)*param_2;
            if ((pcVar6 < (char *)param_2[1]) && (*pcVar6 == '2')) {
              pcVar6 = pcVar6 + 1;
              *param_2 = pcVar6;
LAB_18000bb53:
              piVar1 = (int *)(param_2 + 7);
              *piVar1 = *piVar1 + -1;
              if (*piVar1 < 0) goto LAB_18000bcb0;
              while( true ) {
                uVar8 = FUN_180007510(param_1);
                uVar5 = FUN_1801a61f0(param_2);
                pcVar6 = (char *)FUN_18000a310(uVar8,param_2);
                if (((char)pcVar6 == '\0') ||
                   (pcVar6 = (char *)FUN_1801a5d10(param_2,uVar5), (char)pcVar6 == '\0'))
                goto LAB_18000bcb0;
                pcVar6 = (char *)*param_2;
                if (((char *)param_2[1] <= pcVar6) || (*pcVar6 != '2')) break;
                *param_2 = pcVar6 + 1;
              }
              *(int *)(param_2 + 7) = *(int *)(param_2 + 7) + 1;
              if ((pcVar6 < (char *)param_2[1]) && (*pcVar6 == ':')) {
                *param_2 = pcVar6 + 1;
LAB_18000bbd7:
                uVar8 = FUN_180007580(param_1);
                pcVar6 = (char *)FUN_18000ec40(param_2,uVar8);
                if ((char)pcVar6 == '\0') goto LAB_18000bcb0;
                pcVar6 = (char *)*param_2;
                if ((pcVar6 < (char *)param_2[1]) && (*pcVar6 == '@')) {
                  *param_2 = pcVar6 + 1;
LAB_18000bc15:
                  pcVar6 = (char *)FUN_180001d50(param_2,param_1 + 0x58);
                  if ((char)pcVar6 == '\0') goto LAB_18000bcb0;
                  *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x80;
                  pcVar6 = (char *)param_2[1];
                  if (((char *)*param_2 == pcVar6) &&
                     ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
                      (pcVar6 = (char *)(ulonglong)*(uint *)(param_2 + 5),
                      *(uint *)(param_2 + 3) == *(uint *)(param_2 + 5))))) {
                    *(undefined4 *)(param_2 + 4) = 0;
                    *(undefined1 *)((longlong)param_2 + 0x24) = 1;
LAB_18000bc5a:
                    return CONCAT71((int7)((ulonglong)pcVar6 >> 8),1);
                  }
                }
              }
            }
          }
        }
      }
    }
    goto LAB_18000b900;
  case 1:
    if (iVar10 == 0x10) goto LAB_18000b9f9;
    break;
  case 2:
    if (iVar10 == 0x1a) goto LAB_18000ba8d;
    break;
  case 3:
    if (iVar10 == 0x22) goto LAB_18000bacf;
    break;
  case 4:
    if (iVar10 == 0x2a) goto LAB_18000bb11;
    break;
  case 5:
    if (iVar10 == 0x32) goto LAB_18000bb53;
    break;
  case 6:
    if (iVar10 == 0x3a) goto LAB_18000bbd7;
    break;
  case 7:
    if (iVar10 == 0x40) goto LAB_18000bc15;
  }
LAB_18000bc77:
  if (((int)uVar7 == 0) || (pcVar6 = (char *)(uVar7 & 0xffffffffffffff07), (char)pcVar6 == '\x04'))
  goto LAB_18000bc5a;
  if ((*(byte *)(param_1 + 8) & 1) == 0) {
    uVar9 = FUN_180001be0();
  }
  else {
    uVar9 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
  }
  pcVar6 = (char *)FUN_1801a2980(param_2,uVar7,uVar9);
  if ((char)pcVar6 == '\0') {
LAB_18000bcb0:
    return (ulonglong)pcVar6 & 0xffffffffffffff00;
  }
  goto LAB_18000b900;
}

