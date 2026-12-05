
void FUN_180581b10(undefined8 *param_1)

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
    if (7 < (ulonglong)puVar2[3]) {
      __3_YAXPEAX_Z(*puVar2);
    }
    puVar2[3] = 7;
    puVar2[2] = 0;
    *(undefined2 *)puVar2 = 0;
    puVar2 = puVar2 + 4;
  } while (puVar2 != puVar1);
  param_1[1] = *param_1;
  return;
}

