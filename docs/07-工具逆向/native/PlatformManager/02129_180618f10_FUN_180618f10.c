
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180618f10(undefined8 param_1,longlong *param_2,longlong param_3,longlong param_4,
                  longlong *param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong *plVar4;
  char cVar5;
  undefined4 uVar6;
  int iVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  longlong lVar10;
  longlong lVar11;
  undefined1 auStack_c8 [32];
  undefined4 uStack_a8;
  char *pcStack_a0;
  longlong lStack_98;
  longlong *plStack_90;
  longlong *plStack_88;
  undefined8 uStack_80;
  char acStack_78 [32];
  ulonglong uStack_58;
  
  uStack_80 = 0xfffffffffffffffe;
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  plStack_88 = param_5;
  cVar5 = FUN_18057a5b0(2);
  if (cVar5 != '\0') {
    uVar8 = FUN_18057a310();
    uStack_a8 = 0x9ee;
    FUN_18057a4b0(uVar8,2,&UNK_1807debf8,&UNK_1807dea48);
  }
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  cVar5 = FUN_1805f5520(0x180879580);
  lVar10 = -1;
  if (cVar5 == '\0') {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar8 = FUN_18057a310();
      uStack_a8 = 0x9f6;
      FUN_18057a4b0(uVar8,4,&UNK_1807cca48,&UNK_1807dea48);
    }
    iVar7 = -0x1ffff8e8;
  }
  else {
    lVar3 = *param_2;
    if ((param_2[1] - lVar3 & 0xffffffffffffffe0U) == 0x40) {
      puVar9 = (undefined8 *)(lVar3 + 0x20);
      if (0xf < *(ulonglong *)(lVar3 + 0x38)) {
        puVar9 = (undefined8 *)*puVar9;
      }
      uVar6 = atoi(puVar9);
      if ((uRam000000018087957c & 1) == 0) {
        uRam000000018087957c = uRam000000018087957c | 1;
        FUN_1805d2e40();
        FUN_180745c88(&UNK_18075ec30);
      }
      FUN_1805dd580(0x180879580,&lStack_98,uVar6);
      if (lStack_98 == 0) {
        cVar5 = FUN_18057a5b0(4);
        if (cVar5 != '\0') {
          uVar8 = FUN_18057a310();
          pcStack_a0 = (char *)CONCAT44(pcStack_a0._4_4_,uVar6);
          uStack_a8 = 0xa06;
          FUN_18057a4b0(uVar8,4,&UNK_1807deb60,&UNK_1807dea48);
        }
        iVar7 = -0x1ffffcea;
      }
      else {
        iVar7 = (**(code **)(*(longlong *)(lStack_98 + 0x218) + 8))
                          ((longlong *)(lStack_98 + 0x218),cVar5);
        if (iVar7 == 0) {
          acStack_78[0] = '\0';
          acStack_78[1] = '\0';
          acStack_78[2] = '\0';
          acStack_78[3] = '\0';
          acStack_78[4] = '\0';
          acStack_78[5] = '\0';
          acStack_78[6] = '\0';
          acStack_78[7] = '\0';
          acStack_78[8] = '\0';
          acStack_78[9] = '\0';
          acStack_78[10] = '\0';
          acStack_78[0xb] = '\0';
          acStack_78[0xc] = '\0';
          acStack_78[0xd] = '\0';
          acStack_78[0xe] = '\0';
          acStack_78[0xf] = '\0';
          acStack_78[0x10] = '\0';
          acStack_78[0x11] = '\0';
          acStack_78[0x12] = '\0';
          acStack_78[0x13] = '\0';
          acStack_78[0x14] = '\0';
          acStack_78[0x15] = '\0';
          acStack_78[0x16] = '\0';
          acStack_78[0x17] = '\0';
          acStack_78[0x18] = '\0';
          acStack_78[0x19] = '\0';
          acStack_78[0x1a] = '\0';
          acStack_78[0x1b] = '\0';
          acStack_78[0x1c] = '\0';
          acStack_78[0x1d] = '\0';
          acStack_78[0x1e] = '\0';
          acStack_78[0x1f] = 0;
          uStack_a8 = uVar6;
          _snprintf(acStack_78,0x1f,&UNK_1807cc7a0,0x7d9);
          lVar3 = -1;
          do {
            lVar11 = lVar3;
            lVar3 = lVar11 + 1;
          } while (acStack_78[lVar11 + 1] != '\0');
          iVar7 = FUN_1806203a0(param_1,acStack_78,lVar11 + 2,1);
          plVar4 = plStack_90;
          if (iVar7 == 0) {
            if (plStack_90 != (longlong *)0x0) {
              LOCK();
              plVar1 = plStack_90 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*plStack_90)(plStack_90);
                LOCK();
                piVar2 = (int *)((longlong)plVar4 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plStack_90 + 8))();
                }
              }
            }
            _snprintf(param_3,param_4 + -1,&UNK_1807d7774);
            goto code_r0x000180619290;
          }
          cVar5 = FUN_18057a5b0(4);
          if (cVar5 != '\0') {
            uVar8 = FUN_18057a310();
            pcStack_a0 = acStack_78;
            uStack_a8 = 0xa18;
            FUN_18057a4b0(uVar8,4,&UNK_1807decc0,&UNK_1807dea48);
          }
        }
        else {
          cVar5 = FUN_18057a5b0(4);
          if (cVar5 != '\0') {
            uVar8 = FUN_18057a310();
            uStack_a8 = 0xa0f;
            FUN_18057a4b0(uVar8,4,&UNK_1807deb20,&UNK_1807dea48);
          }
        }
      }
      plVar4 = plStack_90;
      if (plStack_90 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_90 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_90)(plStack_90);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_90 + 8))();
          }
        }
      }
    }
    else {
      iVar7 = -0x1ffffef7;
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        lVar3 = param_2[1];
        lVar11 = *param_2;
        uVar8 = FUN_18057a310();
        uStack_a8 = 0x9fe;
        pcStack_a0 = (char *)(lVar3 - lVar11 >> 5);
        FUN_18057a4b0(uVar8,4,&UNK_1807debb0,&UNK_1807dea48);
      }
    }
  }
  _snprintf(param_3,param_4 + -1,&UNK_1807d7c04,iVar7);
code_r0x000180619290:
  do {
    lVar10 = lVar10 + 1;
  } while (*(char *)(param_3 + lVar10) != '\0');
  *plStack_88 = lVar10;
  cVar5 = FUN_18057a5b0(2);
  if (cVar5 != '\0') {
    uVar8 = FUN_18057a310();
    uStack_a8 = 0xa1d;
    FUN_18057a4b0(uVar8,2,&UNK_1807dec88,&UNK_1807dea48);
  }
  FUN_180745b60(uStack_58 ^ (ulonglong)auStack_c8);
  return;
}

