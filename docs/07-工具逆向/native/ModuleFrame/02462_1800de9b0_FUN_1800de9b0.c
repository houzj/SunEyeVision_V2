
undefined8 FUN_1800de9b0(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined4 uVar4;
  HANDLE pvVar5;
  undefined4 *puVar6;
  undefined8 uVar7;
  undefined8 local_20;
  longlong *plStack_18;
  
  if (*(longlong *)(param_1 + 0x80) == 0) {
    pvVar5 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,1,(LPCWSTR)0x0);
    *(HANDLE *)(param_1 + 0x80) = pvVar5;
  }
  if (*(longlong *)(param_1 + 0x88) == 0) {
    pvVar5 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,1,(LPCWSTR)0x0);
    *(HANDLE *)(param_1 + 0x88) = pvVar5;
  }
  if ((*(longlong *)(param_1 + 0x80) == 0) || (*(longlong *)(param_1 + 0x88) == 0)) {
    uVar7 = 0xe0000002;
  }
  else {
    if (*(longlong *)(param_1 + 0xf0) == 0) {
      puVar6 = operator_new(0x10);
      if (puVar6 == (undefined4 *)0x0) {
        puVar6 = (undefined4 *)0x0;
      }
      else {
        uVar7 = *(undefined8 *)(param_1 + 0x198);
        *puVar6 = *(undefined4 *)(param_1 + 0x50);
        *(undefined8 *)(puVar6 + 2) = uVar7;
        uVar4 = FUN_18007c7f0();
        puVar6[1] = uVar4;
        uVar7 = FUN_18008e7e0(uVar7);
        FUN_1800cb5b0(uVar7,puVar6[1]);
      }
      local_20 = 0;
      plStack_18 = (longlong *)0x0;
      FUN_1800e2e60(&local_20,puVar6);
      FUN_18001d870(param_1 + 0xf0,&local_20);
      plVar3 = plStack_18;
      if (plStack_18 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_18 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_18)(plStack_18);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_18 + 8))();
          }
        }
      }
    }
    uVar7 = 0;
  }
  return uVar7;
}

