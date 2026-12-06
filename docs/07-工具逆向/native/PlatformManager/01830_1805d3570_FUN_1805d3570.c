
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805d3570(longlong param_1,undefined8 *param_2,undefined4 param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  longlong lVar4;
  undefined4 uVar5;
  char cVar6;
  undefined4 uVar7;
  int iVar8;
  undefined8 uVar9;
  code *pcVar10;
  uint uVar11;
  longlong lVar12;
  undefined *puVar14;
  undefined1 auStack_e8 [32];
  undefined4 uStack_c8;
  undefined4 uStack_c0;
  uint uStack_b8;
  longlong *plStack_a0;
  undefined8 *puStack_98;
  undefined8 uStack_90;
  char acStack_88 [64];
  ulonglong uStack_48;
  longlong lVar13;
  
  uStack_90 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  puStack_98 = param_2;
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar9 = FUN_18057a310();
    uStack_c8 = 0x94;
    FUN_18057a4b0(uVar9,2,&UNK_1807d5360,&UNK_1807d5390);
  }
  lVar13 = param_2[1];
  uVar9 = *param_2;
  if (lVar13 != 0) {
    LOCK();
    *(int *)(lVar13 + 8) = *(int *)(lVar13 + 8) + 1;
    UNLOCK();
  }
  plVar3 = *(longlong **)(param_1 + 0x7d488);
  *(longlong *)(param_1 + 0x7d488) = lVar13;
  *(undefined8 *)(param_1 + 0x7d480) = uVar9;
  plStack_a0 = plVar3;
  if (plVar3 != (longlong *)0x0) {
    LOCK();
    plVar1 = plVar3 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plVar3)(plVar3);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_a0 + 8))();
      }
    }
  }
  *(undefined4 *)(param_1 + 0x7d508) = param_3;
  FUN_1805d3f00(param_1);
  if ((uRam000000018087945c & 1) == 0) {
    uRam000000018087945c = uRam000000018087945c | 1;
    FUN_180745c88(&UNK_18075e740);
  }
  uVar7 = FUN_180591370();
  (**(code **)(*(longlong *)(param_1 + 0x7d490) + 8))((longlong *)(param_1 + 0x7d490),uVar7);
  if ((uRam00000001808793b0 & 1) == 0) {
    uRam00000001808793b0 = uRam00000001808793b0 | 1;
    uRam0000000180879360 = 1;
    lRam0000000180879368 = 0;
    plRam0000000180879370 = (longlong *)0x0;
    uRam0000000180879378 = 0;
    uRam0000000180879380 = 0;
    uRam0000000180879388 = 0;
    uRam0000000180879390 = 0;
    uRam0000000180879398 = 0;
    uRam00000001808793a0 = 0;
    FUN_180745c88(&UNK_18075e4e0);
  }
  plVar3 = plRam0000000180879370;
  lVar13 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
  }
  if (lVar13 == 0) {
    if (plVar3 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar3 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar3)(plVar3);
        LOCK();
        piVar2 = (int *)((longlong)plVar3 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar3 + 8))(plVar3);
        }
      }
    }
  }
  else {
    iVar8 = *(int *)(lVar13 + 0x40);
    if (plVar3 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar3 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar3)(plVar3);
        LOCK();
        piVar2 = (int *)((longlong)plVar3 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar3 + 8))(plVar3);
        }
      }
    }
    if (iVar8 < 3) {
      if ((uRam00000001808793b0 & 1) == 0) {
        uRam00000001808793b0 = uRam00000001808793b0 | 1;
        uRam0000000180879360 = 1;
        lRam0000000180879368 = 0;
        plRam0000000180879370 = (longlong *)0x0;
        uRam0000000180879378 = 0;
        uRam0000000180879380 = 0;
        uRam0000000180879388 = 0;
        uRam0000000180879390 = 0;
        uRam0000000180879398 = 0;
        uRam00000001808793a0 = 0;
        FUN_180745c88(&UNK_18075e4e0);
      }
      uStack_c8 = 0xcc;
      FUN_18057a4b0(0x180879360,2,&UNK_1807d5340,&UNK_1807d5390);
    }
  }
  iVar8 = FUN_18063bc40(param_1 + 0x7d510,param_1 + 0x7d438);
  if (iVar8 == 0) {
    if ((uRam00000001808f6ae8 & 1) == 0) {
      uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
      FUN_180602280();
      FUN_180745c88(&UNK_18075ed20);
    }
    uVar5 = uRam0000000180976730;
    uVar7 = uRam000000018097672c;
    acStack_88[0] = '\0';
    acStack_88[1] = '\0';
    acStack_88[2] = '\0';
    acStack_88[3] = '\0';
    acStack_88[4] = '\0';
    acStack_88[5] = '\0';
    acStack_88[6] = '\0';
    acStack_88[7] = '\0';
    acStack_88[8] = '\0';
    acStack_88[9] = '\0';
    acStack_88[10] = '\0';
    acStack_88[0xb] = '\0';
    acStack_88[0xc] = '\0';
    acStack_88[0xd] = '\0';
    acStack_88[0xe] = '\0';
    acStack_88[0xf] = '\0';
    acStack_88[0x10] = '\0';
    acStack_88[0x11] = '\0';
    acStack_88[0x12] = '\0';
    acStack_88[0x13] = '\0';
    acStack_88[0x14] = '\0';
    acStack_88[0x15] = '\0';
    acStack_88[0x16] = '\0';
    acStack_88[0x17] = '\0';
    acStack_88[0x18] = '\0';
    acStack_88[0x19] = '\0';
    acStack_88[0x1a] = '\0';
    acStack_88[0x1b] = '\0';
    acStack_88[0x1c] = '\0';
    acStack_88[0x1d] = '\0';
    acStack_88[0x1e] = '\0';
    acStack_88[0x1f] = '\0';
    acStack_88[0x20] = '\0';
    acStack_88[0x21] = '\0';
    acStack_88[0x22] = '\0';
    acStack_88[0x23] = '\0';
    acStack_88[0x24] = '\0';
    acStack_88[0x25] = '\0';
    acStack_88[0x26] = '\0';
    acStack_88[0x27] = '\0';
    acStack_88[0x28] = '\0';
    acStack_88[0x29] = '\0';
    acStack_88[0x2a] = '\0';
    acStack_88[0x2b] = '\0';
    acStack_88[0x2c] = '\0';
    acStack_88[0x2d] = '\0';
    acStack_88[0x2e] = '\0';
    acStack_88[0x2f] = '\0';
    acStack_88[0x30] = '\0';
    acStack_88[0x31] = '\0';
    acStack_88[0x32] = '\0';
    acStack_88[0x33] = '\0';
    acStack_88[0x34] = '\0';
    acStack_88[0x35] = '\0';
    acStack_88[0x36] = '\0';
    acStack_88[0x37] = '\0';
    acStack_88[0x38] = '\0';
    acStack_88[0x39] = '\0';
    acStack_88[0x3a] = '\0';
    acStack_88[0x3b] = '\0';
    acStack_88[0x3c] = '\0';
    acStack_88[0x3d] = '\0';
    acStack_88[0x3e] = '\0';
    acStack_88[0x3f] = 0;
    if ((uRam00000001809767c4 & 1) == 0) {
      uRam00000001809767c4 = uRam00000001809767c4 | 1;
      FUN_1806a07f0();
      FUN_180745c88(&UNK_18075f4b0);
    }
    uVar11 = (uint)bRam0000000180976880;
    GetCurrentProcessId();
    uStack_c0 = uVar7;
    uStack_c8 = uVar5;
    uStack_b8 = uVar11;
    _snprintf(acStack_88,0x3f,&UNK_1807d5438);
    lVar13 = -1;
    do {
      lVar12 = lVar13 + 1;
      lVar4 = lVar13 + 1;
      lVar13 = lVar12;
    } while (acStack_88[lVar4] != '\0');
    if ((*(longlong *)(param_1 + 0x7d510) == 0) ||
       (pcVar10 = (code *)GetProcAddress(*(longlong *)(param_1 + 0x7d510),&UNK_1807e3af8),
       pcVar10 == (code *)0x0)) {
      if ((uRam00000001808793b0 & 1) == 0) {
        uRam00000001808793b0 = uRam00000001808793b0 | 1;
        uRam0000000180879360 = 1;
        lRam0000000180879368 = 0;
        plRam0000000180879370 = (longlong *)0x0;
        uRam0000000180879378 = 0;
        uRam0000000180879380 = 0;
        uRam0000000180879388 = 0;
        uRam0000000180879390 = 0;
        uRam0000000180879398 = 0;
        uRam00000001808793a0 = 0;
        FUN_180745c88(&UNK_18075e4e0);
      }
      plVar3 = plRam0000000180879370;
      lVar13 = lRam0000000180879368;
      if (plRam0000000180879370 != (longlong *)0x0) {
        LOCK();
        *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
        UNLOCK();
      }
      if (lVar13 == 0) {
        if (plVar3 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar3 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar3)(plVar3);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar3 + 8))(plVar3);
            }
          }
        }
      }
      else {
        iVar8 = *(int *)(lVar13 + 0x40);
        if (plVar3 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar3 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar3)(plVar3);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar3 + 8))(plVar3);
            }
          }
        }
        if (iVar8 < 5) {
          if ((uRam00000001808793b0 & 1) == 0) {
            uRam00000001808793b0 = uRam00000001808793b0 | 1;
            uRam0000000180879360 = 1;
            lRam0000000180879368 = 0;
            plRam0000000180879370 = (longlong *)0x0;
            uRam0000000180879378 = 0;
            uRam0000000180879380 = 0;
            uRam0000000180879388 = 0;
            uRam0000000180879390 = 0;
            uRam0000000180879398 = 0;
            uRam00000001808793a0 = 0;
            FUN_180745c88(&UNK_18075e4e0);
          }
          uStack_c0 = GetLastError();
          uStack_c8 = 0x41;
          FUN_18057a4b0(0x180879360,4,&UNK_1807e3c38,&UNK_1807e3c18);
        }
      }
    }
    else {
      iVar8 = (*pcVar10)(acStack_88,lVar12);
      if (iVar8 == 0) {
        if ((uRam00000001808793b0 & 1) == 0) {
          uRam00000001808793b0 = uRam00000001808793b0 | 1;
          uRam0000000180879360 = 1;
          lRam0000000180879368 = 0;
          plRam0000000180879370 = (longlong *)0x0;
          uRam0000000180879378 = 0;
          uRam0000000180879380 = 0;
          uRam0000000180879388 = 0;
          uRam0000000180879390 = 0;
          uRam0000000180879398 = 0;
          uRam00000001808793a0 = 0;
          FUN_180745c88(&UNK_18075e4e0);
        }
        plVar3 = plRam0000000180879370;
        lVar13 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
        }
        if (lVar13 == 0) {
          if (plVar3 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar3 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar3)(plVar3);
              LOCK();
              piVar2 = (int *)((longlong)plVar3 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar3 + 8))(plVar3);
              }
            }
          }
        }
        else {
          iVar8 = *(int *)(lVar13 + 0x40);
          if (plVar3 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar3 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar3)(plVar3);
              LOCK();
              piVar2 = (int *)((longlong)plVar3 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar3 + 8))(plVar3);
              }
            }
          }
          if (iVar8 < 3) {
            if ((uRam00000001808793b0 & 1) == 0) {
              uRam00000001808793b0 = uRam00000001808793b0 | 1;
              uRam0000000180879360 = 1;
              lRam0000000180879368 = 0;
              plRam0000000180879370 = (longlong *)0x0;
              uRam0000000180879378 = 0;
              uRam0000000180879380 = 0;
              uRam0000000180879388 = 0;
              uRam0000000180879390 = 0;
              uRam0000000180879398 = 0;
              uRam00000001808793a0 = 0;
              FUN_180745c88(&UNK_18075e4e0);
            }
            uStack_c8 = 0xe0;
            FUN_18057a4b0(0x180879360,2,&UNK_1807d53e8,&UNK_1807d5390);
          }
        }
        iVar8 = FUN_18063c1d0(param_1 + 0x7d510);
        if (iVar8 == 0) {
          if ((uRam00000001808793b0 & 1) == 0) {
            uRam00000001808793b0 = uRam00000001808793b0 | 1;
            uRam0000000180879360 = 1;
            lRam0000000180879368 = 0;
            plRam0000000180879370 = (longlong *)0x0;
            uRam0000000180879378 = 0;
            uRam0000000180879380 = 0;
            uRam0000000180879388 = 0;
            uRam0000000180879390 = 0;
            uRam0000000180879398 = 0;
            uRam00000001808793a0 = 0;
            FUN_180745c88(&UNK_18075e4e0);
          }
          plVar3 = plRam0000000180879370;
          lVar13 = lRam0000000180879368;
          if (plRam0000000180879370 != (longlong *)0x0) {
            LOCK();
            *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
            UNLOCK();
          }
          if (lVar13 == 0) {
            if (plVar3 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar3 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar3)(plVar3);
                LOCK();
                piVar2 = (int *)((longlong)plVar3 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar3 + 8))(plVar3);
                }
              }
            }
          }
          else {
            iVar8 = *(int *)(lVar13 + 0x40);
            if (plVar3 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar3 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar3)(plVar3);
                LOCK();
                piVar2 = (int *)((longlong)plVar3 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar3 + 8))(plVar3);
                }
              }
            }
            if (iVar8 < 3) {
              if ((uRam00000001808793b0 & 1) == 0) {
                uRam00000001808793b0 = uRam00000001808793b0 | 1;
                uRam0000000180879360 = 1;
                lRam0000000180879368 = 0;
                plRam0000000180879370 = (longlong *)0x0;
                uRam0000000180879378 = 0;
                uRam0000000180879380 = 0;
                uRam0000000180879388 = 0;
                uRam0000000180879390 = 0;
                uRam0000000180879398 = 0;
                uRam00000001808793a0 = 0;
                FUN_180745c88(&UNK_18075e4e0);
              }
              uStack_c8 = 0xe8;
              FUN_18057a4b0(0x180879360,2,&UNK_1807d54f0,&UNK_1807d5390);
            }
          }
          goto code_r0x0001805d3dc0;
        }
        cVar6 = FUN_18057a5b0(4);
        if (cVar6 != '\0') {
          uVar9 = FUN_18057a310();
          uStack_c8 = 0xe5;
          puVar14 = &UNK_1807d53b0;
          goto code_r0x0001805d3da4;
        }
        goto code_r0x0001805d3db8;
      }
    }
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar9 = FUN_18057a310();
      uStack_c8 = 0xdd;
      puVar14 = &UNK_1807d5410;
      goto code_r0x0001805d3da4;
    }
  }
  else {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar9 = FUN_18057a310();
      uStack_c8 = 0xd1;
      puVar14 = &UNK_1807d5318;
code_r0x0001805d3da4:
      FUN_18057a4b0(uVar9,4,puVar14,&UNK_1807d5390);
    }
  }
code_r0x0001805d3db8:
  FUN_1805d3e50(param_1);
code_r0x0001805d3dc0:
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar9 = FUN_18057a310();
    uStack_c8 = 0xf0;
    FUN_18057a4b0(uVar9,2,&UNK_1807d54c0,&UNK_1807d5390);
  }
  plVar3 = (longlong *)param_2[1];
  if (plVar3 != (longlong *)0x0) {
    LOCK();
    plVar1 = plVar3 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plVar3)(plVar3);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plVar3 + 8))(plVar3);
      }
    }
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_e8);
  return;
}

