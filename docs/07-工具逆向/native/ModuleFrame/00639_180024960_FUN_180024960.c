
void FUN_180024960(undefined8 *param_1,char param_2)

{
  undefined8 uVar1;
  undefined1 *puVar2;
  longlong *plVar3;
  int *piVar4;
  ulonglong uVar5;
  longlong lVar6;
  longlong lVar7;
  undefined4 local_res10 [2];
  undefined8 local_38;
  undefined8 uStack_30;
  undefined8 local_28;
  
  lVar7 = 0;
  puVar2 = (undefined1 *)*param_1;
  lVar6 = param_1[1] - (longlong)puVar2;
  if ((undefined1 *)param_1[1] < puVar2) {
    lVar6 = lVar7;
  }
  if (lVar6 != 0) {
    do {
      lVar7 = lVar7 + 1;
      *puVar2 = 0xff;
      puVar2 = puVar2 + 1;
    } while (lVar7 != lVar6);
  }
  if (param_2 == '\0') {
    if (*(int *)(param_1 + 0x35) == 0) {
      uVar1 = FUN_180024850(param_1,1);
      FUN_180021880(param_1 + 3,uVar1,*param_1);
      local_38 = 0;
      uStack_30 = 0;
      local_28 = 0;
      FUN_180035430(&local_38);
      FUN_180022da0(param_1,&local_38);
      *(int *)((longlong)param_1 + 0x1a4) = (int)uVar1;
    }
    else {
      FUN_180021880(param_1 + 3,
                    (longlong)(*(int *)((longlong)param_1 + 0x1a4) + *(int *)(param_1 + 0x35)),
                    *param_1);
      local_38 = 0;
      uStack_30 = 0;
      local_28 = 0;
      FUN_180035430(&local_38);
      FUN_180022da0(param_1,&local_38);
    }
    *(int *)(param_1 + 0x35) = *(int *)(param_1 + 0x35) + 1;
    plVar3 = param_1 + 0x72;
    lVar6 = (param_1[0x73] - *plVar3 >> 2) + 0x80;
  }
  else {
    for (piVar4 = (int *)((longlong)param_1 + 0x1b4);
        (piVar4 != (int *)(param_1 + 0x6d) && (*piVar4 != -1)); piVar4 = piVar4 + 1) {
    }
    uVar1 = *param_1;
    uVar5 = (longlong)piVar4 + (-0x1b4 - (longlong)param_1) >> 2;
    if (uVar5 < 0x6d) {
      lVar6 = (longlong)(param_1[0x70] - param_1[0x6f]) >> 2;
      FUN_180021880(param_1 + 3,lVar6 + 1,uVar1);
      local_38 = 0;
      uStack_30 = 0;
      local_28 = 0;
      FUN_180035430(&local_38);
      FUN_180022da0(param_1,&local_38);
      *(int *)((longlong)param_1 + uVar5 * 4 + 0x1b4) = (int)lVar6;
      *(int *)((longlong)param_1 + 0x194) = *(int *)((longlong)param_1 + 0x194) + 1;
    }
    else {
      if (*(int *)(param_1 + 0x36) == 0) {
        lVar6 = (longlong)(param_1[0x70] - param_1[0x6f]) >> 2;
        FUN_180021880(param_1 + 3,lVar6,uVar1);
        local_38 = 0;
        uStack_30 = 0;
        local_28 = 0;
        FUN_180035430(&local_38);
        FUN_180022da0(param_1,&local_38);
        *(int *)((longlong)param_1 + 0x1ac) = (int)lVar6;
      }
      else {
        lVar6 = (longlong)(*(int *)((longlong)param_1 + 0x1ac) + *(int *)(param_1 + 0x36));
        FUN_180021880(param_1 + 3,lVar6,uVar1);
        local_38 = 0;
        uStack_30 = 0;
        local_28 = 0;
        FUN_180035430(&local_38);
        FUN_180022da0(param_1,&local_38);
      }
      *(int *)(param_1 + 0x36) = *(int *)(param_1 + 0x36) + 1;
    }
    plVar3 = param_1 + 0x6f;
    if (param_1[0x70] == param_1[0x71]) {
      FUN_18001f010(plVar3,1);
    }
    if ((undefined4 *)param_1[0x70] != (undefined4 *)0x0) {
      *(undefined4 *)param_1[0x70] = 0xfffffffd;
    }
    param_1[0x70] = param_1[0x70] + 4;
    lVar7 = param_1[0x70] + -4;
    if ((*plVar3 + (lVar6 * 4 >> 2) * 4 != lVar7) && (lVar7 != param_1[0x70])) {
      FUN_18003a9f0();
    }
    lVar6 = (param_1[0x70] - *plVar3 >> 2) + 0x7f;
  }
  local_res10[0] = 0xffffffff;
  FUN_180032010(plVar3,lVar6,local_res10);
  return;
}

