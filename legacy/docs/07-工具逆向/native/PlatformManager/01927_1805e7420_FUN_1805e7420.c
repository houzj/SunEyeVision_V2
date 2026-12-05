
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805e7420(undefined8 param_1,longlong *param_2,undefined8 *param_3)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong lVar4;
  longlong *plVar5;
  char cVar6;
  undefined4 uVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined *puVar11;
  longlong lVar12;
  longlong lVar13;
  undefined1 auStack_a8 [32];
  undefined4 uStack_88;
  undefined8 *puStack_80;
  undefined4 uStack_78;
  undefined4 uStack_74;
  longlong *plStack_70;
  longlong *plStack_68;
  undefined8 uStack_60;
  char acStack_58 [16];
  ulonglong uStack_48;
  
  uStack_60 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  if (*param_2 == param_2[1]) {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar8 = FUN_18057a310();
      uStack_88 = 0x18a2;
      FUN_18057a4b0(uVar8,4,&UNK_1807d9660,&UNK_1807d9678);
    }
  }
  else {
    acStack_58[0] = '\0';
    acStack_58[1] = '\0';
    acStack_58[2] = '\0';
    acStack_58[3] = '\0';
    acStack_58[4] = '\0';
    acStack_58[5] = '\0';
    acStack_58[6] = '\0';
    acStack_58[7] = '\0';
    acStack_58[8] = '\0';
    acStack_58[9] = '\0';
    acStack_58[10] = '\0';
    acStack_58[0xb] = '\0';
    acStack_58[0xc] = '\0';
    acStack_58[0xd] = '\0';
    acStack_58[0xe] = '\0';
    acStack_58[0xf] = '\0';
    FUN_180577de0(param_3,&UNK_1807d7da4,3);
    uStack_78 = 0;
    uStack_74 = 0;
    puVar10 = (undefined8 *)*param_2;
    if (puVar10 != (undefined8 *)param_2[1]) {
      do {
        puVar9 = puVar10;
        if (0xf < (ulonglong)puVar10[3]) {
          puVar9 = (undefined8 *)*puVar10;
        }
        uVar7 = atoi(puVar9);
        FUN_1805d6520(param_1,&plStack_70,uVar7);
        if (plStack_70 == (longlong *)0x0) {
          cVar6 = FUN_18057a5b0(4);
          if (cVar6 != '\0') {
            uVar8 = FUN_18057a310();
            puStack_80 = (undefined8 *)CONCAT44(puStack_80._4_4_,uVar7);
            uStack_88 = 0x18b1;
            FUN_18057a4b0(uVar8,4,&UNK_1807d9640,&UNK_1807d9678);
          }
          plVar5 = plStack_68;
          if (plStack_68 != (longlong *)0x0) {
            LOCK();
            plVar1 = plStack_68 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plStack_68)(plStack_68);
              LOCK();
              piVar2 = (int *)((longlong)plVar5 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plStack_68 + 8))();
              }
            }
          }
          break;
        }
        (**(code **)(*plStack_70 + 0x110))(plStack_70,&uStack_78,&uStack_74);
        puStack_80 = (undefined8 *)CONCAT44(puStack_80._4_4_,uStack_74);
        uStack_88 = uStack_78;
        puVar11 = &UNK_1807d9750;
        if (puVar10 == (undefined8 *)*param_2) {
          puVar11 = &UNK_1807d9740;
        }
        _snprintf(acStack_58,0xf,puVar11,uVar7);
        lVar13 = 0;
        if (acStack_58[0] != '\0') {
          lVar12 = -1;
          do {
            lVar4 = lVar12 + 1;
            lVar13 = lVar12 + 1;
            lVar12 = lVar12 + 1;
          } while (acStack_58[lVar4] != '\0');
        }
        FUN_180581e20(param_3,acStack_58,lVar13);
        plVar5 = plStack_68;
        if (plStack_68 != (longlong *)0x0) {
          LOCK();
          plVar1 = plStack_68 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plStack_68)(plStack_68);
            LOCK();
            piVar2 = (int *)((longlong)plVar5 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plStack_68 + 8))();
            }
          }
        }
        puVar10 = puVar10 + 4;
      } while (puVar10 != (undefined8 *)param_2[1]);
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
    plVar5 = plRam0000000180879370;
    lVar13 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar13 == 0) {
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar5 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar5)(plVar5);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar5 + 8))(plVar5);
          }
        }
      }
    }
    else {
      iVar3 = *(int *)(lVar13 + 0x40);
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar5 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar5)(plVar5);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar5 + 8))(plVar5);
          }
        }
      }
      if (iVar3 < 2) {
        if (0xf < (ulonglong)param_3[3]) {
          param_3 = (undefined8 *)*param_3;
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
        uStack_88 = 0x18c2;
        puStack_80 = param_3;
        FUN_18057a4b0(0x180879360,1,&UNK_1807d9728,&UNK_1807d9678);
      }
    }
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_a8);
  return;
}

