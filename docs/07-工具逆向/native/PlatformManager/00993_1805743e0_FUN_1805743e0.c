
ulonglong FUN_1805743e0(longlong param_1,ulonglong *param_2)

{
  byte bVar1;
  byte *pbVar2;
  char *pcVar3;
  longlong lVar4;
  uint uVar5;
  ulonglong uVar6;
  undefined8 uVar7;
  ulonglong uVar8;
  int iVar9;
  
code_r0x000180574401:
  do {
    pbVar2 = (byte *)*param_2;
    uVar8 = 0;
    if (pbVar2 < (byte *)param_2[1]) {
      bVar1 = *pbVar2;
      uVar8 = (ulonglong)bVar1;
      if ((char)bVar1 < '\x01') goto code_r0x00018057441f;
      *(uint *)(param_2 + 4) = (uint)bVar1;
      *param_2 = (ulonglong)(pbVar2 + 1);
code_r0x00018057443e:
      iVar9 = (int)uVar8;
      uVar5 = (int)(uVar8 >> 3) - 1;
      uVar6 = (ulonglong)uVar5;
      if (uVar5 < 0xf) {
        uVar6 = (ulonglong)(int)uVar5;
        switch(uVar5) {
        case 0:
          if (iVar9 == 8) {
            uVar8 = FUN_180571810(param_2,param_1 + 0x18);
            if ((char)uVar8 == '\0') goto code_r0x0001805746ae;
            *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 1;
            pcVar3 = (char *)*param_2;
            if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == '\x10')) {
              *param_2 = (ulonglong)(pcVar3 + 1);
code_r0x0001805744a4:
              uVar8 = FUN_180571810(param_2,param_1 + 0x1c);
              if ((char)uVar8 == '\0') goto code_r0x0001805746ae;
              *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
              pcVar3 = (char *)*param_2;
              if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == '\x1a')) {
                *param_2 = (ulonglong)(pcVar3 + 1);
code_r0x0001805744e3:
                lVar4 = lRam000000018085ce30;
                *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 4;
                if (*(longlong *)(param_1 + 0x20) == lVar4) {
                  FUN_180571410(param_1 + 0x20);
                }
                uVar8 = FUN_1806ef7b0(param_2,*(undefined8 *)(param_1 + 0x20));
                if ((char)uVar8 == '\0') goto code_r0x0001805746ae;
                pcVar3 = (char *)*param_2;
                if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == '\"')) {
                  *param_2 = (ulonglong)(pcVar3 + 1);
code_r0x000180574538:
                  lVar4 = lRam000000018085ce30;
                  *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 8;
                  if (*(longlong *)(param_1 + 0x28) == lVar4) {
                    FUN_180571410(param_1 + 0x28);
                  }
                  uVar8 = FUN_1806ef7b0(param_2,*(undefined8 *)(param_1 + 0x28));
                  if ((char)uVar8 == '\0') goto code_r0x0001805746ae;
                  pcVar3 = (char *)*param_2;
                  if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == '*')) {
                    *param_2 = (ulonglong)(pcVar3 + 1);
code_r0x00018057458d:
                    lVar4 = lRam000000018085ce30;
                    *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x10;
                    if (*(longlong *)(param_1 + 0x30) == lVar4) {
                      FUN_180571410(param_1 + 0x30);
                    }
                    uVar8 = FUN_1806ef7b0(param_2,*(undefined8 *)(param_1 + 0x30));
                    if ((char)uVar8 == '\0') goto code_r0x0001805746ae;
                    pcVar3 = (char *)*param_2;
                    if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == '0')) {
                      *param_2 = (ulonglong)(pcVar3 + 1);
code_r0x0001805745e2:
                      uVar8 = FUN_180571810(param_2,param_1 + 0x40);
                      if ((char)uVar8 == '\0') goto code_r0x0001805746ae;
                      *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x20;
                      pcVar3 = (char *)*param_2;
                      if ((pcVar3 < (char *)param_2[1]) && (*pcVar3 == 'z')) {
                        *param_2 = (ulonglong)(pcVar3 + 1);
code_r0x00018057461d:
                        uVar7 = FUN_180571710(param_1);
                        uVar8 = FUN_1805787e0(param_2,uVar7);
                        if ((char)uVar8 == '\0') goto code_r0x0001805746ae;
                        uVar6 = param_2[1];
                        if ((*param_2 == uVar6) &&
                           ((*(int *)((longlong)param_2 + 0x2c) != 0 ||
                            (uVar6 = (ulonglong)(uint)param_2[5],
                            (uint)param_2[3] == (uint)param_2[5])))) {
                          *(undefined4 *)(param_2 + 4) = 0;
                          *(undefined1 *)((longlong)param_2 + 0x24) = 1;
                          goto code_r0x00018057465e;
                        }
                      }
                    }
                  }
                }
              }
            }
            goto code_r0x000180574401;
          }
          break;
        case 1:
          if (iVar9 == 0x10) goto code_r0x0001805744a4;
          break;
        case 2:
          if (iVar9 == 0x1a) goto code_r0x0001805744e3;
          break;
        case 3:
          if (iVar9 == 0x22) goto code_r0x000180574538;
          break;
        case 4:
          if (iVar9 == 0x2a) goto code_r0x00018057458d;
          break;
        case 5:
          if (iVar9 == 0x30) goto code_r0x0001805745e2;
          break;
        case 0xe:
          if (iVar9 == 0x7a) goto code_r0x00018057461d;
        }
      }
    }
    else {
code_r0x00018057441f:
      uVar5 = FUN_1806f7cc0(param_2,uVar8);
      uVar8 = (ulonglong)uVar5;
      *(uint *)(param_2 + 4) = uVar5;
      uVar5 = uVar5 - 1;
      uVar6 = (ulonglong)CONCAT31((int3)(uVar5 >> 8),uVar5 < 0x7f);
      if (uVar5 < 0x7f) goto code_r0x00018057443e;
    }
    if (((int)uVar8 == 0) || (uVar6 = uVar8 & 0xffffffffffffff07, (char)uVar6 == '\x04')) {
code_r0x00018057465e:
      return CONCAT71((int7)(uVar6 >> 8),1);
    }
    if ((*(byte *)(param_1 + 8) & 1) == 0) {
      uVar6 = FUN_180571530();
    }
    else {
      uVar6 = *(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe;
    }
    uVar8 = FUN_1806f41f0(param_2,uVar8,uVar6);
    if ((char)uVar8 == '\0') {
code_r0x0001805746ae:
      return uVar8 & 0xffffffffffffff00;
    }
  } while( true );
}

