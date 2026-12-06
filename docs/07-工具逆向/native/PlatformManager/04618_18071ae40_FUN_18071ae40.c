
void FUN_18071ae40(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong *plVar5;
  undefined8 uVar6;
  
  uVar6 = 0xfffffffffffffffe;
  *param_1 = &UNK_18076f968;
  plVar5 = (longlong *)**(longlong **)param_1[3];
  if (plVar5 != *(longlong **)param_1[3]) {
    do {
      lVar1 = plVar5[3];
      if (lVar1 != 0) {
        puVar2 = *(undefined8 **)(lVar1 + 0x40);
        if (puVar2 != (undefined8 *)0x0) {
          (**(code **)*puVar2)(puVar2,1,param_3,param_4,uVar6);
        }
        func_0x000180745cac(*(undefined8 *)(lVar1 + 0x48));
        puVar2 = *(undefined8 **)(lVar1 + 0x38);
        if (puVar2 != (undefined8 *)0x0) {
          (**(code **)*puVar2)(puVar2,1);
        }
        func_0x000180745ca0(*(undefined8 *)(lVar1 + 0x30));
        func_0x000180745cac(lVar1);
      }
      plVar5 = (longlong *)*plVar5;
    } while (plVar5 != (longlong *)*(longlong *)param_1[3]);
  }
  FUN_1806e5610(param_1 + 4);
  plVar5 = (longlong *)param_1[3];
  if (plVar5 != (longlong *)0x0) {
    if (plVar5[2] != 0) {
      func_0x000180745cac();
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
        plVar4 = (longlong *)*plVar4;
        func_0x000180745cac();
      } while (plVar4 != (longlong *)*plVar5);
    }
    func_0x000180745cac(*plVar5);
    func_0x000180745cac(plVar5);
  }
  *param_1 = &UNK_180762160;
  return;
}

