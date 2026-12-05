
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805f27c0(undefined8 param_1,longlong param_2,undefined8 param_3)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 *puVar3;
  longlong lVar4;
  undefined4 uVar5;
  longlong *plVar6;
  undefined *puVar7;
  undefined8 *puVar8;
  longlong lVar9;
  longlong lVar10;
  undefined8 *puVar11;
  longlong lVar12;
  undefined1 auStack_188 [32];
  longlong *plStack_168;
  undefined8 uStack_160;
  undefined8 *puStack_158;
  undefined8 uStack_150;
  undefined8 uStack_148;
  char acStack_138 [256];
  ulonglong uStack_38;
  
  uStack_148 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_188;
  if (*(longlong *)(param_2 + 8) != 0) {
    lVar12 = 0;
    uStack_150 = 0;
    puStack_158 = (undefined8 *)FUN_18058c5d0(param_1,0,0);
    FUN_1805d6880(param_1,param_2,&puStack_158);
    acStack_138[0] = '\0';
    func_0x000180746610(acStack_138 + 1,0,0xff);
    _snprintf(acStack_138,0xff);
    lVar10 = lVar12;
    if (acStack_138[0] != '\0') {
      lVar9 = -1;
      do {
        lVar4 = lVar9 + 1;
        lVar10 = lVar9 + 1;
        lVar9 = lVar9 + 1;
      } while (acStack_138[lVar4] != '\0');
    }
    FUN_180577de0(param_3,acStack_138,lVar10);
    puVar11 = puStack_158;
    for (puVar8 = (undefined8 *)*puStack_158; puVar8 != puVar11; puVar8 = (undefined8 *)*puVar8) {
      if (puVar8 != (undefined8 *)*puVar11) {
        FUN_180581e20(param_3,&UNK_1807db3cc,1);
      }
      uVar5 = (**(code **)(*(longlong *)puVar8[2] + 0x58))();
      _snprintf(acStack_138,0xff,&UNK_1807db46c,uVar5);
      lVar10 = lVar12;
      if (acStack_138[0] != '\0') {
        lVar9 = -1;
        do {
          lVar4 = lVar9 + 1;
          lVar10 = lVar9 + 1;
          lVar9 = lVar9 + 1;
        } while (acStack_138[lVar4] != '\0');
      }
      FUN_180581e20(param_3,acStack_138,lVar10);
      plStack_168 = (longlong *)0x0;
      uStack_160 = 0;
      plStack_168 = (longlong *)FUN_1805a18b0();
      (**(code **)(*(longlong *)puVar8[2] + 0xe0))((longlong *)puVar8[2],&plStack_168);
      plVar6 = (longlong *)*plStack_168;
      if (plVar6 != plStack_168) {
        do {
          if (plVar6 != (longlong *)*plStack_168) {
            FUN_180581e20(param_3,&UNK_1807db468,1);
          }
          _snprintf(acStack_138,0xff,&UNK_1807c90b0,(int)plVar6[2]);
          lVar10 = lVar12;
          if (acStack_138[0] != '\0') {
            lVar9 = -1;
            do {
              lVar4 = lVar9 + 1;
              lVar10 = lVar9 + 1;
              lVar9 = lVar9 + 1;
            } while (acStack_138[lVar4] != '\0');
          }
          FUN_180581e20(param_3,acStack_138,lVar10);
          plVar6 = (longlong *)*plVar6;
        } while (plVar6 != plStack_168);
      }
      plVar6 = (longlong *)*plStack_168;
      *plStack_168 = (longlong)plStack_168;
      plStack_168[1] = (longlong)plStack_168;
      uStack_160 = 0;
      if (plVar6 != plStack_168) {
        do {
          plVar6 = (longlong *)*plVar6;
          __3_YAXPEAX_Z();
        } while (plVar6 != plStack_168);
      }
      (**(code **)(*(longlong *)puVar8[2] + 0xd8))((longlong *)puVar8[2],&plStack_168);
      plVar6 = (longlong *)*plStack_168;
      if (plVar6 != plStack_168) {
        do {
          puVar7 = &UNK_1807cfcb0;
          if (plVar6 != (longlong *)*plStack_168) {
            puVar7 = &UNK_1807db468;
          }
          FUN_180581e20(param_3,puVar7,1);
          _snprintf(acStack_138,0xff,&UNK_1807c90b0,(int)plVar6[2]);
          lVar10 = lVar12;
          if (acStack_138[0] != '\0') {
            lVar9 = -1;
            do {
              lVar4 = lVar9 + 1;
              lVar10 = lVar9 + 1;
              lVar9 = lVar9 + 1;
            } while (acStack_138[lVar4] != '\0');
          }
          FUN_180581e20(param_3,acStack_138,lVar10);
          plVar6 = (longlong *)*plVar6;
        } while (plVar6 != plStack_168);
      }
      plVar6 = (longlong *)*plStack_168;
      *plStack_168 = (longlong)plStack_168;
      plStack_168[1] = (longlong)plStack_168;
      uStack_160 = 0;
      if (plVar6 != plStack_168) {
        do {
          plVar6 = (longlong *)*plVar6;
          __3_YAXPEAX_Z();
        } while (plVar6 != plStack_168);
      }
      __3_YAXPEAX_Z(plStack_168);
    }
    puVar8 = (undefined8 *)*puVar11;
    *puVar11 = puVar11;
    puVar11[1] = puVar11;
    if (puVar8 != puVar11) {
      do {
        puVar3 = (undefined8 *)*puVar8;
        plVar6 = (longlong *)puVar8[3];
        if (plVar6 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar6 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          puVar11 = puStack_158;
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar6)(plVar6);
            LOCK();
            piVar2 = (int *)((longlong)plVar6 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            puVar11 = puStack_158;
            if (*piVar2 == 0) {
              (**(code **)(*plVar6 + 8))(plVar6);
              puVar11 = puStack_158;
            }
          }
        }
        __3_YAXPEAX_Z(puVar8);
        puVar8 = puVar3;
      } while (puVar3 != puVar11);
    }
    __3_YAXPEAX_Z(puVar11);
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_188);
  return;
}

