
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18069e710(undefined8 param_1,int param_2,longlong *param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong *plVar4;
  longlong *plVar5;
  int iVar6;
  undefined8 uVar7;
  longlong lVar8;
  longlong *plVar9;
  longlong *plVar10;
  undefined1 auStack_78 [32];
  longlong *plStack_58;
  undefined8 uStack_50;
  undefined8 uStack_48;
  undefined8 auStack_40 [3];
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_48 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  uStack_50 = 0;
  plStack_58 = (longlong *)FUN_18058c5d0(param_1,0,0);
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  FUN_1805dd720(0x180879580,&plStack_58);
  plVar10 = plStack_58;
  plVar9 = (longlong *)*plStack_58;
  do {
    if (plVar9 == plVar10) {
code_r0x00018069e838:
      plVar9 = (longlong *)*plVar10;
      *plVar10 = (longlong)plVar10;
      plVar10[1] = (longlong)plVar10;
      if (plVar9 != plVar10) {
        do {
          plVar4 = (longlong *)*plVar9;
          plVar5 = (longlong *)plVar9[3];
          if (plVar5 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar5 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            plVar10 = plStack_58;
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar5)(plVar5);
              LOCK();
              piVar2 = (int *)((longlong)plVar5 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              plVar10 = plStack_58;
              if (*piVar2 == 0) {
                (**(code **)(*plVar5 + 8))(plVar5);
                plVar10 = plStack_58;
              }
            }
          }
          __3_YAXPEAX_Z(plVar9);
          plVar9 = plVar4;
        } while (plVar4 != plVar10);
      }
      __3_YAXPEAX_Z(plVar10);
      FUN_180745b60(uStack_20 ^ (ulonglong)auStack_78);
      return;
    }
    iVar6 = (**(code **)(*(longlong *)plVar9[2] + 0xf0))();
    if (iVar6 != param_2) {
      uVar7 = (**(code **)(*(longlong *)plVar9[2] + 0x100))((longlong *)plVar9[2],auStack_40);
      lVar3 = *param_3;
      lVar8 = FUN_1805fbc20(param_3,lVar3,*(undefined8 *)(lVar3 + 8),uVar7);
      if (param_3[1] == 0x555555555555554) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
        goto code_r0x00018069e838;
      }
      param_3[1] = param_3[1] + 1;
      *(longlong *)(lVar3 + 8) = lVar8;
      **(longlong **)(lVar8 + 8) = lVar8;
      if (0xf < uStack_28) {
        __3_YAXPEAX_Z(auStack_40[0]);
      }
    }
    plVar9 = (longlong *)*plVar9;
  } while( true );
}

