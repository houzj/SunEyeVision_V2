
void FUN_1801c9280(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  void *pvVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong *plVar5;
  undefined8 uVar6;
  
  uVar6 = 0xfffffffffffffffe;
  *param_1 = google::protobuf::DynamicMessageFactory::vftable;
  plVar5 = (longlong *)**(longlong **)param_1[3];
  if (plVar5 != *(longlong **)param_1[3]) {
    do {
      pvVar1 = (void *)plVar5[3];
      if (pvVar1 != (void *)0x0) {
        puVar2 = *(undefined8 **)((longlong)pvVar1 + 0x40);
        if (puVar2 != (undefined8 *)0x0) {
          (**(code **)*puVar2)(puVar2,1,param_3,param_4,uVar6);
        }
        operator_delete(*(void **)((longlong)pvVar1 + 0x48));
        puVar2 = *(undefined8 **)((longlong)pvVar1 + 0x38);
        if (puVar2 != (undefined8 *)0x0) {
          (**(code **)*puVar2)(puVar2,1);
        }
        operator_delete__(*(void **)((longlong)pvVar1 + 0x30));
        operator_delete(pvVar1);
      }
      plVar5 = (longlong *)*plVar5;
    } while (plVar5 != (longlong *)*(longlong *)param_1[3]);
  }
  FUN_180193c80(param_1 + 4);
  plVar5 = (longlong *)param_1[3];
  if (plVar5 != (longlong *)0x0) {
    if ((void *)plVar5[2] != (void *)0x0) {
      operator_delete((void *)plVar5[2]);
      plVar5[2] = 0;
      plVar5[3] = 0;
      plVar5[4] = 0;
    }
    plVar3 = (longlong *)*plVar5;
    plVar4 = (longlong *)*plVar3;
    *plVar3 = (longlong)plVar3;
    *(longlong *)(*plVar5 + 8) = *plVar5;
    plVar5[1] = 0;
    if (plVar4 != (longlong *)*plVar5) {
      do {
        plVar3 = (longlong *)*plVar4;
        operator_delete(plVar4);
        plVar4 = plVar3;
      } while (plVar3 != (longlong *)*plVar5);
    }
    operator_delete((void *)*plVar5);
    operator_delete(plVar5);
  }
  FUN_1801694b0(param_1);
  return;
}

