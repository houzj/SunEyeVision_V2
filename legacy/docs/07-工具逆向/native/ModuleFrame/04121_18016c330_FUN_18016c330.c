
void FUN_18016c330(undefined8 *param_1,undefined8 *param_2)

{
  undefined4 uVar1;
  undefined8 uVar2;
  longlong lVar3;
  longlong lVar4;
  longlong *plVar5;
  longlong lVar6;
  undefined8 local_38;
  longlong *local_30;
  undefined4 local_28;
  undefined8 local_20;
  
  if (param_1 != param_2) {
    local_20 = 0xfffffffffffffffe;
    lVar6 = 0;
    local_28 = 0;
    lVar3 = lVar6;
    if ((longlong *)param_1[1] != (longlong *)0x0) {
      lVar3 = *(longlong *)param_1[1];
    }
    plVar5 = (longlong *)param_2[1];
    lVar4 = lVar6;
    if (plVar5 != (longlong *)0x0) {
      lVar4 = *plVar5;
    }
    if (lVar3 == lVar4) {
      uVar2 = param_1[1];
      param_1[1] = plVar5;
      param_2[1] = uVar2;
      uVar1 = *(undefined4 *)param_1;
      *(undefined4 *)param_1 = *(undefined4 *)param_2;
      *(undefined4 *)param_2 = uVar1;
      uVar1 = *(undefined4 *)((longlong)param_1 + 4);
      *(undefined4 *)((longlong)param_1 + 4) = *(undefined4 *)((longlong)param_2 + 4);
      *(undefined4 *)((longlong)param_2 + 4) = uVar1;
    }
    else {
      if (plVar5 != (longlong *)0x0) {
        lVar6 = *plVar5;
      }
      local_38 = 0;
      local_30 = (longlong *)0x0;
      if (lVar6 != 0) {
        local_30 = (longlong *)FUN_18000f3a0(lVar6,8);
        *local_30 = lVar6;
      }
      FUN_18000df50(&local_38,param_1);
      *(undefined4 *)param_1 = 0;
      FUN_18000df50(param_1,param_2);
      plVar5 = local_30;
      if (param_2 != &local_38) {
        plVar5 = (longlong *)param_2[1];
        param_2[1] = local_30;
        *(undefined4 *)param_2 = (undefined4)local_38;
        *(undefined4 *)((longlong)param_2 + 4) = local_38._4_4_;
      }
      if ((plVar5 != (longlong *)0x0) && (*plVar5 == 0)) {
        operator_delete__(plVar5);
      }
    }
  }
  return;
}

