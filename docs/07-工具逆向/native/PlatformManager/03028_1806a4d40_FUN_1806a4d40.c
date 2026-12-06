
undefined8 FUN_1806a4d40(longlong param_1,longlong *param_2)

{
  longlong lVar1;
  char cVar2;
  longlong *plVar3;
  longlong lVar4;
  longlong *plVar5;
  longlong *plVar6;
  longlong *plStack_30;
  undefined8 uStack_28;
  
  FUN_18059fa80(param_2);
  plStack_30 = (longlong *)0x0;
  uStack_28 = 0;
  plStack_30 = (longlong *)FUN_1806a5a40();
  lVar1 = param_1 + 0x268;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  if (&plStack_30 != (longlong **)(param_1 + 0x290)) {
    FUN_1806a53f0(&plStack_30,plStack_30[1]);
    plStack_30[1] = (longlong)plStack_30;
    *plStack_30 = (longlong)plStack_30;
    plStack_30[2] = (longlong)plStack_30;
    uStack_28 = 0;
    FUN_1806a5a90(&plStack_30,(longlong **)(param_1 + 0x290),0);
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  plVar6 = (longlong *)*plStack_30;
  plVar5 = plStack_30;
  if (plVar6 != plStack_30) {
    do {
      lVar1 = *param_2;
      lVar4 = FUN_1805a2d50(param_2,lVar1,*(undefined8 *)(lVar1 + 8),plVar6 + 8);
      if (param_2[1] == 0x555555555555554) {
        plVar5 = (longlong *)__Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
        break;
      }
      param_2[1] = param_2[1] + 1;
      *(longlong *)(lVar1 + 8) = lVar4;
      **(longlong **)(lVar4 + 8) = lVar4;
      if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
        plVar5 = (longlong *)plVar6[2];
        if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
          cVar2 = *(char *)(*plVar5 + 0x19);
          plVar6 = plVar5;
          plVar5 = (longlong *)*plVar5;
          while (cVar2 == '\0') {
            cVar2 = *(char *)(*plVar5 + 0x19);
            plVar6 = plVar5;
            plVar5 = (longlong *)*plVar5;
          }
        }
        else {
          cVar2 = *(char *)(plVar6[1] + 0x19);
          plVar3 = (longlong *)plVar6[1];
          plVar5 = plVar6;
          while ((plVar6 = plVar3, cVar2 == '\0' && (plVar5 == (longlong *)plVar6[2]))) {
            cVar2 = *(char *)(plVar6[1] + 0x19);
            plVar3 = (longlong *)plVar6[1];
            plVar5 = plVar6;
          }
        }
      }
      plVar5 = plStack_30;
    } while (plVar6 != plStack_30);
  }
  cVar2 = *(char *)(plVar5[1] + 0x19);
  plVar6 = (longlong *)plVar5[1];
  while (cVar2 == '\0') {
    FUN_1806a53f0(&plStack_30,plVar6[2]);
    plVar5 = (longlong *)*plVar6;
    if (0xf < (ulonglong)plVar6[0xb]) {
      __3_YAXPEAX_Z(plVar6[8]);
    }
    plVar6[0xb] = 0xf;
    plVar6[10] = 0;
    *(undefined1 *)(plVar6 + 8) = 0;
    if (0xf < (ulonglong)plVar6[7]) {
      __3_YAXPEAX_Z(plVar6[4]);
    }
    plVar6[7] = 0xf;
    plVar6[6] = 0;
    *(undefined1 *)(plVar6 + 4) = 0;
    __3_YAXPEAX_Z(plVar6);
    cVar2 = *(char *)((longlong)plVar5 + 0x19);
    plVar6 = plVar5;
    plVar5 = plStack_30;
  }
  plVar5[1] = (longlong)plVar5;
  *plStack_30 = (longlong)plStack_30;
  plStack_30[2] = (longlong)plStack_30;
  uStack_28 = 0;
  __3_YAXPEAX_Z(plStack_30);
  return 0;
}

