
void FUN_1801a5200(longlong param_1)

{
  undefined8 uVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  if (*(int *)(param_1 + 4) == 3) {
    puVar2 = operator_new(0x20);
    if (puVar2 == (undefined8 *)0x0) {
      puVar2 = (undefined8 *)0x0;
    }
    else {
      uVar1 = *(undefined8 *)(param_1 + 8);
      puVar2[3] = 0xf;
      puVar2[2] = 0;
      *(undefined1 *)puVar2 = 0;
      FUN_180006470(puVar2,uVar1,0,0xffffffffffffffff,uVar3);
    }
  }
  else {
    if (*(int *)(param_1 + 4) != 4) {
      return;
    }
    puVar2 = operator_new(8);
    if (puVar2 == (undefined8 *)0x0) {
      puVar2 = (undefined8 *)0x0;
    }
    else {
      *puVar2 = 0;
    }
    FUN_1801a5320(puVar2,*(undefined8 *)(param_1 + 8));
  }
  *(undefined8 **)(param_1 + 8) = puVar2;
  return;
}

