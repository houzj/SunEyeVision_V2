
void FUN_1806ff190(longlong *param_1)

{
  longlong *plVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  
  plVar1 = (longlong *)*param_1;
  plVar3 = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(longlong *)(*param_1 + 8) = *param_1;
  param_1[1] = 0;
  if (plVar3 != (longlong *)*param_1) {
    do {
      plVar1 = (longlong *)*plVar3;
      if (((int)plVar3[3] == 9) && (puVar2 = (undefined8 *)plVar3[2], puVar2 != (undefined8 *)0x0))
      {
        if (0xf < (ulonglong)puVar2[3]) {
          func_0x000180745cac(*puVar2);
        }
        puVar2[3] = 0xf;
        puVar2[2] = 0;
        *(undefined1 *)puVar2 = 0;
        func_0x000180745cac(puVar2);
      }
      if (param_1[2] == 0) {
        free(plVar3);
      }
      plVar3 = plVar1;
    } while (plVar1 != (longlong *)*param_1);
  }
  return;
}

