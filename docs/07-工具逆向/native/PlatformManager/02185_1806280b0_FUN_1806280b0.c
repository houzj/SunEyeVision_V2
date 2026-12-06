
/* WARNING: Removing unreachable block (ram,0x0001806284fd) */
/* WARNING: Removing unreachable block (ram,0x000180628503) */
/* WARNING: Removing unreachable block (ram,0x000180628511) */
/* WARNING: Removing unreachable block (ram,0x000180628548) */
/* WARNING: Removing unreachable block (ram,0x00018062854e) */
/* WARNING: Removing unreachable block (ram,0x00018062855c) */

int FUN_1806280b0(undefined8 param_1,longlong *param_2,longlong param_3,longlong param_4,
                 longlong *param_5)

{
  int *piVar1;
  longlong *plVar2;
  longlong lVar3;
  longlong lVar4;
  longlong *plVar5;
  char cVar6;
  undefined4 uVar7;
  undefined4 uVar8;
  int iVar9;
  undefined8 uVar10;
  undefined8 *puVar11;
  longlong *plVar12;
  longlong lVar13;
  undefined4 uVar14;
  undefined8 in_stack_ffffffffffffff78;
  longlong lStack_70;
  longlong *plStack_68;
  longlong lStack_60;
  longlong *plStack_58;
  undefined1 auStack_50 [16];
  longlong lStack_40;
  longlong *plStack_38;
  
  uVar14 = (undefined4)((ulonglong)in_stack_ffffffffffffff78 >> 0x20);
  lVar3 = *param_2;
  lVar13 = -1;
  if ((param_2[1] - lVar3 & 0xffffffffffffffe0U) == 0x60) {
    puVar11 = (undefined8 *)(lVar3 + 0x20);
    if (0xf < *(ulonglong *)(lVar3 + 0x38)) {
      puVar11 = (undefined8 *)*puVar11;
    }
    uVar7 = atoi(puVar11);
    puVar11 = (undefined8 *)(*param_2 + 0x40);
    if (0xf < *(ulonglong *)(*param_2 + 0x58)) {
      puVar11 = (undefined8 *)*puVar11;
    }
    uVar8 = atoi(puVar11);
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
    plVar2 = plRam0000000180879370;
    lVar3 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar3 == 0) {
      if (plVar2 != (longlong *)0x0) {
        LOCK();
        plVar12 = plVar2 + 1;
        *(int *)plVar12 = (int)*plVar12 + -1;
        UNLOCK();
        if ((int)*plVar12 == 0) {
          (**(code **)*plVar2)(plVar2);
          LOCK();
          piVar1 = (int *)((longlong)plVar2 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar2 + 8))(plVar2);
          }
        }
      }
    }
    else {
      iVar9 = *(int *)(lVar3 + 0x40);
      if (plVar2 != (longlong *)0x0) {
        LOCK();
        plVar12 = plVar2 + 1;
        *(int *)plVar12 = (int)*plVar12 + -1;
        UNLOCK();
        if ((int)*plVar12 == 0) {
          (**(code **)*plVar2)(plVar2);
          LOCK();
          piVar1 = (int *)((longlong)plVar2 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar2 + 8))(plVar2);
          }
        }
      }
      if (iVar9 < 3) {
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
        FUN_18057a4b0(0x180879360,2,&UNK_1807e11f8,&UNK_1807e1218,0x14eb,uVar7,
                      CONCAT44(uVar14,uVar8));
      }
    }
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    FUN_1805d6520(0x180879580,&lStack_70,uVar7);
    if (lStack_70 == 0) {
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar10 = FUN_18057a310();
        FUN_18057a4b0(uVar10,4,&UNK_1807e11d0,&UNK_1807e1218,0x14f0,uVar7);
      }
      iVar9 = -0x1ffffcfe;
    }
    else {
      if ((uRam000000018087957c & 1) == 0) {
        uRam000000018087957c = uRam000000018087957c | 1;
        FUN_1805d2e40();
        FUN_180745c88(&UNK_18075ec30);
      }
      FUN_1805d6520(0x180879580,&lStack_60,uVar8);
      if (lStack_60 == 0) {
        cVar6 = FUN_18057a5b0(4);
        if (cVar6 != '\0') {
          uVar10 = FUN_18057a310();
          FUN_18057a4b0(uVar10,4,&UNK_1807e1288,&UNK_1807e1218,0x14f8,uVar8);
        }
        iVar9 = -0x1ffffcfe;
      }
      else {
        if ((uRam000000018087957c & 1) == 0) {
          uRam000000018087957c = uRam000000018087957c | 1;
          FUN_1805d2e40();
          FUN_180745c88(&UNK_18075ec30);
        }
        iVar9 = FUN_1805e7be0(0x180879580,uVar7,uVar8);
        plVar2 = plStack_58;
        plVar12 = plStack_68;
        if (iVar9 == 0) {
          if (plStack_58 != (longlong *)0x0) {
            LOCK();
            *(int *)(plStack_58 + 1) = (int)plStack_58[1] + 1;
            UNLOCK();
          }
          if (plStack_68 != (longlong *)0x0) {
            LOCK();
            *(int *)(plStack_68 + 1) = (int)plStack_68[1] + 1;
            UNLOCK();
          }
          uVar14 = 0;
          plStack_38 = plStack_68;
          lStack_40 = lStack_70;
          if ((uRam0000000180976944 & 1) == 0) {
            uRam0000000180976944 = uRam0000000180976944 | 1;
            puRam0000000180976948 = &UNK_1807ecd40;
            uRam0000000180976950 = 0;
            uRam0000000180976958 = 0;
            uVar14 = FUN_180745c88(FUN_18075fac0);
          }
          FUN_1806b4580(uVar14,&lStack_40,auStack_50);
          plVar5 = plStack_58;
          if (plVar2 != (longlong *)0x0) {
            LOCK();
            plVar2 = plVar2 + 1;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            plVar12 = plStack_68;
            if ((int)*plVar2 == 0) {
              (**(code **)*plStack_58)(plStack_58);
              LOCK();
              piVar1 = (int *)((longlong)plVar5 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              plVar12 = plStack_68;
              if (*piVar1 == 0) {
                (**(code **)(*plStack_58 + 8))();
                plVar12 = plStack_68;
              }
            }
          }
          plVar2 = plStack_68;
          if (plVar12 != (longlong *)0x0) {
            LOCK();
            plVar12 = plVar12 + 1;
            *(int *)plVar12 = (int)*plVar12 + -1;
            UNLOCK();
            if ((int)*plVar12 == 0) {
              (**(code **)*plStack_68)(plStack_68);
              LOCK();
              piVar1 = (int *)((longlong)plVar2 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plStack_68 + 8))();
              }
            }
          }
          _snprintf(param_3,param_4 + -1,&UNK_1807d7774);
          goto code_r0x000180628625;
        }
        cVar6 = FUN_18057a5b0(4);
        if (cVar6 != '\0') {
          uVar10 = FUN_18057a310();
          FUN_18057a4b0(uVar10,4,&UNK_1807e1258,&UNK_1807e1218,0x1500,iVar9);
        }
      }
      plVar2 = plStack_58;
      if (plStack_58 != (longlong *)0x0) {
        LOCK();
        plVar12 = plStack_58 + 1;
        *(int *)plVar12 = (int)*plVar12 + -1;
        UNLOCK();
        if ((int)*plVar12 == 0) {
          (**(code **)*plStack_58)(plStack_58);
          LOCK();
          piVar1 = (int *)((longlong)plVar2 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plStack_58 + 8))();
          }
        }
      }
    }
    plVar2 = plStack_68;
    if (plStack_68 != (longlong *)0x0) {
      LOCK();
      plVar12 = plStack_68 + 1;
      *(int *)plVar12 = (int)*plVar12 + -1;
      UNLOCK();
      if ((int)*plVar12 == 0) {
        (**(code **)*plStack_68)(plStack_68);
        LOCK();
        piVar1 = (int *)((longlong)plVar2 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plStack_68 + 8))();
        }
      }
    }
  }
  else {
    iVar9 = -0x1ffffef7;
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      lVar3 = param_2[1];
      lVar4 = *param_2;
      uVar10 = FUN_18057a310();
      FUN_18057a4b0(uVar10,4,&UNK_1807deda0,&UNK_1807e1218,0x14e7,3,lVar3 - lVar4 >> 5);
    }
  }
  _snprintf(param_3,param_4 + -1,&UNK_1807d7c04,iVar9);
code_r0x000180628625:
  do {
    lVar13 = lVar13 + 1;
  } while (*(char *)(param_3 + lVar13) != '\0');
  *param_5 = lVar13;
  return iVar9;
}

