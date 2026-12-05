
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 * FUN_1806ac560(longlong *param_1,undefined8 *param_2)

{
  longlong lVar1;
  longlong lVar2;
  longlong *plVar3;
  longlong lVar4;
  
  if (*(int *)(param_2 + 4) != 0) {
    param_2[3] = param_1;
    param_2[8] = param_1[6];
    param_2[9] = 0;
    if (param_1[6] != 0) {
      *(undefined8 **)(param_1[6] + 0x48) = param_2;
      param_1[6] = (longlong)param_2;
      return param_2;
    }
    param_1[5] = (longlong)param_2;
    param_1[6] = (longlong)param_2;
    return param_2;
  }
  (**(code **)*param_2)(param_2,1);
  plVar3 = param_1;
  if (param_1 != (longlong *)0x0) {
    while( true ) {
      lVar2 = (**(code **)(*plVar3 + 0x20))(plVar3);
      if (lVar2 != 0) break;
      plVar3 = (longlong *)plVar3[3];
      if (plVar3 == (longlong *)0x0) {
        return (undefined8 *)0x0;
      }
    }
    lVar2 = (**(code **)(*plVar3 + 0x20))(plVar3);
    if (lVar2 != 0) {
      do {
        lVar2 = (**(code **)(*param_1 + 0x20))(param_1);
        if (lVar2 != 0) {
          lVar2 = (**(code **)(*param_1 + 0x20))(param_1);
          goto code_r0x0001806ac5ea;
        }
        param_1 = (longlong *)param_1[3];
      } while (param_1 != (longlong *)0x0);
      lVar2 = 0;
code_r0x0001806ac5ea:
      lVar1 = _UNK_1807c8688;
      if (*(char *)(lVar2 + 0x50) == '\0') {
        *(undefined1 *)(lVar2 + 0x50) = 1;
        *(undefined4 *)(lVar2 + 0x54) = 0xf;
        lVar4 = -1;
        do {
          lVar4 = lVar4 + 1;
        } while (*(char *)(lVar1 + lVar4) != '\0');
        FUN_1806aba90(lVar2 + 0x58);
        *(undefined8 *)(lVar2 + 100) = 0xffffffffffffffff;
      }
    }
  }
  return (undefined8 *)0x0;
}

