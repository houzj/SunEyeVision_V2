
void FUN_18062d830(undefined8 param_1,longlong *param_2)

{
  int *piVar1;
  longlong *plVar2;
  longlong lVar3;
  longlong *plVar4;
  longlong *plVar5;
  undefined8 *puVar6;
  undefined8 uVar7;
  longlong lVar8;
  longlong *plVar9;
  longlong *plVar10;
  longlong *plStack_40;
  undefined8 uStack_38;
  undefined1 auStack_30 [8];
  longlong *plStack_28;
  
  if ((uRam0000000180879578 & 1) == 0) {
    uRam0000000180879578 = uRam0000000180879578 | 1;
    FUN_1805a6e80();
    FUN_180745c88(&UNK_18075e9f0);
  }
  puVar6 = (undefined8 *)FUN_1805a8080(0x180879460,auStack_30);
  uVar7 = (**(code **)(*(longlong *)*puVar6 + 0x60))();
  FUN_18069a8e0(uVar7,param_2);
  if (plStack_28 != (longlong *)0x0) {
    LOCK();
    plVar9 = plStack_28 + 1;
    *(int *)plVar9 = (int)*plVar9 + -1;
    UNLOCK();
    if ((int)*plVar9 == 0) {
      (**(code **)*plStack_28)(plStack_28);
      LOCK();
      piVar1 = (int *)((longlong)plStack_28 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plStack_28 + 8))(plStack_28);
      }
    }
  }
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  FUN_18069a8e0(0x1808f6a10,param_2);
  uStack_38 = 0;
  plStack_40 = (longlong *)FUN_18058c5d0();
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  FUN_1805dd720(0x180879580,&plStack_40);
  plVar10 = plStack_40;
  plVar9 = (longlong *)*plStack_40;
  do {
    if (plVar9 == plVar10) {
code_r0x00018062d9c9:
      plVar9 = (longlong *)*plVar10;
      *plVar10 = (longlong)plVar10;
      plVar10[1] = (longlong)plVar10;
      if (plVar9 != plVar10) {
        do {
          plVar4 = (longlong *)*plVar9;
          plVar5 = (longlong *)plVar9[3];
          if (plVar5 != (longlong *)0x0) {
            LOCK();
            plVar2 = plVar5 + 1;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            plVar10 = plStack_40;
            if ((int)*plVar2 == 0) {
              (**(code **)*plVar5)(plVar5);
              LOCK();
              piVar1 = (int *)((longlong)plVar5 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              plVar10 = plStack_40;
              if (*piVar1 == 0) {
                (**(code **)(*plVar5 + 8))(plVar5);
                plVar10 = plStack_40;
              }
            }
          }
          __3_YAXPEAX_Z(plVar9);
          plVar9 = plVar4;
        } while (plVar4 != plVar10);
      }
                    /* WARNING: Could not recover jumptable at 0x00018062da37. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      __3_YAXPEAX_Z(plVar10);
      return;
    }
    if ((char)((longlong *)plVar9[2])[0x3a] != '\0') {
      (**(code **)(*(longlong *)plVar9[2] + 0xf0))();
      lVar3 = *param_2;
      lVar8 = FUN_1805a2b50();
      if (param_2[1] == 0xaaaaaaaaaaaaaa9) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
        goto code_r0x00018062d9c9;
      }
      param_2[1] = param_2[1] + 1;
      *(longlong *)(lVar3 + 8) = lVar8;
      **(longlong **)(lVar8 + 8) = lVar8;
    }
    plVar9 = (longlong *)*plVar9;
  } while( true );
}

