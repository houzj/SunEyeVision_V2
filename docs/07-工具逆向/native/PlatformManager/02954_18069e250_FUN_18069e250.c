
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18069e250(longlong *param_1,longlong *param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong *plVar4;
  undefined8 uVar5;
  longlong lVar6;
  longlong *plVar7;
  longlong *plVar8;
  undefined1 auStack_78 [32];
  longlong *plStack_58;
  undefined8 uStack_50;
  undefined8 uStack_48;
  undefined8 auStack_40 [3];
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_48 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  plStack_58 = (longlong *)0x0;
  uStack_50 = 0;
  plStack_58 = (longlong *)FUN_18058c5d0(param_1,0,0);
  (**(code **)(*param_1 + 0x30))(param_1,&plStack_58);
  plVar8 = (longlong *)*plStack_58;
  plVar7 = plStack_58;
  if (plVar8 != plStack_58) {
    do {
      uVar5 = (**(code **)(*(longlong *)plVar8[2] + 0x100))((longlong *)plVar8[2],auStack_40);
      lVar3 = *param_2;
      lVar6 = FUN_1805fbc20(param_2,lVar3,*(undefined8 *)(lVar3 + 8),uVar5);
      if (param_2[1] == 0x555555555555554) {
        plVar7 = (longlong *)__Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
        break;
      }
      param_2[1] = param_2[1] + 1;
      *(longlong *)(lVar3 + 8) = lVar6;
      **(longlong **)(lVar6 + 8) = lVar6;
      if (0xf < uStack_28) {
        __3_YAXPEAX_Z(auStack_40[0]);
      }
      plVar8 = (longlong *)*plVar8;
      plVar7 = plStack_58;
    } while (plVar8 != plStack_58);
  }
  plVar8 = (longlong *)*plVar7;
  *plVar7 = (longlong)plVar7;
  plStack_58[1] = (longlong)plStack_58;
  uStack_50 = 0;
  if (plVar8 != plStack_58) {
    do {
      plVar7 = (longlong *)*plVar8;
      plVar4 = (longlong *)plVar8[3];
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
      __3_YAXPEAX_Z(plVar8);
      plVar8 = plVar7;
    } while (plVar7 != plStack_58);
  }
  __3_YAXPEAX_Z();
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_78);
  return;
}

