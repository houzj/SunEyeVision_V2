
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18069c620(undefined8 *param_1,undefined4 param_2,undefined4 param_3,longlong *param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong *plVar4;
  int iVar5;
  undefined8 uVar6;
  longlong lVar7;
  longlong *plVar8;
  longlong *plVar9;
  undefined1 auStack_88 [32];
  longlong *plStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined8 auStack_50 [3];
  ulonglong uStack_38;
  ulonglong uStack_30;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  plStack_68 = (longlong *)0x0;
  uStack_60 = 0;
  plStack_68 = (longlong *)FUN_18058c5d0(param_1,0,0);
  iVar5 = (**(code **)*param_1)(param_1,param_2,param_3,&plStack_68);
  plVar8 = plStack_68;
  if ((iVar5 == 0) && (plVar9 = (longlong *)*plStack_68, plVar9 != plStack_68)) {
    do {
      uVar6 = (**(code **)(*(longlong *)plVar9[2] + 0x100))((longlong *)plVar9[2],auStack_50);
      lVar3 = *param_4;
      lVar7 = FUN_1805fbc20(param_4,lVar3,*(undefined8 *)(lVar3 + 8),uVar6);
      if (param_4[1] == 0x555555555555554) {
        plVar8 = (longlong *)__Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
        break;
      }
      param_4[1] = param_4[1] + 1;
      *(longlong *)(lVar3 + 8) = lVar7;
      **(longlong **)(lVar7 + 8) = lVar7;
      if (0xf < uStack_38) {
        __3_YAXPEAX_Z(auStack_50[0]);
      }
      plVar9 = (longlong *)*plVar9;
      plVar8 = plStack_68;
    } while (plVar9 != plStack_68);
  }
  plVar9 = (longlong *)*plVar8;
  *plVar8 = (longlong)plVar8;
  plStack_68[1] = (longlong)plStack_68;
  uStack_60 = 0;
  if (plVar9 != plStack_68) {
    do {
      plVar8 = (longlong *)*plVar9;
      plVar4 = (longlong *)plVar9[3];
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
      __3_YAXPEAX_Z(plVar9);
      plVar9 = plVar8;
    } while (plVar8 != plStack_68);
  }
  __3_YAXPEAX_Z();
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_88);
  return;
}

