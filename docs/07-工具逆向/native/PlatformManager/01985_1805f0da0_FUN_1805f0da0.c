
void FUN_1805f0da0(undefined8 param_1,int param_2,longlong *param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong lVar4;
  longlong *plVar5;
  longlong *plVar6;
  longlong lVar7;
  longlong *plVar8;
  longlong *plVar9;
  longlong *plStack_30;
  undefined8 uStack_28;
  
  uStack_28 = 0;
  plStack_30 = (longlong *)FUN_18058c5d0(param_1,0,0,param_4,0xfffffffffffffffe);
  FUN_1805d8420(param_1,param_2,&plStack_30);
  plVar9 = plStack_30;
  plVar8 = (longlong *)*plStack_30;
  do {
    if (plVar8 == plVar9) {
code_r0x0001805f0e70:
      plVar8 = (longlong *)*plVar9;
      *plVar9 = (longlong)plVar9;
      plVar9[1] = (longlong)plVar9;
      if (plVar8 != plVar9) {
        do {
          plVar5 = (longlong *)*plVar8;
          plVar6 = (longlong *)plVar8[3];
          if (plVar6 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar6 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            plVar9 = plStack_30;
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar6)(plVar6);
              LOCK();
              piVar2 = (int *)((longlong)plVar6 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              plVar9 = plStack_30;
              if (*piVar2 == 0) {
                (**(code **)(*plVar6 + 8))(plVar6);
                plVar9 = plStack_30;
              }
            }
          }
          __3_YAXPEAX_Z(plVar8);
          plVar8 = plVar5;
        } while (plVar5 != plVar9);
      }
                    /* WARNING: Could not recover jumptable at 0x0001805f0eda. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      __3_YAXPEAX_Z(plVar9);
      return;
    }
    iVar3 = *(int *)(plVar8[2] + 0x1ac);
    if ((iVar3 == -1) || (param_2 == iVar3)) {
      lVar4 = *param_3;
      lVar7 = FUN_1805a39d0(iVar3,lVar4,*(undefined8 *)(lVar4 + 8));
      if (param_3[1] == 0x7fffffffffffffe) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
        goto code_r0x0001805f0e70;
      }
      param_3[1] = param_3[1] + 1;
      *(longlong *)(lVar4 + 8) = lVar7;
      **(longlong **)(lVar7 + 8) = lVar7;
    }
    plVar8 = (longlong *)*plVar8;
  } while( true );
}

