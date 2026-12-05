
undefined4 FUN_180736960(longlong param_1)

{
  longlong *plVar1;
  undefined4 uVar2;
  
  uVar2 = 0;
  if (param_1 == 0) {
    return 0xffffff9a;
  }
  plVar1 = *(longlong **)(param_1 + 0x110);
  if (plVar1 == (longlong *)0x0) {
    return 0xffffff9a;
  }
  if (((plVar1[0x14] == 0) && ((int)plVar1[0x23] == 0)) &&
     (uVar2 = 0, (int)plVar1[0x12] != *(int *)((longlong)plVar1 + 0x94))) {
    uVar2 = 0xffffff97;
  }
  if (*plVar1 != 0) {
    free();
  }
  *plVar1 = 0;
  if ((int)plVar1[0xd] == 8) {
    FUN_18073b4e0(plVar1 + 1);
  }
  *(undefined4 *)(plVar1 + 0xd) = 0;
  free(plVar1);
  *(undefined8 *)(param_1 + 0x110) = 0;
  return uVar2;
}

