
void FUN_1806fe900(longlong param_1,longlong *param_2)

{
  undefined8 *puVar1;
  
  *(longlong *)param_2[1] = *param_2;
  *(longlong *)(*param_2 + 8) = param_2[1];
  *(longlong *)(param_1 + 8) = *(longlong *)(param_1 + 8) + -1;
  if (((int)param_2[3] == 9) && (puVar1 = (undefined8 *)param_2[2], puVar1 != (undefined8 *)0x0)) {
    if (0xf < (ulonglong)puVar1[3]) {
      func_0x000180745cac(*puVar1);
    }
    puVar1[3] = 0xf;
    puVar1[2] = 0;
    *(undefined1 *)puVar1 = 0;
    func_0x000180745cac(puVar1);
  }
  if (*(longlong *)(param_1 + 0x10) == 0) {
    free(param_2);
  }
  return;
}

