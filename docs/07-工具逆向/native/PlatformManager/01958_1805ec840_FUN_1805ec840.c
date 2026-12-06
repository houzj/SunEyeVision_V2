
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805ec840(undefined8 param_1,undefined4 param_2,longlong *param_3)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 *puVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  longlong *plVar7;
  longlong *plVar8;
  longlong *plVar9;
  undefined1 auStack_e8 [32];
  undefined4 uStack_c8;
  undefined4 uStack_c0;
  int iStack_b8;
  longlong lStack_a8;
  longlong *plStack_a0;
  longlong lStack_98;
  longlong *plStack_90;
  longlong *plStack_88;
  longlong *plStack_80;
  undefined1 auStack_78 [8];
  longlong *plStack_70;
  undefined8 uStack_68;
  undefined1 uStack_60;
  undefined7 uStack_5f;
  undefined8 uStack_50;
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_68 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  if (param_3[1] == 0) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_c8 = 0x1c7d;
      FUN_18057a4b0(uVar6,4,&UNK_1807da540,&UNK_1807da568);
    }
  }
  else {
    FUN_1805d6520(param_1,&plStack_88,param_2);
    if (plStack_88 == (longlong *)0x0) {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar6 = FUN_18057a310();
        uStack_c8 = 0x1c84;
        uStack_c0 = param_2;
        FUN_18057a4b0(uVar6,4,&UNK_1807da6b8,&UNK_1807da568);
      }
    }
    else {
      iVar5 = FUN_1805ec3c0(param_1,param_2,param_3);
      if ((iVar5 != 0) && (cVar4 = FUN_18057a5b0(4), cVar4 != '\0')) {
        uVar6 = FUN_18057a310();
        uStack_c8 = 0x1c8c;
        uStack_c0 = param_2;
        iStack_b8 = iVar5;
        FUN_18057a4b0(uVar6,4,&UNK_1807da670,&UNK_1807da568);
      }
      lStack_98 = 0;
      plStack_90 = (longlong *)0x0;
      uStack_48 = 0xf;
      uStack_50 = 0;
      uStack_60 = 0;
      FUN_180577de0(&uStack_60,&UNK_1807c90ad,0);
      plVar9 = *(longlong **)*param_3;
      if (plVar9 != (longlong *)*param_3) {
        do {
          (**(code **)(*plStack_88 + 0x120))(plStack_88,(int)plVar9[2]);
          plVar7 = (longlong *)FUN_1805d6520(param_1,auStack_78,(int)plVar9[2]);
          plVar1 = plStack_90;
          lStack_a8 = 0;
          if (&lStack_a8 == plVar7) {
            plVar8 = (longlong *)0x0;
          }
          else {
            plVar8 = (longlong *)plVar7[1];
            plVar7[1] = 0;
            lStack_a8 = *plVar7;
            *plVar7 = 0;
          }
          plStack_a0 = plStack_90;
          lStack_98 = lStack_a8;
          if (plStack_90 != (longlong *)0x0) {
            LOCK();
            plVar7 = plStack_90 + 1;
            *(int *)plVar7 = (int)*plVar7 + -1;
            UNLOCK();
            if ((int)*plVar7 == 0) {
              puVar3 = (undefined8 *)*plStack_90;
              plStack_90 = plVar8;
              (*(code *)*puVar3)(plVar1);
              LOCK();
              piVar2 = (int *)((longlong)plVar1 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              plVar8 = plStack_90;
              if (*piVar2 == 0) {
                (**(code **)(*plStack_a0 + 8))();
                plVar8 = plStack_90;
              }
            }
          }
          plStack_90 = plVar8;
          plVar1 = plStack_70;
          if (plStack_70 != (longlong *)0x0) {
            LOCK();
            plVar7 = plStack_70 + 1;
            *(int *)plVar7 = (int)*plVar7 + -1;
            UNLOCK();
            if ((int)*plVar7 == 0) {
              (**(code **)*plStack_70)(plStack_70);
              LOCK();
              piVar2 = (int *)((longlong)plVar1 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar1 + 8))(plVar1);
              }
            }
          }
          if (lStack_a8 == 0) {
            cVar4 = FUN_18057a5b0(4);
            if (cVar4 != '\0') {
              uVar6 = FUN_18057a310();
              uStack_c0 = (undefined4)plVar9[2];
              uStack_c8 = 0x1c9b;
              FUN_18057a4b0(uVar6,4,&UNK_1807da648,&UNK_1807da568);
            }
          }
          else {
            *(undefined4 *)(lStack_a8 + 0x1ac) = 0xffffffff;
            if ((undefined1 *)(lStack_a8 + 0x1b0) != &uStack_60) {
              FUN_180577f30((undefined1 *)(lStack_a8 + 0x1b0),&uStack_60,0,0xffffffffffffffff);
            }
          }
          plVar9 = (longlong *)*plVar9;
        } while (plVar9 != (longlong *)*param_3);
      }
      if (0xf < uStack_48) {
        __3_YAXPEAX_Z(CONCAT71(uStack_5f,uStack_60));
      }
      plVar9 = plStack_90;
      uStack_48 = 0xf;
      uStack_50 = 0;
      uStack_60 = 0;
      if (plStack_90 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_90 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_90)(plStack_90);
          LOCK();
          piVar2 = (int *)((longlong)plVar9 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_90 + 8))();
          }
        }
      }
    }
    plVar9 = plStack_80;
    if (plStack_80 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_80 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_80)(plStack_80);
        LOCK();
        piVar2 = (int *)((longlong)plVar9 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_80 + 8))();
        }
      }
    }
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_e8);
  return;
}

