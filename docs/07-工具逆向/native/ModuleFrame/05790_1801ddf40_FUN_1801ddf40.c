
undefined1 FUN_1801ddf40(longlong param_1,undefined8 param_2,undefined8 *param_3)

{
  undefined8 uVar1;
  undefined8 *puVar2;
  
  puVar2 = (undefined8 *)FUN_1801ddf80(*(undefined8 *)(param_1 + 8));
  if (puVar2 == (undefined8 *)0x0) {
    return 0;
  }
  uVar1 = puVar2[1];
  *param_3 = *puVar2;
  param_3[1] = uVar1;
  uVar1 = puVar2[3];
  param_3[2] = puVar2[2];
  param_3[3] = uVar1;
  return 1;
}

