
undefined8 FUN_1805fd950(longlong param_1,undefined8 param_2)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  
  if (*(longlong *)(param_1 + 0x40) - *(longlong *)(param_1 + 0x38) < 0x10) {
    FUN_1805fdf10(param_1 + 0x20);
  }
  puVar1 = *(undefined8 **)(param_1 + 0x38);
  puVar2 = puVar1 + 2;
  *(undefined8 **)(param_1 + 0x38) = puVar2;
  if (puVar1 != (undefined8 *)0x0) {
    puVar1[1] = 0;
    puVar2 = (undefined8 *)0x216;
    *(undefined2 *)((longlong)puVar1 + 0xe) = 0x216;
    *puVar1 = param_2;
  }
  return CONCAT71((int7)((ulonglong)puVar2 >> 8),1);
}

