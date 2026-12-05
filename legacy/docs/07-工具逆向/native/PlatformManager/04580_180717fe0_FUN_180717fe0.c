
void FUN_180717fe0(longlong param_1)

{
  undefined8 *puVar1;
  
  puVar1 = *(undefined8 **)(param_1 + 0x18);
  if ((puVar1 != puRam000000018085ce30) && (puVar1 != (undefined8 *)0x0)) {
    if (0xf < (ulonglong)puVar1[3]) {
      func_0x000180745cac(*puVar1);
    }
    puVar1[3] = 0xf;
    puVar1[2] = 0;
    *(undefined1 *)puVar1 = 0;
    func_0x000180745cac(puVar1);
  }
  *(undefined8 *)(param_1 + 0x18) = 0;
  puVar1 = *(undefined8 **)(param_1 + 0x28);
  if ((puVar1 != puRam000000018085ce30) && (puVar1 != (undefined8 *)0x0)) {
    if (0xf < (ulonglong)puVar1[3]) {
      func_0x000180745cac(*puVar1);
    }
    puVar1[3] = 0xf;
    puVar1[2] = 0;
    *(undefined1 *)puVar1 = 0;
    func_0x000180745cac(puVar1);
  }
  *(undefined8 *)(param_1 + 0x28) = 0;
  puVar1 = *(undefined8 **)(param_1 + 0x30);
  if ((puVar1 != puRam000000018085ce30) && (puVar1 != (undefined8 *)0x0)) {
    if (0xf < (ulonglong)puVar1[3]) {
      func_0x000180745cac(*puVar1);
    }
    puVar1[3] = 0xf;
    puVar1[2] = 0;
    *(undefined1 *)puVar1 = 0;
    func_0x000180745cac(puVar1);
  }
  *(undefined8 *)(param_1 + 0x30) = 0;
  puVar1 = *(undefined8 **)(param_1 + 0x40);
  if ((puVar1 != puRam000000018085ce30) && (puVar1 != (undefined8 *)0x0)) {
    if (0xf < (ulonglong)puVar1[3]) {
      func_0x000180745cac(*puVar1);
    }
    puVar1[3] = 0xf;
    puVar1[2] = 0;
    *(undefined1 *)puVar1 = 0;
    func_0x000180745cac(puVar1);
  }
  *(undefined8 *)(param_1 + 0x40) = 0;
  puVar1 = *(undefined8 **)(param_1 + 0x48);
  if ((puVar1 != puRam000000018085ce30) && (puVar1 != (undefined8 *)0x0)) {
    if (0xf < (ulonglong)puVar1[3]) {
      func_0x000180745cac(*puVar1);
    }
    puVar1[3] = 0xf;
    puVar1[2] = 0;
    *(undefined1 *)puVar1 = 0;
    func_0x000180745cac(puVar1);
  }
  *(undefined8 *)(param_1 + 0x48) = 0;
  if ((param_1 != lRam000000018085d120) &&
     (puVar1 = *(undefined8 **)(param_1 + 0x50), puVar1 != (undefined8 *)0x0)) {
    (**(code **)*puVar1)(puVar1,1);
  }
  return;
}

