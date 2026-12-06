
int FUN_180619f10(undefined8 param_1,longlong *param_2,longlong param_3,longlong param_4,
                 longlong *param_5)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong lVar4;
  longlong lVar5;
  longlong *plVar6;
  char cVar7;
  undefined4 uVar8;
  int iVar9;
  undefined8 uVar10;
  undefined8 *puVar11;
  longlong lVar12;
  undefined8 in_stack_ffffffffffffffb8;
  undefined4 uVar13;
  longlong lStack_30;
  longlong *plStack_28;
  
  uVar13 = (undefined4)((ulonglong)in_stack_ffffffffffffffb8 >> 0x20);
  lVar4 = *param_2;
  lVar12 = -1;
  if ((param_2[1] - lVar4 & 0xffffffffffffffe0U) == 0x60) {
    puVar11 = (undefined8 *)(lVar4 + 0x20);
    if (0xf < *(ulonglong *)(lVar4 + 0x38)) {
      puVar11 = (undefined8 *)*puVar11;
    }
    uVar8 = atoi(puVar11);
    puVar11 = (undefined8 *)(*param_2 + 0x40);
    if (0xf < *(ulonglong *)(*param_2 + 0x58)) {
      puVar11 = (undefined8 *)*puVar11;
    }
    iVar9 = atoi(puVar11);
    if (iVar9 < 0) {
      cVar7 = FUN_18057a5b0(4);
      if (cVar7 != '\0') {
        uVar10 = FUN_18057a310();
        FUN_18057a4b0(uVar10,4,&UNK_1807defc8,&UNK_1807df008,0xaa3,uVar8,CONCAT44(uVar13,iVar9));
      }
      iVar9 = -0x1fffffff;
    }
    else {
      if ((uRam000000018087957c & 1) == 0) {
        uRam000000018087957c = uRam000000018087957c | 1;
        FUN_1805d2e40();
        FUN_180745c88(&UNK_18075ec30);
      }
      FUN_1805dd580(0x180879580,&lStack_30,uVar8);
      if (lStack_30 == 0) {
        cVar7 = FUN_18057a5b0(4);
        if (cVar7 != '\0') {
          uVar10 = FUN_18057a310();
          FUN_18057a4b0(uVar10,4,&UNK_1807def80,&UNK_1807df008,0xaaa,uVar8);
        }
        iVar9 = -0x1ffffcea;
      }
      else {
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
        plVar6 = plRam0000000180879370;
        lVar4 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
        }
        if (lVar4 == 0) {
          if (plVar6 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar6 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar6)(plVar6);
              LOCK();
              piVar2 = (int *)((longlong)plVar6 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar6 + 8))(plVar6);
              }
            }
          }
        }
        else {
          iVar3 = *(int *)(lVar4 + 0x40);
          if (plVar6 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar6 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar6)(plVar6);
              LOCK();
              piVar2 = (int *)((longlong)plVar6 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar6 + 8))(plVar6);
              }
            }
          }
          if (iVar3 < 2) {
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
            FUN_18057a4b0(0x180879360,1,&UNK_1807df118,&UNK_1807df008,0xaaf);
          }
        }
        iVar9 = (**(code **)(*(longlong *)(lStack_30 + 0x218) + 0x30))
                          ((longlong *)(lStack_30 + 0x218),iVar9);
        plVar6 = plStack_28;
        if (iVar9 == 0) {
          if (plStack_28 != (longlong *)0x0) {
            LOCK();
            plVar1 = plStack_28 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plStack_28)(plStack_28);
              LOCK();
              piVar2 = (int *)((longlong)plVar6 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plStack_28 + 8))();
              }
            }
          }
          _snprintf(param_3,param_4 + -1,&UNK_1807d7774);
          goto code_r0x00018061a2e0;
        }
        cVar7 = FUN_18057a5b0(4);
        if (cVar7 != '\0') {
          uVar10 = FUN_18057a310();
          FUN_18057a4b0(uVar10,4,&UNK_1807df0e0,&UNK_1807df008,0xab3);
        }
      }
      plVar6 = plStack_28;
      if (plStack_28 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_28 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_28)(plStack_28);
          LOCK();
          piVar2 = (int *)((longlong)plVar6 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_28 + 8))();
          }
        }
      }
    }
  }
  else {
    iVar9 = -0x1ffffef7;
    cVar7 = FUN_18057a5b0(4);
    if (cVar7 != '\0') {
      lVar4 = param_2[1];
      lVar5 = *param_2;
      uVar10 = FUN_18057a310();
      FUN_18057a4b0(uVar10,4,&UNK_1807deda0,&UNK_1807df008,0xa9d,3,lVar4 - lVar5 >> 5);
    }
  }
  _snprintf(param_3,param_4 + -1,&UNK_1807d7c04,iVar9);
code_r0x00018061a2e0:
  do {
    lVar12 = lVar12 + 1;
  } while (*(char *)(lVar12 + param_3) != '\0');
  *param_5 = lVar12;
  return iVar9;
}

