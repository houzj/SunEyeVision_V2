
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18069c7c0(longlong *param_1,undefined8 param_2,longlong *param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  longlong lVar8;
  longlong *plVar9;
  longlong *plVar10;
  undefined1 auStack_a8 [32];
  undefined4 uStack_88;
  undefined4 uStack_78;
  undefined4 uStack_74;
  longlong *plStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined8 auStack_58 [3];
  ulonglong uStack_40;
  ulonglong uStack_38;
  
  uStack_60 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  uStack_78 = 0;
  uStack_74 = 0;
  iVar6 = (**(code **)(*param_1 + 0x10))(param_1,param_2,&uStack_78,&uStack_74);
  if (iVar6 == 0) {
    plStack_70 = (longlong *)0x0;
    uStack_68 = 0;
    plStack_70 = (longlong *)FUN_18058c5d0();
    iVar6 = (**(code **)*param_1)(param_1,uStack_78,uStack_74,&plStack_70);
    plVar9 = plStack_70;
    if ((iVar6 == 0) && (plVar10 = (longlong *)*plStack_70, plVar10 != plStack_70)) {
      do {
        iVar6 = (**(code **)(*(longlong *)plVar10[2] + 0x58))();
        if (iVar6 != (int)param_2) {
          uVar7 = (**(code **)(*(longlong *)plVar10[2] + 0x100))((longlong *)plVar10[2],auStack_58);
          lVar3 = *param_3;
          lVar8 = FUN_1805fbc20(param_3,lVar3,*(undefined8 *)(lVar3 + 8),uVar7);
          if (param_3[1] == 0x555555555555554) {
            plVar9 = (longlong *)__Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
            break;
          }
          param_3[1] = param_3[1] + 1;
          *(longlong *)(lVar3 + 8) = lVar8;
          **(longlong **)(lVar8 + 8) = lVar8;
          if (0xf < uStack_40) {
            __3_YAXPEAX_Z(auStack_58[0]);
          }
        }
        plVar10 = (longlong *)*plVar10;
        plVar9 = plStack_70;
      } while (plVar10 != plStack_70);
    }
    plVar10 = (longlong *)*plVar9;
    *plVar9 = (longlong)plVar9;
    plStack_70[1] = (longlong)plStack_70;
    uStack_68 = 0;
    if (plVar10 != plStack_70) {
      do {
        plVar9 = (longlong *)*plVar10;
        plVar4 = (longlong *)plVar10[3];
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
        __3_YAXPEAX_Z(plVar10);
        plVar10 = plVar9;
      } while (plVar9 != plStack_70);
    }
    __3_YAXPEAX_Z();
  }
  else {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18057a310();
      uStack_88 = 0x157;
      FUN_18057a4b0(uVar7,4,&UNK_1807ea108,&UNK_1807ea128);
    }
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_a8);
  return;
}

