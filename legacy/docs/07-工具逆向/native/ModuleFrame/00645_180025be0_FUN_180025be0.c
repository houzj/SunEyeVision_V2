
void FUN_180025be0(longlong param_1,longlong param_2,longlong param_3,ulonglong param_4)

{
  int iVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong *plVar5;
  longlong local_res10;
  longlong *local_res18;
  
  local_res10 = param_2;
  plVar2 = operator_new(0x30);
  plVar4 = (longlong *)0x0;
  plVar5 = plVar4;
  if (plVar2 != (longlong *)0x0) {
    plVar2[3] = 0;
    plVar2[4] = 0;
    plVar2[5] = 0;
    plVar5 = plVar2;
  }
  *plVar5 = local_res10;
  plVar5[1] = param_3;
  plVar5[2] = param_4;
  iVar1 = *(int *)(param_3 + 0x44);
  local_res18 = plVar5;
  if (iVar1 != -1) {
    FUN_180025be0(param_1,local_res10,
                  *(undefined8 *)(*(longlong *)(param_1 + 0x3b8) + (longlong)iVar1 * 8),
                  (longlong)iVar1);
  }
  iVar1 = *(int *)(param_3 + 0x48);
  if (iVar1 != -1) {
    FUN_180025be0(param_1,local_res10,
                  *(undefined8 *)(*(longlong *)(param_1 + 0x3b8) + (longlong)iVar1 * 8),
                  (longlong)iVar1);
  }
  iVar1 = *(int *)(param_3 + 0x4c);
  if (iVar1 != -1) {
    FUN_180025be0(param_1,plVar5,
                  *(undefined8 *)(*(longlong *)(param_1 + 0x3b8) + (longlong)iVar1 * 8),
                  (longlong)iVar1);
  }
  plVar5 = (longlong *)(local_res10 + 0x18);
  plVar2 = (longlong *)(*(longlong *)(local_res10 + 0x20) - *(longlong *)(local_res10 + 0x18) >> 3);
  if (plVar2 != (longlong *)0x0) {
    plVar3 = (longlong *)*plVar5;
    do {
      if (param_4 < *(ulonglong *)(*plVar3 + 0x10)) break;
      plVar4 = (longlong *)((longlong)plVar4 + 1);
      plVar3 = plVar3 + 1;
    } while (plVar4 < plVar2);
  }
  FUN_1800351a0(plVar5,&local_res10,*plVar5 + (longlong)plVar4 * 8);
  FUN_180025d10();
  return;
}

