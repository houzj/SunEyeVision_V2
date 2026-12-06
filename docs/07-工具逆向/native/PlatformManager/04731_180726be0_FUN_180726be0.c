
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180726be0(longlong param_1)

{
  longlong lVar1;
  ulonglong uVar2;
  char cVar3;
  uint uVar4;
  uint uVar5;
  longlong *plVar6;
  longlong *plVar7;
  char *pcVar8;
  ulonglong uVar9;
  undefined8 uVar10;
  ulonglong uVar11;
  char *pcVar12;
  undefined1 *puVar13;
  char *pcVar14;
  bool bVar15;
  undefined1 auStack_98 [32];
  uint uStack_78;
  longlong lStack_70;
  longlong *plStack_68;
  uint uStack_60;
  undefined8 uStack_58;
  char cStack_50;
  undefined7 uStack_4f;
  ulonglong uStack_40;
  ulonglong uStack_38;
  undefined1 uStack_30;
  undefined7 uStack_2f;
  ulonglong uStack_20;
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  uVar4 = 0;
  uStack_78 = 0;
  uStack_60 = 0;
  lStack_70 = param_1;
  if (*(int *)(param_1 + 0x28) == 5) {
    do {
      FUN_180729cb0(param_1 + 0x28);
    } while (*(int *)(param_1 + 0x28) == 5);
  }
  else {
    uStack_38 = 0xf;
    uStack_40 = 0;
    cStack_50 = '\0';
    FUN_180577de0(&cStack_50,&UNK_1807699c8,1);
    uVar2 = uStack_40;
    plVar6 = (longlong *)(param_1 + 0x30);
    pcVar14 = &cStack_50;
    if (0xf < uStack_38) {
      pcVar14 = (char *)CONCAT71(uStack_4f,cStack_50);
    }
    uVar11 = *(ulonglong *)(param_1 + 0x40);
    plVar7 = plVar6;
    if (0xf < *(ulonglong *)(param_1 + 0x48)) {
      plVar7 = (longlong *)*plVar6;
    }
    uVar9 = uStack_40;
    if (uVar11 < uStack_40) {
      uVar9 = uVar11;
    }
    plStack_68 = plVar6;
    if (uVar9 != 0) {
      uVar4 = func_0x00018074660a(plVar7,pcVar14);
      uVar11 = *(ulonglong *)(param_1 + 0x40);
    }
    if (uVar4 == 0) {
      if (uVar11 < uVar2) {
        uVar4 = 0xffffffff;
      }
      else {
        uVar4 = (uint)(uVar11 != uVar2);
      }
    }
    if (uVar4 == 0) {
      FUN_180729cb0(lStack_70 + 0x28);
    }
    if (0xf < uStack_38) {
      func_0x000180745cac(CONCAT71(uStack_4f,cStack_50));
    }
    uVar5 = 0;
    if (uVar4 == 0) {
      do {
        uStack_18 = 0xf;
        uStack_20 = 0;
        uStack_30 = 0;
        FUN_180577de0(&uStack_30,&UNK_180770518,1);
        uVar2 = uStack_20;
        uStack_78 = uStack_78 | 1;
        puVar13 = &uStack_30;
        if (0xf < uStack_18) {
          puVar13 = (undefined1 *)CONCAT71(uStack_2f,uStack_30);
        }
        uVar11 = plVar6[2];
        if (0xf < (ulonglong)plVar6[3]) {
          plVar6 = (longlong *)*plVar6;
        }
        uVar9 = uStack_20;
        if (uVar11 < uStack_20) {
          uVar9 = uVar11;
        }
        uVar4 = uVar5;
        uStack_60 = uStack_78;
        if (uVar9 != 0) {
          uVar4 = func_0x00018074660a(plVar6,puVar13);
        }
        if (uVar4 == 0) {
          if (uVar11 < uVar2) {
            uVar4 = 0xffffffff;
          }
          else {
            uVar4 = (uint)(uVar11 != uVar2);
          }
        }
        if (uVar4 == 0) {
code_r0x000180726e2c:
          bVar15 = false;
        }
        else {
          uStack_38 = 0xf;
          uStack_40 = 0;
          cStack_50 = '\0';
          FUN_180577de0(&cStack_50,&UNK_1807ecadc,1);
          uVar2 = uStack_40;
          uStack_78 = uStack_78 | 2;
          pcVar14 = &cStack_50;
          if (0xf < uStack_38) {
            pcVar14 = (char *)CONCAT71(uStack_4f,cStack_50);
          }
          uVar11 = plStack_68[2];
          plVar6 = plStack_68;
          if (0xf < (ulonglong)plStack_68[3]) {
            plVar6 = (longlong *)*plStack_68;
          }
          uVar9 = uStack_40;
          if (uVar11 < uStack_40) {
            uVar9 = uVar11;
          }
          uVar4 = uVar5;
          if (uVar9 != 0) {
            uVar4 = func_0x00018074660a(plVar6,pcVar14);
          }
          if (uVar4 == 0) {
            if (uVar11 < uVar2) {
              uVar4 = 0xffffffff;
            }
            else {
              uVar4 = (uint)(uVar11 != uVar2);
            }
          }
          if (uVar4 == 0) goto code_r0x000180726e2c;
          bVar15 = true;
        }
        if ((uStack_78 & 2) != 0) {
          uStack_78 = uStack_78 & 0xfffffffd;
          if (0xf < uStack_38) {
            func_0x000180745cac(CONCAT71(uStack_4f,cStack_50));
          }
          uStack_38 = 0xf;
          uStack_40 = 0;
          cStack_50 = '\0';
        }
        if (((uStack_78 & 1) != 0) && (uStack_78 = uStack_78 & 0xfffffffe, 0xf < uStack_18)) {
          func_0x000180745cac(CONCAT71(uStack_2f,uStack_30));
        }
        if (bVar15) {
          cVar3 = FUN_180726be0();
        }
        else {
          cVar3 = FUN_180726990(lStack_70);
        }
        if (cVar3 == '\0') break;
        uStack_18 = 0xf;
        uStack_20 = 0;
        uStack_30 = 0;
        FUN_180577de0(&uStack_30,&UNK_180765904,1);
        uVar2 = uStack_20;
        puVar13 = &uStack_30;
        if (0xf < uStack_18) {
          puVar13 = (undefined1 *)CONCAT71(uStack_2f,uStack_30);
        }
        uVar11 = plStack_68[2];
        plVar6 = plStack_68;
        if (0xf < (ulonglong)plStack_68[3]) {
          plVar6 = (longlong *)*plStack_68;
        }
        uVar9 = uStack_20;
        if (uVar11 < uStack_20) {
          uVar9 = uVar11;
        }
        uVar4 = uVar5;
        if (uVar9 != 0) {
          uVar4 = func_0x00018074660a(plVar6,puVar13);
        }
        lVar1 = lStack_70;
        if (uVar4 == 0) {
          if (uVar11 < uVar2) {
            uVar4 = 0xffffffff;
          }
          else {
            uVar4 = (uint)(uVar11 != uVar2);
          }
        }
        bVar15 = uVar4 == 0;
        if (bVar15) {
          FUN_180729cb0(lStack_70 + 0x28);
        }
        if (0xf < uStack_18) {
          func_0x000180745cac(CONCAT71(uStack_2f,uStack_30));
        }
        if (bVar15) break;
        uStack_18 = 0xf;
        uStack_20 = 0;
        uStack_30 = bVar15;
        FUN_180577de0(&uStack_30,&UNK_1807db468,1);
        cVar3 = FUN_1807201d0(lVar1,&uStack_30);
        if (0xf < uStack_18) {
          func_0x000180745cac(CONCAT71(uStack_2f,uStack_30));
        }
        plVar6 = plStack_68;
      } while (cVar3 != '\0');
    }
    else {
      uStack_18 = 0xf;
      uStack_20 = 0;
      uStack_30 = 0;
      FUN_180577de0(&uStack_30,&UNK_1807ddeb4,1);
      uVar2 = uStack_20;
      puVar13 = &uStack_30;
      if (0xf < uStack_18) {
        puVar13 = (undefined1 *)CONCAT71(uStack_2f,uStack_30);
      }
      uVar11 = *(ulonglong *)(param_1 + 0x40);
      plVar7 = plVar6;
      if (0xf < *(ulonglong *)(param_1 + 0x48)) {
        plVar7 = (longlong *)*plVar6;
      }
      uVar9 = uStack_20;
      if (uVar11 < uStack_20) {
        uVar9 = uVar11;
      }
      uVar4 = uVar5;
      if (uVar9 != 0) {
        uVar4 = func_0x00018074660a(plVar7,puVar13);
        uVar11 = *(ulonglong *)(param_1 + 0x40);
      }
      if (uVar4 == 0) {
        if (uVar11 < uVar2) {
          uVar4 = 0xffffffff;
        }
        else {
          uVar4 = (uint)(uVar11 != uVar2);
        }
      }
      if (uVar4 == 0) {
        FUN_180729cb0(lStack_70 + 0x28);
      }
      if (0xf < uStack_18) {
        func_0x000180745cac(CONCAT71(uStack_2f,uStack_30));
      }
      if (*(int *)(lStack_70 + 0x28) - 2U < 3) {
        if ((uVar4 == 0) && (*(int *)(lStack_70 + 0x28) == 2)) {
          uStack_38 = 0xf;
          uStack_40 = 0;
          cStack_50 = '\0';
          FUN_180577f30(&cStack_50,plVar6,0,0xffffffffffffffff);
          pcVar14 = (char *)CONCAT71(uStack_4f,cStack_50);
          pcVar12 = &cStack_50;
          if (0xf < uStack_38) {
            pcVar12 = pcVar14;
          }
          pcVar12 = pcVar12 + uStack_40;
          pcVar8 = &cStack_50;
          if (0xf < uStack_38) {
            pcVar8 = pcVar14;
          }
          if (pcVar8 != pcVar12) {
            do {
              if ((byte)(*pcVar8 + 0xbfU) < 0x1a) {
                *pcVar8 = *pcVar8 + ' ';
              }
              pcVar8 = pcVar8 + 1;
            } while (pcVar8 != pcVar12);
            pcVar14 = (char *)CONCAT71(uStack_4f,cStack_50);
          }
          uVar11 = uStack_38;
          uVar2 = uStack_40;
          pcVar12 = &cStack_50;
          if (0xf < uStack_38) {
            pcVar12 = pcVar14;
          }
          uVar9 = 3;
          if (uStack_40 < 3) {
            uVar9 = uStack_40;
          }
          uVar4 = uVar5;
          if (uVar9 != 0) {
            uVar4 = func_0x00018074660a(pcVar12,&UNK_1807ca238);
            pcVar14 = (char *)CONCAT71(uStack_4f,cStack_50);
          }
          if (uVar4 == 0) {
            if (uVar2 < 3) {
              uVar4 = 0xffffffff;
            }
            else {
              uVar4 = (uint)(uVar2 != 3);
            }
          }
          if (uVar4 != 0) {
            pcVar12 = &cStack_50;
            if (0xf < uVar11) {
              pcVar12 = pcVar14;
            }
            uVar9 = 8;
            if (uVar2 < 8) {
              uVar9 = uVar2;
            }
            uVar4 = uVar5;
            if (uVar9 != 0) {
              uVar4 = func_0x00018074660a(pcVar12,&UNK_180770730);
              pcVar14 = (char *)CONCAT71(uStack_4f,cStack_50);
            }
            if (uVar4 == 0) {
              if (uVar2 < 8) {
                uVar4 = 0xffffffff;
              }
              else {
                uVar4 = (uint)(uVar2 != 8);
              }
            }
            if (uVar4 != 0) {
              pcVar12 = &cStack_50;
              if (0xf < uVar11) {
                pcVar12 = pcVar14;
              }
              uVar9 = 3;
              if (uVar2 < 3) {
                uVar9 = uVar2;
              }
              if (uVar9 != 0) {
                uVar5 = func_0x00018074660a(pcVar12,&UNK_1807ca230,uVar9);
                pcVar14 = (char *)CONCAT71(uStack_4f,cStack_50);
              }
              if (uVar5 == 0) {
                if (uVar2 < 3) {
                  uVar5 = 0xffffffff;
                }
                else {
                  uVar5 = (uint)(uVar2 != 3);
                }
              }
              if (uVar5 != 0) {
                uVar10 = FUN_1805fb7b0(&uStack_30,&UNK_180770740,&cStack_50);
                FUN_180726130(lStack_70,*(undefined4 *)(lStack_70 + 0x50),
                              *(undefined4 *)(lStack_70 + 0x54),uVar10);
                if (0xf < uStack_18) {
                  func_0x000180745cac(CONCAT71(uStack_2f,uStack_30));
                }
                if (0xf < uStack_38) {
                  func_0x000180745cac(CONCAT71(uStack_4f,cStack_50));
                }
                goto code_r0x000180727263;
              }
            }
          }
          if (0xf < uVar11) {
            func_0x000180745cac(pcVar14);
          }
        }
        FUN_180729cb0(lStack_70 + 0x28);
      }
    }
  }
code_r0x000180727263:
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_98);
  return;
}

