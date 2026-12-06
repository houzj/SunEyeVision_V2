
undefined8 * FUN_1800af280(undefined8 *param_1,undefined4 param_2)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 uVar3;
  longlong *plVar4;
  undefined8 *puVar5;
  HANDLE pvVar6;
  undefined8 local_60;
  longlong *plStack_58;
  undefined8 local_50;
  longlong *plStack_48;
  undefined8 local_40;
  undefined8 uStack_38;
  
  FUN_18001f980();
  *param_1 = CLoopTopology::vftable;
  puVar5 = operator_new(0x128);
  if (puVar5 == (undefined8 *)0x0) {
    puVar5 = (undefined8 *)0x0;
  }
  else {
    FUN_18001dc50(puVar5);
    *puVar5 = CVirtualSourceNode::vftable;
    *(undefined4 *)(puVar5 + 6) = 1;
    *(undefined4 *)(puVar5 + 5) = param_2;
  }
  local_60 = 0;
  plStack_58 = (longlong *)0x0;
  FUN_180020f50(&local_60,puVar5);
  FUN_18001d870(param_1 + 1,&local_60);
  plVar4 = plStack_58;
  if (plStack_58 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_58 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plStack_58)(plStack_58);
      LOCK();
      piVar2 = (int *)((longlong)plVar4 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_58 + 8))();
      }
    }
  }
  puVar5 = operator_new(0x130);
  if (puVar5 == (undefined8 *)0x0) {
    puVar5 = (undefined8 *)0x0;
  }
  else {
    FUN_18001dc50(puVar5);
    *puVar5 = CVirtualTargetNode::vftable;
    pvVar6 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
    puVar5[0x25] = pvVar6;
    *(undefined4 *)(puVar5 + 6) = 2;
    *(undefined4 *)(puVar5 + 5) = param_2;
  }
  local_50 = 0;
  plStack_48 = (longlong *)0x0;
  FUN_180020fc0(&local_50,puVar5);
  FUN_18001d870(param_1 + 3,&local_50);
  plVar4 = plStack_48;
  if (plStack_48 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_48 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plStack_48)(plStack_48);
      LOCK();
      piVar2 = (int *)((longlong)plVar4 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_48 + 8))();
      }
    }
  }
  local_40 = 0;
  uStack_38 = 0;
  uVar3 = param_1[3];
  if (param_1[4] != 0) {
    LOCK();
    piVar2 = (int *)(param_1[4] + 8);
    *piVar2 = *piVar2 + 1;
    UNLOCK();
  }
  FUN_180015c40(&local_40,uVar3);
  FUN_18001dfd0(param_1[1],&local_40);
  return param_1;
}

