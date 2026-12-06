
int FUN_180617c10(undefined8 param_1,longlong param_2,int param_3,longlong *param_4,longlong param_5
                 ,longlong param_6,longlong *param_7)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  undefined8 *puVar4;
  char cVar5;
  undefined4 uVar6;
  undefined8 uVar7;
  longlong lVar8;
  undefined8 *puVar9;
  longlong lVar10;
  undefined8 *puVar11;
  longlong *plVar12;
  undefined8 *puVar13;
  int iVar14;
  longlong lVar15;
  undefined *puVar16;
  longlong lStack_40;
  longlong *plStack_38;
  
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  cVar5 = FUN_1805f5520(0x180879580);
  lVar15 = -1;
  if (cVar5 == '\0') {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18057a310();
      FUN_18057a4b0(uVar7,4,&UNK_1807cca48,&UNK_1807de858,0x923);
    }
    iVar14 = -0x1ffff8e8;
  }
  else {
    puVar16 = &UNK_1807c90ad;
    iVar14 = 0;
    puVar4 = (undefined8 *)*param_4;
    if (2 < (ulonglong)(param_4[1] - (longlong)puVar4 >> 5)) {
      puVar11 = puVar4;
      if (0xf < (ulonglong)puVar4[3]) {
        puVar11 = (undefined8 *)*puVar4;
      }
      puVar13 = puVar4 + 4;
      puVar9 = puVar13;
      if (0xf < (ulonglong)puVar4[7]) {
        puVar9 = (undefined8 *)*puVar13;
      }
      lVar8 = -1;
      do {
        lVar8 = lVar8 + 1;
      } while (*(char *)((longlong)puVar9 + lVar8) != '\0');
      lVar10 = -1;
      do {
        lVar10 = lVar10 + 1;
      } while (*(char *)((longlong)puVar11 + lVar10) != '\0');
      puVar16 = (undefined *)(param_2 + 2 + lVar8 + lVar10);
      puVar11 = puVar4;
      if (0xf < (ulonglong)puVar4[3]) {
        puVar11 = (undefined8 *)*puVar4;
      }
      if (0xf < (ulonglong)puVar4[7]) {
        puVar13 = (undefined8 *)*puVar13;
      }
      lVar8 = -1;
      do {
        lVar8 = lVar8 + 1;
      } while (*(char *)((longlong)puVar11 + lVar8) != '\0');
      lVar10 = -1;
      do {
        lVar10 = lVar10 + 1;
      } while (*(char *)((longlong)puVar13 + lVar10) != '\0');
      iVar14 = ((param_3 - (int)lVar8) - (int)lVar10) + -2;
    }
    plVar12 = puVar4 + 4;
    if (0xf < (ulonglong)puVar4[7]) {
      plVar12 = (longlong *)*plVar12;
    }
    uVar6 = atoi(plVar12);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    FUN_1805dd580(0x180879580,&lStack_40,uVar6);
    if (lStack_40 == 0) {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar7 = FUN_18057a310();
        FUN_18057a4b0(uVar7,4,&UNK_1807de818,&UNK_1807de858,0x935,uVar6);
      }
      iVar14 = -0x1ffffcea;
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
      plVar12 = plRam0000000180879370;
      lVar8 = lRam0000000180879368;
      if (plRam0000000180879370 != (longlong *)0x0) {
        LOCK();
        *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
        UNLOCK();
      }
      if (lVar8 == 0) {
        if (plVar12 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar12 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar12)(plVar12);
            LOCK();
            piVar2 = (int *)((longlong)plVar12 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar12 + 8))(plVar12);
            }
          }
        }
      }
      else {
        iVar3 = *(int *)(lVar8 + 0x40);
        if (plVar12 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar12 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar12)(plVar12);
            LOCK();
            piVar2 = (int *)((longlong)plVar12 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar12 + 8))(plVar12);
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
          FUN_18057a4b0(0x180879360,1,&UNK_1807de7e8,&UNK_1807de858,0x93a,uVar6,puVar16);
        }
      }
      iVar14 = (*(code *)**(undefined8 **)(lStack_40 + 0x218))
                         ((undefined8 *)(lStack_40 + 0x218),puVar16,iVar14,cVar5);
      plVar12 = plStack_38;
      if (iVar14 == 0) {
        if (plStack_38 != (longlong *)0x0) {
          LOCK();
          plVar1 = plStack_38 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plStack_38)(plStack_38);
            LOCK();
            piVar2 = (int *)((longlong)plVar12 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plStack_38 + 8))();
            }
          }
        }
        _snprintf(param_5,param_6 + -1,&UNK_1807d7774);
        goto code_r0x000180618060;
      }
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar7 = FUN_18057a310();
        FUN_18057a4b0(uVar7,4,&UNK_1807de7b0,&UNK_1807de858,0x93e);
      }
    }
    plVar12 = plStack_38;
    if (plStack_38 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_38 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_38)(plStack_38);
        LOCK();
        piVar2 = (int *)((longlong)plVar12 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_38 + 8))();
        }
      }
    }
  }
  _snprintf(param_5,param_6 + -1,&UNK_1807d7c04,iVar14);
code_r0x000180618060:
  do {
    lVar15 = lVar15 + 1;
  } while (*(char *)(param_5 + lVar15) != '\0');
  *param_7 = lVar15;
  return iVar14;
}

