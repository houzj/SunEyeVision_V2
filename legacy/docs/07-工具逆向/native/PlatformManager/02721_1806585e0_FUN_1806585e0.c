
void FUN_1806585e0(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3)

{
  undefined8 *puVar1;
  
  puVar1 = (undefined8 *)*param_1;
  if ((puVar1 != param_2) && (puVar1 != (undefined8 *)0x0)) {
    if (0xf < (ulonglong)puVar1[3]) {
      __3_YAXPEAX_Z(*puVar1);
    }
    puVar1[3] = 0xf;
    puVar1[2] = 0;
    *(undefined1 *)puVar1 = 0;
    __3_YAXPEAX_Z(puVar1);
  }
  if (param_3 != (undefined8 *)0x0) {
    param_2 = param_3;
  }
  *param_1 = param_2;
  return;
}

