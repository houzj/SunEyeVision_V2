
void FUN_1805fb090(undefined8 param_1,undefined4 param_2,longlong *param_3,char param_4,
                  undefined4 param_5)

{
  longlong *plVar1;
  longlong *plVar2;
  int *piVar3;
  int iVar4;
  longlong lVar5;
  code *pcVar6;
  char cVar7;
  undefined4 uVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  longlong lVar11;
  undefined8 uVar12;
  longlong *plStack_80;
  longlong *plStack_78;
  longlong *plStack_70;
  longlong *plStack_68;
  longlong lStack_60;
  longlong *plStack_58;
  longlong *plStack_50;
  longlong *plStack_48;
  undefined1 auStack_40 [8];
  longlong *plStack_38;
  undefined1 auStack_30 [8];
  longlong *plStack_28;
  
  uVar12 = 0xfffffffffffffffe;
  FUN_1805d6520(param_1,&plStack_70,param_2);
  if (plStack_70 == (longlong *)0x0) {
    cVar7 = FUN_18057a5b0(4);
    if (cVar7 != '\0') {
      uVar9 = FUN_18057a310();
      FUN_18057a4b0(uVar9,4,&UNK_1807cd220,&UNK_1807dc918,0x287c,param_2,uVar12);
    }
  }
  else {
    plStack_80 = (longlong *)0x0;
    plStack_78 = (longlong *)0x0;
    iVar4 = *(int *)((longlong)plStack_70 + 0x1ac);
    if (iVar4 == -1) {
      uVar8 = (**(code **)(*plStack_70 + 0xf0))();
      puVar10 = (undefined8 *)FUN_1805dd580(param_1,auStack_40,uVar8);
      plStack_80 = (longlong *)*puVar10;
      plStack_78 = (longlong *)puVar10[1];
      *puVar10 = 0;
      puVar10[1] = 0;
      plStack_50 = plStack_80;
      plStack_48 = plStack_78;
      plVar2 = plStack_38;
    }
    else {
      uVar12 = FUN_1805d6520(param_1,auStack_30,iVar4);
      FUN_180581950(&plStack_80,uVar12);
      plVar2 = plStack_28;
    }
    if (plVar2 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar2 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar2)(plVar2);
        LOCK();
        piVar3 = (int *)((longlong)plVar2 + 0xc);
        *piVar3 = *piVar3 + -1;
        UNLOCK();
        if (*piVar3 == 0) {
          (**(code **)(*plVar2 + 8))(plVar2);
        }
      }
    }
    if (plStack_80 == (longlong *)0x0) {
      cVar7 = FUN_18057a5b0(4);
      if (cVar7 != '\0') {
        uVar12 = FUN_18057a310();
        FUN_18057a4b0(uVar12,4,&UNK_1807dc9f0,&UNK_1807dc918,0x288e,iVar4);
      }
    }
    else if (param_4 == '\0') {
      (**(code **)(*plStack_80 + 0x150))(plStack_80,param_3);
    }
    else {
      uVar8 = (**(code **)(*plStack_80 + 0x148))(plStack_80,&lStack_60,param_5);
      if (lStack_60 != 0) {
        lVar5 = *param_3;
        lVar11 = FUN_1805a39d0(uVar8,lVar5,*(undefined8 *)(lVar5 + 8),&lStack_60);
        if (param_3[1] == 0x7fffffffffffffe) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          pcVar6 = (code *)swi(3);
          (*pcVar6)();
          return;
        }
        param_3[1] = param_3[1] + 1;
        *(longlong *)(lVar5 + 8) = lVar11;
        **(longlong **)(lVar11 + 8) = lVar11;
      }
      if (plStack_58 != (longlong *)0x0) {
        LOCK();
        plVar2 = plStack_58 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        if ((int)*plVar2 == 0) {
          (**(code **)*plStack_58)(plStack_58);
          LOCK();
          piVar3 = (int *)((longlong)plStack_58 + 0xc);
          *piVar3 = *piVar3 + -1;
          UNLOCK();
          if (*piVar3 == 0) {
            (**(code **)(*plStack_58 + 8))(plStack_58);
          }
        }
      }
    }
    plVar2 = plStack_78;
    if (plStack_78 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_78 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_78)(plStack_78);
        LOCK();
        piVar3 = (int *)((longlong)plVar2 + 0xc);
        *piVar3 = *piVar3 + -1;
        UNLOCK();
        if (*piVar3 == 0) {
          (**(code **)(*plStack_78 + 8))();
        }
      }
    }
  }
  plVar2 = plStack_68;
  if (plStack_68 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_68 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plStack_68)(plStack_68);
      LOCK();
      piVar3 = (int *)((longlong)plVar2 + 0xc);
      *piVar3 = *piVar3 + -1;
      UNLOCK();
      if (*piVar3 == 0) {
        (**(code **)(*plStack_68 + 8))();
      }
    }
  }
  return;
}

