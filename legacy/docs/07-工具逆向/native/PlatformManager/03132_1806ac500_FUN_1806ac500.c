
void FUN_1806ac500(longlong param_1)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  
  puVar2 = *(undefined8 **)(param_1 + 0x28);
  if (puVar2 == (undefined8 *)0x0) {
    *(undefined8 *)(param_1 + 0x28) = 0;
    *(undefined8 *)(param_1 + 0x30) = 0;
    return;
  }
  do {
    puVar1 = (undefined8 *)puVar2[9];
    (**(code **)*puVar2)(puVar2,1);
    puVar2 = puVar1;
  } while (puVar1 != (undefined8 *)0x0);
  *(undefined8 *)(param_1 + 0x28) = 0;
  *(undefined8 *)(param_1 + 0x30) = 0;
  return;
}

