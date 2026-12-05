
void FUN_1800d3580(longlong param_1)

{
  int *piVar1;
  longlong *plVar2;
  longlong *plVar3;
  undefined1 local_res18 [8];
  undefined1 local_res20 [8];
  undefined1 local_40 [8];
  undefined1 local_38 [8];
  undefined1 local_30 [8];
  undefined1 local_28 [16];
  
  FUN_1800d3fc0();
  FUN_1801e5300(param_1);
  plVar2 = *(longlong **)(param_1 + 0xd8);
  if (plVar2 != (longlong *)0x0) {
    LOCK();
    plVar3 = plVar2 + 1;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)*plVar3 == 0) {
      (**(code **)*plVar2)(plVar2);
      LOCK();
      piVar1 = (int *)((longlong)plVar2 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plVar2 + 8))(plVar2);
      }
    }
  }
  *(undefined8 *)(param_1 + 0xa0) = vm::ModuleResultPack::vftable;
  FUN_180006b00(param_1 + 0xb8);
  FUN_180001b70(param_1 + 0xa8);
  *(undefined8 *)(param_1 + 0xa0) = google::protobuf::MessageLite::vftable;
  FUN_180092660(param_1 + 0x90,local_res18,**(undefined8 **)(param_1 + 0x90),
                *(undefined8 **)(param_1 + 0x90));
  operator_delete(*(void **)(param_1 + 0x90));
  FUN_18006ed20(param_1 + 0x80,local_res20,**(undefined8 **)(param_1 + 0x80),
                *(undefined8 **)(param_1 + 0x80));
  operator_delete(*(void **)(param_1 + 0x80));
  FUN_18006f0c0(param_1 + 0x70,local_40,**(undefined8 **)(param_1 + 0x70),
                *(undefined8 **)(param_1 + 0x70));
  operator_delete(*(void **)(param_1 + 0x70));
  FUN_1800d6a10(param_1 + 0x60,local_38,**(undefined8 **)(param_1 + 0x60),
                *(undefined8 **)(param_1 + 0x60));
  operator_delete(*(void **)(param_1 + 0x60));
  plVar2 = *(longlong **)(param_1 + 0x50);
  plVar3 = (longlong *)*plVar2;
  *plVar2 = (longlong)plVar2;
  *(longlong *)(*(longlong *)(param_1 + 0x50) + 8) = *(longlong *)(param_1 + 0x50);
  *(undefined8 *)(param_1 + 0x58) = 0;
  if (plVar3 != *(longlong **)(param_1 + 0x50)) {
    do {
      plVar2 = (longlong *)*plVar3;
      operator_delete(plVar3);
      plVar3 = plVar2;
    } while (plVar2 != (longlong *)*(longlong *)(param_1 + 0x50));
  }
  operator_delete(*(void **)(param_1 + 0x50));
  FUN_180092660(param_1 + 0x30,local_30,**(undefined8 **)(param_1 + 0x30),
                *(undefined8 **)(param_1 + 0x30));
  operator_delete(*(void **)(param_1 + 0x30));
  FUN_180092660(param_1 + 0x20,local_28,**(undefined8 **)(param_1 + 0x20),
                *(undefined8 **)(param_1 + 0x20));
                    /* WARNING: Could not recover jumptable at 0x0001800d3733. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete(*(void **)(param_1 + 0x20));
  return;
}

