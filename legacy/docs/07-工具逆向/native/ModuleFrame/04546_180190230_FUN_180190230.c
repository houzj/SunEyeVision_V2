
void FUN_180190230(undefined8 *param_1)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  
  puVar1 = (undefined8 *)param_1[1];
  puVar2 = (undefined8 *)*param_1;
  if (puVar2 == puVar1) {
    param_1[1] = puVar2;
    return;
  }
  do {
    if (0xf < (ulonglong)puVar2[3]) {
      operator_delete((void *)*puVar2);
    }
    puVar2[3] = 0xf;
    puVar2[2] = 0;
    *(undefined1 *)puVar2 = 0;
    puVar2 = puVar2 + 4;
  } while (puVar2 != puVar1);
  param_1[1] = *param_1;
  return;
}

