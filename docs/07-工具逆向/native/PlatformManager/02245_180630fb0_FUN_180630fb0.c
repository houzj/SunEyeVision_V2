
int FUN_180630fb0(undefined8 param_1,longlong *param_2,longlong param_3,longlong param_4,
                 longlong *param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong lVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  char cVar8;
  int iVar9;
  undefined8 uVar10;
  undefined8 *puVar11;
  longlong lVar12;
  undefined4 uVar13;
  undefined8 in_stack_ffffffffffffffa0;
  undefined8 *puStack_40;
  undefined8 *puStack_38;
  undefined8 uStack_30;
  
  uVar13 = (undefined4)((ulonglong)in_stack_ffffffffffffffa0 >> 0x20);
  lVar12 = -1;
  if ((param_2[1] - *param_2 & 0xffffffffffffffe0U) == 0x40) {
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
    lVar3 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar3 == 0) {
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
      iVar9 = *(int *)(lVar3 + 0x40);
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
      if (iVar9 < 3) {
        puVar11 = (undefined8 *)(*param_2 + 0x20);
        if (0xf < *(ulonglong *)(*param_2 + 0x38)) {
          puVar11 = (undefined8 *)*puVar11;
        }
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
        FUN_18057a4b0(0x180879360,2,&UNK_1807e2b80,&UNK_1807e2c18,0x1bd1,puVar11);
      }
    }
    puStack_40 = (undefined8 *)0x0;
    puStack_38 = (undefined8 *)0x0;
    uStack_30 = 0;
    uVar13 = FUN_18058cf50(*param_2 + 0x20,&UNK_1807cc60c,&puStack_40);
    puVar7 = puStack_38;
    puVar11 = puStack_40;
    if ((ulonglong)((longlong)puStack_38 - (longlong)puStack_40 >> 5) < 2) {
      cVar8 = FUN_18057a5b0(4);
      if (cVar8 != '\0') {
        uVar10 = FUN_18057a310();
        FUN_18057a4b0(uVar10,4,&UNK_1807e2bf0,&UNK_1807e2c18,0x1bd6);
      }
      iVar9 = -0x1fffffe9;
      puVar5 = puVar11;
      if (puVar11 != (undefined8 *)0x0) {
        for (; puVar5 != puVar7; puVar5 = puVar5 + 4) {
          if (0xf < (ulonglong)puVar5[3]) {
            __3_YAXPEAX_Z(*puVar5);
          }
          puVar5[3] = 0xf;
          puVar5[2] = 0;
          *(undefined1 *)puVar5 = 0;
        }
code_r0x000180631308:
        __3_YAXPEAX_Z(puVar11);
      }
    }
    else {
      iVar9 = FUN_1806a8ad0(uVar13,puStack_40,puStack_40 + 4);
      if (iVar9 == 0) {
        puVar5 = puVar11;
        if (puVar11 != (undefined8 *)0x0) {
          for (; puVar5 != puVar7; puVar5 = puVar5 + 4) {
            if (0xf < (ulonglong)puVar5[3]) {
              __3_YAXPEAX_Z(*puVar5);
            }
            puVar5[3] = 0xf;
            puVar5[2] = 0;
            *(undefined1 *)puVar5 = 0;
          }
          __3_YAXPEAX_Z(puVar11);
        }
        _snprintf(param_3,param_4 + -1,&UNK_1807d7774);
        goto code_r0x000180631380;
      }
      cVar8 = FUN_18057a5b0(4);
      if (cVar8 != '\0') {
        uVar10 = FUN_18057a310();
        FUN_18057a4b0(uVar10,4,&UNK_1807cc748,&UNK_1807e2c18,0x1bdb,&UNK_1807e2be0);
      }
      puVar5 = puVar11;
      if (puVar11 != (undefined8 *)0x0) {
        for (; puVar5 != puVar7; puVar5 = puVar5 + 4) {
          if (0xf < (ulonglong)puVar5[3]) {
            __3_YAXPEAX_Z(*puVar5);
          }
          puVar5[3] = 0xf;
          puVar5[2] = 0;
          *(undefined1 *)puVar5 = 0;
        }
        goto code_r0x000180631308;
      }
    }
  }
  else {
    iVar9 = -0x1ffffef7;
    cVar8 = FUN_18057a5b0(4);
    if (cVar8 != '\0') {
      lVar3 = param_2[1];
      lVar4 = *param_2;
      uVar10 = FUN_18057a310();
      FUN_18057a4b0(uVar10,4,&UNK_1807deda0,&UNK_1807e2c18,0x1bd0,CONCAT44(uVar13,2),
                    lVar3 - lVar4 >> 5);
    }
  }
  _snprintf(param_3,param_4 + -1,&UNK_1807d7c04,iVar9);
code_r0x000180631380:
  do {
    lVar12 = lVar12 + 1;
  } while (*(char *)(param_3 + lVar12) != '\0');
  *param_5 = lVar12;
  return iVar9;
}

