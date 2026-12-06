
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18061a320(undefined8 param_1,longlong *param_2,longlong param_3,longlong param_4,
                  longlong *param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  int iVar7;
  int iVar8;
  undefined4 uVar9;
  undefined8 uVar10;
  undefined8 *puVar11;
  undefined1 *puVar12;
  longlong lVar13;
  longlong lVar14;
  undefined1 auStack_c8 [32];
  undefined4 uStack_a8;
  int iStack_a0;
  undefined1 *puStack_98;
  int iStack_90;
  longlong lStack_88;
  longlong *plStack_80;
  longlong lStack_78;
  longlong *plStack_70;
  undefined8 uStack_68;
  undefined1 uStack_60;
  undefined7 uStack_5f;
  undefined8 uStack_50;
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_68 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  plStack_70 = param_5;
  lVar13 = *param_2;
  lVar14 = -1;
  lStack_78 = param_4;
  if ((param_2[1] - lVar13 & 0xffffffffffffffe0U) == 0x80) {
    puVar11 = (undefined8 *)(lVar13 + 0x20);
    if (0xf < *(ulonglong *)(lVar13 + 0x38)) {
      puVar11 = (undefined8 *)*puVar11;
    }
    iVar6 = atoi(puVar11);
    puVar11 = (undefined8 *)(*param_2 + 0x40);
    if (0xf < *(ulonglong *)(*param_2 + 0x58)) {
      puVar11 = (undefined8 *)*puVar11;
    }
    iVar7 = atoi(puVar11);
    uStack_48 = 0xf;
    uStack_50 = 0;
    uStack_60 = 0;
    FUN_180577f30(&uStack_60,*param_2 + 0x60,0,0xffffffffffffffff);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    iVar8 = FUN_1805e5c10(0x180879580,iVar6,iVar7,&uStack_60);
    if (iVar8 == 0) {
      if ((uRam000000018087957c & 1) == 0) {
        uRam000000018087957c = uRam000000018087957c | 1;
        FUN_1805d2e40();
        FUN_180745c88(&UNK_18075ec30);
      }
      FUN_1805dd580(0x180879580,&lStack_88,iVar6);
      lVar13 = lStack_88;
      if (lStack_88 != 0) {
        if (iVar7 == 4) {
          puVar12 = &uStack_60;
          if (0xf < uStack_48) {
            puVar12 = (undefined1 *)CONCAT71(uStack_5f,uStack_60);
          }
          iVar6 = atoi(puVar12);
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
          plVar4 = plRam0000000180879370;
          lVar3 = lRam0000000180879368;
          if (plRam0000000180879370 != (longlong *)0x0) {
            LOCK();
            *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
            UNLOCK();
            lVar13 = lStack_88;
          }
          if (lVar3 == 0) {
            if (plVar4 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar4 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              lVar13 = lStack_88;
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar4)(plVar4);
                LOCK();
                piVar2 = (int *)((longlong)plVar4 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                lVar13 = lStack_88;
                if (*piVar2 == 0) {
                  (**(code **)(*plVar4 + 8))(plVar4);
                  lVar13 = lStack_88;
                }
              }
            }
          }
          else {
            iVar7 = *(int *)(lVar3 + 0x40);
            if (plVar4 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar4 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar4)(plVar4);
                LOCK();
                piVar2 = (int *)((longlong)plVar4 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar4 + 8))(plVar4);
                }
              }
            }
            lVar13 = lStack_88;
            if (iVar7 < 3) {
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
              puStack_98 = (undefined1 *)CONCAT44(puStack_98._4_4_,(uint)(iVar6 == 1));
              iStack_a0 = *(int *)(lStack_88 + 0x1a0);
              uStack_a8 = 0x129;
              FUN_18057a4b0(0x180879360,2,&UNK_1807eb640,&UNK_1807eb6d8);
              lVar13 = lStack_88;
            }
          }
          *(uint *)(lVar13 + 0x2a4) = (uint)(iVar6 == 1);
        }
        else if (iVar7 == 8) {
          puVar12 = &uStack_60;
          if (0xf < uStack_48) {
            puVar12 = (undefined1 *)CONCAT71(uStack_5f,uStack_60);
          }
          uVar9 = atoi(puVar12);
          cVar5 = FUN_18057a5b0(2);
          if (cVar5 != '\0') {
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
            puStack_98 = (undefined1 *)CONCAT44(puStack_98._4_4_,uVar9);
            iStack_a0 = *(int *)(lStack_88 + 0x1a0);
            uStack_a8 = 0x202;
            FUN_18057a4b0(0x180879360,2,&UNK_1807eb928,&UNK_1807eb900);
          }
          *(undefined4 *)(lStack_88 + 0x2a8) = uVar9;
        }
        plVar4 = plStack_80;
        if (plStack_80 != (longlong *)0x0) {
          LOCK();
          plVar1 = plStack_80 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plStack_80)(plStack_80);
            LOCK();
            piVar2 = (int *)((longlong)plVar4 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plStack_80 + 8))();
            }
          }
        }
        if (0xf < uStack_48) {
          __3_YAXPEAX_Z(CONCAT71(uStack_5f,uStack_60));
        }
        _snprintf(param_3,lStack_78 + -1,&UNK_1807d7774);
        goto code_r0x00018061a870;
      }
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar10 = FUN_18057a310();
        uStack_a8 = 0xad2;
        iStack_a0 = iVar6;
        FUN_18057a4b0(uVar10,4,&UNK_1807df1d0,&UNK_1807df0b0);
      }
      plVar4 = plStack_80;
      iVar8 = -0x1ffffcea;
      if (plStack_80 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_80 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_80)(plStack_80);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_80 + 8))();
          }
        }
      }
    }
    else {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        puVar12 = &uStack_60;
        if (0xf < uStack_48) {
          puVar12 = (undefined1 *)CONCAT71(uStack_5f,uStack_60);
        }
        uVar10 = FUN_18057a310();
        uStack_a8 = 0xacb;
        iStack_a0 = iVar7;
        puStack_98 = puVar12;
        iStack_90 = iVar6;
        FUN_18057a4b0(uVar10,4,&UNK_1807df070,&UNK_1807df0b0);
      }
    }
    if (0xf < uStack_48) {
      __3_YAXPEAX_Z(CONCAT71(uStack_5f,uStack_60));
    }
  }
  else {
    iVar8 = -0x1ffffef7;
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      lVar13 = param_2[1];
      lVar3 = *param_2;
      uVar10 = FUN_18057a310();
      iStack_a0 = 4;
      uStack_a8 = 0xac3;
      puStack_98 = (undefined1 *)(lVar13 - lVar3 >> 5);
      FUN_18057a4b0(uVar10,4,&UNK_1807deda0,&UNK_1807df0b0);
    }
  }
  _snprintf(param_3,lStack_78 + -1,&UNK_1807d7c04,iVar8);
code_r0x00018061a870:
  do {
    lVar14 = lVar14 + 1;
  } while (*(char *)(param_3 + lVar14) != '\0');
  *plStack_70 = lVar14;
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_c8);
  return;
}

